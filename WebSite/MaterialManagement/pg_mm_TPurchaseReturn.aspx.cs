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
namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TPurchaseReturn : System.Web.UI.Page
    {
        //*** Replace MM_tPurchaseReturndetail With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration
        const byte pconstDataSet_Table_MM_TPurchaseReturn = 0;
        const byte pconstDataSet_Table_MM_TPurchaseReturnDetail = 0;
        const string pconst_grdBlankSpace = "&nbsp;";

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Finance objWS_Finance;
        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        const byte varConstNewRow = 0;
        const byte varConstOrganizationUnit = 1;
        const byte varConstWarehouse = 2;
        const byte varConstStorageLocation = 3;

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_PurchaseReturnDetailID = "PurchaseReturnDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_PurchaseReturnID = "PurchaseReturnID";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_ItemNatureID = "ItemNatureID";
        const string pconst_grdItemInformation_ItemNature = "ItemNature";
        const string pconst_grdItemInformation_BarcodeID = "BarcodeID";
        const string pconst_grdItemInformation_BarcodeNo = "BarcodeNo";
        const string pconst_grdItemInformation_BarcodeDetailID = "BarcodeDetailID";
        const string pconst_grdItemInformation_ItemID = "ItemID";
        const string pconst_grdItemInformation_ItemIDComp = "ItemID";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item";
        const string pconst_grdItemInformation_ItemComp = "Item";
        const string pconst_grdItemInformation_Item1 = "Item1";
        const string pconst_grdItemInformation_Item1Comp = "Item1";

        const string pconst_grdItemInformation_RevenueTypeAccountDefinationID = "RevenueTypeAccountDefinationID";
        const string pconst_grdItemInformation_RevenueTypeAccountDefinationCode = "RevenueTypeAccountDefinationCode";
        const string pconst_grdItemInformation_RevenueTypeAccountDefination = "RevenueTypeAccountDefination";

        const string pconst_grdItemInformation_ClassManagementID = "ClassManagementID";
        const string pconst_grdItemInformation_UOMID = "UOMID";
        const string pconst_grdItemInformation_UOMCode = "UOMCode";
        const string pconst_grdItemInformation_UOM = "UOM";
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_ReferenceUnits = "RefDocUnits";
        const string pconst_grdItemInformation_ReturnUnits = "ReturnUnits";
        const string pconst_grdItemInformation_PendingUnits = "RefDocBalanceUnits";
        const string pconst_grdItemInformation_DebitUnits = "DebitNoteUnits";
        const string pconst_grdItemInformation_PriceListID = "PriceListID";
        const string pconst_grdItemInformation_PriceListCode = "PriceListCode@";
        const string pconst_grdItemInformation_PriceList = "PriceList$$";
        const string pconst_grdItemInformation_Rate = "Rate";
        const string pconst_grdItemInformation_Amount = "Amount";
        const string pconst_grdItemInformation_BalanceAmount = "BalanceAmount";
        const string pconst_grdItemInformation_BaseUOMUnitsRate = "BaseUOMUnitsRate";
        const string pconst_grdItemInformation_StockTypeID = "StockTypeID";
        const string pconst_grdItemInformation_StockTypeIDComp = "StockTypeID#";
        const string pconst_grdItemInformation_StockSubTypeID = "StockSubTypeID";
        const string pconst_grdItemInformation_StockSubTypeIDComp = "StockSubTypeID#";
        const string pconst_grdItemInformation_StockStatusID = "StockStatusID";
        const string pconst_grdItemInformation_StockStatusIDComp = "StockStatusID#";
        const string pconst_grdItemInformation_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdItemInformation_OrganizationUnitCode = "OrganizationUnitCode@";
        const string pconst_grdItemInformation_OrganizationUnit = "OrganizationUnit$$";
        const string pconst_grdItemInformation_WarehouseID = "WarehouseID";
        const string pconst_grdItemInformation_WarehouseCode = "WarehouseCode@";
        const string pconst_grdItemInformation_Warehouse = "Warehouse$$";
        const string pconst_grdItemInformation_StorageLocationIDComp = "StorageLocationID";
        const string pconst_grdItemInformation_StorageLocationID = "StorageLocationID";
        const string pconst_grdItemInformation_StorageLocationCode = "StorageLocationCode@";
        const string pconst_grdItemInformation_StorageLocation = "StorageLocation$$";
        const string pconst_grdItemInformation_GroupTCDID = "GroupTCDID";
        const string pconst_grdItemInformation_GroupTCDCode = "GroupTCDCode@";
        const string pconst_grdItemInformation_GroupTCD = "GroupTCD$$";
        const string pconst_grdItemInformation_Cost = "Cost";
        const string pconst_grdItemInformation_TCDAmount = "TCDAmount";
        const string pconst_grdItemInformation_ItemTCDAmount = "ItemTCDAmount";
        const string pconst_grdItemInformation_ItemDiscountAmount = "ItemTCDDiscountAmount";
        const string pconst_grdItemInformation_SuspenseAmount = "SuspenseAmount";
        const string pconst_grdItemInformation_NetAmount = "NetAmount";
        const string pconst_grdItemInformation_NetRate = "NetRate";
        const string pconst_grdItemInformation_RefDocSoftwaresubcomponentID = "RefDocSoftwaresubcomponentID";
        const string pconst_grdItemInformation_RefDocID = "RefDocID";
        const string pconst_grdItemInformation_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdItemInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdItemInformation_RefRefDocSoftwaresubcomponent = "RefDocSoftwaresubcomponent";
        const string pconst_grdItemInformation_GRINVNo = "GRINVNo";
        const string pconst_grdItemInformation_GRINVDate = "GRINVDate";
        const string pconst_grdItemInformation_RefDocNo = "RefDocNo";
        const string pconst_grdItemInformation_RefDocDate = "RefDocDate";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_AutoAdjustedInvoiceAmount = "AutoAdjustedInvoiceAmount";
        const string pconst_grdItemInformation_DebitNoteAmount = "DebitNoteAmount";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";

        const string pconst_grdItemInformation_IGSTRate = "IGSTRate";
        const string pconst_grdItemInformation_IGSTAmount = "IGSTAmount";
        const string pconst_grdItemInformation_CGSTRate = "CGSTRate";
        const string pconst_grdItemInformation_CGSTAmount = "CGSTAmount";
        const string pconst_grdItemInformation_SGSTRate = "SGSTRate";
        const string pconst_grdItemInformation_SGSTAmount = "SGSTAmount";
        const string pconst_grdItemInformation_Type = "Type";

        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_PurchaseReturnDetailID = 2;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdItemInformation_ColIndex_PurchaseReturnID = 4;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 5;
        const int pconst_grdItemInformation_ColIndex_ItemNatureID = 6;
        const int pconst_grdItemInformation_ColIndex_ItemNature = 7;
        const int pconst_grdItemInformation_ColIndex_BarcodeID = 8;
        const int pconst_grdItemInformation_ColIndex_BarcodeNo = 9;
        const int pconst_grdItemInformation_ColIndex_BarcodeDetailID = 10;
        const int pconst_grdItemInformation_ColIndex_ItemID = 11;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 12;
        const int pconst_grdItemInformation_ColIndex_Item = 13;
        const int pconst_grdItemInformation_ColIndex_Item1 = 14;

        const int pconst_grdItemInformation_ColIndex_RevenueTypeAccountDefinationID = 15;
        const int pconst_grdItemInformation_ColIndex_RevenueTypeAccountDefinationCode = 16;
        const int pconst_grdItemInformation_ColIndex_RevenueTypeAccountDefination = 17;

        const int pconst_grdItemInformation_ColIndex_ClassManagementID = 18;
        const int pconst_grdItemInformation_ColIndex_UOMID = 19;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 20;
        const int pconst_grdItemInformation_ColIndex_UOM = 21;
        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 22;
        const int pconst_grdItemInformation_ColIndex_ReferenceUnits = 23;
        const int pconst_grdItemInformation_ColIndex_ReturnUnits = 24;
        const int pconst_grdItemInformation_ColIndex_PendingUnits = 25;
        const int pconst_grdItemInformation_ColIndex_DebitUnits = 26;
        const int pconst_grdItemInformation_ColIndex_PriceListID = 27;
        const int pconst_grdItemInformation_ColIndex_PriceListCode = 28;
        const int pconst_grdItemInformation_ColIndex_PriceList = 29;
        const int pconst_grdItemInformation_ColIndex_Rate = 30;
        const int pconst_grdItemInformation_ColIndex_Amount = 31;
        const int pconst_grdItemInformation_ColIndex_BalanceAmount = 32;

        const int pconst_grdItemInformation_ColIndex_BaseUOMUnitsRate = 33;
        const int pconst_grdItemInformation_ColIndex_StockTypeID = 34;
        const int pconst_grdItemInformation_ColIndex_StockType = 35;
        const int pconst_grdItemInformation_ColIndex_StockSubTypeID = 36;
        const int pconst_grdItemInformation_ColIndex_StockSubType = 37;
        const int pconst_grdItemInformation_ColIndex_StockStatusID = 38;
        const int pconst_grdItemInformation_ColIndex_StockStatus = 39;
        const int pconst_grdItemInformation_ColIndex_OrganizationUnitID = 40;
        const int pconst_grdItemInformation_ColIndex_OrganizationUnitCode = 41;
        const int pconst_grdItemInformation_ColIndex_OrganizationUnit = 42;
        const int pconst_grdItemInformation_ColIndex_WarehouseID = 43;
        const int pconst_grdItemInformation_ColIndex_WarehouseCode = 44;
        const int pconst_grdItemInformation_ColIndex_Warehouse = 45;
        const int pconst_grdItemInformation_ColIndex_StorageLocationID = 46;
        const int pconst_grdItemInformation_ColIndex_StorageLocationCode = 47;
        const int pconst_grdItemInformation_ColIndex_StorageLocation = 48;
        const int pconst_grdItemInformation_ColIndex_GroupTCDID = 49;
        const int pconst_grdItemInformation_ColIndex_GroupTCDCode = 50;
        const int pconst_grdItemInformation_ColIndex_GroupTCD = 51;
        const int pconst_grdItemInformation_ColIndex_Cost = 52;
        const int pconst_grdItemInformation_ColIndex_TCDAmount = 53;
        const int pconst_grdItemInformation_ColIndex_ItemTCDAmount = 54;
        const int pconst_grdItemInformation_ColIndex_ItemTCDDiscountAmount = 55;
        const int pconst_grdItemInformation_ColIndex_SuspenseAmount = 56;
        const int pconst_grdItemInformation_ColIndex_NetAmount = 57;
        const int pconst_grdItemInformation_ColIndex_NetRate = 58;
        const int pconst_grdItemInformation_ColIndex_RefDocSoftwaresubcomponentID = 59;
        const int pconst_grdItemInformation_ColIndex_RefDocID = 60;
        const int pconst_grdItemInformation_ColIndex_RefDocDetailID = 61;
        const int pconst_grdItemInformation_ColIndex_RefDocReferenceID = 62;
        const int pconst_grdItemInformation_ColIndex_RefRefDocSoftwaresubcomponent = 63;
        const int pconst_grdItemInformation_ColIndex_GRINVNo = 64;
        const int pconst_grdItemInformation_ColIndex_GRINVDate = 65;
        const int pconst_grdItemInformation_ColIndex_RefDocNo = 66;
        const int pconst_grdItemInformation_ColIndex_RefDocDate = 67;
        const int pconst_grdItemInformation_ColIndex_Remark = 68;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 69;
        const int pconst_grdItemInformation_ColIndex_AutoAdjustedInvoiceAmount = 70;
        const int pconst_grdItemInformation_ColIndex_DebitNoteAmount = 71;
        const int pconst_grdItemInformation_ColIndex_Createdby = 72;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 73;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 74;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 75;


        const int pconst_grdItemInformation_ColIndex_BarcodeshelvesID = 76;
        const int pconst_grdItemInformation_ColIndex_CGSTRate = 77;
        const int pconst_grdItemInformation_ColIndex_CGSTAmount = 78;
        const int pconst_grdItemInformation_ColIndex_SGSTRate = 79;
        const int pconst_grdItemInformation_ColIndex_SGSTAmount = 80;
        const int pconst_grdItemInformation_ColIndex_IGSTRate = 81;
        const int pconst_grdItemInformation_ColIndex_IGSTAmount = 82;
        const int pconst_grdItemInformation_ColIndex_CGSTSaleTypeID = 83;
        const int pconst_grdItemInformation_ColIndex_CGSTSaleTypeTCDID = 84;
        const int pconst_grdItemInformation_ColIndex_SGSTSaleTypeID = 85;
        const int pconst_grdItemInformation_ColIndex_SGSTSaleTypeTCDID = 86;
        const int pconst_grdItemInformation_ColIndex_IGSTSaleTypeID = 87;
        const int pconst_grdItemInformation_ColIndex_IGSTSaleTypeTCDID = 88;
        const int pconst_grdItemInformation_ColIndex_Type = 89;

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



        const string pconst_grdInvoiceTCD_Edit = "Edit";
        const string pconst_grdInvoiceTCD_Delete = "Delete";
        const string pconst_grdInvoiceTCD_TCDType = "TCDType";
        const string pconst_grdInvoiceTCD_SerialNo = "SerialNo";
        const string pconst_grdInvoiceTCD_Remark = "Remark";
        const string pconst_grdInvoiceTCD_TCDAppliedOnID = "TCDAppliedOnID";
        const string pconst_grdInvoiceTCD_TCDAccountRuleID = "TCDAccountRuleID";
        const string pconst_grdInvoiceTCD_SlabBased = "SlabBased";
        //******
        #endregion

        //protected void Set_MultiLanguage_Attribute(short varSoftwareSubComponentFunctions)
        //{
        //    btnLanguage_Top.Attributes.Remove("onclick");
        //    btnLanguage.Attributes.Remove("onclick");
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn) + ",'" + ViewState["PurchaseReturnID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true," + varSoftwareSubComponentFunctions + ")");
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn) + ",'" + ViewState["PurchaseReturnID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true," + varSoftwareSubComponentFunctions + ")");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            }
            else if (Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }
            Page page = HttpContext.Current.CurrentHandler as Page;
            //if (cmbSupplierType.SelectedValue != "" && cmbSupplierType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            //{
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn) + ",'" + ViewState["PurchaseReturnID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,'" + varSituationID + "')", true);
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn) + ",'" + ViewState["PurchaseReturnID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)", true);
            //}
        }


        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, txtPurchaseReturnNo, txtPurchaseReturnNo.ID, imgbtnPurchaseReturnNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupplier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierBranchCode, txtSupplierBranchCode.ID, imgbtnSupplierBranch.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierName, txtSupplierName.ID, imgbtnSupplierName.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD, txtGroupTCD.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtOtherGroupTCDCode, txtOtherGroupTCDCode.ID, imgbtnOtherGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.Ten, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn_Reversal));

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtDebitNoteNumSystem, txtDebitNoteNumSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote);

            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchasingOrganizationCode, txtPurchasingOrganizationCode.ID, imgbtnPurchasingOrganization.ID, "", 0, "");
        }
        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvOrganizationUnitCode.ErrorMessage = (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvPurchaseReturnno.ErrorMessage = (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvPurchaseReturnDate.ErrorMessage = (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvStatusID.ErrorMessage = (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvSupplierType.ErrorMessage = (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvSupplierName.ErrorMessage = (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvSupplierCode.ErrorMessage = (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();
                rqfvDebitNoteNumberingSysID.ErrorMessage = (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                rqfvDebitNoteDate.ErrorMessage = (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                rqfvExchageRate.ErrorMessage = (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString();
                rqfvReversalDate.ErrorMessage = (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString();
                rqfvRefDocType.ErrorMessage = (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);

                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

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

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["MM_TPurchaseReturn_DataSet"] == null ? null : (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["MM_TPurchaseReturn_DataSet"] == null ? null : (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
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
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["PurchaseReturnID"] = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["PurchaseReturnID"].ToString();
                ViewState["ReferenceID"] = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                cmbStatus.SelectedValue = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                hdfOrganizationUnitID.Value = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                // hdfOUCalendarStartingDate.Value = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;

                // Added by Sudhir
                bool FinancialYearClose_New = BL_Common.Form_Common_Method.Check_FinancialYearClose_New_OR_Not(Convert.ToInt16(ViewState["ReferenceID"]));
                objLogin_Information.FinancialYearClose_New = FinancialYearClose_New;
                // End

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
                cmbNumberingSystem.SelectedValue = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                txtPurchaseReturnNo.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();

                // txtPurchaseReturnDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToShortDateString());
                //Set_Calendar_Property(txtPurchaseReturnDate, Convert.ToDateTime((ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Transactiondate"]));
                dtpPurchaseReturnDate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToShortDateString()));
                //Set_Calendar_Property(dtpPurchaseReturnDate, Convert.ToDateTime((ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Transactiondate"]));
                //<<rupesh
                dtpOperationalDate_Top.Value = Convert.ToDateTime((ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime((ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                //>>

                txtReferanceentryno.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["EntryDate"]).ToShortDateString()));
                //Set_Calendar_Property(dtpEntryDate, Convert.ToDateTime((ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                cmbSupplierType.SelectedValue = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"].ToString();
                SetSupplierControl(true);

                hdfSupplierID.Value = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                txtSupplierCode.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierCode"].ToString();
                txtSupplier.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Supplier"].ToString();
                hdfSupplierBranchID.Value = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierBranchID"].ToString();
                txtSupplierBranchCode.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierBranchCode"].ToString();
                txtSupplierBranch.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierBranch"].ToString();
                txtSupplierName.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Suppliername"].ToString();
                txtContactperson.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ContactPerson"].ToString();
                hdfGroupTCDID.Value = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCD.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();

                cmbRefDocType.SelectedValue = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"].ToString();
                Open_Search_Component_Window_based_ON_Reference_Doc();

                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    //Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["SupplierTCDID"]), false, 0, (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet));
                }
                else
                {
                    //Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                    Set_Grid_Value_From_DataSet_Invoice_TCD(false, false, Convert.ToInt32(ViewState["SupplierTCDID"]), false, 0, (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet));
                }

                if (Convert.ToInt32(cmbRefDocType.SelectedValue == "" ? "0" : cmbRefDocType.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt))
                {
                    btnAccountEffect.Visible = true;
                    btnAccountEffect_Top.Visible = true;
                }
                else
                {
                    btnAccountEffect.Visible = false;
                    btnAccountEffect_Top.Visible = false;
                }

                //cmbRoundingOffTo.SelectedValue = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["RoundTypeID"].ToString();
                txtGrossAmount.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Amount"].ToString();
                txtTCDAmount.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["TCDAmount"].ToString();
                txtDiscount.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"].ToString();
                txtTCDAmount.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"].ToString();
                //txtTotalItemDiscountAmount.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"].ToString();
                txtAdjustmentAmount.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString();
                //txtSuspenseAmount.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SuspenseAmount"].ToString();
                txtNetAmount.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["NetAmount"].ToString();

                ViewState["NetAmount"] = txtNetAmount.Text;
                hdfOtherGroupTCDAmount.Value = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["OtherTCDAmount"].ToString();
                // Session["ItemLevelTCDAmount"] = hdfOtherGroupTCDAmount.Value;
                ActivateRelatedButtons();
                if (txtOtherGroupTCDDescription.Text != "" && txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lnkbtnOtherTCD.Enabled = true;
                    lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn) + "," + Convert.ToInt32(ViewState["PurchaseReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpPurchaseReturnDate.SelectedDate + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");
                }
                else
                {
                    lnkbtnOtherTCD.Enabled = false;
                    lnkbtnOtherTCD.Attributes.Remove("onclick");
                }

                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] = null;

                ViewState["Remember_Supplier"] = txtSupplierCode.Text;
                ViewState["Remember_SupplierName"] = txtSupplierName.Text;
                ViewState["Remember_SupplierType"] = cmbSupplierType.SelectedValue;
                ViewState["RefDocType"] = cmbRefDocType.SelectedValue;

                txtCarrierDetails.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["CarrierDetail"].ToString();
                txtPackingDetails.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["PackingDetail"].ToString();

                txtDebitNoteNumSystem.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteNumberingSystem"].ToString();
                txtDebitNoteNo.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteNo"].ToString();
                txtDebitnoteamount.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteDateAmount"].ToString();

                if (((ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteDate"]) == DBNull.Value)
                {
                    txtDebitNoteDate.Text = "";
                }
                else
                {
                    txtDebitNoteDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteDate"]).ToShortDateString());
                    Set_Calendar_Property(txtDebitNoteDate, Convert.ToDateTime((ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteDate"]));
                }

                cmbCurrency.SelectedValue = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                txtExchangerate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString());
                txtDebitnoteamount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Amount"].ToString());
                txtRemark.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                Set_Control_Status_Wise();
                txtRefDocNoForm.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["RefDocNo"].ToString();
                hdfRefDocNoFromID.Value = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfRefDocFromReferenceID.Value = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();

                txtReversalNumber.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();

                if (((ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]) == DBNull.Value)
                {
                    dtpReversalDate.SelectedDate = null;
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]).ToShortDateString()));
                    //Set_Calendar_Property(dtpReversalDate, Convert.ToDateTime((ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));
                }
                txtReversalRemark.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                Reversal_Information_Related();

                if ((txtExchangerate.Text != "") && (BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangerate.Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    if (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) != 0)
                    {
                        txtNetAmountinINR.Text = Convert.ToString((Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) * Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangerate.Text))) + Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value));
                    }
                    else
                    {
                        txtNetAmountinINR.Text = "";
                    }
                }

                Set_Grid_Column_Visible_RefDocTypeWise();
                ViewState["RecordToBeDeleted"] = false;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PurchaseReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                Open_Search_Component_Window_based_ON_Reference_Doc();
                Status_Changed(false);
                cmbDebitNoteNumSystem.SelectedValue = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteNumberingSystemID"].ToString();

                lblCreatedBy.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows.Count.ToString());

                PnlUnDeleteAll.Visible = true;
                btnUnDeleteAll.Enabled = false;
                PnlDeleteAll.Visible = false;
                btnCalculate_Click(null, null);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseReturnNo);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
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
                Sql_MyDataSet = (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToInt32(cmbStatus.SelectedValue);
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtPurchaseReturnNo.Text.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"] = txtReferanceentryno.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(dtpEntryDate.SelectedDate);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"] = Convert.ToInt32(cmbSupplierType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierID"] = Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtSupplierCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Supplier"] = txtSupplier.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierBranchID"] = Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierBranchCode"] = txtSupplierBranchCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierBranch"] = txtSupplierBranch.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Suppliername"] = txtSupplierName.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ContactPerson"] = txtContactperson.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["CarrierDetail"] = txtCarrierDetails.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["PackingDetail"] = txtPackingDetails.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteNumberingSystemID"] = Convert.ToInt32(cmbDebitNoteNumSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDebitNoteNumSystem.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteNumberingSystem"] = txtDebitNoteNumSystem.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteNo"] = txtDebitNoteNo.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteDateAmount"] = Convert.ToDecimal(txtDebitnoteamount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDebitnoteamount.Text));

                if (txtDebitNoteDate.Text == "")
                {
                    (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteDate"]) = DBNull.Value;
                }
                else
                {
                    (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteDate"]) = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDebitNoteDate.Text));
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["CurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangerate.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"] = Convert.ToInt16(cmbRefDocType.SelectedValue);

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCD.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCDDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["OtherGroupTCDID"] = hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["OtherGroupTCD"] = txtOtherGroupTCDDescription.Text.Trim();

                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["RoundTypeID"] = cmbRoundingOffTo.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Amount"] = txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["TCDAmount"] = txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"] = txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["NetAmount"] = txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"] = txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"] = txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalItemDiscountAmount.Text;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["SuspenseAmount"] = txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSuspenseAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["OtherTCDAmount"] = hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["RefDocNo"] = txtRefDocNoForm.Text.Trim();

                Sql_MyDataSet.AcceptChanges();
                ViewState["MM_TPurchaseReturn_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }
        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TPurchaseReturnDetail_DataSet"];
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Common = new WS_DentaSoft.WS_Common();
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            try
            {
                if (BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangerate.Text) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangerate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));

                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblPurchaseReturnDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPurchaseReturnDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblPurchaseReturnDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), objLogin_Information.NullDate,
                    //Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPurchaseReturnDate.Text))
                    Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());

                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_RefDocID, pconst_grdItemInformation_ColIndex_RefDocReferenceID, pconst_grdItemInformation_ColIndex_RefDocDetailID, pconst_grdItemInformation_ColIndex_RefDocSoftwaresubcomponentID, pconst_grdItemInformation_ColIndex_ItemNatureID, pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_StockTypeID, pconst_grdItemInformation_ColIndex_StockSubTypeID, pconst_grdItemInformation_ColIndex_StockStatusID, pconst_grdItemInformation_ColIndex_OrganizationUnitID, pconst_grdItemInformation_ColIndex_WarehouseID, pconst_grdItemInformation_ColIndex_StorageLocationID) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                {
                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblPurchaseReturnDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpReversalDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.Check_Admin_MInformationLocking_For_Date(Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpReversalDate.SelectedDate)).Date, objLogin_Information.LoginReferenceID) == true)
                    {
                        ajxmngr.Alert(lblReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InformationLocking_Date_Clash]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    int varReturnValue = 0;
                    varReturnValue = objWS_MaterialManagement.MM_TPurchaseReturn_SavingValidations_Reverse(Convert.ToInt32(ViewState["PurchaseReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix:
                            {
                                ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                    }

                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReturnUnits]) == 0)
                        {
                            ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReturnUnits, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        //if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Rate]) == 0)
                        //{
                        //    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID]) == 0)
                        {
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WarehouseID]) == 0)
                            {
                                ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        else if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WarehouseID]) == 0)
                        {
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID]) == 0)
                            {
                                ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))))
                {
                    if ((BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDebitnoteamount.Text) == BL_Common.Common.Const_Zero_Value_In_String_DataType ||
                        BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDebitnoteamount.Text) == "") && (Convert.ToDouble(ViewState["TotalNoteAmount"]) != 0))
                    {
                        ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    //if ((cmbDebitNoteNumSystem.SelectedValue == "" ||
                    //    cmbDebitNoteNumSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //     && (Convert.ToDouble(ViewState["TotalNoteAmount"]) != 0))
                    //{
                    //    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitNoteNumSystem);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}



                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    int varReturnValue = 0;
                    varReturnValue = objWS_MaterialManagement.MM_TPurchase_Return_SavingValidations(objLogin_Information.LoginCompanyID, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                        //Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPurchaseReturnDate.Text)),
                        Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate),
                        Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDecimal(txtExchangerate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangerate.Text)), Convert.ToInt16(cmbRefDocType.SelectedValue),
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo:
                            {
                                ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangerate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                            {
                                ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseReturnNo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight:
                            {
                                ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseReturnNo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    varReturnValue = 0;
                    varReturnValue = objWS_Common.Saving_Validation_For_Supplier(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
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


                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                        {
                            //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_GRINVDate].ToString() != "")
                            //{
                            //    if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_GRINVDate]).Date > Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate).Date)
                            //    {
                            //        ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                            //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            //}

                            //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocDate].ToString() != "")
                            //{
                            //    if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocDate]).Date > Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate).Date)
                            //    {
                            //        ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString());
                            //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            //}

                            //Balance Valaidation On this
                            //if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Amount"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Amount"]) != 0)
                            //{

                            //    decimal BalanceAmt = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["BalanceAmount"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["BalanceAmount"]);
                            //    decimal Amount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Amount"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Amount"]);

                            //    if (Amount > BalanceAmt)
                            //    {
                            //        ajxmngr.Alert("Amount can't be greater than Org. invoice balance Amount .. ! ");
                            //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Amount, true);
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            //}

                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]) != 0)
                            {
                                decimal BalanceRate = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetRate"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetRate"]);
                                decimal Rate = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]);

                                if (Rate > BalanceRate)
                                {
                                    ajxmngr.Alert("Rate can't be greater than Org. invoice Rate .. ! ");
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }

                            if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDate"].ToString() == "" ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDate"]) != null)
                            {
                                DateTime RefDocDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDate"].ToString() == "" ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDate"]);
                                DateTime InvoiceDate = Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate == null ? objLogin_Information.NullDate : dtpPurchaseReturnDate.SelectedDate);

                                if (InvoiceDate < RefDocDate)
                                {
                                    ajxmngr.Alert("Purchase Return Date can't be less than Org. invoice Date .. ! ");
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPurchaseReturnDate);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocUnits"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocUnits"]) != 0)
                            {
                                int RefDocUnits = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocUnits"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocUnits"]);
                                int ReturnUnits = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReturnUnits"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReturnUnits"]);

                                if (ReturnUnits > RefDocUnits)
                                {
                                    ajxmngr.Alert("Unit can't be greater than Org. invoice Unit .. ! ");
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Amount, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }
                    // << --- Item , UOM, Price list, Group TCD   >>
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                        {
                            int varOutputRowCounter = 0;
                            decimal varMinimumRate = 0;
                            decimal varMaximumRate = 0;
                            varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail], true, Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);

                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOMCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOM, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOMCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOM, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceListCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceList, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Currency_Mismatch:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Currency_Mismatch]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_TransactionDate_Mismatch:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_TransactionDate_Mismatch]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Item_UOM_Mismatch:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Item_UOM_Mismatch]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceListCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceList, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Units_Mismatch:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Units_Mismatch]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReturnUnits, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_FixRate:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_FixRate]["Description"].ToString() + " " + varMaximumRate);
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_Rate, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Rate_Slab_Mismatch:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Rate_Slab_Mismatch]["Description"].ToString() + " " + "(" + varMinimumRate + "," + varMaximumRate + ")");
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_Rate, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Fixed:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Fixed]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceListCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceList, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReturnUnits, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReturnUnits, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }

                            //if (Convert.ToInt32((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i]["OrganizationUnitID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i]["OrganizationUnitID"]) != Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value))
                            //{
                            //    varReturnValue = objWS_MaterialManagement.MM_TPurchaseReturn_Pending_Stock_Issue_check(Convert.ToInt32((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i]["ItemID"]), objLogin_Information.LoginReferenceID, Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate), Convert.ToByte((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i]["ItemNatureID"]));

                            //    if (varReturnValue != 0)
                            //    {
                            //        ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseReturnNo);
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;


                            //    }
                            //}
                            //else if (Convert.ToInt32((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i]["OrganizationUnitID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i]["OrganizationUnitID"]) == Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value))
                            //{
                            //    varReturnValue = objWS_MaterialManagement.MM_TPurchaseReturn_Stock_Account_check(Convert.ToInt32((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i]["ItemID"]), objLogin_Information.LoginReferenceID, Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate), Convert.ToByte((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i]["ItemNatureID"]));

                            //    if (varReturnValue != 0)
                            //    {
                            //        ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseReturnNo);
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;


                            //    }
                            //}
                            //}



                        }
                    }
                }

                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //    // saving validation for retruned quantity  and rate must be provided even when providing reference document...
                //    if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReturnUnits.Remove(pconst_grdItemInformation_ReturnUnits.Length - 1)].ToString()) == Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                //    {
                //        ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReturnUnits, true);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }

                //    if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Rate.Remove(pconst_grdItemInformation_Rate.Length - 1)].ToString()) == Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                //    {
                //        ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            objWS_MaterialManagement.Dispose();
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        private decimal GetItemWiseSumOfQuantity(DataSet SQL_MyDataSet_Detail_Information, int ItemID)
        {
            decimal varPurchaseReturnTotalQty = 0;
            DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ItemID=" + ItemID);
            //DataRow[] dr1 =SQL_MyDataSet_Detail_Information.Tables[0].Select("sum(ReleaseSlipUnits) where ItemID=" +ItemID);
            if (dr.Length > 0)
            {
                for (int i = 0; i < dr.Length; i++)
                {
                    varPurchaseReturnTotalQty = varPurchaseReturnTotalQty + Convert.ToDecimal(dr[i][pconst_grdItemInformation_ReturnUnits]);
                }
            }
            return varPurchaseReturnTotalQty;

        }

        #region Saving_Validation_For_Multilanguage

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_For_Multilanguage()
        {
            DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] as DataSet);

            if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            {
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn), Convert.ToInt32(ViewState["PurchaseReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt16(BL_Common.Common.Enum_SituationID.Two)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            else if (Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
            {
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn), Convert.ToInt32(ViewState["PurchaseReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt16(BL_Common.Common.Enum_SituationID.One)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            else
            {
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn), Convert.ToInt32(ViewState["PurchaseReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt16(BL_Common.Common.Enum_SituationID.None)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] = SQL_MyDataSet_MultiLanguage_Information;
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion


        protected void Set_DeleteAll_RefDocWise(DataSet MyDataSet)
        {
            DataSet Sql_MyDetailDataset = new DataSet();
            Sql_MyDetailDataset = ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet;

            for (int i = 0; i < Sql_MyDetailDataset.Tables[0].Rows.Count; i++)
            {
                Sql_MyDetailDataset.Tables[0].Rows[i]["Delete"] = true;
            }
            ViewState["MM_TPurchaseReturnDetail_DataSet"] = Sql_MyDetailDataset;
            ViewState["Set_Edit_Delete_Column"] = true;
            grdItemInformation.DataBind();
            btnUnDeleteAll.Enabled = true;
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varPurchaseReturnID, int varReferenceID, bool varCalculateBalanceQty, bool varFromPageLoad, bool varGetDetail, byte varSituationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (varPurchaseReturnID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    ViewState["MM_TPurchaseReturnDetail_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["MM_TPurchaseReturnDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varPurchaseReturnID == 0 && varFromPageLoad == false && varGetDetail == false)
                {
                    (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["MM_TPurchaseReturnDetail_DataSet_Original"] = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Copy();
                    //(ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].AcceptChanges();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    //DataRow[] dr;
                    //dr = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Select("RefDocSoftwaresubcomponentID =" + cmbRefDocType.SelectedValue);

                    //if (varGetDetail == false)
                    //{
                    //    (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    //    ViewState["MM_TPurchaseReturnDetail_DataSet"] = null;
                    //}
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    returnVal = objWS_MaterialManagement.MM_TPurchaseReturn_Search_Detail_Information(
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    0, varReferenceID, varPurchaseReturnID,
                    varCalculateBalanceQty, varSituationID,
                    Convert.ToInt32(cmbSupplierType.SelectedValue),
                    Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                    txtSupplierName.Text,
                    Convert.ToByte(cmbCurrency.SelectedValue),
                    Convert.ToInt16(cmbRefDocType.SelectedValue),
                    txtRefDocNoForm.Text,
                    txtRefDocNoTo.Text,
                    Convert.ToDateTime(dtpRefDocDateFrom.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpRefDocDateFrom.SelectedDate)),
                    Convert.ToDateTime(dtpRefdateto.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpRefdateto.SelectedDate)),
                    (ViewState["MM_TPurchaseReturnDetail_DataSet"] == null ? null : (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet)),
                    out SQL_MyDataSet_Detail_Information,
                    out SQL_MyDataAdapter
                    );

                    ViewState["MM_TPurchaseReturnDetail_DataSet"] = SQL_MyDataSet_Detail_Information;

                    //if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    //    if (varGetDetail == true && varSituationID != Convert.ToByte(BL_Common.Common.Enum_SituationID.Five))
                    //    {
                    //        (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                    //    }
                    //    else
                    //    {
                    //        ViewState["MM_TPurchaseReturnDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    //    }
                    //}

                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);

                    if (varSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                    {
                        if (SQL_MyDataSet_Detail_Information != null)
                        {
                            Set_DeleteAll_RefDocWise(SQL_MyDataSet_Detail_Information);
                        }
                    }
                }
                //objWS_MaterialManagement.Dispose();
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varPurchaseReturnID, int varReferenceID, bool varCalculateBalanceQty, bool varFromPageLoad, bool varGeDetail, byte varSituationID)
        {
            try
            {
                if (Search_Detail_Information(varPurchaseReturnID, varReferenceID, varCalculateBalanceQty, varFromPageLoad, varGeDetail, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)ViewState["MM_TPurchaseReturnDetail_DataSet"];
                    ViewState["Set_Edit_Delete_Column"] = true;
                    grdItemInformation.DataBind();

                    if ((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows.Count != 0)
                    {
                        ViewState["ReferenceDocumentID"] = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[0]["RefDocID"].ToString();
                        ViewState["ReferenceDocumentRefID"] = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[0]["RefDocReferenceID"].ToString();
                        string varRefDocSoftwareSubComponentID = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[0]["RefDocSoftwareSubComponentID"].ToString();


                        if (varRefDocSoftwareSubComponentID != "" && Convert.ToBoolean((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[0]["Edit"].ToString()) == true)
                        {
                            cmbRefDocType.SelectedValue = varRefDocSoftwareSubComponentID;
                            if (Convert.ToInt32((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[0][pconst_grdItemInformation_RevenueTypeAccountDefinationID].ToString() == "" ? "0" : (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[0][pconst_grdItemInformation_RevenueTypeAccountDefinationID].ToString()) != 0)
                            {
                                GridColumnChange(12103);
                            }
                            else
                            {
                                GridColumnChange(0);
                            }

                        }

                        //bool varIsGSTCN = Convert.ToBoolean((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[0]["IsGSTCN"].ToString());

                        //if (varIsGSTCN)
                        //{
                        //    chkGenerateGSTAmt.Enabled = false;
                        //    chkGenerateGSTAmt.Checked = false;
                        //    btnCalculateBaseAmount.Enabled = false;
                        //    ViewState["IsGSTCN"] = varIsGSTCN;
                        //}
                        //else
                        //{
                        //    ViewState["IsGSTCN"] = varIsGSTCN;
                        //}

                        int varRow = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Select("RevenueTypeAccountDefinationID <> 0").Count();
                        if (varRow != 0)
                        {
                            ViewState["RevenueTypeAccountDefinationID"] = true;
                        }
                        else
                        {
                            ViewState["RevenueTypeAccountDefinationID"] = false;
                        }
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

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
                ViewState["PurchaseReturnID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["RecordToBeDeleted"] = false;
                ViewState["GrossAmount"] = 0;
                ViewState["TotalNoteAmount"] = 0;
                ViewState["TotalItemTCDAmount"] = 0;
                ViewState["TotalItemDiscountAmount"] = 0;
                ViewState["TotalAmount"] = 0;
                ViewState["NetAmount"] = 0;
                ViewState["From_SupplierCode"] = false;
                ViewState["From_SupplierName"] = false;
                ViewState["SupplierTCDID"] = 0;

                cmbStatus.SelectedValue = "1";
                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingSystem.Text = "";
                txtPurchaseReturnNo.Text = "";
                dtpPurchaseReturnDate.SelectedDate = null;
                txtReferanceentryno.Text = "";
                dtpEntryDate.SelectedDate = null;
                cmbSupplierType.SelectedValue = "1";
                cmbSupplierType.Enabled = false;
                hdfSupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplier.Text = "";
                hdfSupplierBranchID.Value = "";
                txtSupplierBranchCode.Text = "";
                txtSupplierBranch.Text = "";
                txtSupplierName.Text = "";
                txtContactperson.Text = "";
                txtSupplierName.Enabled = false;
                lblSupplierName.Font.Bold = false;

                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbRefDocType.Enabled = true;
                txtRefDocNoFrom.ReadOnly = false;
                imgbtnRefDocNoFrom.Enabled = true;
                txtRefDocNoTo.ReadOnly = false;
                imgbtnRefDocNoTo.Enabled = true;
                dtpRefDocDateFrom.Enabled = true;
                dtpRefdateto.Enabled = true;
                hdfRefDocIDFrom.Value = "";
                hdfRefDocReferanceIDFrom.Value = "";
                txtRefDocNoFrom.Text = "";
                hdfRefDocNoToID.Value = "";
                hdfRefDocNoToReferenceID.Value = "";
                txtRefDocNoTo.Text = "";
                btnGetDetail.Enabled = true;
                txtSupplierCode.ReadOnly = false;
                imgbtnSupplier.Enabled = true;
                dtpRefDocDateFrom.SelectedDate = null;
                dtpRefdateto.SelectedDate = null;

                hdfGroupTCDID.Value = "";
                txtGroupTCD.Text = "";
                txtGroupTCDDescription.Text = "";
                hdfOtherGroupTCDID.Value = "";
                txtOtherGroupTCDCode.Text = "";
                txtOtherGroupTCDDescription.Text = "";

                btnCalculate.Enabled = true;
                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtTCDAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtDiscount.Text = "";
                //txtSuspenseAmount.Text = "";
                //txtDiscountAmount.Text = "";
                txtNetAmount.Text = "";
                txtNetAmountinINR.Text = "";
                //Session["ItemLevelTCDAmount"] = null;
                //ViewState["NetAmount"] = txtNetAmount.Text;
                txtGSTAmount.Text = "";
                lblSupplier.Font.Bold = false;
                lblRefDocNoFrom.Font.Bold = false;

                rqfvSupplierCode.Enabled = false;
                rqfvSupplierName.Enabled = false;

                btnGetDetail.Enabled = true;
                imgbtnSupplierName.Enabled = false;
                txtCarrierDetails.Text = "";
                txtPackingDetails.Text = "";
                hdfSupplierDebitDebitNoteID.Value = "";
                hdfSupplierDebitDebitNoteReferenceID.Value = "";
                txtDebitNoteNo.Text = "";
                cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                txtExchangerate.Text = "1";

                cmbCurrency.Enabled = false;
                txtExchangerate.Enabled = false;

                txtDebitnoteamount.Text = "";
                txtRemark.Text = "";

                txtRefDocNoForm.Text = "";
                hdfRefDocNoFromID.Value = "";
                hdfRefDocFromReferenceID.Value = "";
                InvoiceCategoryID.Value = "";

                Status_Changed(false);


                btnAccountEffect.Visible = false;
                btnAccountEffect_Top.Visible = false;

                //Set_Calendar_Property(dtpPurchaseReturnDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpRefDocDateFrom, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpRefdateto, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtDebitNoteDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpReversalDate, objLogin_Information.ServerDate);

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Values_In_Control();
                    currencyChange();
                    SetSupplierControl(true);
                }
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    SetLoginOrganizationUnitDetail();
                }
                else
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    txtNumberingSystem.Text = "";
                    hdfOUCalendarStartingDate.Value = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnitCode.Enabled = true;
                }
                Set_Grid_Column_Visible_RefDocTypeWise();
                Set_Grid_Value_From_DataSet(0, 0, true, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, Convert.ToInt32(ViewState["SupplierTCDID"]), false, 0, (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet));

                PnlUnDeleteAll.Visible = true;
                btnUnDeleteAll.Enabled = false;
                PnlDeleteAll.Visible = false;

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

                dtpReversalDate.SelectedDate = null;
                txtReversalNumber.Text = "";
                txtReversalRemark.Text = "";

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] = null;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["StatusID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["RefDocType"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                Session["MM_TPurchaseReturn_DataAdapter"] = null;
                ViewState["MM_TPurchaseReturn_DataSet"] = null;
                ActivateRelatedButtons();
                Reversal_Information_Related();

                //Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] = null;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                hdfSearchComponent.Value = "";
                lnkbtnViewErrorDetails.Visible = false;

                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtDiscount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtGSTAmount.Text = "";
                txtNetAmount.Text = "";
                txtNetAmountinINR.Text = "";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSupplierType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRoundingOffTo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        protected void dsItemNature_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
        }

        protected void dsStockStatusID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockStatusID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
        }

        protected void dsStockSubType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_StockSubType, objLogin_Information.LoginLanguageID, false, true);
        }
        protected void dsStockType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype, objLogin_Information.LoginLanguageID, false, true);
        }
        #endregion

        private void Reversal_Information_Related()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                {
                    pnlReverseInformation.Enabled = true;
                    lblReversalDate.Font.Bold = true;
                    rqfvReversalDate.Enabled = true;
                }
                else
                {
                    pnlReverseInformation.Enabled = false;
                    lblReversalDate.Font.Bold = false;
                    rqfvReversalDate.Enabled = false;
                }
            }
            else
            {
                pnlReverseInformation.Enabled = true;
                lblReversalDate.Font.Bold = false;
                rqfvReversalDate.Enabled = false;
            }
        }

        protected void cmbAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetSupplierAddressAttrubute();
        }

        private void SetSupplierAddressAttrubute()
        {
            if (cmbAddress.SelectedValue != "" && cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                btnAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn) + "," + Convert.ToInt32(cmbAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["PurchaseReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PurchaseReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbSupplierType.SelectedValue + ",'" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                btnAddressDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAddressDetail);
            }
            else
            {
                btnAddressDetail.Enabled = false;
                btnAddressDetail.Attributes.Remove("onclick");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAddress);
            }
        }


        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            currencyChange();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangerate);
        }

        private void currencyChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                txtExchangerate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangerate.Enabled = false;
            }
            else
            {
                txtExchangerate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate)), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                txtExchangerate.Enabled = true;
            }
        }

        #region Set_Control_Status_Wise
        protected void Set_Control_Status_Wise()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))
            {
                cmbRefDocType.Enabled = false;
                txtRefDocNoFrom.ReadOnly = true;
                imgbtnRefDocNoFrom.Enabled = false;
                txtRefDocNoTo.ReadOnly = true;
                imgbtnRefDocNoTo.Enabled = false;
                dtpRefDocDateFrom.Enabled = false;
                dtpRefdateto.Enabled = false;
                txtRefDocNoFrom.Text = "";
                txtRefDocNoTo.Text = "";
                btnGetDetail.Enabled = false;
                txtSupplierCode.ReadOnly = true;
                imgbtnSupplier.Enabled = false;

            }
            else
            {


                cmbRefDocType.Enabled = true;
                txtRefDocNoFrom.ReadOnly = false;
                imgbtnRefDocNoFrom.Enabled = true;
                txtRefDocNoTo.ReadOnly = false;
                imgbtnRefDocNoTo.Enabled = true;
                dtpRefDocDateFrom.Enabled = true;
                dtpRefdateto.Enabled = true;
                txtRefDocNoFrom.Text = "";
                txtRefDocNoTo.Text = "";
                btnGetDetail.Enabled = true;
                txtSupplierCode.ReadOnly = false;
                imgbtnSupplier.Enabled = true;


            }
        }

        #endregion

        protected void Set_Default_Values_In_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpPurchaseReturnDate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString()));
            dtpEntryDate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString()));

            //Set_Calendar_Property(dtpPurchaseReturnDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbSupplierType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            //cmbRoundingOffTo.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype);
            SetLoginOrganizationUnitDetail();
            Reversal_Information_Related();
            //SetLoginPurchasingOrganizationDetail();

            //cmbRefDocType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);
            int varRefDocType = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice);
            cmbRefDocType.SelectedValue = Convert.ToString(varRefDocType);

            ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
            Open_Search_Component_Window_based_ON_Reference_Doc();

            SqlDataAdapter SQL_MyDataAdapter_SystemConfing = new SqlDataAdapter();
            DataSet Sql_MyDataSet_SystemConfing = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            //  SearchResult = objWS_Admin.Admin_USystemConfiguration_Search(objLogin_Information.LoginCompanyID, out Sql_MyDataSet_SystemConfing, out SQL_MyDataAdapter_SystemConfing);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ViewState["AllowPurchaseReturnWithoutReference"] = Convert.ToBoolean(Sql_MyDataSet_SystemConfing.Tables[0].Rows[0]["AllowPurchaseReturnWithouReference"]);
                if (Convert.ToBoolean(ViewState["AllowPurchaseReturnWithoutReference"]) == false)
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

        //#region Set_Control_Status_Wise
        //protected void Set_Control_Status_Wise()
        //{
        //    if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))
        //    {
        //        btnGetDetail.Enabled = false;
        //    }
        //    else
        //    {
        //        btnGetDetail.Enabled = true;
        //    }
        //}

        //#endregion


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
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtPurchaseReturnNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseReturnNo);
                }

                else if (dtpPurchaseReturnDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPurchaseReturnDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (txtRefDocNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (dtpRefDocDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateFrom);
                }
                else if (dtpRefdateto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdateto);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }

            }

            else if (sender == cmbNumberingSystem)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtPurchaseReturnNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseReturnNo);
                }

                else if (dtpPurchaseReturnDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPurchaseReturnDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (txtSupplierBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                }
                else if (cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (txtRefDocNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (dtpRefDocDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateFrom);
                }
                else if (dtpRefdateto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdateto);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }

            }
            else if (sender == dtpPurchaseReturnDate)
            {
                if (dtpPurchaseReturnDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPurchaseReturnDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (txtSupplierBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                }
                else if (cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (txtRefDocNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (dtpRefDocDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateFrom);
                }
                else if (dtpRefdateto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdateto);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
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
                else if (cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (txtSupplierBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                }
                else if (cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (txtRefDocNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (dtpRefDocDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateFrom);
                }
                else if (dtpRefdateto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdateto);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (txtSupplierBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                }
                else if (cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (txtRefDocNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (dtpRefDocDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateFrom);
                }
                else if (dtpRefdateto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdateto);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == cmbSupplierType)
            {
                if (cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (txtSupplierBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                }
                else if (cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (txtRefDocNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (dtpRefDocDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateFrom);
                }
                else if (dtpRefdateto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdateto);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangerate);

                }
            }
            else if (sender == txtSupplierCode)
            {
                if (txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (txtSupplierBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                }
                else if (cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (txtRefDocNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (dtpRefDocDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateFrom);
                }
                else if (dtpRefdateto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdateto);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtSupplierName)
            {
                if (cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
                else if (txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (txtSupplierBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                }
                else if (cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (txtRefDocNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == cmbRefDocType)
            {
                if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (txtRefDocNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (dtpRefDocDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateFrom);
                }
                else if (dtpRefdateto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdateto);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtRefDocNoFrom)
            {
                if (txtRefDocNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (txtRefDocNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (dtpRefDocDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateFrom);
                }
                else if (dtpRefdateto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdateto);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtRefDocNoTo)
            {
                if (txtRefDocNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                }
                else if (dtpRefDocDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateFrom);
                }
                else if (dtpRefdateto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdateto);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == dtpRefDocDateFrom)
            {
                if (dtpRefDocDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefDocDateFrom);
                }
                else if (dtpRefdateto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdateto);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtDebitNoteDate)
            {
                if (txtDebitNoteDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDebitNoteDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGenerateNote);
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


        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out int varPurchaseReturnTransactionID)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            string varPurchaseReturnTransactionNumber;
            int varError_Number = 0;
            varPurchaseReturnTransactionID = 0;

            try
            {


                varError_Number = objWS_MaterialManagement.MM_TPurchaseReturn_Insert(
                         Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                         Convert.ToByte(cmbStatus.SelectedValue),
                         Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                         txtPurchaseReturnNo.Text.Trim(),
                         Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate),
                         txtReferanceentryno.Text.Trim(),
                         Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(Convert.ToDateTime(dtpEntryDate.SelectedDate))),
                         txtReversalNumber.Text.Trim(), objLogin_Information.NullDate,
                         Convert.ToByte(cmbSupplierType.SelectedValue),
                         Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                         Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value),
                         txtSupplierName.Text.Trim(),
                         Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue),
                         txtContactperson.Text.Trim(), 0,
                         //Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue),
                         Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                         Convert.ToInt32(hdfRefDocNoFromID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoFromID.Value),
                         Convert.ToInt32(hdfRefDocFromReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocFromReferenceID.Value),
                         txtCarrierDetails.Text.Trim(),
                         txtPackingDetails.Text.Trim(),
                         Convert.ToInt32(cmbDebitNoteNumSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDebitNoteNumSystem.SelectedValue),
                         txtDebitNoteNo.Text,
                         Convert.ToDateTime(txtDebitNoteDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDebitNoteDate.Text))),
                         Convert.ToDecimal(txtDebitnoteamount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDebitnoteamount.Text)),
                         Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                         Convert.ToDecimal(txtExchangerate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangerate.Text.Trim())),
                         Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                         Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                         Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text),
                        Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text),
                        Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text),
                        Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text),
                        Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text),
                        //Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalItemDiscountAmount.Text),
                        0,
                        //Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSuspenseAmount.Text),
                        0,
                        Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value),
                        txtRemark.Text.Trim(), "",
                         (bool)ViewState["AutomaticNumberingSystem"],
                         varFromAuthorized,
                         (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet),
                         (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet),
                         (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] as DataSet).Copy(),
                         (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] as DataSet).Copy(),
                         ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] as DataSet)),
                         out varPurchaseReturnTransactionNumber,
                         Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text));

                //(ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                //grdItemInformation.DataSource = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0];
                //grdItemInformation.DataBind();


                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_Operation_Button();

                    }
                    if (varFromAmendment == false)
                    {
                        ViewState["FromAuthorized"] = varFromAuthorized;
                        ViewState["PurchaseReturnTransactionNumber"] = varPurchaseReturnTransactionNumber;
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
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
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
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            try
            {



                varError_Number = objWS_MaterialManagement.MM_TPurchaseReturn_Update(Convert.ToInt32(ViewState["PurchaseReturnID"]),
                         Convert.ToInt32(ViewState["ReferenceID"]),
                         txtPurchaseReturnNo.Text.Trim(), Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate),
                         txtReferanceentryno.Text.Trim(),
                         Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEntryDate.SelectedDate)),
                         Convert.ToByte(cmbSupplierType.SelectedValue),
                         Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                         Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value),
                         txtSupplierName.Text.Trim(),
                         Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue),
                         txtContactperson.Text.Trim(), 0,
                         //Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue),
                         Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                         Convert.ToInt32(hdfRefDocNoFromID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoFromID.Value),
                         Convert.ToInt32(hdfRefDocFromReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocFromReferenceID.Value),
                         txtCarrierDetails.Text.Trim(),
                         txtPackingDetails.Text.Trim(),
                         Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                         Convert.ToDecimal(txtExchangerate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangerate.Text.Trim())),
                         Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                         Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                         Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text),
                        Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text),
                        Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text),
                        Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text),
                        Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text),
                        //Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalItemDiscountAmount.Text)
                        0,
                        //Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSuspenseAmount.Text),
                        0,
                        Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value),
                     Convert.ToInt32(cmbDebitNoteNumSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDebitNoteNumSystem.SelectedValue),
                     Convert.ToDateTime(txtDebitNoteDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDebitNoteDate.Text))),
                     Convert.ToDecimal(txtDebitnoteamount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDebitnoteamount.Text)),
                     txtRemark.Text.Trim(),
                     (bool)ViewState["AutomaticNumberingSystem"],
                     (bool)ViewState["RecordToBeDeleted"],
                     varFromAuthorized,
                     (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet),
                     (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet),
                     (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] as DataSet).Copy(),
                     (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] as DataSet).Copy(),
                     ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] as DataSet)),
                     Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text));


                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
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
                objWS_MaterialManagement.Dispose();
            }
            return varError_Number;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn), Convert.ToInt32(ViewState["PurchaseReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                ((DataSet)ViewState["MM_TPurchaseReturn_DataSet"]).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Set_Control_Value_From_DataSet();
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
        }

        #endregion

        #region Reverse_Record

        protected void Reverse_Record(object sender)
        {
            string varOutputReversalTransactionNumber = "";
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn_Reversal, 0, Convert.ToInt32(ViewState["PurchaseReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpReversalDate.SelectedDate)), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] as DataSet)));

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + " " + varOutputReversalTransactionNumber;
                cmbStatus.SelectedValue = (Convert.ToByte((BL_Common.Common.Enum_Common_Status.Reverse))).ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                txtReversalNumber.Text = varOutputReversalTransactionNumber;

                ((DataSet)ViewState["MM_TPurchaseReturn_DataSet"]).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                ((DataSet)ViewState["MM_TPurchaseReturn_DataSet"]).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = txtReversalNumber.Text.Trim();
                ((DataSet)ViewState["MM_TPurchaseReturn_DataSet"]).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionDate"] = dtpReversalDate.SelectedDate;
                ((DataSet)ViewState["MM_TPurchaseReturn_DataSet"]).Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalRemark"] = txtReversalRemark.Text.Trim();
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

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["PurchaseReturnID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn + "," + 0 + ")");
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
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn);
                    ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, hlnkHelp);
                    // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmPurchaseReturn);
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Fill_Combo();

                    ViewState["ScreenInEditMode"] = false;
                    Set_Default_Values_In_Control();
                    currencyChange();

                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["PurchaseReturnID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["GrossAmount"] = 0;
                    ViewState["TotalNoteAmount"] = 0;
                    ViewState["RecordToBeDeleted"] = false;
                    ViewState["From_SupplierCode"] = false;
                    ViewState["From_SupplierName"] = false;

                    ViewState["TotalItemTCDAmount"] = 0;
                    ViewState["TotalItemDiscountAmount"] = 0;
                    ViewState["TotalAmount"] = 0;
                    ViewState["NetAmount"] = 0;
                    ViewState["SupplierTCDID"] = 0;
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;

                    SetSupplierControl(true);
                    ActivateRelatedButtons();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PurchaseReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, true, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    //Set_Grid_Value_From_DataSet_Invoice_TCD(true, true);
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, Convert.ToInt32(ViewState["SupplierTCDID"]), false, 0, (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet));
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, null);


                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    Set_Operation_Button();
                    Status_Changed(false);
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = true;
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = true;

                            grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = true;
                        }
                        else
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;


                            grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;
                        }
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PriceList].HeaderStyle.Font.Bold = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_GroupTCD].HeaderStyle.Font.Bold = false;

                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = true;
                    }

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtPurchaseReturnNo.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    lnkbtnViewErrorDetails.Visible = false;
                    Page_Locking_Setup();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement.Dispose();
                }
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {

                objWS_Report = new WS_DentaSoft.WS_Reports();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                ReportDocument myReportDocument = new ReportDocument();
                //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TPurchaseReturn.rpt"));
                myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_mm_TSupplier_Debit_Note.rpt"));
                //if (objWS_Report.Purchase_Return(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["PurchaseReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PurchaseReturnID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                //    return;
                //}

                if (objWS_Report.Purchase_Return_new(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, Convert.ToInt32(objLogin_Information.LoginCompanyID),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["PurchaseReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PurchaseReturnID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])
                    , Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                     Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                     Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value), Convert.ToString(objLogin_Information.LoginOrganizationUnit)
                    ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                    return;
                }
            }
            else
            {
                ajxmngr.Alert("Nothing to Print");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                btnSaveAndAuthorize_Click(sender, e);
                return;

                //if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                //{
                //    if (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] == null || (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                //    {
                //        //Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                //        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["SupplierTCDID"]), false, Convert.ToInt16(cmbRefDocType.SelectedValue), (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet));
                //    }
                //    btnCalculate_Click(sender, e);
                //}
                //else
                //{
                //    txtGrossAmount.Text = ViewState["GrossAmount"].ToString();
                //    txtTCDAmount.Text = ViewState["TotalItemTCDAmount"].ToString();
                //    txtDiscount.Text = ViewState["TotalItemDiscountAmount"].ToString();
                //    txtTCDAmount.Text = "";
                //    txtAdjustmentAmount.Text = "";
                //    //txtDiscountAmount.Text = "";
                //    //txtSuspenseAmount.Text = "";
                //    ViewState["PurchaseReturn_Invoice_TCD_DataSet"] = null;
                //}
                //ganretnote(false);
                //if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{
                //    if (Saving_Validation_For_Multilanguage() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //    {
                //        //if (Session["ItemLevelTCDAmount"] != null)
                //        //{
                //        //    hdfOtherGroupTCDAmount.Value = Session["ItemLevelTCDAmount"].ToString();
                //        //}
                //        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                //        int varError_Number = 0;
                //        int varPurchaseReturnTransactionID = 0;

                //        switch (Convert.ToByte(cmbStatus.SelectedValue))
                //        {
                //            case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                //                {
                //                    if ((bool)ViewState["ScreenInEditMode"] == true)
                //                    {
                //                        varError_Number = Update_Record(false);
                //                        if (varError_Number == 0)
                //                        {
                //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                //                        }
                //                        else
                //                        {
                //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                //                        }
                //                    }
                //                    else
                //                    {
                //                        varError_Number = Insert_Record(false, false, out varPurchaseReturnTransactionID);
                //                    }
                //                }
                //                break;

                //            case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                //                {
                //                    // AS WE UPDATE THE RECORD ON AUTHORIZE
                //                    //Authorize_Record();

                //                    Update_Record(true);


                //                    if (varError_Number == 0)
                //                    {
                //                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                //                    }
                //                    else
                //                    {
                //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                //                    }
                //                }
                //                break;
                //            case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                //                {
                //                    Cancel_Record();
                //                }
                //                break;
                //            case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                //                {
                //                    Reverse_Record(sender);
                //                }
                //                break;
                //        }
                //    }
                //}
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                //if (ganretnote(true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation_For_Multilanguage() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        //if (Session["ItemLevelTCDAmount"] != null)
                        //{
                        //    hdfOtherGroupTCDAmount.Value = Session["ItemLevelTCDAmount"].ToString();
                        //}
                        int varError_Number = 0;
                        int varPurchaseReturnTransactionID = 0;
                        btnCalculate_Click(null, null);
                        switch (Convert.ToByte(cmbStatus.SelectedValue))
                        {
                            case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(true);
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
                                    varError_Number = Insert_Record(false, true, out varPurchaseReturnTransactionID);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());

                                    }
                                }
                                break;
                        }
                    }
                }
                //}
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_MaterialManagement.MM_TPurchaseReturn_Search(0, 0, 0, 0, txtPurchaseReturnNo.Text,
                          objLogin_Information.NullDate,
                          "",
                          objLogin_Information.NullDate, txtReversalNumber.Text.Trim(), objLogin_Information.NullDate,
                          0, 0, 0, "", 0, 0, 0, 0, "", "", 0, 0, 0, "", "",
                        out Sql_MyDataSet, out SQL_MyDataAdapter);

                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {

                    SearchResult = objWS_MaterialManagement.MM_TPurchaseReturn_Search(
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0,
                        Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                        txtPurchaseReturnNo.Text,
                        Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate)),
                        txtReferanceentryno.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEntryDate.SelectedDate)),
                        txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpReversalDate.SelectedDate)),
                        Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue),
                        Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                        Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value),
                        txtSupplierName.Text.Trim(), 0,
                        //Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue),
                        Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                        Convert.ToInt32(hdfRefDocNoFromID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoFromID.Value),
                         Convert.ToInt32(hdfRefDocFromReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocFromReferenceID.Value),
                        txtCarrierDetails.Text.Trim(),
                        txtPackingDetails.Text.Trim(),
                        Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                        Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                        Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                        txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["MM_TPurchaseReturn_DataSet"] = Sql_MyDataSet;
                    Session["MM_TPurchaseReturn_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                objWS_MaterialManagement.Dispose();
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TPurchaseReturn_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_TPurchaseReturn_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows.Count)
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
                        Clear_Page_Control(true);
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

        protected void btnDeleteAll_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDetailDataset = new DataSet();
            Sql_MyDetailDataset = ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet;

            for (int i = 0; i < Sql_MyDetailDataset.Tables[0].Rows.Count; i++)
            {
                Sql_MyDetailDataset.Tables[0].Rows[i]["Delete"] = true;
            }
            ViewState["MM_TPurchaseReturnDetail_DataSet"] = Sql_MyDetailDataset;
            BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
            ViewState["Set_Edit_Delete_Column"] = true;
            grdItemInformation.Rebind();
            PnlUnDeleteAll.Visible = true;
            PnlDeleteAll.Visible = false;
            btnUnDeleteAll.Enabled = true;

        }
        protected void btnUnDeleteAll_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDetailDataset = new DataSet();
            Sql_MyDetailDataset = ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet;

            for (int i = 0; i < Sql_MyDetailDataset.Tables[0].Rows.Count; i++)
            {
                Sql_MyDetailDataset.Tables[0].Rows[i]["Delete"] = false;
            }
            ViewState["MM_TPurchaseReturnDetail_DataSet"] = Sql_MyDetailDataset;
            ViewState["Set_Edit_Delete_Column"] = true;
            BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
            grdItemInformation.Rebind();
            PnlUnDeleteAll.Visible = false;
            PnlDeleteAll.Visible = true;
            btnDeleteAll.Enabled = true;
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
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["MM_TPurchaseReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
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

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue) != 0)
            {
                txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["NumberingSystemID"] = cmbNumberingSystem.SelectedValue;
                Set_Numbering_System_ViewState();
            }
        }

        protected void cmbSupplierType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdItemInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Supplier"] = true;
                return;
            }

            SetSupplierControl(false);

            ViewState["Remember_Supplier"] = txtSupplierCode.Text;
            ViewState["Remember_SupplierName"] = txtSupplierName.Text;
            ViewState["Remember_SupplierType"] = cmbSupplierType.SelectedValue;
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            Status_Changed(false);
            Reversal_Information_Related();
        }

        protected void cmbStockStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue) != 0)
            {
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, objLogin_Information.LoginCompanyID, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox));
            }
        }

        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Status_Changed(bool varFromAuthorize)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToDouble(ViewState["TotalNoteAmount"]) != 0)
            {
                lblDebitNoteNumSystem.Font.Bold = true;
                rqfvDebitNoteNumberingSysID.Enabled = true;
                lblCreditNoteDate.Font.Bold = true;
                rqfvDebitNoteDate.Enabled = true;
                rqfvDebitNoteNumberingSysID.Enabled = true;


                cmbDebitNoteNumSystem.Enabled = true;
                txtDebitNoteDate.Enabled = true;
                //txtDebitNoteDate.DatePopupButton.Enabled = true;
                txtDebitNoteDate.Text = txtDebitNoteDate.Text == "" ? BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString()) : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, txtDebitNoteDate.Text);

                txtDebitnoteamount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, ViewState["TotalNoteAmount"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitNoteNumSystem);

                if (hdfOrganizationUnitID.Value != "" || hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    if (cmbDebitNoteNumSystem.Items.Count == 0)
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDebitNoteNumSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, false);
                    }

                    if (cmbDebitNoteNumSystem.Items.Count == 0)
                    {
                        ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitNoteNumSystem);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else
                    {
                        txtDebitNoteNumSystem.Text = (cmbDebitNoteNumSystem.Items[cmbDebitNoteNumSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    }
                }
                else
                {
                    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            else
            {

                lblDebitNoteNumSystem.Font.Bold = false;
                rqfvDebitNoteNumberingSysID.Enabled = false;
                lblCreditNoteDate.Font.Bold = false;
                rqfvDebitNoteDate.Enabled = false;
                rqfvDebitNoteNumberingSysID.Enabled = false;

                cmbDebitNoteNumSystem.Enabled = false;
                cmbDebitNoteNumSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtDebitNoteNumSystem.Text = "";

                txtDebitNoteDate.Enabled = false;
                //txtDebitNoteDate.DatePopupButton.Enabled = false;
                txtDebitNoteDate.Text = "";
                txtDebitNoteNo.Text = "";
                txtDebitnoteamount.Text = "";

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        private void SetSupplierControl(bool varFromPageLoad)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                hdfSupplierID.Value = "";
                hdfSupplierBranchID.Value = "";
                lblSupplier.Font.Bold = false;
                txtSupplierCode.Text = "";
                txtSupplier.Text = "";
                txtSupplierBranchCode.Text = "";
                txtSupplierBranch.Text = "";
                txtSupplierCode.Enabled = false;
                txtSupplierBranchCode.Enabled = false;
                imgbtnSupplier.Enabled = false;
                imgbtnSupplierBranch.Enabled = false;

                txtSupplierName.Enabled = true;
                lblSupplierName.Font.Bold = true;
                imgbtnSupplierName.Enabled = true;

                rqfvSupplierCode.Enabled = false;
                //rqfvSupplierBranch.Enabled = false;
                rqfvSupplierName.Enabled = true;

                if (varFromPageLoad == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }

                cmbAddress.Enabled = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, Convert.ToInt32(ViewState["PurchaseReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, true, false, true);
                if (cmbAddress.SelectedValue != "" && cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    btnAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn) + "," + Convert.ToInt32(cmbAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["PurchaseReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PurchaseReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbSupplierType.SelectedValue + ",'" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                    btnAddressDetail.Enabled = true;
                }
                else
                {
                    btnAddressDetail.Enabled = false;
                    btnAddressDetail.Attributes.Remove("onclick");
                }
            }
            else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                lblSupplier.Font.Bold = false;
                txtSupplierCode.Enabled = false;
                txtSupplierBranchCode.Enabled = false;
                imgbtnSupplier.Enabled = false;
                imgbtnSupplierBranch.Enabled = false;

                txtSupplierName.Text = "";
                txtSupplierName.Enabled = false;
                lblSupplierName.Font.Bold = false;
                imgbtnSupplierName.Enabled = false;

                rqfvSupplierCode.Enabled = false;
                rqfvSupplierName.Enabled = false;
                //rqfvSupplierBranch.Enabled = true;

                cmbAddress.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbAddress.Enabled = false;
                if (varFromPageLoad == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
            }
            else
            {

                hdfSupplierID.Value = "";
                hdfSupplierBranchID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplier.Text = "";
                txtSupplierBranchCode.Text = "";
                txtSupplierBranch.Text = "";
                txtSupplierCode.Enabled = false;
                txtSupplierBranchCode.Enabled = false;
                imgbtnSupplier.Enabled = false;
                imgbtnSupplierBranch.Enabled = false;
                lblSupplier.Font.Bold = false;
                rqfvSupplierCode.Enabled = false;
                rqfvSupplierName.Enabled = false;
                txtSupplierName.Text = "";
                txtSupplierName.Enabled = false;
                lblSupplierName.Font.Bold = false;
                imgbtnSupplierName.Enabled = false;
                cmbAddress.Enabled = false;
                cmbAddress.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                if (varFromPageLoad == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
            }
        }

        private void SetLoginOrganizationUnitDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnitCode.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        private void Set_Numbering_System_ViewState()
        {
            if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
            {
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);

            }

            else if (cmbNumberingSystem.SelectedValue == Convert.ToString(Convert.ToInt32((BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblPurchaseReturnNo.Font.Bold = true;
                lblPurchaseReturnNo.Font.Italic = true;
                rqfvPurchaseReturnno.Enabled = true;
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = true;
                lblPurchaseReturnNo.Font.Bold = false;
                lblPurchaseReturnNo.Font.Italic = false;
                rqfvPurchaseReturnno.Enabled = false;
            }
            Set_Focus_To_Next_Control(cmbNumberingSystem);
        }

        protected void cmbDebitNoteNumSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtDebitNoteNumSystem.Text = (cmbDebitNoteNumSystem.Items[cmbDebitNoteNumSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
        }
        protected void btnGenerateNote_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ganretnote(false);
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ganretnote(bool varFromAuthorize)
        {
            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PurchaseReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five));
            if (Status_Changed(varFromAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

        }


        #region Image_Button_Click_events


        protected void imgbtnSupplierName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierName_TextChanged(sender, e);
        }

        protected void txtSupplierName_TextChanged(object sender, EventArgs e)
        {
            if (grdItemInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Supplier"] = true;
                ViewState["From_SupplierCode"] = false;
                ViewState["From_SupplierName"] = true;
                return;
            }

            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtSupplierName.Text.Trim(), true, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);
            txtSupplierName.Text = My_DataRow["SupplierName"].ToString();
            Set_Focus_To_Next_Control(txtSupplierName);
            ViewState["SupplierName"] = txtSupplierName.Text.ToString();
            ViewState["ImageButtonClicked"] = false;

            ViewState["Remember_Supplier"] = txtSupplierCode.Text;
            ViewState["Remember_SupplierName"] = txtSupplierName.Text;
            ViewState["Remember_SupplierType"] = cmbSupplierType.SelectedValue;

        }

        protected void imgbtnPurchaseReturnno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchaseReturnNo_TextChanged(sender, e);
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

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow);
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

        protected void imgbtnSupplier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }

        protected void imgbtnSupplierBranch_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierBranchCode_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnGroupTCD_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCD_TextChanged(sender, e);
        }

        protected void imgbtnRefDocNoFrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNoFrom_TextChanged(sender, e);
        }

        protected void imgbtnRefDocNoTo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNoTo_TextChanged(sender, e);
        }

        #endregion

        #region Text Changed Events

        protected void txtPurchaseReturnNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, txtPurchaseReturnNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseReturnNo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), txtPurchaseReturnNo.Text.Trim(), BL_Common.Common.Enum_SituationID.One);

                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    txtPurchaseReturnNo.Text = My_DataRow["TransactionNumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseReturnNo);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPurchaseReturnDate);
            }
        }

        protected void txtPurchasingOrganizationCode_TextChanged(object sender, EventArgs e)
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //  objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            // DataRow My_DataRow;
            // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchasingOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchasingOrganizationCode.ID, out My_DataRow);
            // hdfPurchasingOrganizationID.Value = My_DataRow["ID"].ToString();
            // txtPurchasingOrganizationCode.Text = My_DataRow["Code"].ToString();
            // txtPurchasingOrganization.Text = My_DataRow["Description"].ToString();
            // hdfPurchasingOrganizationLevelID.Value = My_DataRow["PurchaseOrganizationTypeID"].ToString();
            // hdfPOCompanyID.Value = My_DataRow["CompanyID"].ToString();

            // if (hdfPurchasingOrganizationID.Value != "")
            // {
            //     BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value), true, true);
            //     if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //     {
            //         Set_Numbering_System_ViewState();
            //     }
            // }
            // else
            // {
            //     cmbNumberingSystem.Items.Clear();
            //     txtNumberingSystem.Text = "";
            //     BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
            // }
            // ViewState["ImageButtonClicked"] = false;
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfRefDocNoFromID.Value == "" ? "0" : hdfRefDocNoFromID.Value) == 0)
            {
                ajxmngr.Alert("Please Provide Supplier .. !");
                txtSupplierCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                return;
            }


            if (hdfOrganizationUnitID.Value != "")//aDdEd bY vIVeK
            {
                if ((hdfSupplierID.Value != "") && ((grdItemInformation.Items.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true)))
                {
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Customer"] = true;
                    return;
                }
            }
            if (grdItemInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Supplier"] = true;
                ViewState["From_SupplierCode"] = true;
                ViewState["From_SupplierName"] = false;
                return;
            }
            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
            {
                ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtSupplierCode.Text, true, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);
                hdfSupplierID.Value = My_DataRow["ID"].ToString();
                txtSupplierCode.Text = My_DataRow["Code"].ToString();
                txtSupplier.Text = My_DataRow["Description"].ToString();
                hdfSupplierBranchID.Value = My_DataRow["BranchID"].ToString();
                txtSupplierBranchCode.Text = My_DataRow["BranchCode"].ToString();
                txtSupplierBranch.Text = My_DataRow["Branch"].ToString();

                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Code"].ToString() != "")
                {
                    QuickSearch_For_default_PayTerm_GroupTcd_Currency_PriceList(sender);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }

                ViewState["Remember_Supplier"] = txtSupplierCode.Text;
                ViewState["Remember_SupplierName"] = txtSupplierName.Text;
                ViewState["Remember_SupplierType"] = cmbSupplierType.SelectedValue;
            }

        }

        protected void txtSupplierBranchCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfSupplierID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, txtSupplierBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierBranchCode.ID, out My_DataRow,
                    Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), 0, txtSupplierBranchCode.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

                hdfSupplierBranchID.Value = My_DataRow["ID"].ToString();
                txtSupplierBranchCode.Text = My_DataRow["Code"].ToString();
                txtSupplierBranch.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
                if (hdfSupplierBranchID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                }

            }
            else
            {
                txtSupplierBranchCode.Text = "";
                ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);

            }
        }


        protected void txtRefDocNoFrom_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((cmbRefDocType.SelectedValue == "") || (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
            else if (cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                {
                    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    DataRow My_DataRow = null;
                    if (Convert.ToInt16(cmbRefDocType.SelectedValue) == 11)//Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn))
                    {
                        // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, txtRefDocNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginSalesOrganizationID, 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoFrom.Text, BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtRefDocNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoFrom.Text, 0, BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, txtRefDocNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, 0, txtRefDocNoFrom.Text, BL_Common.Common.Enum_Common_Status.Authorize, BL_Common.Common.Enum_SituationID.None);
                    }
                    //else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice))
                    //{
                    //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoFrom.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, 0, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoFrom.Text, 0, 0, "", false, BL_Common.Common.Enum_SituationID.None);
                    //}
                    else
                    {
                        //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtRefDocNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, txtRefDocNoFrom.Text, 0, 0, "", false, BL_Common.Common.Enum_SituationID.None);
                    }

                    ViewState["ImageButtonClicked"] = false;
                    txtRefDocNoFrom.Text = My_DataRow["TransactionNumber"].ToString();
                    hdfRefDocIDFrom.Value = My_DataRow["ID"].ToString();
                    hdfRefDocReferanceIDFrom.Value = My_DataRow["ReferenceID"].ToString();
                    if ((My_DataRow["TransactionDate"]).ToString() == "" || Convert.ToDateTime(My_DataRow["TransactionDate"]) == objLogin_Information.NullDate)
                    {
                        dtpRefDocDateFrom.SelectedDate = null;
                    }
                    else
                    {
                        dtpRefDocDateFrom.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString()));
                    }
                    if (txtRefDocNoFrom.Text != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                    }
                }
            }
        }

        protected void txtRefDocNoTo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((cmbRefDocType.SelectedValue == "") || (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
            else if (cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                {
                    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    DataRow My_DataRow = null;
                    if (Convert.ToInt16(cmbRefDocType.SelectedValue) == 11)//Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn))
                    {
                        // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, txtRefDocNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginSalesOrganizationID, 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoTo.Text, BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtRefDocNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoTo.Text, 0, BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, txtRefDocNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, 0, txtRefDocNoTo.Text, BL_Common.Common.Enum_Common_Status.Authorize, BL_Common.Common.Enum_SituationID.None);
                    }
                    //else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice))
                    //{
                    //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, 0, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoTo.Text, 0, 0, "", false, BL_Common.Common.Enum_SituationID.None);
                    //}
                    else
                    {
                        // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtRefDocNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, txtRefDocNoTo.Text, 0, 0, "", false, BL_Common.Common.Enum_SituationID.None);
                    }

                    ViewState["ImageButtonClicked"] = false;
                    txtRefDocNoTo.Text = My_DataRow["TransactionNumber"].ToString();
                    hdfRefDocNoToID.Value = My_DataRow["ID"].ToString();
                    hdfRefDocNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                    if ((My_DataRow["TransactionDate"]).ToString() == "" || Convert.ToDateTime(My_DataRow["TransactionDate"]) == objLogin_Information.NullDate)
                    {
                        dtpRefdateto.SelectedDate = null;
                    }
                    else
                    {
                        dtpRefdateto.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString()));
                    }
                    if (txtRefDocNoTo.Text != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                    }
                }

            }
        }

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow,
                objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);

            (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PurchaseUOMID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["PurchaseUOMCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["PurchaseUOM"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());
            ViewState["SearchComponentButtonClicked"] = false;
            //BL_Common.Grid_Common_Function.SetNumberFormat(varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, true, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
            //if ((varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
            //{
            //    (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
            //    (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
            //}
            //else
            //{
            //    (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
            //    (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
            //}

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                if (((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text) != "")
                {
                    if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageLocationIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageLocationIDComp].Controls[0] as RadNumericTextBox).Text) == 0)
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, (sender as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, objLogin_Information.LoginCompanyID, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);

                        (varGridEditableItem[pconst_grdItemInformation_StorageLocationIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();

                        (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedOrganizationUnitID"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["PreferedOrganizationUnitCode"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["PreferedOrganizationUnit"].ToString();

                        (varGridEditableItem[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedWareHouseID"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).Text = My_DataRow["PreferedWareHouseCode"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).Text = My_DataRow["PreferedWareHouse"].ToString();

                    }
                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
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

                }
            }
            if (((cmbSupplierType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular).ToString() && hdfSupplierID.Value != "") || cmbSupplierType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time).ToString()) && dtpPurchaseReturnDate.SelectedDate != null)
            {
                int varItemID;
                if (Convert.ToByte(((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0]) as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    varItemID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text);
                }
                else
                {
                    varItemID = 0;
                }

                int varUOMID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text);
                decimal varQuantity = Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text);

                if (varItemID != 0)
                {
                    if (varUOMID != 0)
                    {
                        if (varQuantity != 0)
                        {
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.ToString(), Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate)), varItemID, varUOMID, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Purchase, varQuantity, false, false, BL_Common.Common.Enum_SituationID.None);
                            (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["ActualRate"].ToString());
                            (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text)) * Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text))).ToString());
                            ViewState["SearchComponentButtonClicked"] = false;
                            if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text) != 0)
                            {
                                (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).AutoPostBack = true;
                            }
                            else
                            {
                                (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).AutoPostBack = false;
                            }

                            if ((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text != "")
                            {
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox));
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox));
                                }
                            }
                        }
                    }
                }
            }
            if ((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_ItemCode, false);
            }
            else
            {
                if (((varGridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox);
                }
            }
            hdfSearchComponent.Value = "";
        }

        protected void Units_Changed(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text) != 0)
                {
                    if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text) != 0)
                    {
                        if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text) != 0)
                        {
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text.ToString(), Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate)), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Purchase, Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text)), false, false, BL_Common.Common.Enum_SituationID.None);
                            (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["ActualRate"].ToString());
                            (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text)) * Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text))).ToString());
                            if ((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" || BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
                            }
                        }
                        else
                        {
                            if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox));
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox));
                            }
                        }
                    }
                    else
                    {
                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                        }
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
                }
            }
        }

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();

            if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow,
                    (sender as TextBox).Text.Trim(), ((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), false, true, BL_Common.Common.Enum_SituationID.Two);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow,
                    (sender as TextBox).Text.Trim(), ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), false, true, BL_Common.Common.Enum_SituationID.Two);
            }

            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

            //BL_Common.Grid_Common_Function.SetNumberFormat(varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, true, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
            {
                int varItemID;
                if (Convert.ToByte(((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0]) as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    varItemID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text);
                }
                else
                {
                    varItemID = 0;
                }

                int varUOMID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text);
                decimal varQuantity = Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text);

                if (varItemID != 0)
                {
                    if (varUOMID != 0)
                    {
                        if (varQuantity != 0)
                        {
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.ToString(), Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate)), varItemID, varUOMID, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Purchase, varQuantity, false, false, BL_Common.Common.Enum_SituationID.None);
                            (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["ActualRate"].ToString());
                            (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text)) * Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text))).ToString());
                            ViewState["SearchComponentButtonClicked"] = false;
                            if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text) != 0)
                            {
                                (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).AutoPostBack = true;
                            }
                            else
                            {
                                (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).AutoPostBack = false;
                            }

                            if ((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text != "")
                            {
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox));
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox));
                                }
                            }
                        }
                    }
                }
                hdfSearchComponent.Value = "";
            }

            ViewState["SearchComponentButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() == "")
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
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox));
            }





            // GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            // DataRow My_DataRow = null;

            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //  objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            // int varItemID;
            // if (Convert.ToByte(((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0]) as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            // {
            //     varItemID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text);
            // }
            // else
            // {
            //     varItemID = 0;
            // }

            // if (Convert.ToByte(((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0]) as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular) && varItemID == 0)
            // {
            //     ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
            //     BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            // }
            // else
            // {
            //     Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, (sender as TextBox).Text, varItemID, false, true, BL_Common.Common.Enum_SituationID.Two);
            //     (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            //     (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            //     (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            //     (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? false : My_DataRow["DecimalAllowed"]);

            //     if ((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
            //     {
            //         //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Quantity].Controls[0] as RadComboBox));
            //     }
            //     else
            //     {
            //         if (objLogin_Information.MultiLanguageSupported == true)
            //         {
            //             BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
            //         }
            //         else
            //         {
            //             BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
            //         }
            //     }
            // }
        }

        //protected void txtPriceListCode_TextChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //    DataRow My_DataRow = null;

        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, 0, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Purchase, 0, false, true, BL_Common.Common.Enum_SituationID.None);
        //    (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
        //    ViewState["SearchComponentButtonClicked"] = false;
        //    if ((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
        //    }
        //    else
        //    {
        //        if (objLogin_Information.MultiLanguageSupported == true)
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox));
        //        }
        //        else
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox));
        //        }
        //    }
        //}

        protected void txtPriceListCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (((cmbSupplierType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular).ToString() && hdfSupplierID.Value != "") || cmbSupplierType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time).ToString()) && dtpPurchaseReturnDate.SelectedDate != null)
            {
                // *********  price lists are coming based on Supplier , transaction date and quantity....................

                GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
                DataRow My_DataRow;
                int varItemID;
                if (Convert.ToByte(((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0]) as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    varItemID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text);
                }
                else
                {
                    varItemID = 0;
                }

                int varUOMID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text);
                decimal varQuantity = Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text));

                if (varItemID != 0)
                {
                    if (varUOMID != 0)
                    {
                        if (varQuantity != 0)
                        {
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.ToString(), Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate)), varItemID, varUOMID, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Purchase, varQuantity, false, false, BL_Common.Common.Enum_SituationID.None);
                            //  Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.ToString(), BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDocumentDate.Text), ((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), ((varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_Auto_sd_pricelist_type.Purchase), Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_OrderUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_OrderUnits].Controls[0] as TextBox).Text)), false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                            (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["ActualRate"].ToString());
                            (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text)) * Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text))).ToString());

                            hdfSearchComponent.Value = "";
                            ViewState["SearchComponentButtonClicked"] = false;
                            if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text) != 0)
                            {
                                (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).AutoPostBack = true;
                            }
                            else
                            {
                                (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).AutoPostBack = false;
                            }

                            if ((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "")
                            {
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox));
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox));
                                }
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
                            }
                        }
                        else
                        {
                            ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox));
                        }
                    }
                    else
                    {
                        ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                }
            }
            else
            {
                //if (Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value) == 0)
                //{
                //    ajxmngr.Alert((Session["PM_ACC_TSupplierDirectInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                //}
                if (dtpPurchaseReturnDate.SelectedDate == null)
                {
                    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPurchaseReturnDate);
                    return;
                }
                else if (cmbCurrency.SelectedValue == "" || cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    return;
                }
            }

        }

        protected void txtGroupTCD_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCD.ID, out My_DataRow);
            hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtGroupTCD.Text = My_DataRow["Code"].ToString();
            txtGroupTCDDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (hdfGroupTCDID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD);
            }
        }

        protected void txtOtherGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            //if (hdfOtherGroupTCDID.Value != "" && hdfOtherGroupTCDID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfOtherGroupTCDAmount.Value != "" && hdfOtherGroupTCDAmount.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    BL_Common.Error_Message.ShowConfirm((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFour]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_OtherTCD"] = true;
            //    return;
            //}
            //DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtOtherGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOtherGroupTCDCode.ID, out My_DataRow, 0, txtOtherGroupTCDCode.Text.Trim(), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            //hdfOtherGroupTCDID.Value = My_DataRow["ID"].ToString();
            //txtOtherGroupTCDCode.Text = My_DataRow["Code"].ToString();
            //txtOtherGroupTCDDescription.Text = My_DataRow["Description"].ToString();
            //ViewState["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text;

            //txtGrossAmount.Text = ViewState["GrossAmount"].ToString();

            //if (txtOtherGroupTCDDescription.Text != "" && txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    lnkbtnOtherTCD.Enabled = true;
            //    lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn) + "," + Convert.ToInt32(ViewState["PurchaseReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + txtPurchaseReturnDate.Text + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");

            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnOtherTCD);
            //}
            //else
            //{
            //    Session["ItemLevelTCDAmount"] = null;
            //    hdfOtherGroupTCDAmount.Value = "";
            //    lnkbtnOtherTCD.Enabled = false;
            //    lnkbtnOtherTCD.Attributes.Remove("onclick");
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
            //}

        }

        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCDCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";

            if ((varGridEditableItem[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox));
                }
            }
        }

        protected void txtStorageLocation_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocationCode.ToString()), out My_DataRow,
                0, (sender as TextBox).Text, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false, true, BL_Common.Common.Enum_SituationID.None);


            (varGridEditableItem[pconst_grdItemInformation_StorageLocationIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;

            Set_Issueing_Locations(varGridEditableItem, varConstStorageLocation);
            if ((varGridEditableItem[pconst_grdItemInformation_StorageLocationIDComp].Controls[0] as RadNumericTextBox).Text == "")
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

        protected void txtWareHouse_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_WarehouseCode.ToString()), out My_DataRow,
            //    objLogin_Information.LoginCompanyID, 0, (sender as TextBox).Text, 0, false, true, false, true, BL_Common.Common.Enum_SituationID.Three);


            (varGridEditableItem[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;

            Set_Issueing_Locations(varGridEditableItem, varConstWarehouse);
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

        }

        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
              (short)BL_Common.Common.Enum_SoftwareComponent.Administrator,
              (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser,
              (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
              HttpUtility.UrlEncode(pconst_grdItemInformation_OrganizationUnitCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;

            Set_Issueing_Locations(varGridEditableItem, varConstOrganizationUnit);
            if ((varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "" || (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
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
                if ((varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == Convert.ToString(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)))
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
        }

        #endregion

        #region Set_Issueing_Locations
        private void Set_Issueing_Locations(GridEditableItem varGridItem, byte varCase)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (varCase)
            {
                case varConstOrganizationUnit:
                    {
                        if ((
                            (varGridItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "" ||
                            (varGridItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType
                           ))
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationIDComp;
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
                        }

                        else if ((varGridItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == Convert.ToString(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) && Convert.ToByte((varGridItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationIDComp;
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }
                            else
                            {
                                (varGridItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }

                        }
                        else
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID;
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = "";
                                (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = "";
                                (varGridItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = "";
                            }
                            else
                            {
                                (varGridItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = "";
                                (varGridItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = "";
                                (varGridItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = "";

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
                            if (Convert.ToByte((varGridItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                            {
                                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID;
                            }
                            else
                            {
                                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationIDComp;
                            }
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
                        }
                        else
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID;
                            (varGridItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = "";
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
                        }
                    }
                    break;
                case varConstStorageLocation:
                    {
                        if (
                            (varGridItem[pconst_grdItemInformation_StorageLocationIDComp].Controls[0] as RadNumericTextBox).Text == "" ||
                            (varGridItem[pconst_grdItemInformation_StorageLocationIDComp].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType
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
                        }
                    }
                    break;

                case varConstNewRow:
                    {
                        if (Convert.ToByte((varGridItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID;
                        }
                        else
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationIDComp;
                        }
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
                    }
                    break;
                    //grdItemInformation.Rebind();
            }

        }
        #endregion

        #region btnrdwinclose & btnSearch Component

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }

        }
        #endregion
        #region Search_For_NumberingSystem

        protected void Search_For_NumberingSystem_DebitNote()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDebitNoteNumSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, false);
            if (Numbering_Type_Defined_Debit() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtDebitNoteNumSystem.Text = (cmbDebitNoteNumSystem.Items[cmbDebitNoteNumSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            }
            else
            {
                cmbDebitNoteNumSystem.Items.Clear();
                txtDebitNoteNumSystem.Text = "";
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
        }

        #endregion
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined_Debit()
        {
            if (cmbDebitNoteNumSystem.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }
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
                        if (varSearchComponent[1].ToString() == Convert.ToString((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote))
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbDebitNoteNumSystem.ID, false);

                            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                            {
                                Search_For_NumberingSystem_DebitNote();
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                        }
                        else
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
                            if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn), (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                Set_Operation_Button();
                            }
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
                        if (varSearchComponent[1] == grdItemInformation.ID)
                        {
                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                            if (e1 != null)
                            {
                                Units_Changed((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox, e1);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            }
                        }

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
                                txtPurchaseReturnNo.Text = ViewState["PurchaseReturnTransactionNumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["PurchaseReturnTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["PurchaseReturnTransactionNumber"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["PurchaseReturnTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["PurchaseReturnTransactionNumber"];
                                }
                            }
                            ViewState["PurchaseReturnTransactionNumber"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Customer"]) == true)//aDdEd bY vIVeK
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                                grdItemInformation.Rebind();
                                txtSupplierCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtSupplierCode.Text = ViewState["Remember_Supplier"].ToString();

                            }
                            ViewState["ConfirmationPostBack_Customer"] = false;
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSupplierCode.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbRefDocType.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {

                                ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
                                Open_Search_Component_Window_based_ON_Reference_Doc();
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }

                                hdfRefDocNoFromID.Value = "";
                                hdfRefDocFromReferenceID.Value = "";
                                hdfRefDocNoToReferenceID.Value = "";
                                hdfRefDocNoToID.Value = "";
                                txtRefDocNoForm.Text = "";
                                txtRefDocNoTo.Text = "";
                                dtpRefDocDateFrom.SelectedDate = null;
                                dtpRefdateto.SelectedDate = null;

                                Set_Grid_Column_Visible_RefDocTypeWise();
                                Set_Grid_Value_From_DataSet(0, 0, false, true, false, 0);


                            }
                            else
                            {
                                cmbRefDocType.SelectedValue = ViewState["RefDocType"].ToString();
                            }

                            ViewState["ConfirmationPostBack_RefDocType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }


                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNoForm"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocNoForm.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {

                                ViewState["RefDocNoForm"] = txtRefDocNoForm.Text;
                                Open_Search_Component_Window_based_ON_Reference_Doc();
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }

                                hdfRefDocNoFromID.Value = "";
                                hdfRefDocFromReferenceID.Value = "";
                                hdfRefDocNoToReferenceID.Value = "";
                                hdfRefDocNoToID.Value = "";
                                txtRefDocNoForm.Text = "";
                                txtRefDocNoTo.Text = "";
                                dtpRefDocDateFrom.SelectedDate = null;
                                dtpRefdateto.SelectedDate = null;

                                cmbSupplierType.SelectedValue = "1";
                                hdfSupplierID.Value = "0";
                                txtSupplierCode.Text = "";
                                txtSupplier.Text = "";
                                txtSupplierName.Text = "";
                                hdfSupplierBranchID.Value = "0";
                                cmbCurrency.SelectedValue = "59";
                                txtExchangerate.Text = "1";
                                txtSupplierBranchCode.Text = "";
                                txtSupplierBranch.Text = "";

                                Set_Grid_Column_Visible_RefDocTypeWise();
                                Set_Grid_Value_From_DataSet(0, 0, false, true, false, 0);
                            }
                            else
                            {
                                txtRefDocNoForm.Text = ViewState["RefDocNoForm"].ToString();
                            }

                            ViewState["ConfirmationPostBack_RefDocNoForm"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }


                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                txtOrganizationUnitCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["Remember_OU"].ToString();
                            }
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Supplier"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSupplierCode.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSupplierName.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbSupplierType.ID.ToString(), false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                SetSupplierControl(false);
                                if (Convert.ToBoolean(ViewState["From_SupplierCode"] = true))
                                {
                                    txtSupplierCode_TextChanged(sender, e);
                                    if ((bool)ViewState["ScreenInEditMode"] == true)
                                    {
                                        ViewState["RecordToBeDeleted"] = true;
                                    }
                                    ViewState["From_SupplierCode"] = false;
                                }
                                else if (Convert.ToBoolean(ViewState["From_SupplierName"] = true))
                                {
                                    txtSupplierName_TextChanged(sender, e);
                                    if ((bool)ViewState["ScreenInEditMode"] == true)
                                    {
                                        ViewState["RecordToBeDeleted"] = true;
                                    }
                                    ViewState["From_SupplierName"] = false;
                                }
                            }
                            else
                            {
                                txtSupplierCode.Text = ViewState["Remember_Supplier"].ToString();
                                txtSupplierName.Text = ViewState["Remember_SupplierName"].ToString();
                                cmbSupplierType.SelectedValue = ViewState["Remember_SupplierType"].ToString();
                            }

                            ViewState["ConfirmationPostBack_Supplier"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OtherTCD"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                hdfOtherGroupTCDAmount.Value = "";
                                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)] = null;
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

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn);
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
                        if (varSearchComponent.Length > 1)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPurchaseReturnNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPurchaseReturnID);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtPurchaseReturnNo);
                                            varControlArrayList.Add(dtpPurchaseReturnDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPurchaseReturnID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseReturnNo);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                                {

                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);


                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_ItemCode, false);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_ReturnUnits, false);
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);

                                                    }
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }


                                    }
                                    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtPurchasingOrganizationCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfPurchasingOrganizationID);
                                //            varControlArrayList.Add(txtPurchasingOrganizationCode);
                                //            varControlArrayList.Add(txtPurchasingOrganization);
                                //            varControlArrayList.Add(hdfPOCompanyID);
                                //            varControlArrayList.Add(null);
                                //            varControlArrayList.Add(hdfPurchasingOrganizationLevelID);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                //            if (hdfPurchasingOrganizationID.Value != "")
                                //            {
                                //                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value), true, true);
                                //                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                //                {
                                //                    Set_Numbering_System_ViewState();
                                //                }
                                //            }
                                //            else
                                //            {
                                //                cmbNumberingSystem.Items.Clear();
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                                //            }
                                //        }
                                //    }
                                //    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {

                                                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                }
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                                                Set_Numbering_System_ViewState();
                                            }
                                            else
                                            {
                                                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                            }

                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_OrganizationUnitCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox);
                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    hdfSearchComponent.Value = "";
                                                    Set_Issueing_Locations((e1.Item as GridEditableItem), varConstOrganizationUnit);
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
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == Convert.ToString(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)))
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
                                                Session["grdItemInformation_Row"] = null;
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
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_StorageLocationCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationIDComp].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    Set_Issueing_Locations((e1.Item as GridEditableItem), varConstStorageLocation);
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationIDComp].Controls[0] as RadNumericTextBox).Text == "")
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
                                                Session["grdItemInformation_Row"] = null;
                                            }

                                        }

                                    }
                                    break;

                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                //    {
                                //        if (hdfSearchComponent.Value != "")
                                //        {
                                //            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                //            {
                                //                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                //                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_WarehouseCode)
                                //                {
                                //                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox);
                                //                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox);
                                //                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox);
                                //                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //                    hdfSearchComponent.Value = "";
                                //                    Set_Issueing_Locations((e1.Item as GridEditableItem), varConstWarehouse);
                                //                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text == "")
                                //                    {
                                //                        if (objLogin_Information.MultiLanguageSupported == true)
                                //                        {
                                //                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox));
                                //                        }
                                //                        else
                                //                        {
                                //                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox));
                                //                        }
                                //                    }
                                //                    else
                                //                    {

                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                //                    }
                                //                }
                                //                Session["grdItemInformation_Row"] = null;
                                //            }

                                //        }

                                //    }
                                //    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierID);
                                            varControlArrayList.Add(txtSupplierCode);
                                            varControlArrayList.Add(txtSupplier);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(hdfSupplierBranchID);
                                            varControlArrayList.Add(txtSupplierBranchCode);
                                            varControlArrayList.Add(txtSupplierBranch);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                            if (hdfSupplierID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                                                QuickSearch_For_default_PayTerm_GroupTcd_Currency_PriceList(txtSupplierCode);

                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtSupplierName.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtSupplierName);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtSupplierName);
                                            ViewState["SupplierName"] = txtSupplierName.Text.ToString();
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierBranchCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierBranchID);
                                            varControlArrayList.Add(txtSupplierBranchCode);
                                            varControlArrayList.Add(txtSupplierBranch);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSupplierBranchID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                                            }
                                        }
                                    }
                                    break;



                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNoFrom.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocIDFrom);
                                            varControlArrayList.Add(hdfRefDocReferanceIDFrom);
                                            varControlArrayList.Add(txtRefDocNoFrom);
                                            varControlArrayList.Add(dtpRefDocDateFrom);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);


                                            if (hdfRefDocIDFrom.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocNoToID);
                                            varControlArrayList.Add(hdfRefDocNoToReferenceID);
                                            varControlArrayList.Add(txtRefDocNoTo);
                                            varControlArrayList.Add(dtpRefdateto);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);


                                            if (hdfRefDocIDFrom.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoFrom);
                                            }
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
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfGroupTCDID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtOtherGroupTCDCode.ID.ToString())
                                        {
                                            //varControlArrayList.Add(hdfOtherGroupTCDID);
                                            //varControlArrayList.Add(txtOtherGroupTCDCode);
                                            //varControlArrayList.Add(txtOtherGroupTCDDescription);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            //ViewState["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text;
                                            //if (txtOtherGroupTCDDescription.Text != "" && txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                            //{
                                            //    lnkbtnOtherTCD.Enabled = true;
                                            //    lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn) + "," + Convert.ToInt32(ViewState["PurchaseReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + txtPurchaseReturnDate.Text + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");

                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnOtherTCD);
                                            //}
                                            //else
                                            //{
                                            //    Session["ItemLevelTCDAmount"] = null;
                                            //    hdfOtherGroupTCDAmount.Value = "";
                                            //    lnkbtnOtherTCD.Enabled = false;
                                            //    lnkbtnOtherTCD.Attributes.Remove("onclick");
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseReturnNo);
                                            //}
                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_GroupTCDCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    Session["grdItemInformation_Row"] = null;
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox));
                                                        }
                                                    }

                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_PriceListCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    Session["grdItemInformation_Row"] = null;
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text)) * Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text))).ToString());
                                                        // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequiredDate].Controls[0] as RadDatePicker));
                                                    }
                                                    else
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "";
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_UOMCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                    {
                                                        int varItemID;
                                                        if (Convert.ToByte((((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0]) as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                                                        {
                                                            varItemID = Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text);
                                                        }
                                                        else
                                                        {
                                                            varItemID = 0;
                                                        }

                                                        int varUOMID = Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text);
                                                        decimal varQuantity = Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text);

                                                        if (varItemID != 0)
                                                        {
                                                            if (varUOMID != 0)
                                                            {
                                                                if (varQuantity != 0)
                                                                {
                                                                    DataRow My_DataRow;
                                                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.ToString(), Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate)), varItemID, varUOMID, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Purchase, varQuantity, false, false, BL_Common.Common.Enum_SituationID.None);
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["ActualRate"].ToString());
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text)) * Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).Text))).ToString());

                                                                    hdfSearchComponent.Value = "";
                                                                    ViewState["SearchComponentButtonClicked"] = false;
                                                                    if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                                    {
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).AutoPostBack = true;
                                                                    }
                                                                    else
                                                                    {
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).AutoPostBack = false;
                                                                    }

                                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text != "")
                                                                    {
                                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                                        {
                                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox));
                                                                        }
                                                                        else
                                                                        {
                                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox));
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }

                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {

                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox);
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
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox) : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox));

                                                    }
                                                    //BL_Common.Grid_Common_Function.SetNumberFormat((e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, true, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }

                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                        {
                                            //varControlArrayList.Add(hdfRefDocNoFromID);
                                            varControlArrayList.Add(hdfRefDocNoFromID);
                                            varControlArrayList.Add(hdfRefDocFromReferenceID);
                                            varControlArrayList.Add(txtRefDocNoForm);

                                            varControlArrayList.Add(cmbSupplierType);
                                            varControlArrayList.Add(hdfSupplierID);
                                            varControlArrayList.Add(txtSupplierCode);
                                            varControlArrayList.Add(txtSupplier);
                                            varControlArrayList.Add(txtSupplierName);
                                            varControlArrayList.Add(hdfSupplierBranchID);
                                            varControlArrayList.Add(cmbCurrency);
                                            varControlArrayList.Add(txtExchangerate);
                                            varControlArrayList.Add(txtSupplierBranchCode);
                                            varControlArrayList.Add(txtSupplierBranch);
                                            varControlArrayList.Add(InvoiceCategoryID);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);

                                            if (hdfRefDocNoFromID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                            }

                                            if (Convert.ToInt32(InvoiceCategoryID.Value == "" ? "0" : InvoiceCategoryID.Value) == (int)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased)
                                            {
                                                lblBarcodeNo.Text = "Particulars Code";
                                            }
                                            else
                                            {
                                                lblBarcodeNo.Text = "Barcode No.";
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocNoFromID);
                                            varControlArrayList.Add(hdfRefDocFromReferenceID);
                                            varControlArrayList.Add(txtRefDocNoForm);

                                            varControlArrayList.Add(cmbSupplierType);
                                            varControlArrayList.Add(hdfSupplierID);
                                            varControlArrayList.Add(txtSupplierCode);
                                            varControlArrayList.Add(txtSupplier);
                                            varControlArrayList.Add(txtSupplierName);
                                            varControlArrayList.Add(hdfSupplierBranchID);
                                            varControlArrayList.Add(cmbCurrency);
                                            varControlArrayList.Add(txtExchangerate);
                                            varControlArrayList.Add(txtSupplierBranchCode);
                                            varControlArrayList.Add(txtSupplierBranch);
                                            varControlArrayList.Add(InvoiceCategoryID);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);

                                            if (hdfRefDocNoFromID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocNoFromID);
                                            varControlArrayList.Add(hdfRefDocFromReferenceID);
                                            varControlArrayList.Add(txtRefDocNoForm);

                                            varControlArrayList.Add(cmbSupplierType);
                                            varControlArrayList.Add(hdfSupplierID);
                                            varControlArrayList.Add(txtSupplierCode);
                                            varControlArrayList.Add(txtSupplier);
                                            varControlArrayList.Add(txtSupplierName);
                                            varControlArrayList.Add(hdfSupplierBranchID);
                                            varControlArrayList.Add(cmbCurrency);
                                            varControlArrayList.Add(txtExchangerate);
                                            varControlArrayList.Add(txtSupplierBranchCode);
                                            varControlArrayList.Add(txtSupplierBranch);
                                            varControlArrayList.Add(InvoiceCategoryID);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);

                                            if (hdfRefDocNoFromID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                            }
                                        }
                                    }
                                    break;


                            }
                        }

                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                        hdfSearchComponent.Value = "";
                    }
                    break;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), e);
                    }
                }
                //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                //{
                //    ViewState["SearchComponentButtonClicked"] = true;
                //    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];

                //    txtBarcodeNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox), e);
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, (e1.Item as GridEditableItem).ItemIndex, pconst_grdItemInformation_ReturnUnits, false);
                //}
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtPriceListCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtPriceListCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox), e);
                    }
                }

                //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                //{
                //    ViewState["SearchComponentButtonClicked"] = true;
                //    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        txtWareHouse_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox), e);
                //    }
                //    else
                //    {
                //        txtWareHouse_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox), e);
                //    }
                //}
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {

                        txtStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtGroupTCDCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtGroupTCDCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingSystem.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            try
            {
                if (hdfOrganizationUnitID.Value != "")
                {
                    if (cmbSupplierType.SelectedValue != "" && cmbSupplierType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        if ((hdfSupplierID.Value == "" || hdfSupplierID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            && txtSupplierName.Text == "")
                        {
                            if (txtSupplierName.Text == "" && Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                            {
                                // provide supplier name

                                ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                            }
                            else if ((hdfSupplierID.Value == "" || hdfSupplierID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                            {
                                // provide supplier 
                                ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                            }
                        }
                        else
                        {
                            if ((cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                && (cmbCurrency.SelectedValue != "" && cmbCurrency.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                )
                            {
                                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ReferenceID"]), true, false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                                ViewState["Set_Edit_Delete_Column"] = true;
                            }
                            else
                            {
                                if (cmbRefDocType.SelectedValue == "" || cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    // provide cmbref

                                    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);

                                }
                                else if (cmbCurrency.SelectedValue == "" || cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    // provide cmbcurrency

                                    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                                }
                            }
                        }
                    }
                    else
                    {
                        // provide supplier type .........
                        ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                    }
                }
                else
                {
                    // provide ou
                    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }


        }

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_ReturnUnits, pconst_grdItemInformation_Rate, pconst_grdItemInformation_Amount, pconst_grdItemInformation_ReferenceUnits, pconst_grdItemInformation_PendingUnits, pconst_grdItemInformation_GRINVNo, pconst_grdItemInformation_GRINVDate, pconst_grdItemInformation_RefDocDate, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);

        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)ViewState["MM_TPurchaseReturnDetail_DataSet"];
            }
        }

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //BL_Common.Grid_Common_Function.SetNumberFormat(item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                //BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdItemInformation_Rate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                //BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdItemInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, true, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_Rate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text = (grdItemInformation.Items.Count + 1).ToString();
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ReferenceUnits].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_PendingUnits].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_GRINVNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_GRINVDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_RefDocDate].Controls[0] as TextBox).ReadOnly = true;
                // (item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                // (item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;


                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_ReferenceUnits].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_PendingUnits].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_GRINVNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_GRINVDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_RefDocDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                //(item[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_Rate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_Rate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_BalanceAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_BalanceAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                (item[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_CGSTAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_CGSTAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_SGSTAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SGSTAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_IGSTAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_IGSTAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_RevenueTypeAccountDefination].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_RevenueTypeAccountDefination].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_Type].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Type].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_ReturnUnits, pconst_grdItemInformation_Rate, pconst_grdItemInformation_Amount, pconst_grdItemInformation_ReferenceUnits, pconst_grdItemInformation_PendingUnits, pconst_grdItemInformation_GRINVNo, pconst_grdItemInformation_GRINVDate, pconst_grdItemInformation_RefDocDate, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);

                if ((item[pconst_grdItemInformation_GRINVDate].Controls[0] as TextBox).Text != "")
                {
                    (item[pconst_grdItemInformation_GRINVDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (item[pconst_grdItemInformation_GRINVDate].Controls[0] as TextBox).Text)).ToShortDateString());
                }
                if ((item[pconst_grdItemInformation_RefDocDate].Controls[0] as TextBox).Text != "")
                {
                    (item[pconst_grdItemInformation_RefDocDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (item[pconst_grdItemInformation_RefDocDate].Controls[0] as TextBox).Text)).ToShortDateString());
                }

                if ((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_item_itemtype);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                    (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                }
                ItemNature_Changed();
                if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbRefDocType.SelectedValue == "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                        {
                            BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                        }
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                }
                else
                {
                    if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                    }

                }

                if (
                   ((item[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "") &&
                   ((item[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                   )
                {
                    Set_Issueing_Locations(item, varConstOrganizationUnit);
                }
                else if (
                   ((item[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text != "") &&
                   ((item[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                   )
                {
                    Set_Issueing_Locations(item, varConstWarehouse);
                }
                else
                {
                    Set_Issueing_Locations(item, varConstNewRow);
                }
                (item[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfDefaultPriceListID.Value;
                (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = hdfDefaultPriceListCode.Value;
                (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = hdfDefaultPriceList.Value;

                if (cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbRefDocType.SelectedValue != "")
                {
                    (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).Enabled = false;
                    if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                    {
                        (item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = true;
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                    }
                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;

                    (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                }

                //if ((item[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text == "")
                //{
                //    DataRow My_DataRow = null;

                //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, "", false, Convert.ToBoolean(true), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocationCode.ToString()), out My_DataRow,
                //        0, "", Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false, false, BL_Common.Common.Enum_SituationID.None);

                //    (item[pconst_grdItemInformation_StorageLocationIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                //    (item[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                //    (item[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                //}

                (item[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));

            }

            if (e.Item is GridCommandItem)
            {
                //hdfFixedColumnText1.Value = pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                // BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);

            }
        }

        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdItemInformation_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtWareHouse_TextChanged);
                    //  BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_WarehouseCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceListCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGroupTCDCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCDCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }
                else
                {

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceListCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceList.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OrganizationUnit.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).TextChanged += new EventHandler(txtWareHouse_TextChanged);
                    // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_Warehouse.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocation.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).TextChanged += new EventHandler(txtGroupTCDCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCD.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }
                //((e.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtBarcodeNo_TextChanged);


                //((e.Item as GridEditableItem)[pconst_grdJobDispatch_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdJobDispatch_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobEntryNo_TextChanged);


                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbItemNature_SelectedIndexChanged);

                //((e.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(Units_Changed);

                if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName == pconst_grdItemInformation_StockTypeIDComp)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockType_SelectedIndexChanged);
                }

                ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockStatus_SelectedIndexChanged);

                //  BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationAmount(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as RadNumericTextBox), null);
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReturnUnits].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox));
            }
        }

        private void ItemNature_Changed()
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
            GridEditableItem item = (GridEditableItem)e1.Item;

            if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemIDComp;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                //(item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = false;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {
                    (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = false;
                }


                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusIDComp;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeIDComp;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeIDComp;

                (item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                (item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                (item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).Enabled = true;

                if ((item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                }
                if ((item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                }
                if ((item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                }
                BL_Common.Grid_Common_Function.Set_StockSubType(item, Convert.ToByte((item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue), pconst_grdItemInformation_StockSubTypeIDComp);



            }
            else if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;

                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {//Arabic
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1Comp;

                    (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (item[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_ItemComp;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;

                    (item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }

                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";

            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item1;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;

                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;

                (item[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
                (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
            }
        }

        private void ItemType_Changed()
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
            GridEditableItem item = (GridEditableItem)e1.Item;

            if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusIDComp;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeIDComp;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeIDComp;

                (item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                (item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                (item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).Enabled = true;

                if ((item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                }
                if ((item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                }
                if ((item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                }
                BL_Common.Grid_Common_Function.Set_StockSubType(item, Convert.ToByte((item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue), pconst_grdItemInformation_StockSubTypeIDComp);


            }
            else if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;

                (item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;
            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;

                (item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;
            }
        }

        protected void cmbStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_StockSubType(varGridEditableItem, Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue), pconst_grdItemInformation_StockSubTypeIDComp);
            (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox);
        }

        protected void cmbRoundingOffTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Decimal varRoundingValue = 0;
            //BL_Common.Form_Common_Method.Get_RoundingValue(Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue), Convert.ToDecimal(ViewState["NetAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["NetAmount"]));
            txtNetAmount.Text = varRoundingValue.ToString();
            txtAdjustmentAmount.Text = Convert.ToString(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) - Convert.ToDecimal(ViewState["NetAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["NetAmount"]));
        }

        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user

            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_PurchaseReturnDetailID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_PurchaseReturnDetailID].Text != pconst_grdBlankSpace)
                         && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit and Delete Not Allowed.");
                    return;
                }
            }
            if ((e.CommandName == RadGrid.EditCommandName) ||
                (e.CommandName == RadGrid.InitInsertCommandName))
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit Not Allowed.");
                    return;
                }
            }

            hdfSearchComponent.Value = "";
            if (hdfOrganizationUnitID.Value == "")
            {
                ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                e.Canceled = true;
                return;
            }

            if (hdfSupplierID.Value == "")
            {
                ajxmngr.Alert("Please Provide Supplier.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                e.Canceled = true;
                return;
            }
            if (cmbRefDocType.SelectedValue == "" || cmbRefDocType.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Select Reference Document Type.");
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
                Update_Single_Row_In_Dataset_ItemGrid(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName || e.CommandName == RadGrid.UpdateCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);

                    if (e.CommandName == RadGrid.DeleteCommandName)
                    {
                        if (hdfRefDocIDFrom.Value != "")
                        {
                            DataRow[] dr;
                            dr = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Select("Delete=False");

                            if (dr.Length > 0)
                            {
                                PnlUnDeleteAll.Visible = false;
                                PnlDeleteAll.Visible = true;
                                btnDeleteAll.Enabled = true;

                            }
                            else
                            {
                                PnlUnDeleteAll.Visible = true;
                                PnlDeleteAll.Visible = false;
                                btnUnDeleteAll.Enabled = true;
                            }
                        }
                    }
                }
            }

            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["MM_TPurchaseReturnDetail_DataSet"] = null;
                ViewState["MM_TPurchaseReturnDetail_DataSet"] = (ViewState["MM_TPurchaseReturnDetail_DataSet_Original"] as DataSet).Copy();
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
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, true) == false)
                    {
                        e.Canceled = true;
                    }
                    if (ViewState["AllowPurchaseReturnWithoutReference"] != null)
                    {
                        if (Convert.ToBoolean(ViewState["AllowPurchaseReturnWithoutReference"]) == false && Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) == 0)
                        {
                            e.Canceled = true;
                            ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                            return;
                        }
                    }
                    //if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != 0)
                    //{
                    //    e.Canceled = true;
                    //    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                    //    return;
                    //}

                }
            }
        }

        private void Display_Message_For_Compulsary_Column_ItemGrid(string varColumnUniqueName, int varRowIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_ReturnUnits)
                {
                    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ReturnUnits, false);
                }
                //if (varColumnUniqueName == pconst_grdItemInformation_Rate)
                //{
                //    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_Rate, false);
                //}

                //if (varColumnUniqueName == pconst_grdItemInformation_Amount)
                //{
                //    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_Amount, false);
                //}

                //if (varColumnUniqueName == pconst_grdItemInformation_UOMID)
                //{
                //    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_UOMCode, false);
                //}

                //if (varColumnUniqueName == pconst_grdItemInformation_ItemNatureID)
                //{
                //    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ReturnUnits, false);
                //}
                //if (varColumnUniqueName == pconst_grdItemInformation_ItemIDComp)
                //{
                //    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ItemCode, false);
                //}
                //if (varColumnUniqueName == pconst_grdItemInformation_ItemComp)
                //{
                //    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                //    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_Item1, false);
                //    }
                //    else
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ItemComp, false);
                //    }
                //}

                //if (varColumnUniqueName == pconst_grdItemInformation_Item1Comp)
                //{
                //    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_Item1Comp, false);
                //}
                //if (varColumnUniqueName == pconst_grdItemInformation_StorageLocationIDComp)
                //{
                //    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_StorageLocationCode, false);
                //    }
                //    else
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_StorageLocation, false);

                //    }
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset_ItemGrid(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TPurchaseReturnDetail_DataSet"];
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
                        Display_Message_For_Compulsary_Column_ItemGrid(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            ViewState["Detail_Info_Changed"] = true;
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdItemInformation_Delete] = false;
                                DataSet_Row[pconst_grdItemInformation_PurchaseReturnDetailID] = 0;
                                //DataSet_Row[pconst_grdItemInformation_ModuleSoftwaresubcomponentID] = Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue);
                                //DataSet_Row[pconst_grdItemInformation_SerialNo] = grdItemInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["MM_TPurchaseReturnDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                ViewState["MM_TPurchaseReturnDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }

                            //if ((cmbRefDocType.SelectedValue == "" || cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                            //{
                            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                            //}
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TPurchaseReturnDetail_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
                    ViewState["MM_TPurchaseReturnDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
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

        protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalNetAmount = 0, varTotalNoteAmount = 0;
            if ((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDecimal(row[pconst_grdItemInformation_Amount]);
                        varTotalNoteAmount = varTotalNoteAmount + Convert.ToDecimal(row[pconst_grdItemInformation_DebitNoteAmount]);
                    }
                }

                //if (varTotalNetAmount.ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,varTotalNetAmount.ToString());
                //}
                ViewState["TotalNoteAmount"] = varTotalNoteAmount.ToString();
                if (e.Column.UniqueName == pconst_grdItemInformation_Amount)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalNetAmount.ToString());
                    CustomAggregate();

                    //if (hdfOtherGroupTCDID.Value != "" && hdfOtherGroupTCDID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //{
                    //    lnkbtnOtherTCD.Enabled = true;
                    //    lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn) + "," + Convert.ToInt32(ViewState["PurchaseReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + txtPurchaseReturnDate.Text + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");
                    //}
                    //else
                    //{
                    //    lnkbtnOtherTCD.Enabled = false;
                    //    lnkbtnOtherTCD.Attributes.Remove("onclick");
                    //}

                    if (cmbStatus.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize).ToString())
                    {
                        txtDebitnoteamount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, ViewState["TotalNoteAmount"].ToString());
                    }
                }
                //if (e.Column.UniqueName == pconst_grdItemInformation_ItemTCDAmount)
                //{
                //    e.Result = varItemWiseTotalTCDAmount;
                //    ViewState["TotalItemTCDAmount"] = varItemWiseTotalTCDAmount.ToString();
                //}
                //if (e.Column.UniqueName == pconst_grdItemInformation_ItemDiscountAmount)
                //{
                //    e.Result = varItemwiseTotalDiscountAmount;
                //    ViewState["TotalItemDiscountAmount"] = varItemWiseTotalTCDAmount.ToString();
                //}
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

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (grdItemInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                cmbNumberingSystem.Items.Clear();
                cmbNumberingSystem.SelectedValue = "";
                txtNumberingSystem.Text = "";
            }

            if (Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value) != 0)
            {
                hdfSupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplier.Text = "";
                txtSupplierName.Text = "";
                hdfSupplierBranchID.Value = "";
                txtSupplierBranchCode.Text = "";
                txtSupplierBranch.Text = "";
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSupplierCode.ID, (sender as Control).ID, true);
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSupplierBranchCode.ID, (sender as Control).ID, true);

            }
            if (Convert.ToInt32(hdfRefDocIDFrom.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocIDFrom.Value) != 0)
            {
                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                hdfRefDocIDFrom.Value = "";
                hdfRefDocReferanceIDFrom.Value = "";
                txtRefDocNoFrom.Text = "";
                dtpRefDocDateFrom.SelectedDate = null;
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtRefDocNoFrom.ID, (sender as Control).ID, true);

                hdfRefDocNoToID.Value = "";
                hdfRefDocNoToReferenceID.Value = "";
                txtRefDocNoTo.Text = "";
                dtpRefdateto.SelectedDate = null;
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtRefDocNoTo.ID, (sender as Control).ID, true);


            }

            ViewState["Remember_OU"] = txtOrganizationUnitCode.Text;
        }

        protected void cmbRefDocType_OnSelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocType"] = true;
                return;
            }

            ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
            Open_Search_Component_Window_based_ON_Reference_Doc();

            hdfRefDocIDFrom.Value = "";
            hdfRefDocReferanceIDFrom.Value = "";
            hdfRefDocNoToReferenceID.Value = "";
            hdfRefDocNoToID.Value = "";
            txtRefDocNoFrom.Text = "";
            txtRefDocNoTo.Text = "";
            dtpRefDocDateFrom.SelectedDate = null;
            dtpRefdateto.SelectedDate = null; 
        }
        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }
        protected void btnAttached_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "PurchaseReturn")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xlsx")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "PurchaseReturn")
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

                    ds_result = objWS_ProductionPlanning.PO_Import(
                    objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                    txtBarcodeNo.Text.Trim(), (int)BL_Common.Common.Enum_SituationID.TwentyEight,
                    ViewState["strFileType"].ToString(), ViewState["strNewPath"].ToString(), txtRefDocNoForm.Text.Trim(),
                    Convert.ToInt32(hdfRefDocNoFromID.Value == "" ? "0" : hdfRefDocNoFromID.Value),
                    Convert.ToInt32(hdfRefDocFromReferenceID.Value == "" ? "0" : hdfRefDocFromReferenceID.Value),
                    Convert.ToInt32(cmbRefDocType.SelectedValue == "" ? "0" : cmbRefDocType.SelectedValue),
                    Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value)
                    );

                    int varInvoiceCategoryID = Convert.ToInt32(InvoiceCategoryID.Value == "" ? "0" : InvoiceCategoryID.Value);
                    if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                    {
                        if (ds_result == null || ds_result.Tables[1].Rows.Count == 0)
                        {
                            ViewState["MM_TPurchaseReturnDetail_DataSet"] = ds_result;
                            ViewState["Detail_Original"] = ds_result.Copy();


                            if ((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows.Count != 0)
                            {
                                ViewState["ReferenceDocumentID"] = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[0]["RefDocID"].ToString();
                                ViewState["ReferenceDocumentRefID"] = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[0]["RefDocReferenceID"].ToString();
                                string varRefDocSoftwareSubComponentID = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[0]["RefDocSoftwareSubComponentID"].ToString();

                                if (varRefDocSoftwareSubComponentID != "" && Convert.ToBoolean((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[0]["Delete"].ToString()) == false)
                                {
                                    cmbRefDocType.SelectedValue = varRefDocSoftwareSubComponentID;
                                    GridColumnChange(varInvoiceCategoryID);
                                }
                                int varRow = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Select("RevenueTypeAccountDefinationID <> 0").Count();
                                if (varRow != 0)
                                {
                                    ViewState["RevenueTypeAccountDefinationID"] = true;
                                }
                                else
                                {
                                    ViewState["RevenueTypeAccountDefinationID"] = false;
                                }

                            }
                            grdItemInformation.DataSource = (DataSet)ViewState["MM_TPurchaseReturnDetail_DataSet"];
                            grdItemInformation.DataBind(); 
                            decimal GrossAmount = 0;

                            for (int i = 0; i < (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                            {
                                GrossAmount = GrossAmount + Convert.ToDecimal((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[i]["Amount"].ToString() == "" ? "0" : (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[i]["Amount"].ToString());
                            }

                            txtGrossAmount.Text = GrossAmount.ToString();
                            Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["SupplierTCDID"]), true, Convert.ToInt16(cmbRefDocType.SelectedValue), (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet));

                            for (int i = 0; i < (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
                            {
                                (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = "0";
                            }

                            btnCalculate_Click(null, null);
                            txtBarcodeNo.Text = "";
                            ViewState["UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            ViewState["OrganizationMapping_Edit_Row"] = true;
                        }
                        else
                        {
                            ds_result.Tables[0].Rows.Clear();
                            ViewState["MM_TPurchaseReturnDetail_DataSet"] = ds_result;
                            ViewState["Detail_Original"] = ds_result.Copy();
                            grdItemInformation.DataSource = (DataSet)ViewState["MM_TPurchaseReturnDetail_DataSet"];
                            grdItemInformation.DataBind();
                            ViewState["UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                    }
                    else
                    {
                        ds_result.Tables[0].Rows.Clear();
                        ViewState["MM_TPurchaseReturnDetail_DataSet"] = ds_result;
                        ViewState["Detail_Original"] = ds_result.Copy();
                        grdItemInformation.DataSource = (DataSet)ViewState["MM_TPurchaseReturnDetail_DataSet"];
                        grdItemInformation.DataBind();

                        if (ds_result == null || ds_result.Tables[1].Rows.Count > 0)
                        {
                            ViewState["UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                        else
                        {
                            ds_result.Tables[1].Rows.Clear();
                            ViewState["UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            ajxmngr.Alert("No Records Found.");
                        }
                    }

                }
                else
                {
                    ajxmngr.Alert("File type should be .xls or .xslx");
                }
            }
            else
            {
                ajxmngr.Alert("File not found");
            }
            objWS_ProductionPlanning.Dispose();
            //objWS_Admin.Dispose();
        }


        protected void QuickSearch_For_default_PayTerm_GroupTcd_Currency_PriceList(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (hdfSupplierID.Value != "" && hdfOrganizationUnitID.Value != "")
            {
                ViewState["ImageButtonClicked"] = true;
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Purchasing_Info, "", false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), null, out My_DataRow, Convert.ToInt32(hdfSupplierID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate)), BL_Common.Common.Enum_SituationID.One);

                if (My_DataRow["GroupTCDID"].ToString() != "" && My_DataRow["GroupTCDID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                    txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                    txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);
                }

                if (My_DataRow["PriceListID"].ToString() != "" && My_DataRow["PriceListID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    hdfDefaultPriceListID.Value = My_DataRow["PriceListID"].ToString();
                    hdfDefaultPriceListCode.Value = My_DataRow["ParentPriceListCode"].ToString();
                    hdfDefaultPriceList.Value = My_DataRow["hdfDefaultPriceList"].ToString();

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, hdfDefaultPriceListCode.ID, (sender as Control).ID, true);
                }

                ViewState["ImageButtonClicked"] = false;
            }
        }


        private void Set_Grid_Column_Visible_RefDocTypeWise()
        {
            //if (cmbRefDocType.SelectedValue != "" || cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PendingUnits].Visible = true;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReferenceUnits].Visible = true;
            //}
            //else
            //{
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PendingUnits].Visible = false;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReferenceUnits].Visible = false;
            //}
        }

        protected void Open_Search_Component_Window_based_ON_Reference_Doc()
        {
            if (Convert.ToInt16(cmbRefDocType.SelectedValue) == 11)//Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn))
            {
                // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, txtRefDocNoFrom, txtRefDocNoFrom.ID, imgbtnRefDocNoFrom.ID, "", 0, "");
                // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtRefDocNoFrom, txtRefDocNoFrom.ID, imgbtnRefDocNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion))  //For stock status conversion
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Stock_Status_Conversion_OU, txtRefDocNoFrom, txtRefDocNoFrom.ID, imgbtnRefDocNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Stock_Status_Conversion_OU, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice))  //For stock status conversion
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice), txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice), txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice))  //For stock status conversion
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
        }

        protected void cmbItemNature_SelectedIndexChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue != "" && (sender as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemIDComp;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusIDComp;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeIDComp;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeIDComp;

                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                    (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                    (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));

                    if ((varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                    }
                    if ((varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                    }
                    if ((varGridEditableItem[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        (varGridEditableItem[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                    }
                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = false;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = false;
                    }
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                    (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                    (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;

                    (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {//Arabic
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1Comp;


                        (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (varGridEditableItem[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox));
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_ItemComp;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;

                        (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox));
                    }

                    if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationIDComp;
                    }

                }
            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;

                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                //(varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;

                (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue = "";
                (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = "";
                (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue = "";
                (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox));
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationIDComp;
            }

        }

        # region  INVOICELEVELTCD

        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        //private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad)
        //{
        //    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
        //    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //    objWS_General = new WS_DentaSoft.WS_General();
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        //    try
        //    {
        //        if (varFromPageLoad == true)
        //        {
        //            SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, 0, 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
        //            ViewState["PurchaseReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
        //            ViewState["PurchaseReturn_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
        //        }
        //        else
        //        {

        //            //Grid New Code
        //            //*** Screen wise changes for parameter
        //            SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, Convert.ToInt32(ViewState["SaleQuotationID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpPurchaseReturnDate.SelectedDate)), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
        //            ViewState["PurchaseReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
        //            ViewState["PurchaseReturn_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
        //        }
        //        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert(ex.Message);
        //        //
        //        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //    }
        //    finally
        //    {
        //        SQL_MyDataSet_Detail_Information = null;
        //    }
        //    return returnVal;
        //}

        #endregion

        #region Set_Grid_Value_From_DataSet_Invoice_TCD//Grid New Code

        //private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad)
        //{
        //    try
        //    {
        //        if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            grdInvoiceTCD.DataSource = (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
        //            grdInvoiceTCD.VirtualItemCount = (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
        //            ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
        //            grdInvoiceTCD.DataBind();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert(ex.Message);
        //        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}

        #endregion

        //protected void grdInvoiceTCD_PreRender(object source, EventArgs e)
        //{
        //    if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column_Invoice_TCD"]) == true)
        //    {
        //        for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
        //        {
        //            grdInvoiceTCD.Items[i].Edit = true;
        //        }
        //        ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = false;
        //        grdInvoiceTCD.Rebind();
        //    }
        //}

        protected void grdInvoiceTCD_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_Invoice_TCD"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PurchaseReturn_Invoice_TCD_DataSet"];
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdInvoiceTCD, (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[0], pconst_grdInvoiceTCD_Edit, pconst_grdInvoiceTCD_Delete, i);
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
                grdInvoiceTCD.DataSource = (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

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
                //BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdInvoiceTCD_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                //BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdInvoiceTCD_Percentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
            }
        }

        //Change
        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double GrossAmount = 0;
            double varDiscountAmount = 0;
            double varSuspenseAmount = 0;
            if ((ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToByte(row["TCDTypeID"]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount && Convert.ToBoolean(row["HasEffectOnNetRate"]) == true)
                    {
                        GrossAmount = GrossAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_Amount].ToString());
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
                    //e.Result = GrossAmount;
                    //txtTCDAmount.Text = GrossAmount.ToString();
                    //txtDiscount.Text = varDiscountAmount.ToString();
                    ////txtSuspense.Text = varSuspenseAmount.ToString();
                    //// txtNetAmount.Text = objWS_General.Compute_Net_Amount(0, Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
                    //ViewState["NetAmount"] = txtNetAmount.Text;

                    //Decimal varRoundingValue = 0;
                    ////BL_Common.Form_Common_Method.Get_RoundingValue(Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue), Convert.ToDecimal(ViewState["NetAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["NetAmount"]));
                    //txtNetAmount.Text = varRoundingValue.ToString();
                    //txtAdjustmentAmount.Text = Convert.ToString(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) - Convert.ToDecimal(ViewState["NetAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["NetAmount"]));

                    objWS_General = new WS_DentaSoft.WS_General();
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, GrossAmount.ToString());
                    txtTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, GrossAmount.ToString());
                    txtDiscount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varDiscountAmount.ToString());
                    //txtSuspenseAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varSuspenseAmount.ToString());
                    //decimal varNetAmount = (Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) + objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]));
                    //txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varNetAmount.ToString());

                    txtNetAmount.Text = (
                                      (
                                      Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                      Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                      Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                       Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                      ) -
                                      (

                                       Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                      ).ToString();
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
            SQL_MyDataSet_Detail_Information = (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet);
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierIsMandatory]) == true && SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString() + (i + 1).ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }

        //change
        //protected void btnCalculateTCD_Click(object sender, EventArgs e)
        //{
        //    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //    objWS_General = new WS_DentaSoft.WS_General();

        //    txtGrossAmount.Text = ViewState["GrossAmount"].ToString();
        //    txtTotalItemTCDAmount.Text = ViewState["TotalItemTCDAmount"].ToString();
        //    txtTotalItemDiscountAmount.Text = ViewState["TotalItemDiscountAmount"].ToString();

        //    if (txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TCDCalculation_Amount_Zero]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculateTCD);
        //        return;
        //    }
        //    if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
        //    {
        //        if (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] == null || (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
        //        {
        //            Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
        //        }
        //        if (objWS_General.Update_Into_TCD_Detail_DataSet((ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            ViewState["PurchaseReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
        //            objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_Slab_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
        //            grdInvoiceTCD.Rebind();
        //            CalculateTCDAmount((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet), Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text), Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text));
        //        }
        //    }
        //    else
        //    {
        //        txtNetAmount.Text = objWS_General.Compute_Net_Amount(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
        //        ViewState["NetAmount"] = txtNetAmount.Text;
        //    }

        //    if ((txtExchangerate.Text != "") && (txtExchangerate.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType))
        //    {
        //        if (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) != 0)
        //        {
        //            txtNetAmountIncludingOH.Text = Convert.ToString((Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) * Convert.ToDecimal(txtExchangerate.Text)) + Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value));
        //        }
        //        else
        //        {
        //            txtNetAmountIncludingOH.Text = "";
        //        }
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session["MM_TGoodsReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangerate);
        //        return;
        //    }
        //}

        //private void CalculateTCDAmount(DataSet SQL_MyDataSet_Detail_Information, double varInvoiceTCDAmount, double varGrossAmount)
        //{
        //    if (Session["ItemLevelTCDAmount"] != null)
        //    {
        //        hdfOtherGroupTCDAmount.Value = Session["ItemLevelTCDAmount"].ToString();
        //    }
        //    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows.Count; i++)
        //    {
        //        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i][pconst_grdItemInformation_Delete]) == false)
        //        {
        //            double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i][pconst_grdItemInformation_Amount]);
        //            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i][pconst_grdItemInformation_TCDAmount] = ((varAmount * varInvoiceTCDAmount) / varGrossAmount);
        //        }
        //    }

        //    ViewState["MM_TPurchaseReturnDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
        //}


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
                    Set_Calendar_Property(sender, varSelectedDate);
                    Set_Focus_To_Next_Control(sender as TextBox);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        //protected void calPurchaseReturnDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pcePurchaseReturnDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calPurchaseReturnDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtPurchaseReturnDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtEntryDate);
        //}

        //protected void calRefDocDateFrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceRefDocDateFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calRefDocDateFrom.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtRefDocDateFrom);
        //}

        //protected void calRefdateto_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceRefdateto.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calRefdateto.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpRefdateto);
        //}

        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpReversalDate);
        //}

        protected void calDebitNoteDate_SelectionChanged(object sender, EventArgs e)
        {
            pceDebitNoteDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calDebitNoteDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtDebitNoteDate);
        }

        private void Set_Calendar_Property(object sender, DateTime varDate)
        {
            //if ((sender as TextBox).ID == txtPurchaseReturnDate.ID)
            //{
            //    calPurchaseReturnDate.VisibleDate = varDate;
            //    calPurchaseReturnDate.SelectedDate = varDate;
            //}
            //if ((sender as TextBox).ID == txtEntryDate.ID)
            //{
            //    calEntryDate.VisibleDate = varDate;
            //    calEntryDate.SelectedDate = varDate;
            //}
            //if ((sender as TextBox).ID == txtRefDocDateFrom.ID)
            //{
            //    calRefDocDateFrom.VisibleDate = varDate;
            //    calRefDocDateFrom.SelectedDate = varDate;
            //}
            //if ((sender as TextBox).ID == dtpRefdateto.ID)
            // {
            //     calRefdateto.VisibleDate = varDate;
            //     calRefdateto.SelectedDate = varDate;
            // }
            if ((sender as TextBox).ID == txtDebitNoteDate.ID)
            {
                calDebitNoteDate.VisibleDate = varDate;
                calDebitNoteDate.SelectedDate = varDate;
            }
            //else if ((sender as TextBox).ID == dtpReversalDate.ID)
            //{
            //    calReversalDate.VisibleDate = varDate;
            //    calReversalDate.SelectedDate = varDate;
            //}
        }
        protected void txtBarcodeNo_TextChanged(object sender, EventArgs e)
        {
            if (txtBarcodeNo.Text == "")
            {
                txtBarcodeNo.Text = "";
                return;
            }

            if (Convert.ToInt32(hdfRefDocNoFromID.Value == "" ? "0" : hdfRefDocNoFromID.Value) == 0)
            {
                ajxmngr.Alert("Please Provide Ref. doc. No... !");
                txtBarcodeNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                return;
            }

            if (Convert.ToInt32(hdfSupplierID.Value == "" ? "0" : hdfSupplierID.Value) == 0)
            {
                ajxmngr.Alert("Please Provide Supplier .. !");
                txtBarcodeNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                return;
            }
            int varInvoiceCategoryID = Convert.ToInt32(InvoiceCategoryID.Value == "" ? "0" : InvoiceCategoryID.Value);

            if (varInvoiceCategoryID == 0 || varInvoiceCategoryID == 12102)
            {
                DataRow[] drExisting = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Select("BarcodeNo = '" + txtBarcodeNo.Text.Trim() + "' and delete = false");
                if (drExisting.Length > 0)
                {
                    txtBarcodeNo.Text = "";
                    ajxmngr.Alert("Provided Barcode no. already exists.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBarcodeNo);
                    return;
                }

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                grdItemInformation.Focus();
                //GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

                LinkButton lnkbtnAttribute = new LinkButton();

                string msg1 = BL_Common.Form_Common_Method.MM_Consumption_Check_Barcode(Session, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                     0, txtBarcodeNo.Text.Trim(), (int)BL_Common.Common.Enum_SituationID.TwentyEight);
                if (msg1 != "")
                {
                    txtBarcodeNo.Text = "";
                    ajxmngr.Alert(msg1);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBarcodeNo);
                    return;
                }
            }
            else
            {
                DataRow[] drExisting = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Select("RevenueTypeAccountDefinationCode = '" + txtBarcodeNo.Text.Trim() + "' and delete = false");
                if (drExisting.Length > 0)
                {
                    txtBarcodeNo.Text = "";
                    ajxmngr.Alert("Provided Barcode no. already exists.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBarcodeNo);
                    return;
                }

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                grdItemInformation.Focus();
            }

            DataSet BarcodeDataSet = new DataSet();
            BarcodeDataSet = objWS_MaterialManagement.Barcode_For_PurchaseReturn(Convert.ToInt16(cmbRefDocType.SelectedValue), txtBarcodeNo.Text.Trim(), Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSupplierID.Value == "" ? "0" : hdfSupplierID.Value),
                Convert.ToInt32(hdfRefDocNoFromID.Value == "" ? "0" : hdfRefDocNoFromID.Value), Convert.ToInt32(hdfRefDocFromReferenceID.Value == "" ? "0" : hdfRefDocFromReferenceID.Value), 0, txtRefDocNoForm.Text,
                Convert.ToInt32(InvoiceCategoryID.Value == "" ? "0" : InvoiceCategoryID.Value));

            if (BarcodeDataSet.Tables[0].Rows.Count == 0)
            {
                txtBarcodeNo.Text = "";
                ajxmngr.Alert("No record found ...");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBarcodeNo);
                return;
            }

            if ((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows.Count != 0)
            {
                (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Merge(BarcodeDataSet.Tables[0]);
            }
            else
            {
                ViewState["MM_TPurchaseReturnDetail_DataSet"] = BarcodeDataSet;
            }

            if ((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows.Count != 0)
            {
                ViewState["ReferenceDocumentID"] = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[0]["RefDocID"].ToString();
                ViewState["ReferenceDocumentRefID"] = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[0]["RefDocReferenceID"].ToString();
                string varRefDocSoftwareSubComponentID = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[0]["RefDocSoftwareSubComponentID"].ToString();

                if (varRefDocSoftwareSubComponentID != "" && Convert.ToBoolean((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[0]["Delete"].ToString()) == false)
                {
                    cmbRefDocType.SelectedValue = varRefDocSoftwareSubComponentID;
                    GridColumnChange(varInvoiceCategoryID);
                }
                int varRow = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Select("RevenueTypeAccountDefinationID <> 0").Count();
                if (varRow != 0)
                {
                    ViewState["RevenueTypeAccountDefinationID"] = true;
                }
                else
                {
                    ViewState["RevenueTypeAccountDefinationID"] = false;
                }
            }

            grdItemInformation.VirtualItemCount = (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows.Count;
            grdItemInformation.CurrentPageIndex = 0;
            grdItemInformation.DataSource = (DataSet)ViewState["MM_TPurchaseReturnDetail_DataSet"];
            grdItemInformation.DataBind();

            decimal GrossAmount = 0;

            for (int i = 0; i < (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
            {
                GrossAmount = GrossAmount + Convert.ToDecimal((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[i]["Amount"].ToString() == "" ? "0" : (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows[i]["Amount"].ToString());
            }

            txtGrossAmount.Text = GrossAmount.ToString();
            Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["SupplierTCDID"]), true, Convert.ToInt16(cmbRefDocType.SelectedValue), (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet));

            for (int i = 0; i < (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
            {
                (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = "0";
            }

            btnCalculate_Click(null, null);
            txtBarcodeNo.Text = "";
            hdfSearchComponent.Value = "";
            objWS_MaterialManagement.Dispose();
        }


        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (dtpPurchaseReturnDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn), Convert.ToInt32(objLogin_Information.LoginUserID), dtpPurchaseReturnDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                btnSave_Top.Enabled = false;
                dtpPurchaseReturnDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPurchaseReturnDate);
                return;
            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }

        protected void dtpPurchaseReturnDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            Page_Locking_Setup();
        }

        protected void imgbtnRefDocNoForm_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNoForm_TextChanged(sender, e);
        }

        protected void txtRefDocNoForm_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow = null;
            //System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            if (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocNoForm"] = true;
                return;
            }

            ViewState["RefDocNoForm"] = txtRefDocNoForm.Text;


            //New Code - Nikhil
            if (hdfOrganizationUnitID.Value == "" || hdfOrganizationUnitID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            //if (cmbSupplierType.SelectedValue == "" || cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
            //    return;
            //}
            if ((Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)) && txtSupplierName.Text.Trim() == "")
            {
                ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                return;
            }
            //if ((Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)) && (hdfSupplierID.Value == "" || hdfSupplierID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            //{
            //    ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            //    return;
            //}

            //New Code - Nikhil


            if (cmbRefDocType.SelectedValue == "" || cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["MM_TPurchaseReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Twelve, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocNoForm.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNoForm.Text.Trim(), Convert.ToByte(cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.Twelve));

                hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
                hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoForm.Text = My_DataRow["TransactionNumber"].ToString();

                cmbSupplierType.SelectedValue = My_DataRow["OnetimeRegularID"].ToString();
                hdfSupplierID.Value = My_DataRow["SupplierID"].ToString();
                txtSupplierCode.Text = My_DataRow["SupplierCode"].ToString();
                txtSupplier.Text = My_DataRow["Supplier"].ToString();
                txtSupplierName.Text = My_DataRow["SupplierName"].ToString();
                hdfSupplierBranchID.Value = My_DataRow["SupplierBranchID"].ToString();
                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                txtExchangerate.Text = My_DataRow["ExchangeRate"].ToString();
                txtSupplierBranchCode.Text = My_DataRow["SupplierBranchCode"].ToString();
                txtSupplierBranch.Text = My_DataRow["SupplierBranch"].ToString();
                InvoiceCategoryID.Value = My_DataRow["InvoiceCategoryID"].ToString();

                if (Convert.ToInt32(InvoiceCategoryID.Value == "" ? "0" : InvoiceCategoryID.Value) == (int)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased)
                {
                    lblBarcodeNo.Text = "Particulars Code";
                }
                else
                {
                    lblBarcodeNo.Text = "Barcode No.";
                }


                //if (My_DataRow["TransactionDate"].ToString() != "")
                //    dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                //else
                //    dtpRefdatefrom.SelectedDate = null;
                //txtRefDocBalAmtFrom.Text = My_DataRow["BalanceAmount"].ToString();

            }
            else if (Convert.ToInt32(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Twelve, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtRefDocNoForm.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, objLogin_Information.LoginCompanyID,
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, txtRefDocNoForm.Text.Trim(), Convert.ToByte(cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Twelve));

                hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
                hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoForm.Text = My_DataRow["TransactionNumber"].ToString();

                cmbSupplierType.SelectedValue = My_DataRow["OnetimeRegularID"].ToString();
                hdfSupplierID.Value = My_DataRow["SupplierID"].ToString();
                txtSupplierCode.Text = My_DataRow["SupplierCode"].ToString();
                txtSupplier.Text = My_DataRow["Supplier"].ToString();
                txtSupplierName.Text = My_DataRow["SupplierName"].ToString();
                hdfSupplierBranchID.Value = My_DataRow["SupplierBranchID"].ToString();
                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                txtExchangerate.Text = My_DataRow["ExchangeRate"].ToString();
                txtSupplierBranchCode.Text = My_DataRow["SupplierBranchCode"].ToString();
                txtSupplierBranch.Text = My_DataRow["SupplierBranch"].ToString();

                //if (My_DataRow["TransactionDate"].ToString() != "")
                //    dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                //else
                //    dtpRefdatefrom.SelectedDate = null;

                //txtRefDocBalAmtFrom.Text = My_DataRow["BalanceAmount"].ToString();

                if (Convert.ToInt32(InvoiceCategoryID.Value == "" ? "0" : InvoiceCategoryID.Value) == (int)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased)
                {
                    lblBarcodeNo.Text = "Particulars Code";
                }
                else
                {
                    lblBarcodeNo.Text = "Barcode No.";
                }
            }
            else if (Convert.ToInt32(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Twelve, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt,
                    txtRefDocNoForm.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow,
                        objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, BL_Common.Common.Enum_Common_Status.Authorize,
                        txtRefDocNoForm.Text.Trim(), false, BL_Common.Common.Enum_SituationID.Twelve,
                        Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), 0, 0);

                hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
                hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoForm.Text = My_DataRow["TransactionNumber"].ToString();

                cmbSupplierType.SelectedValue = My_DataRow["OnetimeRegularID"].ToString();
                hdfSupplierID.Value = My_DataRow["SupplierID"].ToString();
                txtSupplierCode.Text = My_DataRow["SupplierCode"].ToString();
                txtSupplier.Text = My_DataRow["Supplier"].ToString();
                txtSupplierName.Text = My_DataRow["SupplierName"].ToString();
                hdfSupplierBranchID.Value = My_DataRow["SupplierBranchID"].ToString();
                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                txtExchangerate.Text = My_DataRow["ExchangeRate"].ToString();
                txtSupplierBranchCode.Text = My_DataRow["SupplierBranchCode"].ToString();
                txtSupplierBranch.Text = My_DataRow["SupplierBranch"].ToString();

                lblBarcodeNo.Text = "Barcode No.";

            }

            ViewState["ImageButtonClicked"] = false;
            if (hdfRefDocNoFromID.Value == "" || hdfRefDocNoFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtRefDocNoForm.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
            }

        }

        protected void btnCalculateBaseAmount_Click(object sender, EventArgs e)
        {
            if (chkGenerateGSTAmt.Checked)
            {
                decimal varBaseAmt = GenerateGSTAmount(Convert.ToDecimal(ViewState["Amount_TCD"].ToString() == "" ? "0" : ViewState["Amount_TCD"]));
                CalculateBaseAmount((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet), varBaseAmt);
            }
            btnCalculate_Click(null, null);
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

            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows.Count; i++)
            {
                Decimal BalanceAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i]["BalanceAmount"]);
                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i][pconst_grdItemInformation_Amount] = Math.Round(((varTotalBaseAmount * BalanceAmount) / varTotalofBalanceCNAmount), 2);
                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i][pconst_grdItemInformation_Delete] = false;
                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i]["Units"] = 0;
                (grdItemInformation.Items[i]["Units"].Controls[0] as TextBox).Text = "0";
            }
            ViewState["MM_TPurchaseReturnDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
        }

        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();

            //Update_Into_DataSet();
            if (txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert("For TCD Calculation Gross Amount Is Compulsory.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculate);
                grdItemInformation.Rebind();
                txtGSTAmount.Text = "0";
                return;
            }
            if (objWS_General.Update_Into_TCD_Detail_DataSet_New1((ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                ViewState["PurchaseReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                objWS_General.Calculate_Grid_Percentage_Amount_New(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[0], null, null, true);
                grdInvoiceTCD.Rebind();
                ViewState["Set_Edit_Delete_Column"] = true;

                CalculateTCDAmount((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet),
                    Convert.ToDouble(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscount.Text)),
                    Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)),
                    Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)));

                grdItemInformation.Rebind();
            }
            //vivek
            //CustomAggregate();
            //ViewState["NetAmount"] = txtNetAmount.Text;
            objWS_General.Dispose();
        }

        private void CalculateTCDAmount(DataSet SQL_MyDataSet_Detail_Information, double varInvoiceTCDDiscountAmount, double varInvoiceTCDAmount, double varGrossAmount)
        {
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i][pconst_grdItemInformation_Delete]) == false)
                {

                    double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i]["Amount"]);
                    double varItemDiscount = Math.Round(((varAmount * varInvoiceTCDDiscountAmount) / varGrossAmount), 2);

                    double varTCDAmount;
                    if (varInvoiceTCDAmount == 0)
                    {
                        varTCDAmount = 0;
                    }
                    else
                    {
                        varTCDAmount = Math.Round(((varAmount * (varInvoiceTCDAmount == 0 ? 1 : varInvoiceTCDAmount)) / (varGrossAmount == 0 ? 1 : varGrossAmount)), 2);
                    }
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i][pconst_grdItemInformation_TCDAmount] = varTCDAmount;

                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i][pconst_grdItemInformation_TCDAmount] = Math.Round(((varAmount * varInvoiceTCDAmount) / varGrossAmount), 2);

                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i][pconst_grdItemInformation_Discount] = varItemDiscount;
                    double varIGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i][pconst_grdItemInformation_IGSTRate]);
                    double varCGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i][pconst_grdItemInformation_CGSTRate]);
                    double varSGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i][pconst_grdItemInformation_SGSTRate]);

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i][pconst_grdItemInformation_IGSTAmount] = Math.Round((((varAmount - varItemDiscount) * varIGSTRate) / 100), 2);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i][pconst_grdItemInformation_CGSTAmount] = Math.Round((((varAmount - varItemDiscount) * varSGSTRate) / 100), 2);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[i][pconst_grdItemInformation_SGSTAmount] = Math.Round((((varAmount - varItemDiscount) * varCGSTRate) / 100), 2);
                }
            }

            ViewState["MM_TPurchaseReturnDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
        }
        protected void CustomAggregate()
        {
            double varTotalNetAmount = 0;

            double varTotalIGSTAmount = 0;
            double varTotalCGSTAmount = 0;
            double varTotalSGSTAmount = 0;

            double varGSTAmount = 0;
            if ((ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["MM_TPurchaseReturnDetail_DataSet"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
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
                txtNetAmountinINR.Text = (Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) *
                                        Convert.ToDecimal(txtExchangerate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangerate.Text)).ToString();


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
                ViewState["PurchaseReturn_Invoice_TCD_DataSet"] = null;
                ViewState["PurchaseReturn_Invoice_TCD_DataSet"] = (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Copy();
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PurchaseReturn_Invoice_TCD_DataSet"];
                    ViewState["PurchaseReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }

        }

        protected void Update_Single_Row_In_Dataset_TCD(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PurchaseReturn_Invoice_TCD_DataSet"];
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
                                ViewState["PurchaseReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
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
                                ViewState["PurchaseReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdInvoiceTCD.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PurchaseReturn_Invoice_TCD_DataSet"];
                    if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete].ToString()));
                    }
                    ViewState["PurchaseReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                //if (varColumnUniqueName == pconst_grdItemInformation_RefDocSoftwareSubComponentID)
                //{
                //    ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_RefDocSoftwareSubComponentID, false);
                //}
                //if (varColumnUniqueName == pconst_grdItemInformation_RefDocNo)
                //{
                //    ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_RefDocNo, false);
                //}

                //if (varColumnUniqueName == pconst_grdItemInformation_Amount)
                //{
                //    ajxmngr.Alert((ViewState["Rm_acc_TCustomerCreditNote_HSN_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Amount, false);
                //}

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, int varDirectSaleTCDID, bool varFromGetDetail, int varReferencedocumenttype, DataSet Dataset)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad, varDirectSaleTCDID, varFromGetDetail, varReferencedocumenttype, Dataset) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceTCD.DataSource = (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (ViewState["PurchaseReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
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

                }
                else if (varDirectSaleTCDID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, 0, 0, 0,
                    objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);

                }
                else if (varFromGetDetail == true && varReferencedocumenttype == 12044)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice,
                    Convert.ToInt32(ViewState["ReferenceDocumentID"]), Convert.ToInt32(ViewState["ReferenceDocumentRefID"]),
                    0,
                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);

                }
                else if (varFromGetDetail == true && varReferencedocumenttype == 12009)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice,
                    Convert.ToInt32(ViewState["ReferenceDocumentID"]), Convert.ToInt32(ViewState["ReferenceDocumentRefID"]),
                    0,
                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);

                }
                else
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn,
                    Convert.ToInt32(ViewState["PurchaseReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]),
                    0,
                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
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
                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDTypeID]) == (int)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge)
                        {
                            decimal Amount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Amount].ToString());
                            //decimal TCDAmt = Convert.ToDecimal(Dataset.Tables[0].Rows[i]["OldTCDAmount"].ToString());
                            decimal TCDAmt = 0;
                            Result = Amount - TCDAmt;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Amount] = Result;

                        }
                    }

                    ViewState["Amount_TCD"] = TCDAmount;
                    ViewState["PurchaseReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        public void GridColumnChange(int varInvoiceCategoryID)
        {
            if (Convert.ToInt32(cmbRefDocType.SelectedValue == "" ? "0" : cmbRefDocType.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_RevenueTypeAccountDefination].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_UOMCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_UOM].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_BarcodeNo].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CGSTRate].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CGSTAmount].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SGSTRate].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SGSTAmount].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_IGSTRate].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_IGSTAmount].Visible = true;
            }
            else if (Convert.ToInt32(cmbRefDocType.SelectedValue == "" ? "0" : cmbRefDocType.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_RevenueTypeAccountDefination].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_UOM].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_UOMCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_BarcodeNo].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CGSTRate].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CGSTAmount].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SGSTRate].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SGSTAmount].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_IGSTRate].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_IGSTAmount].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].Visible = true;
            }
            else if (Convert.ToInt32(cmbRefDocType.SelectedValue == "" ? "0" : cmbRefDocType.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice)
            {

                if (varInvoiceCategoryID == 12103)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_RevenueTypeAccountDefination].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].Visible = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].Visible = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_BarcodeNo].Visible = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_UOMCode].Visible = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_UOM].Visible = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CGSTRate].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CGSTAmount].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SGSTRate].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SGSTAmount].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_IGSTRate].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_IGSTAmount].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].Visible = false;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_RevenueTypeAccountDefination].Visible = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_UOM].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_BarcodeNo].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CGSTRate].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CGSTAmount].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SGSTRate].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SGSTAmount].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_IGSTRate].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_IGSTAmount].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].Visible = true;
                }
            }
            grdItemInformation.Rebind();
        }


        protected void btnDelete_Click(object sender, EventArgs e)
        {

            //if condition added -- Srinivas 26-11-2019
            //Unable to do before GST of account effect from Purchase return page. Acccount Effect going to do manual from Voucher Page by Naresh Thanvi
            //if condition commented as per Naresh Thanvi -- 09-10-2021
            //if (Convert.ToInt32(cmbRefDocType.SelectedValue == "" ? "0" : cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice))
            //{
            //    ajxmngr.Alert("Cannot be delete record for reference of Supplier Order Invoice . Kindly Contact Naresh Thanvi (022-61437928)");

            //}
            //else
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                /* Reversal Validation */
                DataSet Sql_MyDataSet1 = new DataSet();
                Sql_MyDataSet1 = (DataSet)ViewState["MM_TPurchaseReturn_DataSet"];

                string varReturnValue = "";
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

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
                    Sql_MyDataSet = (DataSet)ViewState["MM_TPurchaseReturn_DataSet"];
                    try
                    {


                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows.Count;

                        int varDeletedSupplierAdvanceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["PurchaseReturnID"]);
                        int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ReferenceID"]);

                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_MaterialManagement.MM_TPurchaseReturn_Delete(varDeletedSupplierAdvanceID, varReferenceID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                ViewState["MM_TPurchaseReturn_DataSet"] = Sql_MyDataSet;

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
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;
                        Sql_MyDataSet = null;
                        Sql_MyDataSet1 = null;
                    }
                }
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
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, txtPurchaseReturnNo.Text, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn_Reversal);
                grdAccountEffect.DataSource = SQL_MyDataSet_Detail_Information;
                grdItemReturn.DataSource = SQL_MyDataSet_Detail_Information.Tables[3];
                DataTable table;
                table = SQL_MyDataSet_Detail_Information.Tables[0];
                object sumObject, sumObject1;
                sumObject = table.Compute("Sum(LocalAmount)", "LocalAmount<0");
                sumObject1 = table.Compute("Sum(LocalAmount)", "LocalAmount>0");
                txtgrdTotalCreditAmount.Text = (Math.Round(Convert.ToDecimal(sumObject), 2)).ToString();
                txtgrdTotalDebitAmount.Text = (Math.Round(Convert.ToDecimal(sumObject1), 2)).ToString();

                grdAccountEffect.DataBind();
                grdItemReturn.DataBind();
                tltpAccountEffect.Visible = true;
                tltpAccountEffect.Show();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        protected void ImgBalanceAmount_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.PP_Check_Invoice_Reference(0, Convert.ToInt32(cmbRefDocType.SelectedValue == "" ? "0" : cmbRefDocType.SelectedValue), txtRefDocNoForm.Text.Trim());
                grdBalanceAmount.DataSource = ds;
                grdBalanceAmount.VirtualItemCount = ds.Tables[0].Rows.Count;
                grdBalanceAmount.CurrentPageIndex = 0;
                grdBalanceAmount.DataBind();
                tltpBalanceAmount.Show();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        //private void Get_Document_Amount(int varSupplierOrderInvoiceID, int varReferenceID)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    try
        //    {
        //        objWS_Finance = new WS_DentaSoft.WS_Finance();

        //        decimal varAmount = new WS_DentaSoft.WS_Finance().Get_document_amount(
        //                          ((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice),
        //                           Convert.ToInt32(ViewState["SupplierOrderInvoiceID"].ToString() == "" ? "0" : ViewState["SupplierOrderInvoiceID"].ToString()),
        //                             Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? "0" : ViewState["ReferenceID"].ToString()), 0,
        //                             Convert.ToDecimal(txtNetAmount.Text.ToString() == "" ? "0" : txtNetAmount.Text.ToString()),
        //                             0, 0, 0, 0, 0, objLogin_Information.NullDate);

        //        txtBalanceAmount.Text = varAmount.ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert(ex.Message);
        //        throw ex;
        //    }
        //}
    }
}
