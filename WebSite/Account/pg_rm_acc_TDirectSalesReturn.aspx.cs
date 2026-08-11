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
    public partial class pg_rm_acc_TDirectSalesReturn : System.Web.UI.Page
    {

        #region Variable Declaration

        const byte pconstDataSet_Table_RM_ACC_TDirectSalesReturn = 0;
        const byte pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail = 0;
        const byte pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail_Receipt = 0;

        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;


        //int varOrgUnitID = 0;
        //int varWarehouseID = 0;

        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Admin objWS_Admin;
        //WS_DentaSoft.WS_Logistic objWS_Logistic;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Finance objWS_Finance;
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        //WS_DentaSoft.WS_WarehouseManagement objWS_WarehouseManagement;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;

        int pvarDataSet_RowCounter;

        const string pconst_grdDirectSaleReturn_Edit = "Edit";
        const string pconst_grdDirectSaleReturn_Delete = "Delete";
        const string pconst_grdDirectSaleReturn_DirectSaleReturnDetailID = "DirectSaleReturnDetailID";
        const string pconst_grdDirectSaleReturn_ReferenceID = "ReferenceID";
        const string pconst_grdDirectSaleReturn_DirectSaleReturnID = "DirectSaleReturnID";
        const string pconst_grdDirectSaleReturn_DirectSaleDetailID = "DirectSaleDetailID";
        const string pconst_grdDirectSaleReturn_DirectSaleReferenceID = "DirectSaleReferenceID";
        const string pconst_grdDirectSaleReturn_ItemNatureID = "ItemNatureID#";
        const string pconst_grdDirectSaleReturn_ItemID = "ItemID#";
        const string pconst_grdDirectSaleReturn_ItemCode = "ItemCode";
        const string pconst_grdDirectSaleReturn_Item = "Item#";
        const string pconst_grdDirectSaleReturn_Item1 = "Item1";
        const string pconst_grdDirectSaleReturn_Item1Comp = "Item1#";
        const string pconst_grdDirectSaleReturn_ClassManagementID = "ClassManagementID";
        const string pconst_grdDirectSaleReturn_UOMID = "UOMID#";
        const string pconst_grdDirectSaleReturn_UOMCode = "UOMCode@";
        const string pconst_grdDirectSaleReturn_UOM = "UOM$";
        const string pconst_grdDirectSaleReturn_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdDirectSaleReturn_ReturnUnits = "ReturnUnits#";
        const string pconst_grdDirectSaleReturn_TotalQuantity = "ReturnUnits";
        const string pconst_grdDirectSaleReturn_PriceListID = "PriceListID";
        const string pconst_grdDirectSaleReturn_PriceListCode = "PriceListCode@";
        const string pconst_grdDirectSaleReturn_PriceList = "PriceList$$";
        const string pconst_grdDirectSaleReturn_AdhocRate = "AdhocRate";
        const string pconst_grdDirectSaleReturn_AdhocRateComp = "AdhocRate#";
        const string pconst_grdDirectSaleReturn_Rate = "Rate";
        const string pconst_grdDirectSaleReturn_CompareRate = "CompareRate";
        const string pconst_grdDirectSaleReturn_PenaltyAmount = "PenaltyAmount";
        const string pconst_grdDirectSaleReturn_Amount = "Amount";

        const string pconst_grdDirectSaleReturn_TCDAmount = "TCDAmount";
        const string pconst_grdDirectSaleReturn_ItemTCDAmount = "ItemTCDAmount";
        const string pconst_grdDirectSaleReturn_ItemDiscountAmount = "ItemTCDDiscountAmount";
        const string pconst_grdDirectSaleReturn_SuspenseAmount = "SuspenseAmount";
        const string pconst_grdDirectSaleReturn_NetAmount = "NetAmount";
        const string pconst_grdDirectSaleReturn_NetSaleRateComp = "NetSaleRate#";
        const string pconst_grdDirectSaleReturn_NetSaleRate = "NetSaleRate";
        const string pconst_grdDirectSaleReturn_NetSaleReturnRate = "NetSaleReturnRate";
        const string pconst_grdDirectSaleReturn_NetSaleReturnRateComp = "NetSaleReturnRate#";
        const string pconst_grdDirectSaleReturn_BaseUOMUnits = "BaseUOMUnits";
        const string pconst_grdDirectSaleReturn_NetSaleReturnRateInLocal = "NetSaleReturnRateInLocal";
        const string pconst_grdDirectSaleReturn_BaseUOMUnitsRate = "BaseUOMUnitsRate";
        const string pconst_grdDirectSaleReturn_NetSaleReturnRateExcludingOtherGroupTCD = "NetSaleReturnRateExcludingOtherGroupTCD";

        const string pconst_grdDirectSaleReturn_ReplacementModeID = "ReplacementModeID#";
        const string pconst_grdDirectSaleReturn_ReplacementMode = "ReplacementMode";
        const string pconst_grdDirectSaleReturn_ReasonUserDefineTypeID = "ReasonUserDefineTypeID";
        const string pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode = "ReasonUserDefineTypeCode@";
        const string pconst_grdDirectSaleReturn_ReasonUserDefineType = "ReasonUserDefineType$$";

        const string pconst_grdDirectSaleReturn_StockTypeID = "StockTypeID#";
        const string pconst_grdDirectSaleReturn_StockType = "StockType";
        const string pconst_grdDirectSaleReturn_StockSubTypeID = "StockSubTypeID#";
        const string pconst_grdDirectSaleReturn_StockSubType = "StockSubType";
        const string pconst_grdDirectSaleReturn_StockStatusID = "StockStatusID#";
        const string pconst_grdDirectSaleReturn_StockStatus = "StockStatus";
        const string pconst_grdDirectSaleReturn_GroupTCDID = "GroupTCDID";
        const string pconst_grdDirectSaleReturn_GroupTCDCode = "GroupTCDCode@";
        const string pconst_grdDirectSaleReturn_GroupTCD = "GroupTCD$$";
        const string pconst_grdDirectSaleReturn_Cost = "Cost";
        const string pconst_grdDirectSaleReturn_StorageLocationID = "StorageLocationID#";
        const string pconst_grdDirectSaleReturn_StorageLocationCode = "StorageLocationCode@";
        const string pconst_grdDirectSaleReturn_StorageLocation = "StorageLocation$";
        const string pconst_grdDirectSaleReturn_StorageSectionID = "StorageSectionID";
        const string pconst_grdDirectSaleReturn_StorageSectionIDComp = "StorageSectionID#";
        const string pconst_grdDirectSaleReturn_StorageSectionCode = "StorageSectionCode@";
        const string pconst_grdDirectSaleReturn_StorageSection = "StorageSection$";
        const string pconst_grdDirectSaleReturn_StorageBinID = "StorageBinID";
        const string pconst_grdDirectSaleReturn_StorageBinIDComp = "StorageBinID#";
        const string pconst_grdDirectSaleReturn_StorageBinCode = "StorageBinCode@";
        const string pconst_grdDirectSaleReturn_StorageBin = "StorageBin$";
        const string pconst_grdDirectSaleReturn_Remark = "Remark";
        const string pconst_grdDirectSaleReturn_Remark1 = "Remark1";
        const string pconst_grdDirectSaleReturn_SerialNo = "SerialNo";
        const string pconst_grdDirectSaleReturn_Createdby = "Createdby";
        const string pconst_grdDirectSaleReturn_CreationDate = "CreationDate";
        const string pconst_grdDirectSaleReturn_ModifyBy = "ModifyBy";
        const string pconst_grdDirectSaleReturn_ModificationDate = "ModificationDate";

        const int pconst_grdDirectSaleReturn_ColIndex_Edit = 0;
        const int pconst_grdDirectSaleReturn_ColIndex_Delete = 1;
        const int pconst_grdDirectSaleReturn_ColIndex_SerialNo = 2;
        const int pconst_grdDirectSaleReturn_ColIndex_DirectSaleReturnDetailID = 3;
        const int pconst_grdDirectSaleReturn_ColIndex_ReferenceID = 4;
        const int pconst_grdDirectSaleReturn_ColIndex_DirectSaleReturnID = 5;
        const int pconst_grdDirectSaleReturn_ColIndex_DirectSaleDetailID = 6;
        const int pconst_grdDirectSaleReturn_ColIndex_DirectSaleReferenceID = 7;
        const int pconst_grdDirectSaleReturn_ColIndex_ItemNatureID = 8;
        const int pconst_grdDirectSaleReturn_ColIndex_ItemNature = 9;
        const int pconst_grdDirectSaleReturn_ColIndex_ItemID = 10;
        const int pconst_grdDirectSaleReturn_ColIndex_ItemCode = 11;
        const int pconst_grdDirectSaleReturn_ColIndex_Item = 12;
        const int pconst_grdDirectSaleReturn_ColIndex_Item1 = 13;
        const int pconst_grdDirectSaleReturn_ColIndex_ClassManagementID = 14;
        const int pconst_grdDirectSaleReturn_ColIndex_UOMID = 15;
        const int pconst_grdDirectSaleReturn_ColIndex_UOMCode = 16;
        const int pconst_grdDirectSaleReturn_ColIndex_UOM = 17;
        const int pconst_grdDirectSaleReturn_ColIndex_DecimalAllowed = 18;
        const int pconst_grdDirectSaleReturn_ColIndex_ReturnUnits = 19;
        const int pconst_grdDirectSaleReturn_ColIndex_PriceListID = 20;
        const int pconst_grdDirectSaleReturn_ColIndex_PriceListCode = 21;
        const int pconst_grdDirectSaleReturn_ColIndex_PriceList = 22;
        const int pconst_grdDirectSaleReturn_ColIndex_AdhocRate = 23;
        const int pconst_grdDirectSaleReturn_ColIndex_NetSaleRate = 24;
        const int pconst_grdDirectSaleReturn_ColIndex_Rate = 25;
        const int pconst_grdDirectSaleReturn_ColIndex_CompareRate = 26;
        const int pconst_grdDirectSaleReturn_ColIndex_PenaltyAmount = 27;
        const int pconst_grdDirectSaleReturn_ColIndex_Amount = 28;
        const int pconst_grdDirectSaleReturn_ColIndex_TCDAmount = 29;
        const int pconst_grdDirectSaleReturn_ColIndex_ItemTCDAmount = 30;
        const int pconst_grdDirectSaleReturn_ColIndex_ItemTCDDiscountAmount = 31;
        const int pconst_grdDirectSaleReturn_ColIndex_SuspenseAmount = 32;
        const int pconst_grdDirectSaleReturn_ColIndex_NetAmount = 33;
        const int pconst_grdDirectSaleReturn_ColIndex_ReplacementModeID = 34;
        const int pconst_grdDirectSaleReturn_ColIndex_ReplacementMode = 35;
        const int pconst_grdDirectSaleReturn_ColIndex_ReasonUserDefineTypeID = 36;
        const int pconst_grdDirectSaleReturn_ColIndex_ReasonUserDefineTypeCode = 37;
        const int pconst_grdDirectSaleReturn_ColIndex_ReasonUserDefineType = 38;

        const int pconst_grdDirectSaleReturn_ColIndex_StockTypeID = 39;
        const int pconst_grdDirectSaleReturn_ColIndex_StockType = 40;
        const int pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID = 41;
        const int pconst_grdDirectSaleReturn_ColIndex_StockSubType = 42;
        const int pconst_grdDirectSaleReturn_ColIndex_StockStatusID = 43;
        const int pconst_grdDirectSaleReturn_ColIndex_StockStatus = 44;
        const int pconst_grdDirectSaleReturn_ColIndex_GroupTCDID = 45;
        const int pconst_grdDirectSaleReturn_ColIndex_GroupTCDCode = 46;
        const int pconst_grdDirectSaleReturn_ColIndex_GroupTCD = 47;
        const int pconst_grdDirectSaleReturn_ColIndex_Cost = 48;
        const int pconst_grdDirectSaleReturn_ColIndex_StorageLocationID = 49;
        const int pconst_grdDirectSaleReturn_ColIndex_StorageLocationCode = 50;
        const int pconst_grdDirectSaleReturn_ColIndex_StorageLocation = 51;
        const int pconst_grdDirectSaleReturn_ColIndex_StorageSectionID = 52;
        const int pconst_grdDirectSaleReturn_ColIndex_StorageSectionCode = 53;
        const int pconst_grdDirectSaleReturn_ColIndex_StorageSection = 54;
        const int pconst_grdDirectSaleReturn_ColIndex_StorageBinID = 55;
        const int pconst_grdDirectSaleReturn_ColIndex_StorageBinCode = 56;
        const int pconst_grdDirectSaleReturn_ColIndex_StorageBin = 57;
        const int pconst_grdDirectSaleReturn_ColIndex_Remark = 58;
        const int pconst_grdDirectSaleReturn_ColIndex_Remark1 = 59;

        const int pconst_grdDirectSaleReturn_ColIndex_BaseUOMUnits = 60;
        const int pconst_grdDirectSaleReturn_ColIndex_BaseUOMUnitsRate = 61;

        const int pconst_grdDirectSaleReturn_ColIndex_Createdby = 62;
        const int pconst_grdDirectSaleReturn_ColIndex_CreationDate = 63;
        const int pconst_grdDirectSaleReturn_ColIndex_ModifyBy = 64;
        const int pconst_grdDirectSaleReturn_ColIndex_ModificationDate = 65;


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

        const int pconst_grdInvoiceTCD_ColIndex_GroupTCDID = 0;
        const int pconst_grdInvoiceTCD_ColIndex_TCDID = 1;
        const int pconst_grdInvoiceTCD_ColIndex_TCDCode = 2;
        const int pconst_grdInvoiceTCD_ColIndex_TCD = 3;
        const int pconst_grdInvoiceTCD_ColIndex_TCD1 = 4;
        const int pconst_grdInvoiceTCD_ColIndex_Percentage = 5;
        const int pconst_grdInvoiceTCD_ColIndex_Amount = 6;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierID = 7;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierCode = 8;
        const int pconst_grdInvoiceTCD_ColIndex_Supplier = 9;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccountID = 10;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccountCode = 11;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccount = 12;
        const int pconst_grdInvoiceTCD_ColIndex_CommonGroupTCDDetailID = 13;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleSoftwareSubComponentID = 14;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleID = 15;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleReferenceID = 16;
        const int pconst_grdInvoiceTCD_ColIndex_Fixed = 17;
        const int pconst_grdInvoiceTCD_ColIndex_TCDTypeID = 18;
        const int pconst_grdInvoiceTCD_ColIndex_TCDBasisID = 19;
        const int pconst_grdInvoiceTCD_ColIndex_TCDLevelID = 20;
        const int pconst_grdInvoiceTCD_ColIndex_RoundTypeID = 21;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes      

                rqfvCompanyCode.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne]["Description"].ToString();
                rqfvOrganizationUnitCode.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvWarehouseCode.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvInvoiceNumber.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvInvoiceDate.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvSalesOrganizationCode.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight]["Description"].ToString();
                rqfvDistributionChannel.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine]["Description"].ToString();
                rqvfCustomerCode.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvCustomerName.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvSaleType.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvCustomerType.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyTwo]["Description"].ToString();
                rqfvReversalDate.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyThree]["Description"].ToString();
                rqfvCreditDebitNoteDate.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyEight]["Description"].ToString();
                rqfvCreditDebitNumSystemID.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixty]["Description"].ToString();
                rqfvPaymentRoute.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString();
                rqfvBankCashCode.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString();
                rqfvPayee.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyOne]["Description"].ToString();
                rqfvDirectSaleNo.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SeventyThree]["Description"].ToString();
                rqfvPaymentMode.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SeventyNine]["Description"].ToString();
                rqfvInstrumentNumber.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighty]["Description"].ToString();
                rqfvInstrumentDate.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightyOne]["Description"].ToString();
                rqfvSalesSalesPerson.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightyTwo]["Description"].ToString();
                rqfvSalesReturnSalesPerson.ErrorMessage = (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightyThree]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["RM_ACC_TDirectSalesReturn_DataSet"] == null ? null : (Session["RM_ACC_TDirectSalesReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["RM_ACC_TDirectSalesReturn_DataSet"] == null ? null : (Session["RM_ACC_TDirectSalesReturn_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = varRowCounter;
                //*** Screen wise changes
                ViewState["DirectSaleReturnID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DirectSaleReturnID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                hdfCompanyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["Company"].ToString();

                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                cmbNumberingSystem.Items.Clear();
                hdfWarehouseID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["WarehouseID"].ToString();
                txtWareHouseCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["WarehouseCode"].ToString();
                txtWareHouse.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["Warehouse"].ToString();

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);


                }
                else
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);

                }

                ViewState["SockIsManagedInSubDivision"] = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["StockIsManagedInSubDivison"].ToString();
                hdfSalesOrganizationID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"].ToString();
                txtSalesOrganizationCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"].ToString();
                txtSalesOrganization.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesOrganization"].ToString();

                hdfDistributionChannelID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DistributionChannel"].ToString();

                txtInvoiceNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();

                dtpInvoiceDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                //Set_Calendar_Property(txtInvoiceDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["Transactiondate"]));

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(txtEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                GridColumnChange();

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                }
                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                Set_Numbering_System_ViewState();

                cmbPenaltyType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PenaltyTypeID"].ToString();
                txtPenaltyAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PenaltyAmount"].ToString());

                hdfSaleTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesTypeID"].ToString();
                txtSaleTypeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesTypeCode"].ToString();
                txtSaleTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesType"].ToString();

                hdfCostAsBenchMark.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CostAsBenchMark"].ToString();
                hdfPriceListAsBenchMark.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PriceListAsBenchMark"].ToString();
                hdfParentPricelistID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ParentPriceListID"].ToString();
                hdfPriceListID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PriceListID"].ToString();


                SetPenaltyTypeControl(false);
                hdfPenaltySalesPersonID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployeeID"].ToString();
                txtPenaltySalesPersonCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployeeCode"].ToString();
                txtPenaltySalesPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployee"].ToString();

                cmbCustomerType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"].ToString();

                hdfCustomerID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomerDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                txtCustomerName.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerName"].ToString();
                txtContactPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ContactPerson"].ToString();
                txtContactNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ContactNumber"].ToString();

                hdfCustomerBranchID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerBranchID"].ToString();
                txtCustomerBranch.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"].ToString();
                txtCustomerBranchDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerBranch"].ToString();
                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                hdfLocalCurrencyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString());
                hdfGroupTCDID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCD.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();
                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                }
                hdfOtherGroupTCDID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["OtherGroupTCDID"].ToString();
                txtOtherGroupTCDCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["OtherGroupTCDCode"].ToString();
                txtOtherGroupTCDDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["OtherGroupTCD"].ToString();

                ViewState["OtherGroupTCDID"] = hdfOtherGroupTCDID.Value;
                ViewState["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text;
                ViewState["OtherGroupTCDDescription"] = txtOtherGroupTCDDescription.Text;

                cmbRoundingOffTo.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["RoundTypeID"].ToString();
                txtGrossAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["Amount"].ToString();
                txtTCDAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["TCDAmount"].ToString();
                txtDiscountAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"].ToString();
                txtTotalItemTCDAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"].ToString();
                txtTotalItemDiscountAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"].ToString();
                txtAdjustmentAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString();
                txtSuspenseAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SuspenseAmount"].ToString();
                txtNetAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["NetAmountExcludingOtherTCD"].ToString();
                ViewState["NetAmount"] = txtNetAmount.Text;
                hdfOtherGroupTCDAmount.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["OtherTCDAmount"].ToString();
                Session["ItemLevelTCDAmount"] = hdfOtherGroupTCDAmount.Value;

                if (txtOtherGroupTCDDescription.Text != "" && txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lnkbtnOtherTCD.Enabled = true;
                    lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + "," + Convert.ToInt32(ViewState["DirectSaleReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpInvoiceDate.SelectedDate.ToString() + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");
                }
                else
                {
                    lnkbtnOtherTCD.Enabled = false;
                    lnkbtnOtherTCD.Attributes.Remove("onclick");
                }
                BL_Common.Form_Common_Method.TranslateNumerals_Panel(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, pnlTCDAmount);

                hdfPricelist.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DefaultPriceListID"].ToString();
                txtPricelist.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DefaultPriceListCode"].ToString();
                txtPricelistDesc.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DefaultPriceList"].ToString();

                hdfSalesSalesPersonID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesSalesPersonEmployeeID"].ToString();
                txtSalesSalesPersonCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesSalesPersonEmployeeCode"].ToString();
                txtSalesSalesPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesSalesPersonEmployee"].ToString();

                hdfSalesReturnSalesPersonID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesReturnSalesPersonEmployeeID"].ToString();
                txtSalesReturnSalesPersonCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesReturnSalesPersonEmployeeCode"].ToString();
                txtSalesReturnSalesPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesReturnSalesPersonEmployee"].ToString();

                hdfDirectSaleID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DirectSaleID"].ToString();
                txtDirectSaleNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DirectSaleNo"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DirectSaleDate"] == DBNull.Value)
                {
                    txtDirectSaleDate.Text = "";
                }
                else
                {
                    txtDirectSaleDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DirectSaleDate"]).ToShortDateString());
                }
                hdfDirectSaleReferenceID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DirectSaleReferenceID"].ToString();
                if (Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value) != 0)
                {
                    ViewState["ProperReference_GetDetail"] = true;
                }
                ViewState["DirectSaleNumber"] = txtDirectSaleNumber.Text;
                DisableRefControls();
                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                cmbPaymentRoute.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["VoucherPaymentReceiptRouteID"].ToString();
                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    hdfBankID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["VoucherBankDetailID"].ToString();
                    txtBankCashCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["VoucherBankDetailCode"].ToString();
                    txtBankCashDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["VoucherBankDetail"].ToString();
                }
                else
                {
                    hdfCashID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["VoucherCashDetailID"].ToString();
                    txtBankCashCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["VoucherCashDetailCode"].ToString();
                    txtBankCashDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["VoucherCashDetail"].ToString();
                }

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
                cmbPaymentMode.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"].ToString();

                txtInstrumentNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["InstrumentNumber"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["InstrumentDate"] == DBNull.Value)
                {
                    dtpInstrumentDate.SelectedDate = null;
                }
                else
                {
                    dtpInstrumentDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["InstrumentDate"]);
                    //Set_Calendar_Property(txtInstrumentDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["InstrumentDate"]));

                }
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["BankDate"] == DBNull.Value)
                {
                    txtBankDate.SelectedDate = null;
                }
                else
                {
                    txtBankDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["BankDate"]);
                    //txtBankDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true,Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["BankDate"]).ToString("dd-MM-yyyy"));
                }

                txtPayee.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PayeeVoucher"].ToString();
                txtAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PaymentAmount"].ToString());

                Set_Voucher_Information(true);


                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] == DBNull.Value)
                {
                    dtpReversalDate.SelectedDate = null;
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                    //Set_Calendar_Property(txtReversalDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));

                }
                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                if ((txtExchangeRate.Text != "") && (txtExchangeRate.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {

                    txtNetAmountIncludingOH.Text = Convert.ToString(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)) + (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) / Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text))));
                    txtNetAmountIncludingOH.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtNetAmountIncludingOH.Text);
                    //if (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) != 0)
                    //{
                    //    txtNetAmountIncludingOH.Text = Convert.ToString(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) + (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) / Convert.ToDecimal(txtExchangeRate.Text)));
                    //}
                    //else
                    //{
                    //    txtNetAmountIncludingOH.Text = "";
                    //}

                }

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DirectSaleReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                DataSet SQL_MyDataSet_Detail_Information;
                SQL_MyDataSet_Detail_Information = (DataSet)Session["RM_ACC_TDirectSalesReturnDetail"];
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDirectSaleReturn_ReplacementModeID.Remove(pconst_grdDirectSaleReturn_ReplacementModeID.IndexOf("#"))]) == Convert.ToByte(BL_Common.Common.Enum_Auto_sd_replacementmodereturn.Credit_Note))
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCreditNoteNumSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, false);

                        txtCreditnoteamount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[i]["CustomerDebitCreditNoteAmount"].ToString();
                        rqfvCreditDebitNumSystemID.Enabled = true;
                        rqfvCreditDebitNoteDate.Enabled = true;
                        lblCreditNoteDate.Font.Bold = true;
                        lblCreditNoteNumSystem.Font.Bold = true;

                        dtpCreditDebitNoteDate.Enabled = true;
                        dtpCreditDebitNoteDate.DatePopupButton.Enabled = true;
                    }
                    else
                    {
                        txtCreditnoteamount.Text = "";
                        rqfvCreditDebitNumSystemID.Enabled = false;
                        rqfvCreditDebitNoteDate.Enabled = false;
                        lblCreditNoteDate.Font.Bold = false;
                        lblCreditNoteNumSystem.Font.Bold = false;
                        dtpCreditDebitNoteDate.Enabled = false;
                        dtpCreditDebitNoteDate.DatePopupButton.Enabled = false;
                    }
                }

                cmbCreditNoteNumSystem.SelectedValue = (Sql_MyDataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteNumberingsystemID"].ToString();
                txtCreditNoteNumSystem.Text = (Sql_MyDataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteNumberingsystem"].ToString();

                txtCreditNoteNumber.Text = (Sql_MyDataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteNumber"].ToString();

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteDate"] == DBNull.Value || Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteDate"]) == objLogin_Information.NullDate)
                {
                    dtpCreditDebitNoteDate.SelectedDate = null;
                }
                else
                {
                    dtpCreditDebitNoteDate.SelectedDate = Convert.ToDateTime((Sql_MyDataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteDate"].ToString());
                }

                txtCreditnoteamount.Text = (Sql_MyDataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteAmount"].ToString();
                ViewState["BalanceAmount"] = (Sql_MyDataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["BalanceAmount"].ToString();
                ViewState["SysConfingIsfixed"] = false;
                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] = null;

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows.Count.ToString());

                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows.Count.ToString());

                statusChanged();
                ChangeCustomerType();
                Set_Customer_And_Branch_Readonly(false);
                ActivateRelatedButtons();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;
                cmbNumberingSystem.Enabled = false;
                txtSalesOrganizationCode.ReadOnly = true;
                imgbtnSalesOrganization.Enabled = false;
                SetPaymentModeControls(false);

                PnlUnDeleteAll.Visible = true;
                btnUnDeleteAll.Enabled = false;
                PnlDeleteAll.Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNumber);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (Session["RM_ACC_TDirectSalesReturn_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtInvoiceNumber.Text.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = Convert.ToInt32(cmbNumberingSystem.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["Transactiondate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["EntryDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PenaltyTypeID"] = cmbPenaltyType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PenaltyAmount"] = txtPenaltyAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenaltyAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesTypeID"] = hdfSaleTypeID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesTypeCode"] = txtSaleTypeCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesType"] = txtSaleTypeDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CostAsBenchMark"] = hdfCostAsBenchMark.Value == "" ? false.ToString() : hdfCostAsBenchMark.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PriceListAsBenchMark"] = hdfPriceListAsBenchMark.Value == "" ? false.ToString() : hdfPriceListAsBenchMark.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ParentPriceListID"] = hdfParentPricelistID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPricelistID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PriceListID"] = hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"] = Convert.ToInt32(cmbCustomerType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerID"] = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerName"] = txtCustomerName.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ContactPerson"] = txtContactPerson.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ContactNumber"] = txtContactNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerBranchID"] = Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"] = txtCustomerBranch.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerBranch"] = txtCustomerBranchDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCD.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCDDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["OtherGroupTCDID"] = Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["OtherGroupTCD"] = txtOtherGroupTCDDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesSalesPersonEmployeeID"] = Convert.ToInt32(hdfSalesSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesSalesPersonID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesSalesPersonEmployeeCode"] = txtSalesSalesPersonCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesSalesPersonEmployee"] = txtSalesSalesPerson.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesReturnSalesPersonEmployeeID"] = Convert.ToInt32(hdfSalesReturnSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesReturnSalesPersonID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesReturnSalesPersonEmployeeCode"] = txtSalesReturnSalesPersonCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SalesReturnSalesPersonEmployee"] = txtSalesReturnSalesPerson.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DirectSaleID"] = hdfDirectSaleID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DirectSaleNo"] = txtDirectSaleNumber.Text;
                if (txtDirectSaleDate.Text == "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DirectSaleDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DirectSaleDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDirectSaleDate.Text); ;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["DirectSaleReferenceID"] = hdfDirectSaleReferenceID.Value;


                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text;
                if (dtpReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()); ;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;

                BL_Common.Form_Common_Method.TranslateNumerals_Panel(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, pnlTCDAmount);

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["RoundTypeID"] = cmbRoundingOffTo.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["Amount"] = txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["TCDAmount"] = txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"] = txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalItemTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["NetAmountExcludingOtherTCD"] = txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"] = txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscountAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"] = txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalItemDiscountAmount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["SuspenseAmount"] = txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSuspenseAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["OtherTCDAmount"] = hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["VoucherPaymentReceiptRouteID"] = cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue;

                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["VoucherBankDetailID"] = Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["VoucherBankDetailCode"] = txtBankCashCode.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["VoucherBankDetail"] = txtBankCashDescription.Text;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["VoucherCashDetailID"] = Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["VoucherCashDetailCode"] = txtBankCashCode.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["VoucherCashDetail"] = txtBankCashDescription.Text;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"] = cmbPaymentMode.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["InstrumentNumber"] = txtInstrumentNumber.Text.Trim();
                if (dtpInstrumentDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()); ;
                }


                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PayeeVoucher"] = txtPayee.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PaymentAmount"] = txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim());

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployeeID"] = hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployeeCode"] = txtPenaltySalesPersonCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["PenaltySalesPersonEmployee"] = txtPenaltySalesPerson.Text.Trim();

                if (dtpCreditDebitNoteDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteDate"] = objLogin_Information.NullDate;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteDate"] = dtpCreditDebitNoteDate.SelectedDate;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteNumberingsystemID"] = Convert.ToInt32(cmbCreditNoteNumSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditNoteNumSystem.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteNumberingsystem"] = txtCreditNoteNumSystem.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteAmount"] = Convert.ToDecimal(txtCreditnoteamount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtCreditnoteamount.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteNumber"] = txtCreditNoteNumber.Text.Trim();
                //*** Screen wise changes as a as 

                Sql_MyDataSet.AcceptChanges();
                Session["RM_ACC_TDirectSalesReturn_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;

            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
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

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                //*** Screen wise changes

                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["Set_Edit_Delete_Column_Receipt"] = true;
                ViewState["Detail_Info_Changed"] = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["DirectSaleReturnID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["SetReadOnlyColumn"] = true;
                ViewState["ProperReference_GetDetail"] = false;
                ViewState["UpdateReferenceData"] = false;
                ViewState["GetDetail"] = false;

                ViewState["OrganizationUnitCode"] = "";
                ViewState["WarehouseCode"] = "";

                ViewState["GrossAmount"] = 0;
                ViewState["TotalItemTCDAmount"] = 0;
                ViewState["TotalItemDiscountAmount"] = 0;
                ViewState["TotalAmount"] = 0;
                ViewState["NetAmount"] = 0;
                ViewState["BalanceAmount"] = 0;
                ViewState["SockIsManagedInSubDivision"] = 0;
                ViewState["ReceiptPaymentRouteID"] = 0;
                txtCustomerName.ReadOnly = true;
                txtCustomerBranch.ReadOnly = true;
                imgbtnCustomerBranch.Enabled = false;

                txtCustomerCode.ReadOnly = false;
                imgbtnCustomerCode.Enabled = true;
                rqvfCustomerCode.Enabled = true;

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                cmbNumberingSystem.Enabled = true;

                hdfSaleTypeID.Value = "";
                txtSaleTypeCode.Text = "";
                txtSaleTypeDescription.Text = "";

                hdfCostAsBenchMark.Value = "";
                hdfPriceListAsBenchMark.Value = "";
                hdfParentPricelistID.Value = "";
                hdfPriceListID.Value = "";

                hdfSalesOrganizationID.Value = "";
                txtSalesOrganizationCode.Text = "";
                txtSalesOrganization.Text = "";

                hdfDistributionChannelID.Value = "";
                txtDistributionChannelCode.Text = "";
                txtDistributionChannel.Text = "";

                hdfPenaltySalesPersonID.Value = "";
                txtPenaltySalesPersonCode.Text = "";
                txtPenaltySalesPerson.Text = "";
                imgbtnPenaltySalesPersonCode.Enabled = false;
                txtPenaltySalesPersonCode.ReadOnly = true;
                btnGetDetail.Enabled = true;

                txtSalesOrganizationCode.ReadOnly = false;
                imgbtnSalesOrganization.Enabled = true;

                cmbCustomerType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                SetGridColumn(true);
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtContactPerson.Text = "";

                dtpInvoiceDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;

                cmbPenaltyType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtPenaltyAmount.Text = "";

                //cmbPaymentMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtInstrumentNumber.Text = "";
                dtpInstrumentDate.SelectedDate = null;
                txtBankDate.SelectedDate = null;

                txtInvoiceNumber.Text = "";
                txtReferenceEntryNumber.Text = "";
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                txtCustomerName.Text = "";
                hdfCustomerBranchID.Value = "";
                txtCustomerBranch.Text = "";
                txtCustomerBranchDescription.Text = "";
                txtContactNo.Text = "";
                txtRemark.Text = "";
                txtExchangeRate.Text = "";
                hdfPricelist.Value = "";
                txtPricelist.Text = "";
                txtPricelistDesc.Text = "";
                hdfGroupTCDID.Value = "";
                txtGroupTCD.Text = "";
                txtGroupTCDDescription.Text = "";
                hdfOtherGroupTCDID.Value = "";
                txtOtherGroupTCDCode.Text = "";
                txtOtherGroupTCDDescription.Text = "";
                dtpInvoiceDate.SelectedDate = null;

                hdfDirectSaleID.Value = "";
                txtDirectSaleNumber.Text = "";
                txtDirectSaleDate.Text = "";
                hdfDirectSaleReferenceID.Value = "";

                btnCalculateTCD.Enabled = true;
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
                hdfRevarsalDirectSaleReturnID.Value = "";

                hdfSalesSalesPersonID.Value = "";
                txtSalesSalesPersonCode.Text = "";
                txtSalesSalesPerson.Text = "";

                hdfSalesReturnSalesPersonID.Value = "";
                txtSalesReturnSalesPersonCode.Text = "";
                txtSalesReturnSalesPerson.Text = "";

                if (cmbCreditNoteNumSystem.Items.Count > 0)
                {
                    cmbCreditNoteNumSystem.Items.Clear();
                }
                txtCreditNoteNumSystem.Text = "";
                dtpCreditDebitNoteDate.SelectedDate = null;
                txtCreditNoteNumber.Text = "";
                txtCreditnoteamount.Text = "";

                //cmbPaymentRoute.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbPaymentRoute.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbPaymentMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                hdfBankID.Value = "";
                hdfCashID.Value = "";
                txtBankCashCode.Text = "";
                txtBankCashDescription.Text = "";
                txtPayee.Text = "";
                txtAmount.Text = "";
                cmbRoundingOffTo.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                lblCreditNoteNumSystem.Font.Bold = false;
                lblCreditNoteDate.Font.Bold = false;

                //Set_Calendar_Property(txtInvoiceDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtInstrumentDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);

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


                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";

                txtWareHouseCode.Text = "";
                txtWareHouse.Text = "";
                hdfWarehouseID.Value = "";
                hdfWarehouseCalendarStartingDate.Value = "";
                hdfStockIsManagedInSubDivision.Value = "";
                ViewState["SockIsManagedInSubDivision"] = false;
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                txtSalesOrganizationCode.ReadOnly = false;
                imgbtnSalesOrganization.Enabled = true;
                txtWareHouseCode.ReadOnly = false;
                imgbtnWareHouseCode.Enabled = true;

                //if (objLogin_Information.RoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                //{
                //    txtOrganizationUnitCode.Text = "";
                //    txtOrganizationUnit.Text = "";
                //    hdfOrganizationUnitID.Value = "";
                //    hdfOUCalendarStartingDate.Value = "";
                //    cmbNumberingSystem.Items.Clear();
                //    txtNumberingSystem.Text = "";
                //    txtWareHouseCode.Text = "";
                //    txtWareHouse.Text = "";
                //    hdfWarehouseID.Value = "";
                //    hdfWarehouseCalendarStartingDate.Value = "";
                //    hdfStockIsManagedInSubDivision.Value = "";
                //    ViewState["SockIsManagedInSubDivision"] = false;
                //    txtOrganizationUnitCode.ReadOnly = false;
                //    imgbtnOrganizationUnit.Enabled = true;
                //    txtWareHouseCode.ReadOnly = false;
                //    imgbtnWareHouseCode.Enabled = true;
                //    Set_Focus_To_Next_Control(txtCompanyCode);
                //}

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls(true);
                }
                else
                {
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingSystem.Text = "";
                    SetLoginOrgUnitWarehouseDetail(true, true);


                    //if (objLogin_Information.RoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    //{
                    //    txtWareHouseCode.Text = "";
                    //    txtWareHouse.Text = "";
                    //    hdfWarehouseID.Value = "";
                    //    hdfWarehouseCalendarStartingDate.Value = "";
                    //    hdfStockIsManagedInSubDivision.Value = "";
                    //    ViewState["SockIsManagedInSubDivision"] = false;
                    //    txtWareHouseCode.ReadOnly = false;
                    //    imgbtnWareHouseCode.Enabled = true;
                    //    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                    //}
                    //else if (objLogin_Information.RoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                    //{
                    //    txtOrganizationUnitCode.Text = "";
                    //    txtOrganizationUnit.Text = "";
                    //    hdfOrganizationUnitID.Value = "";
                    //    hdfOUCalendarStartingDate.Value = "";

                    //    txtOrganizationUnitCode.ReadOnly = false;
                    //    imgbtnOrganizationUnit.Enabled = true;

                    //    txtCompanyCode.Text = "";
                    //    txtCompany.Text = "";
                    //    hdfCompanyID.Value = "";
                    //    txtCompanyCode.ReadOnly = false;
                    //    imgbtnCompanyCode.Enabled = true;
                    //    Set_Focus_To_Next_Control(txtCompanyCode);
                    //}
                }

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                //cmbAddress.Enabled = false;
                //cmbAddress.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                Session["RM_ACC_TDirectSalesReturn_DataAdapter"] = null;
                Session["RM_ACC_TDirectSalesReturn_DataSet"] = null;
                Session["RM_ACC_TDirectSalesReturn"] = null;
                Session["ItemLevelTCDAmount"] = null;
                ViewState["SysConfingIsfixed"] = false;
                GridColumnChange();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DirectSaleReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);

                Set_Voucher_Information(true);

                PnlUnDeleteAll.Visible = true;
                btnUnDeleteAll.Enabled = false;
                PnlDeleteAll.Visible = false;

                cmbCreditNoteNumSystem.Enabled = true;
                dtpCreditDebitNoteDate.Enabled = true;
                statusChanged();
                Set_Customer_And_Branch_Readonly(true);
                ChangeCustomerType();
                DisableRefControls();
                ActivateRelatedButtons();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] = null;
                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] = null;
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
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, txtInvoiceNumber, txtInvoiceNumber.ID, imgbtnInvoiceNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWareHouseCode, txtWareHouseCode.ID, imgbtnWareHouseCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode, txtSalesOrganizationCode.ID, imgbtnSalesOrganization.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode, txtDistributionChannelCode.ID, imgbtnDistributionChannel.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerBranch, txtCustomerBranch.ID, imgbtnCustomerBranch.ID, "", 0, "");


            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtPricelist, txtPricelist.ID, imgbtnPricelist.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD, txtGroupTCD.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, txtSaleTypeCode, txtSaleTypeCode.ID, imgbtnSaleTypeCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesSalesPersonCode, txtSalesSalesPersonCode.ID, imgbtnSalesSalesPerson.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesReturnSalesPersonCode, txtSalesReturnSalesPersonCode.ID, imgbtnSalesReturnSalesPerson.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtPenaltySalesPersonCode, txtPenaltySalesPersonCode.ID, imgbtnPenaltySalesPersonCode.ID, "", 0, "");


            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD, txtGroupTCD.ID, imgbtnGroupTCD.ID, "", 0, "");



            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerName, txtCustomerName.ID, imgbtnCustomerName.ID, "", 0, "");

            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSale, txtDirectSaleNumber, txtDirectSaleNumber.ID, imgbtnDirectSaleNumber.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_DirectSaleReturn_Reversal));
            }
            else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSale, txtDirectSaleNumber, txtDirectSaleNumber.ID, imgbtnDirectSaleNumber.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WH_DirectSaleReturn_Reversal));
            }

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", Convert.ToInt16(Request.QueryString["SSCID"]));


            Set_Atribute_For_Search_Component_And_Link_Window_BankCash();

        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window_BankCash()
        {
            if (cmbPaymentRoute.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Bank).ToString())
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
            else if (cmbPaymentRoute.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Cash).ToString())
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
        }
        #endregion

        #region Set_MultiLanguage_Attribute
        //protected void Set_MultiLanguage_Attribute()
        //{
        //    if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
        //    {
        //        if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //        {
        //            btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + ",'" + ViewState["DirectSaleReturnID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_Supplier_RevarsalRemark) + "')");
        //            btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + ",'" + ViewState["DirectSaleReturnID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_Supplier_RevarsalRemark) + "')");
        //        }
        //        else
        //        {
        //            btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + ",'" + ViewState["DirectSaleReturnID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_Supplier) + "')");
        //            btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + ",'" + ViewState["DirectSaleReturnID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_Supplier) + "')");
        //        }
        //    }
        //    else if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + ",'" + ViewState["DirectSaleReturnID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + ",'" + ViewState["DirectSaleReturnID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + ",'" + ViewState["DirectSaleReturnID"].ToString() + "',0,0,true,0)");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + ",'" + ViewState["DirectSaleReturnID"].ToString() + "',0,0,true,0)");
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
            if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            }

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + ",'" + ViewState["DirectSaleReturnID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,'" + varSituationID + "')", true);
        }


        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varDirectSaleReturnID, int varReferenceID, bool varFromPageLoad, byte varSituationID)
        {
            try
            {
                if (Search_Detail_Information(varDirectSaleReturnID, varReferenceID, varFromPageLoad, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdDirectSaleReturn);

                    grdDirectSaleReturn.DataSource = (DataSet)Session["RM_ACC_TDirectSalesReturnDetail"];
                    grdDirectSaleReturn.DataBind();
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

        protected void Set_DeleteAll_RefDocWise(DataSet MyDataSet)
        {
            DataSet Sql_MyDetailDataset = new DataSet();
            Sql_MyDetailDataset = Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet;

            for (int i = 0; i < Sql_MyDetailDataset.Tables[0].Rows.Count; i++)
            {
                Sql_MyDetailDataset.Tables[0].Rows[i]["Delete"] = true;
            }
            Session["RM_ACC_TDirectSalesReturnDetail"] = Sql_MyDetailDataset;
            ViewState["Set_Edit_Delete_Column"] = true;
            grdDirectSaleReturn.DataBind();
            btnUnDeleteAll.Enabled = true;
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varDirectSaleReturnID, int varReferenceID, bool varFromPageLoad, byte varSituationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_Receipt = new DataSet();
            try
            {
                if (varDirectSaleReturnID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDirectSaleReturn);
                    Session["RM_ACC_TDirectSalesReturnDetail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["RM_ACC_TDirectSalesReturnDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                }
                //else if (varDirectSaleReturnID == 0 && varFromPageLoad == false)
                //{
                //    (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows.Clear();
                //    Session["RM_ACC_TDirectSalesReturnDetail_Original"] = (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Copy();
                //}
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    SQL_MyDataSet_Detail_Information = objWS_Account.RM_ACC_TDirectSaleReturn_Search_Detail_Information((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), 0, varReferenceID, varDirectSaleReturnID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale), Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value), Convert.ToInt32(hdfDirectSaleReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleReferenceID.Value), true, varSituationID);
                    Session["RM_ACC_TDirectSalesReturnDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["RM_ACC_TDirectSalesReturnDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                    {
                        SetSerialNoAndDefaultReason(SQL_MyDataSet_Detail_Information);

                        if (varSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                        {
                            if (SQL_MyDataSet_Detail_Information != null)
                            {
                                Set_DeleteAll_RefDocWise(SQL_MyDataSet_Detail_Information);
                            }
                        }
                    }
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
                SQL_MyDataSet_Detail_Information_Receipt = null;
            }
            return returnVal;
        }

        private void SetSerialNoAndDefaultReason(DataSet SQL_MyDataSet_Detail_Information)
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Grid_Common_Function.Set_Serial_Number(SQL_MyDataSet_Detail_Information.Tables[0], pconst_grdDirectSaleReturn_Edit, pconst_grdDirectSaleReturn_Delete, pconst_grdDirectSaleReturn_SerialNo);
            SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn_Reason, "", false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out SQL_MyDataAdapter, out Sql_MyDataSet);
            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReasonUserDefineTypeID"]) == 0)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReasonUserDefineTypeID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[0]["UserDefineTypeID"].ToString();
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReasonUserDefineTypeCode"] = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[0]["Code"].ToString();
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReasonUserDefineType"] = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[0]["Description"].ToString();
                    }
                }
            }
            Session["RM_ACC_TDirectSalesReturnDetail"] = SQL_MyDataSet_Detail_Information;
        }


        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            objWS_Account = new WS_DentaSoft.WS_Account();
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            //objWS_WarehouseManagement = new WS_DentaSoft.WS_WarehouseManagement();
            objWS_Common = new WS_DentaSoft.WS_Common();

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    if (dtpInstrumentDate.SelectedDate != null)
                    {
                        if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblInstrumentDate, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                }
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet);

                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                }
                if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
                }

                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), Convert.ToInt32(ViewState["DirectSaleReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] = SQL_MyDataSet_MultiLanguage_Information;

                //if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                //{
                //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                //    {
                //        if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), Convert.ToInt32(ViewState["DirectSaleReturnID"]), 0, Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_Supplier_RevarsalRemark)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //        {
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //    else
                //    {
                //        if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), Convert.ToInt32(ViewState["DirectSaleReturnID"]), 0, Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_Supplier)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //        {
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}
                //else if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                //{
                //    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), Convert.ToInt32(ViewState["DirectSaleReturnID"]), 0, Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                //else
                //{
                //    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), Convert.ToInt32(ViewState["DirectSaleReturnID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}


                if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)) == 0)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (Session["RM_ACC_TDirectSalesReturn_DataSet"] as DataSet);
                    if (
                        (Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[(int)ViewState["DataSet_RowCounter"]]["DirectSaleID"]) || Convert.ToInt32(hdfDirectSaleReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleReferenceID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows[(int)ViewState["DataSet_RowCounter"]]["DirectSaleReferenceID"])))
                    {
                        ViewState["UpdateReferenceData"] = true;
                    }
                    else
                    {
                        ViewState["UpdateReferenceData"] = false;
                    }
                }

                if (Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value) != 0)
                {
                    if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                    {
                        //*** Common Message Will come 
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdDirectSaleReturn, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0], pconst_grdDirectSaleReturn_ItemNatureID, pconst_grdDirectSaleReturn_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDirectSaleReturn);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdDirectSaleReturn, (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdDirectSaleReturn_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdDirectSaleReturn_ColIndex_ItemID, pconst_grdDirectSaleReturn_ColIndex_Item, pconst_grdDirectSaleReturn_ColIndex_Item1, pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID, pconst_grdDirectSaleReturn_ColIndex_StockStatusID, pconst_grdDirectSaleReturn_ColIndex_StorageLocationID, pconst_grdDirectSaleReturn_ColIndex_StorageSectionID, pconst_grdDirectSaleReturn_ColIndex_StorageBinID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDirectSaleReturn);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if ((objLogin_Information.RoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User) && Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                //|| objLogin_Information.RoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                //{
                //    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdDirectSaleReturn_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdDirectSaleReturn_ColIndex_ItemID, pconst_grdDirectSaleReturn_ColIndex_Item, pconst_grdDirectSaleReturn_ColIndex_Item1, pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID, pconst_grdDirectSaleReturn_ColIndex_StockStatusID, pconst_grdDirectSaleReturn_ColIndex_StorageLocationID) == false)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDirectSaleReturn);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                //else if ((objLogin_Information.RoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User) && Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                //|| objLogin_Information.RoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                //{
                //    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdDirectSaleReturn_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdDirectSaleReturn_ColIndex_ItemID, pconst_grdDirectSaleReturn_ColIndex_Item, pconst_grdDirectSaleReturn_ColIndex_Item1, pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID, pconst_grdDirectSaleReturn_ColIndex_StockStatusID, pconst_grdDirectSaleReturn_ColIndex_StorageSectionID, pconst_grdDirectSaleReturn_ColIndex_StorageBinID) == false)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDirectSaleReturn);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}

                //// *** If Balance Amount then ask For Contact No
                //if (Convert.ToDecimal(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) - Convert.ToDecimal(ViewState["TotalAmount"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["TotalAmount"])) != 0)
                //{
                //    if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtContactNo.Text == "")
                //    {
                //        ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftySix]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContactNo);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                if ((cmbStatus.SelectedValue != Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))) || (cmbStatus.SelectedValue != Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled))))
                {
                    if (GeneratePenalty() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (Convert.ToByte(cmbPenaltyType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_SD_Penaltytype.Sales_Person) && Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value) == 0)
                    {
                        ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SeventyFour]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPenaltySalesPersonCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenaltyAmount.Text) != "" && BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenaltyAmount.Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType && (cmbPenaltyType.SelectedValue == "" || cmbPenaltyType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftySeven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPenaltyType);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                // *** Saving Validation for Credit Note Numbering System 
                //for (int i = 0; i < (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows.Count; i++)
                //{
                //    if (Convert.ToBoolean((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i][pconst_grdDirectSaleReturn_Delete]) == false)
                //    {
                //        if (Convert.ToByte((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i][pconst_grdDirectSaleReturn_ReplacementModeID.Remove(pconst_grdDirectSaleReturn_ReplacementModeID.IndexOf("#"))]) == Convert.ToByte(BL_Common.Common.Enum_Auto_sd_replacementmodereturn.Credit_Note))
                //        {
                //            if (Convert.ToInt32(cmbCreditNoteNumSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditNoteNumSystem.SelectedValue) == 0)
                //            {
                //                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyEight]["Description"].ToString());
                //                Set_Credit_Note_Compulsory(true);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //            else if (Convert.ToDateTime(dtpCreditDebitNoteDate.SelectedDate).Date != null && Convert.ToDateTime(dtpCreditDebitNoteDate.SelectedDate).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, txtInvoiceDate.Text)).Date)
                //            {
                //                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyTwo]["Description"].ToString());
                //                Set_Credit_Note_Compulsory(true);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //            //else
                //            //{
                //            //    rqfvCreditDebitNoteDate.Enabled = false;
                //            //    rqfvCreditDebitNumSystemID.Enabled = false;
                //            //    lblCreditNoteDate.Font.Bold = false;
                //            //    lblCreditNoteNumSystem.Font.Bold = false;
                //            //    cmbCreditNoteNumSystem.Enabled = true;
                //            //    dtpCreditDebitNoteDate.Enabled = true;
                //            //    dtpCreditDebitNoteDate.SelectedDate = null;
                //            //    dtpCreditDebitNoteDate.DatePopupButton.Enabled = true;
                //            //    txtCreditnoteamount.Text = "";
                //            //    cmbCreditNoteNumSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //            //    txtCreditNoteNumSystem.Text = "";
                //            //    if (cmbCreditNoteNumSystem.Items.Count > 0)
                //            //    {
                //            //        cmbCreditNoteNumSystem.Items.Clear();
                //            //    }
                //            //}
                //        }
                //    }
                //}


                //for (int i = 0; i < (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows.Count; i++)
                //{
                //    if (Convert.ToBoolean((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i][pconst_grdDirectSaleReturn_Delete]) == false)
                //    {
                //        if (Convert.ToByte((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i][pconst_grdDirectSaleReturn_ReplacementModeID.Remove(pconst_grdDirectSaleReturn_ReplacementModeID.IndexOf("#"))]) == Convert.ToByte(BL_Common.Common.Enum_Auto_sd_replacementmode.Credit_Note))
                //        {
                //            if (cmbCreditNoteNumSystem.Items.Count == 0)
                //            {
                //                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCreditNoteNumSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, false);
                //            }

                //            if (cmbCreditNoteNumSystem.Items.Count == 0)
                //            {
                //                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyEight]["Description"].ToString());
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }

                //            if (Convert.ToInt32(cmbCreditNoteNumSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditNoteNumSystem.SelectedValue) == 0)
                //            {
                //                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyEight]["Description"].ToString());
                //                Set_Credit_Note_Compulsory(false);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //            else if (Convert.ToDateTime(dtpCreditDebitNoteDate.SelectedDate).Date != null && Convert.ToDateTime(dtpCreditDebitNoteDate.SelectedDate).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, txtInvoiceDate.Text)).Date)
                //            {
                //                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyEight]["Description"].ToString());
                //                Set_Credit_Note_Compulsory(false);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //        //else
                //        //{
                //        //    rqfvCreditDebitNoteDate.Enabled = false;
                //        //    rqfvCreditDebitNumSystemID.Enabled = false;
                //        //    lblCreditNoteDate.Font.Bold = false;
                //        //    lblCreditNoteNumSystem.Font.Bold = false;
                //        //    cmbCreditNoteNumSystem.Enabled = true;
                //        //    dtpCreditDebitNoteDate.Enabled = true;
                //        //    dtpCreditDebitNoteDate.SelectedDate = null;
                //        //    dtpCreditDebitNoteDate.DatePopupButton.Enabled = true;
                //        //    txtCreditnoteamount.Text = "";

                //        //    if (cmbCreditNoteNumSystem.Items.Count > 0)
                //        //    {
                //        //        cmbCreditNoteNumSystem.Items.Clear();
                //        //    }
                //        //    txtCreditNoteNumSystem.Text = "";
                //        //}
                //    }
                //}

                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))
                    || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                {

                    // TO CALCULATE PAYMENT AMOUNT.................
                    GetPaymentAmount(!Convert.ToBoolean(ViewState["ScreenInEditMode"]), true);
                    // WHEN PAYMENT AMOUNT EXISTS.. ALL BELOW CHECKED FIELDS WILL BE MANDATORY..

                    if (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtAmount.Text)) != Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        //if (txtPayee.Text == "")
                        //{
                        //    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyOne]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayee);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        //}
                        //else
                        if (Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue) == 0)
                        {
                            ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;


                        }
                        else if (Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue) == 0)
                        {
                            ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SeventyNine]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
                        else if (Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value) == 0 &&
                            Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value) == 0)
                        {
                            ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
                        if (Convert.ToByte(cmbPaymentMode.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit) && Convert.ToByte(cmbPaymentMode.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash))
                        {
                            if (txtInstrumentNumber.Text == "")
                            {
                                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighty]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            else if (dtpInstrumentDate.SelectedDate == null)
                            {
                                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightyOne]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }



                    }


                    /*** Authorization Validation  ***/
                    if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                    {
                        int varReturnValue = 0;
                        varReturnValue = objWS_Account.RM_ACC_TDirectSaleReturn_SavingValidations(Session, Convert.ToBoolean(ViewState["ScreenInEditMode"]),
                                                Convert.ToInt32(ViewState["DirectSaleReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectSaleReturnID"]),
                                                Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
                                                Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)),
                                                Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)),
                                                Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value),
                                                Convert.ToInt32(hdfDirectSaleReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleReferenceID.Value),
                                                Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                                                Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                                Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                                Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                                                Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                                                Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value),
                                                Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))),
                                                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                                Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())),
                                                Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                                                Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                                                Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                                                Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                                                Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value),
                                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
);

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFive:
                                {
                                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFive]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightyNine:
                                {
                                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightyNine]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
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
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }


                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive:
                                {
                                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                                {
                                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightyFour:
                                {
                                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightyFour]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                                {
                                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight:
                                {
                                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine:
                                {
                                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne:
                                {
                                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne:
                                {
                                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo:
                                {
                                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight:
                                {
                                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyThree:
                                {
                                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyThree]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDirectSaleNumber);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventy:
                                {
                                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventy]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SeventyFive:
                                {
                                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SeventyFive]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyNine:
                                {
                                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyNine]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }

                        //Validation For Customer
                        if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
                        {
                            byte varRetVal = 0;
                            varRetVal = objWS_Common.Saving_Validation_For_Customer(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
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
                            varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfSalesSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesSalesPersonID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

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

                        if (Convert.ToInt32(hdfSalesReturnSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesReturnSalesPersonID.Value) != 0)
                        {
                            varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfSalesReturnSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesReturnSalesPersonID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesReturnSalesPersonCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesReturnSalesPersonCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesReturnSalesPersonCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesReturnSalesPersonCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                        }

                        // new checking related to employee------; penalty
                        objWS_Common = new WS_DentaSoft.WS_Common();
                        if (Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value) != 0)
                        {
                            varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPenaltySalesPersonCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPenaltySalesPersonCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPenaltySalesPersonCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPenaltySalesPersonCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }

                        }


                        for (int i = 0; i < (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToBoolean((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i][pconst_grdDirectSaleReturn_Delete]) == false)
                            {
                                //if (Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["ReasonUserDefineTypeID"]).ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                //{
                                //    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyNine]["Description"].ToString());
                                //    if (objLogin_Information.MultiLanguageSupported == true)
                                //    {
                                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode, true);
                                //    }
                                //    else
                                //    {
                                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_ReasonUserDefineType, true);
                                //    }
                                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //}
                                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                                {

                                    //if (objWS_WarehouseManagement.Check_WM_mwarehouse_stockismanagedinsubdivison(Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value)) == true)
                                    //{
                                    //    if (Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i][pconst_grdDirectSaleReturn_StorageSectionID]) == 0)
                                    //    {
                                    //        ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                    //        if (objLogin_Information.MultiLanguageSupported == true)
                                    //        {
                                    //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_StorageSectionCode, true);
                                    //        }
                                    //        else
                                    //        {
                                    //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_StorageSection, true);
                                    //        }
                                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    //    }
                                    //}

                                    //if (objWS_WarehouseManagement.Check_WM_mstoragesection_stockismanagedinstoragebin(Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["StorageSectionID"])) == true)
                                    //{
                                    //    if (Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i][pconst_grdDirectSaleReturn_StorageBinID]) == 0)
                                    //    {
                                    //        ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                                    //        if (objLogin_Information.MultiLanguageSupported == true)
                                    //        {
                                    //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_StorageBinCode, true);
                                    //        }
                                    //        else
                                    //        {
                                    //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_StorageBin, true);

                                    //        }
                                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    //    }

                                    //}

                                }


                                // zero value sale validation

                                if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn))
                                {
                                    byte varReturnVal = 0;
                                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                                    varReturnVal = (objWS_Admin.Check_ZeroValue_Purchase_Sale(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0,
                                    Convert.ToByte(BL_Common.Common.Enum_SituationID.One)));

                                    if (varReturnVal != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                                    {
                                        for (int j = 0; j < (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows.Count; j++)
                                        {
                                            if (varReturnVal == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two) && Convert.ToBoolean((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[j][pconst_grdDirectSaleReturn_Delete]) == false && Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[j][pconst_grdDirectSaleReturn_Rate]) == 0)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ZeroValueSale_NotAllowedToLoginUser]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, j, pconst_grdDirectSaleReturn_Rate, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                            else if (varReturnVal == Convert.ToByte(BL_Common.Common.Enum_SituationID.One) && Convert.ToBoolean((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[j][pconst_grdDirectSaleReturn_Delete]) == false && Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[j][pconst_grdDirectSaleReturn_Rate]) == 0)
                                            {
                                                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightyFive]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, j, pconst_grdDirectSaleReturn_Rate, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        }
                                    }
                                }
                                else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn))
                                {
                                    byte varReturnVal = 0;
                                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                                    varReturnVal = (objWS_Admin.Check_ZeroValue_Purchase_Sale(0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                        Convert.ToByte(BL_Common.Common.Enum_SituationID.One)));
                                    if (varReturnVal != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                                    {
                                        for (int j = 0; j < (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows.Count; j++)
                                        {
                                            if (varReturnVal == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two) && Convert.ToBoolean((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[j][pconst_grdDirectSaleReturn_Delete]) == false && Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[j][pconst_grdDirectSaleReturn_Rate]) == 0)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ZeroValueSale_NotAllowedToLoginUser]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, j, pconst_grdDirectSaleReturn_Rate, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                            else if (varReturnVal == Convert.ToByte(BL_Common.Common.Enum_SituationID.One) && Convert.ToBoolean((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[j][pconst_grdDirectSaleReturn_Delete]) == false && Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[j][pconst_grdDirectSaleReturn_Rate]) == 0)
                                            {
                                                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightySix]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, j, pconst_grdDirectSaleReturn_Rate, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        }
                                    }
                                }

                                varReturnValue = (objWS_Account.RM_ACC_TDirectSaleReturn_SavingValidations_Detail(
                                                Convert.ToInt32(ViewState["DirectSaleReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectSaleReturnID"]),
                                                Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value),
                                                Convert.ToInt32(hdfDirectSaleReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleReferenceID.Value),
                                                Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["DirectSaleDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["DirectSaleDetailID"]),
                                                Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                                Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                                Convert.ToInt32(objLogin_Information.LoginReferenceID),
                                                Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["ItemID"]),
                                                Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["UOMID"]),
                                                Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["PriceListID"]),
                                                Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["GroupTCDID"]),
                                                Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["StorageLocationID"]),
                                                Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["StorageSectionID"]),
                                                Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["StorageBinID"]),
                                                Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())),
                                                Convert.ToByte(cmbCurrency.SelectedValue),
                                                Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["ReturnUnits"]),
                                                Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["Rate"]),
                                                Convert.ToByte((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["StockTypeID"]),
                                                Convert.ToByte((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["StockSubTypeID"]),
                                                Convert.ToByte((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["StockStatusID"]),
                                                Convert.ToByte((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["ItemNatureID"]),
                                                Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["PenaltyAmount"]),
                                                Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value),
                                                Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
                                                Convert.ToInt32(hdfSalesReturnSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesReturnSalesPersonID.Value),
                                                Convert.ToByte(cmbPenaltyType.SelectedValue),
                                               Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)

                                                ));
                                switch (varReturnValue)
                                {
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_ItemCode, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_ItemCode, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_ItemCode, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_ItemCode, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_ItemCode, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_ItemCode, true);

                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_UOMCode, true);
                                            }
                                            else
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_UOM, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_UOMCode, true);
                                            }
                                            else
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_UOM, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceListCode, true);
                                            }
                                            else
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceList, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_GroupTCDCode, true);
                                            }
                                            else
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_GroupTCD, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_StorageLocationCode, true);
                                            }
                                            else
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_StorageLocationCode, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_StorageSectionCode, true);
                                            }
                                            else
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_StorageSection, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_StorageBinCode, true);
                                            }
                                            else
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_StorageBin, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceListCode, true);
                                            }
                                            else
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceList, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyFive:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyFive]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_ReturnUnits, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtySix:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtySix]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_ItemCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtySeven:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtySeven]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_ItemCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyEight:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyEight]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_ItemCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    //<< commisson/ Penalty
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNumber);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNumber);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNumber);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_Penalty_Account:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_Penalty_Account]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNumber);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_Penalty_Account:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_Penalty_Account]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNumber);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                        //>>
                                }


                                //Pricelist Of Grid Checking
                                if (Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i][pconst_grdDirectSaleReturn_PriceListID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i][pconst_grdDirectSaleReturn_PriceListID]) != 0)
                                {
                                    decimal varMinimumRate = 0, varMaximumRate = 0;
                                    bool varIsValid;
                                    int varValidPriceListID;
                                    byte varOutPutSituationID;

                                    objWS_SalesDistribution.Check_SD_MPricelist_Valid_New(Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), 0, 0, 0,
                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                    Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                    0,
                                    Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_PriceListID]),
                                    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(cmbCurrency.SelectedValue),
                                    Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_ItemID.Remove(pconst_grdDirectSaleReturn_ItemID.IndexOf("#"))]),
                                    Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_UOMID.Remove(pconst_grdDirectSaleReturn_UOMID.IndexOf("#"))]),
                                    Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_ReturnUnits.Remove(pconst_grdDirectSaleReturn_ReturnUnits.IndexOf("#"))]),
                                    Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_Rate]),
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
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceListCode, true);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceList, true);
                                                    }
                                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                                }
                                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Currency_Mismatch]["Description"].ToString());
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceListCode, true);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceList, true);
                                                    }
                                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                                }
                                            case (byte)BL_Common.Common.Enum_SituationID.Three:
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_TransactionDate_Mismatch]["Description"].ToString());
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceListCode, true);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceList, true);
                                                    }
                                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                                }
                                            case (byte)BL_Common.Common.Enum_SituationID.Four:
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Item_UOM_Mismatch]["Description"].ToString());
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceListCode, true);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceList, true);
                                                    }
                                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                                }
                                            case (byte)BL_Common.Common.Enum_SituationID.Five:
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Units_Mismatch]["Description"].ToString());
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceListCode, true);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceList, true);
                                                    }
                                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                                }
                                            case (byte)BL_Common.Common.Enum_SituationID.Six:
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_FixRate]["Description"].ToString());
                                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_Rate, true);
                                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                                }
                                            case (byte)BL_Common.Common.Enum_SituationID.Seven:
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Rate_Slab_Mismatch]["Description"].ToString());
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceListCode, true);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceList, true);
                                                    }

                                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                                }
                                            case (byte)BL_Common.Common.Enum_SituationID.Eight:
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Fixed]["Description"].ToString());
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceListCode, true);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_PriceList, true);
                                                    }
                                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                                }
                                        }
                                    }
                                }
                            }
                        }


                    }


                }

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                {
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (DataSet)Session["RM_ACC_TDirectSalesReturn_DataSet"];

                    if (dtpReversalDate.SelectedDate == null)
                    {
                        ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.Check_Admin_MInformationLocking_For_Date(Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))).Date, objLogin_Information.LoginReferenceID) == true)
                    {
                        ajxmngr.Alert(lblReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InformationLocking_Date_Clash]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    for (int i = 0; i < (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i][pconst_grdDirectSaleReturn_Delete]) == false)
                        {

                            int varReturnValue;
                            varReturnValue = (objWS_Account.RM_ACC_TDirectSaleReturn_SavingValidations_Detail_Reverse(
                                            Convert.ToInt32(ViewState["DirectSaleReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectSaleReturnID"]),
                                            Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value),
                                            Convert.ToInt32(hdfDirectSaleReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleReferenceID.Value),
                                            Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["DirectSaleDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["DirectSaleDetailID"]),
                                            Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                            Convert.ToInt32(objLogin_Information.LoginReferenceID),
                                            Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["ItemID"]),
                                            Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["UOMID"]),
                                            Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["PriceListID"]),
                                            Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["GroupTCDID"]),
                                            Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["StorageLocationID"]),
                                            Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["StorageSectionID"]),
                                            Convert.ToInt32((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["StorageBinID"]),
                                            Convert.ToDateTime(objLogin_Information.NullDate),
                                            Convert.ToByte(cmbCurrency.SelectedValue),
                                            Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["ReturnUnits"]),
                                            Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["BaseUOMUnits"]),
                                            Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["Rate"]),
                                            Convert.ToByte((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["StockTypeID"]),
                                            Convert.ToByte((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["StockSubTypeID"]),
                                            Convert.ToByte((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["StockStatusID"]),
                                            Convert.ToByte((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["ItemNatureID"]),
                                            Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows[i]["PenaltyAmount"]),
                                            Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value),
                                            Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
                                            Convert.ToInt32(hdfSalesReturnSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesReturnSalesPersonID.Value),
                                            Convert.ToByte(cmbPenaltyType.SelectedValue),
                                            Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)),
                                            Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text))));
                            switch (varReturnValue)
                            {

                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_ItemCode, true);

                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyFour:
                                    {
                                        ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyFour]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    //>>
                            }


                        }
                    }

                }
            }

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCreditNoteNumSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, false);
                txtCreditNoteNumSystem.Text = (cmbCreditNoteNumSystem.Items[cmbCreditNoteNumSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;

                rqfvCreditDebitNoteDate.Enabled = true;
                rqfvCreditDebitNumSystemID.Enabled = true;
                lblCreditNoteDate.Font.Bold = true;
                lblCreditNoteNumSystem.Font.Bold = true;
                dtpCreditDebitNoteDate.Enabled = true;
                cmbCreditNoteNumSystem.Enabled = true;
                dtpCreditDebitNoteDate.DatePopupButton.Enabled = true;
                dtpCreditDebitNoteDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                txtCreditnoteamount.Text = ViewState["TotalCreditAmount"].ToString();
            }
            else
            {
                txtCreditNoteNumSystem.Text = "";
                rqfvCreditDebitNoteDate.Enabled = false;
                rqfvCreditDebitNumSystemID.Enabled = false;
                lblCreditNoteDate.Font.Bold = false;
                lblCreditNoteNumSystem.Font.Bold = false;
                dtpCreditDebitNoteDate.Enabled = false;
                cmbCreditNoteNumSystem.Enabled = false;
                dtpCreditDebitNoteDate.DatePopupButton.Enabled = false;
                dtpCreditDebitNoteDate.SelectedDate = null;
                txtCreditnoteamount.Text = "";
            }

        }

        #region Fill_Combo

        protected void Fill_Combo()
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRoundingOffTo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPenaltyType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SD_Penaltytype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentRoute, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoice, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoice_Top, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), objLogin_Information.LoginLanguageID, false);
            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn))
            {
                BL_Common.Form_Common_Method.Set_PenaltyCombo_Record(true, (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], cmbPenaltyType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_PenaltyCombo_Record(false, (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], cmbPenaltyType);

            }
        }

        protected void dsItemNature_Init(object sender, EventArgs e)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
        }

        protected void dsStockSubType_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping, objLogin_Information.LoginLanguageID, Convert.ToByte(BL_Common.Common.Enum_StockTpe.Valueated_Stock), false, true);
        }

        protected void dsStockType_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
        }

        protected void dsStockStatus_Init(object sender, EventArgs e)
        {
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus, objLogin_Information.LoginLanguageID, false, false);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
        }

        protected void dsReplacementMode_Init(object sender, EventArgs e)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsReplacementMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_replacementmodereturn, objLogin_Information.LoginLanguageID, false);
        }

        #endregion

        private void SetDefaultReceiptInformation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    SqlDataAdapter SQL_MyDataAdapter_OU = new SqlDataAdapter();
                    DataSet Sql_MyDataSet_OU = new DataSet();
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                    SearchResult = objWS_Admin.Admin_USystemConfiguration_OU_Search(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    out Sql_MyDataSet_OU, out SQL_MyDataAdapter_OU);

                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        ViewState["ReceiptPaymentRouteID"] = (Sql_MyDataSet_OU.Tables[0].Rows[0]["ReceiptModeID"].ToString());
                        cmbPaymentRoute.SelectedValue = (Sql_MyDataSet_OU.Tables[0].Rows[0]["ReceiptModeID"].ToString());
                        if (cmbPaymentRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
                        }
                        if (Convert.ToByte(ViewState["ReceiptPaymentRouteID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Bank))
                        {
                            cmbPaymentMode.SelectedValue = (Sql_MyDataSet_OU.Tables[0].Rows[pvarDataSet_RowCounter]["ReceiptTypeID"].ToString());
                            hdfBankID.Value = (Sql_MyDataSet_OU.Tables[0].Rows[pvarDataSet_RowCounter]["BankDetailID"].ToString());
                            txtBankCashCode.Text = (Sql_MyDataSet_OU.Tables[0].Rows[0]["BankCashDetailCode"].ToString());
                            txtBankCashDescription.Text = (Sql_MyDataSet_OU.Tables[0].Rows[0]["BankCashDetail"].ToString());
                            if (Convert.ToByte(cmbPaymentMode.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                            {
                                dtpInstrumentDate.SelectedDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())));
                            }
                        }
                        else if (Convert.ToByte(ViewState["ReceiptPaymentRouteID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Cash))
                        {
                            cmbPaymentMode.SelectedValue = (Sql_MyDataSet_OU.Tables[0].Rows[pvarDataSet_RowCounter]["ReceiptTypeID"].ToString());
                            hdfCashID.Value = (Sql_MyDataSet_OU.Tables[0].Rows[pvarDataSet_RowCounter]["CashDetailID"].ToString());
                            txtBankCashCode.Text = (Sql_MyDataSet_OU.Tables[0].Rows[0]["BankCashDetailCode"].ToString());
                            txtBankCashDescription.Text = (Sql_MyDataSet_OU.Tables[0].Rows[0]["BankCashDetail"].ToString());

                        }

                        //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, cmbPaymentRoute.ID, (sender as Control).ID, true);

                        ViewState["SysConfingIsfixed"] = Convert.ToBoolean(Sql_MyDataSet_OU.Tables[0].Rows[0]["Isfixed"]);

                        if (Convert.ToBoolean(ViewState["SysConfingIsfixed"]) == true)
                        {
                            cmbPaymentRoute.Enabled = false;
                            cmbPaymentMode.Enabled = false;
                            txtBankCashCode.ReadOnly = true;
                        }
                        else
                        {
                            cmbPaymentRoute.Enabled = true;
                            cmbPaymentMode.Enabled = true;
                            txtBankCashCode.ReadOnly = false;
                        }

                    }
                }
                else if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {


                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    SqlDataAdapter SQL_MyDataAdapter_OU = new SqlDataAdapter();
                    DataSet Sql_MyDataSet_OU = new DataSet();
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                    SearchResult = objWS_Admin.Admin_USystemConfiguration_warehouse_Search(Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                    out Sql_MyDataSet_OU, out SQL_MyDataAdapter_OU);

                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        ViewState["ReceiptPaymentRouteID"] = (Sql_MyDataSet_OU.Tables[0].Rows[0]["ReceiptModeID"].ToString());

                        cmbPaymentRoute.SelectedValue = (Sql_MyDataSet_OU.Tables[0].Rows[0]["ReceiptModeID"].ToString());
                        if (cmbPaymentRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
                        }
                        if (Convert.ToByte(ViewState["ReceiptPaymentRouteID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Bank))
                        {
                            cmbPaymentMode.SelectedValue = (Sql_MyDataSet_OU.Tables[0].Rows[pvarDataSet_RowCounter]["ReceiptTypeID"].ToString());
                            hdfBankID.Value = (Sql_MyDataSet_OU.Tables[0].Rows[pvarDataSet_RowCounter]["BankDetailID"].ToString());
                            txtBankCashCode.Text = (Sql_MyDataSet_OU.Tables[0].Rows[0]["BankCashDetailCode"].ToString());
                            txtBankCashDescription.Text = (Sql_MyDataSet_OU.Tables[0].Rows[0]["BankCashDetail"].ToString());
                            if (Convert.ToByte(cmbPaymentMode.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                            {
                                dtpInstrumentDate.SelectedDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInvoiceDate.SelectedDate));
                            }
                        }
                        else if (Convert.ToByte(ViewState["ReceiptPaymentRouteID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Cash))
                        {
                            cmbPaymentMode.SelectedValue = (Sql_MyDataSet_OU.Tables[0].Rows[pvarDataSet_RowCounter]["ReceiptTypeID"].ToString());
                            hdfCashID.Value = (Sql_MyDataSet_OU.Tables[0].Rows[pvarDataSet_RowCounter]["CashDetailID"].ToString());
                            txtBankCashCode.Text = (Sql_MyDataSet_OU.Tables[0].Rows[0]["BankCashDetailCode"].ToString());
                            txtBankCashDescription.Text = (Sql_MyDataSet_OU.Tables[0].Rows[0]["BankCashDetail"].ToString());

                        }

                        ViewState["SysConfingIsfixed"] = Convert.ToBoolean(Sql_MyDataSet_OU.Tables[0].Rows[0]["Isfixed"]);

                        if (Convert.ToBoolean(ViewState["SysConfingIsfixed"]) == true)
                        {
                            cmbPaymentRoute.Enabled = false;
                            cmbPaymentMode.Enabled = false;
                            txtBankCashCode.ReadOnly = true;
                        }
                        else
                        {
                            cmbPaymentRoute.Enabled = true;
                            cmbPaymentMode.Enabled = true;
                            txtBankCashCode.ReadOnly = false;
                        }
                    }
                }

                else
                {
                    ViewState["ReceiptPaymentRouteID"] = 0;
                    ViewState["SysConfingIsfixed"] = false;
                    cmbPaymentMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbPaymentRoute.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    hdfBankID.Value = "";
                    hdfCashID.Value = "";
                    txtBankCashCode.Text = "";
                    txtBankCashDescription.Text = "";
                    cmbPaymentRoute.Enabled = true;
                    cmbPaymentMode.Enabled = true;
                    txtBankCashCode.ReadOnly = false;
                    if (Convert.ToByte(cmbPaymentMode.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                    {
                        dtpInstrumentDate.SelectedDate = null;
                    }
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

        }

        private void SetOUSystemConfigurationInfo(int varOrganizationUnitID, Control sender)
        {
            if (varOrganizationUnitID != 0)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                SqlDataAdapter SQL_MyDataAdapter_OU = new SqlDataAdapter();
                DataSet Sql_MyDataSet_OU = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                SearchResult = objWS_Admin.Admin_USystemConfiguration_OU_Search(varOrganizationUnitID, out Sql_MyDataSet_OU, out SQL_MyDataAdapter_OU);

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Convert.ToInt32(Sql_MyDataSet_OU.Tables[0].Rows[0]["GroupTCDID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_OU.Tables[0].Rows[0]["GroupTCDID"].ToString()) != 0)
                    {
                        hdfGroupTCDID.Value = Sql_MyDataSet_OU.Tables[0].Rows[0]["GroupTCDID"].ToString();
                        txtGroupTCD.Text = Sql_MyDataSet_OU.Tables[0].Rows[0]["GroupTCDCode"].ToString();
                        txtGroupTCDDescription.Text = Sql_MyDataSet_OU.Tables[0].Rows[0]["GroupTCD"].ToString();

                        if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                        {
                            btnCalculateTCD.Enabled = true;
                        }
                        else
                        {
                            btnCalculateTCD.Enabled = false;
                        }

                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);
                    }

                    if (Convert.ToInt32(Sql_MyDataSet_OU.Tables[0].Rows[0]["PriceListID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_OU.Tables[0].Rows[0]["PriceListID"].ToString()) != 0)
                    {
                        hdfPricelist.Value = Sql_MyDataSet_OU.Tables[0].Rows[0]["PriceListID"].ToString();
                        txtPricelist.Text = Sql_MyDataSet_OU.Tables[0].Rows[0]["PriceListCode"].ToString();
                        txtPricelistDesc.Text = Sql_MyDataSet_OU.Tables[0].Rows[0]["PriceList"].ToString();

                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPricelist.ID, (sender as Control).ID, true);
                    }
                }
                else
                {
                    hdfGroupTCDID.Value = "";
                    txtGroupTCD.Text = "";
                    txtGroupTCDDescription.Text = "";
                    if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                    {
                        btnCalculateTCD.Enabled = true;
                    }
                    else
                    {
                        btnCalculateTCD.Enabled = false;
                    }
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);
                    hdfPricelist.Value = "";
                    txtPricelist.Text = "";
                    txtPricelistDesc.Text = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPricelist.ID, (sender as Control).ID, true);
                }
            }
            else
            {
                hdfGroupTCDID.Value = "";
                txtGroupTCD.Text = "";
                txtGroupTCDDescription.Text = "";
                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    btnCalculateTCD.Enabled = true;
                }
                else
                {
                    btnCalculateTCD.Enabled = false;
                }
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);
                hdfPricelist.Value = "";
                txtPricelist.Text = "";
                txtPricelistDesc.Text = "";
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPricelist.ID, (sender as Control).ID, true);
            }
        }

        private void SetWHSystemConfigurationInfo(int varWarehouseID, Control sender)
        {
            if (varWarehouseID != 0)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                SqlDataAdapter SQL_MyDataAdapter_WH = new SqlDataAdapter();
                DataSet Sql_MyDataSet_WH = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                SearchResult = objWS_Admin.Admin_USystemConfiguration_warehouse_Search(varWarehouseID, out Sql_MyDataSet_WH, out SQL_MyDataAdapter_WH);

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Convert.ToInt32(Sql_MyDataSet_WH.Tables[0].Rows[0]["GroupTCDID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_WH.Tables[0].Rows[0]["GroupTCDID"].ToString()) != 0)
                    {
                        hdfGroupTCDID.Value = Sql_MyDataSet_WH.Tables[0].Rows[0]["GroupTCDID"].ToString();
                        txtGroupTCD.Text = Sql_MyDataSet_WH.Tables[0].Rows[0]["GroupTCDCode"].ToString();
                        txtGroupTCDDescription.Text = Sql_MyDataSet_WH.Tables[0].Rows[0]["GroupTCD"].ToString();
                        if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                        {
                            btnCalculateTCD.Enabled = true;
                        }
                        else
                        {
                            btnCalculateTCD.Enabled = false;
                        }
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);
                    }

                    if (Convert.ToInt32(Sql_MyDataSet_WH.Tables[0].Rows[0]["PriceListID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_WH.Tables[0].Rows[0]["PriceListID"].ToString()) != 0)
                    {
                        hdfPricelist.Value = Sql_MyDataSet_WH.Tables[0].Rows[0]["PriceListID"].ToString();
                        txtPricelist.Text = Sql_MyDataSet_WH.Tables[0].Rows[0]["PriceListCode"].ToString();
                        txtPricelistDesc.Text = Sql_MyDataSet_WH.Tables[0].Rows[0]["PriceList"].ToString();

                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPricelist.ID, (sender as Control).ID, true);
                    }
                }
                else
                {
                    hdfGroupTCDID.Value = "";
                    txtGroupTCD.Text = "";
                    txtGroupTCDDescription.Text = "";
                    if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                    {
                        btnCalculateTCD.Enabled = true;
                    }
                    else
                    {
                        btnCalculateTCD.Enabled = false;
                    }
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);
                    hdfPricelist.Value = "";
                    txtPricelist.Text = "";
                    txtPricelistDesc.Text = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPricelist.ID, (sender as Control).ID, true);
                }

            }
            else
            {
                hdfGroupTCDID.Value = "";
                txtGroupTCD.Text = "";
                txtGroupTCDDescription.Text = "";
                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    btnCalculateTCD.Enabled = true;
                }
                else
                {
                    btnCalculateTCD.Enabled = false;
                }
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);
                hdfPricelist.Value = "";
                txtPricelist.Text = "";
                txtPricelistDesc.Text = "";
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPricelist.ID, (sender as Control).ID, true);
            }
        }

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls(bool varSearchNumberingSystem)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Fill_Combo();
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            //cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            cmbPaymentRoute.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute);

            cmbInvoice.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            cmbInvoice_Top.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);

            cmbRoundingOffTo.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype);
            cmbCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
            hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();


            Set_Value_To_DateTime_Controls();
            currencyChange();
            ChangeCustomerType();
            SetLoginOrgUnitWarehouseDetail(varSearchNumberingSystem, false);
            GridColumnChange();

            objWS_Admin = new WS_DentaSoft.WS_Admin();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            SearchResult = objWS_Admin.Admin_USystemConfiguration_HRConfig_Search(out Sql_MyDataSet, out SQL_MyDataAdapter);
            //txtCustomerName.Text = Sql_MyDataSet.Tables[0].Rows[0]["CustomerName"].ToString();
        }

        #endregion

        #region SetLoginOrgUnitWarehouseDetail

        protected void SetLoginOrgUnitWarehouseDetail(bool varSearchNumberingSystem, bool varFromClear)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();

                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                //if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                //{
                //    if (varSearchNumberingSystem == true)
                //    {
                //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, 0, 0, true, true);
                //        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //        {
                //            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                //            Set_Numbering_System_ViewState();
                //        }
                //        else
                //        {
                //            cmbNumberingSystem.Items.Clear();
                //            txtNumberingSystem.Text = "";
                //        }
                //    }
                //}

                Set_Focus_To_Next_Control(txtCompanyCode);
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();

                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;

                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;
                if (varFromClear == false)
                {
                    SetDefaultReceiptInformation();
                    SetOUSystemConfigurationInfo(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtOrganizationUnitCode);
                    SetSystemConfigurationInfoForDefaultSaleType(objLogin_Information.LoginOrganizationUnitID);
                }

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    if (varSearchNumberingSystem == true)
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                            Set_Numbering_System_ViewState();
                        }
                        else
                        {
                            cmbNumberingSystem.Items.Clear();
                            txtNumberingSystem.Text = "";
                        }
                    }
                    DataRow My_DataRow;
                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, true, txtSalesOrganizationCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);

                        hdfSalesOrganizationID.Value = My_DataRow["ID"].ToString();
                        txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                        txtSalesOrganization.Text = My_DataRow["Description"].ToString();
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSalesOrganizationCode.ID, txtOrganizationUnitCode.ID, true);

                        hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                        txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                        txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtDistributionChannelCode.ID, txtOrganizationUnitCode.ID, true);

                        hdfWarehouseID.Value = "";
                        txtWareHouseCode.Text = "";
                        txtWareHouse.Text = "";
                        hdfWarehouseCalendarStartingDate.Value = "";
                        hdfStockIsManagedInSubDivision.Value = "";
                        ViewState["SockIsManagedInSubDivision"] = false;
                        txtWareHouseCode.ReadOnly = true;
                        imgbtnWareHouseCode.Enabled = false;
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtWareHouseCode.ID, txtOrganizationUnitCode.ID, true);

                        GridColumnChange();
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, grdDirectSaleReturn.ID, txtOrganizationUnitCode.ID, true);
                    }
                    else
                    {
                        hdfSalesOrganizationID.Value = "";
                        txtSalesOrganizationCode.Text = "";
                        txtSalesOrganization.Text = "";
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSalesOrganizationCode.ID, txtOrganizationUnitCode.ID, true);

                        hdfDistributionChannelID.Value = "";
                        txtDistributionChannelCode.Text = "";
                        txtDistributionChannel.Text = "";
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtDistributionChannelCode.ID, txtOrganizationUnitCode.ID, true);

                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtWareHouseCode.ID, txtOrganizationUnitCode.ID, true);

                        GridColumnChange();
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, grdDirectSaleReturn.ID, txtOrganizationUnitCode.ID, true);
                    }
                }
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            {
                //txtWareHouseCode.Text = objLogin_Information.LoginWarehouseCode;
                //txtWareHouse.Text = objLogin_Information.LoginWarehouse;
                hdfWarehouseID.Value = objLogin_Information.LoginWarehouseID.ToString();
                //hdfWarehouseCalendarStartingDate.Value = objLogin_Information.LoginWHCalenderStartingDate.ToString();
                //hdfStockIsManagedInSubDivision.Value = objLogin_Information.LoginWareHouseStockManagedInStorageSection.ToString();
                ViewState["SockIsManagedInSubDivision"] = hdfStockIsManagedInSubDivision.Value;
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                hdfCompanyID.Value = "";
                txtCompanyCode.Text = "";
                txtCompany.Text = "";
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                SetWHSystemConfigurationInfo(Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), txtWareHouseCode);
                SetDefaultReceiptInformation();
                if (varSearchNumberingSystem == true)
                {
                    if (hdfCompanyID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfCompanyID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                            Set_Numbering_System_ViewState();
                        }
                        else
                        {
                            cmbNumberingSystem.Items.Clear();
                            txtNumberingSystem.Text = "";
                        }
                    }
                }
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;

                Set_Focus_To_Next_Control(txtCompanyCode);
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
            {
                hdfSalesOrganizationID.Value = objLogin_Information.LoginSalesOrganizationID.ToString();
                txtSalesOrganizationCode.Text = objLogin_Information.LoginSalesOrganizationCode;
                txtSalesOrganization.Text = objLogin_Information.LoginSalesOrganization;

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrganizationCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtSalesOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                txtSalesOrganizationCode.ReadOnly = false;
                imgbtnSalesOrganization.Enabled = false;
            }
            else
            {
                txtCompanyCode.Text = "";
                txtCompany.Text = "";
                hdfCompanyID.Value = "";

                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";

                txtWareHouseCode.Text = "";
                txtWareHouse.Text = "";
                hdfWarehouseID.Value = "";
                hdfWarehouseCalendarStartingDate.Value = "";
                hdfStockIsManagedInSubDivision.Value = "";
                ViewState["SockIsManagedInSubDivision"] = false;
                txtCompanyCode.ReadOnly = false;
                imgbtnCompanyCode.Enabled = true;
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                txtWareHouseCode.ReadOnly = false;
                imgbtnWareHouseCode.Enabled = true;

                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";

                Set_Focus_To_Next_Control(txtCompanyCode);
            }

            SetControlsAsPerMenu();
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

                SearchResult = objWS_Admin.Admin_USystemConfiguration_OU_SSCSalesType_Search(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, varOrganizationUnitID, out Sql_MyDataSet_OU, out SQL_MyDataAdapter_OU);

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


        private void SetControlsAsPerMenu()
        {
            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn))
            {
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.ReadOnly = true;
                txtOrganizationUnit.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                lblWareHouse.Font.Bold = true;
                rqfvWarehouseCode.Enabled = true;
            }
            else
            {
                hdfWarehouseID.Value = "";
                hdfWarehouseCalendarStartingDate.Value = "";
                txtWareHouseCode.Text = "";
                txtWareHouse.Text = "";
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;
                rqfvOrganizationUnitCode.Enabled = true;
                lblOrganizationUnit.Font.Bold = true;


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
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

        private void currencyChange()
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.ReadOnly = true;
            }
            else
            {
                txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                txtExchangeRate.ReadOnly = false;
            }
        }

        private void Set_Numbering_System_ViewState()
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Set_Focus_To_Next_Control(cmbNumberingSystem);
            }
            else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblInvoiceNumber.Font.Bold = true;
                lblInvoiceNumber.Font.Italic = true;
                rqfvInvoiceNumber.Enabled = true;
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblInvoiceNumber.Font.Bold = false;
                lblInvoiceNumber.Font.Italic = false;
                rqfvInvoiceNumber.Enabled = false;
            }
            Set_Focus_To_Next_Control(cmbNumberingSystem);
        }

        #region Set DateTime Controls
        public void Set_Value_To_DateTime_Controls()
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpInvoiceDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(txtInvoiceDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

        }
        #endregion

        #region Component Search

        protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnitCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnit_TextChanged(sender, e);
        }
        protected void imgbtnWareHouseCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWareHouseCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerBranch_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerBranch_TextChanged(sender, e);
        }


        protected void imgbtnSalesOrganization_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesOrganizationCode_TextChanged(sender, e);
        }

        protected void imgbtnDistributionChannel_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDistributionChannelCode_TextChanged(sender, e);
        }

        protected void imgbtnPricelist_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPricelist_TextChanged(sender, e);
        }

        protected void imgbtnSaleTypeCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSaleTypeCode_TextChanged(sender, e);
        }

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }

        protected void imgbtnCustomerName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerName_TextChanged(sender, e);
        }

        protected void imgbtnInvoiceNumber_Click(object sender, EventArgs e)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, Convert.ToInt16(Request.QueryString["SSCID"]), txtInvoiceNumber.Text.Trim(), true, true, txtInvoiceNumber.ID, out My_DataRow,
            Convert.ToInt16(Request.QueryString["SSCID"]),
            Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
            0, objLogin_Information.LoginReferenceID, 0, txtInvoiceNumber.Text.Trim(),
            Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

            if (My_DataRow["ID"].ToString() != "")
            {
                hdfInvoiceNumber.Value = My_DataRow["ID"].ToString();
                txtInvoiceNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                Set_Focus_To_Next_Control(txtInvoiceNumber);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnGroupTCD_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCD_TextChanged(sender, e);
        }

        protected void imgbtnSalesSalesPerson_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesSalesPersonCode_TextChanged(sender, e);
        }

        protected void imgbtnSalesReturnSalesPerson_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesReturnSalesPersonCode_TextChanged(sender, e);
        }

        protected void imgbtnOtherGroupTCD_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOtherGroupTCDCode_TextChanged(sender, e);
        }

        protected void imgbtnDirectSaleNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDirectSaleNumber_TextChanged(sender, e);
        }

        protected void imgbtnBankCashCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBankCashCode_TextChanged(sender, e);
        }

        protected void imgbtnPenaltySalesPersonCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPenaltySalesPersonCode_TextChanged(sender, e);
        }


        #endregion


        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["DirectSaleReturnID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn + "," + 0 + ")");
            }
            else
            {
                //lnkbtnUploadDocument.Enabled = false;
                //lnkbtnUploadDocument.Attributes.Remove("OnClick");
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
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn))
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    }
                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn))
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    }
                    Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTDirectSaleReturn);

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.

                    ViewState["SockIsManagedInSubDivision"] = false;

                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Set_Edit_Delete_Column_Receipt"] = true;
                    ViewState["Detail_Info_Changed"] = false;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["DirectSaleReturnID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["ConfirmationPostBack_OU_WH"] = false;
                    ViewState["OrganizationUnitID"] = 0;
                    ViewState["OrganizationUnitCode"] = "";
                    ViewState["OrganizationUnit"] = "";
                    ViewState["OUCalendarStartingDate"] = "";
                    ViewState["UpdateReferenceData"] = false;

                    ViewState["ProperReference_GetDetail"] = false;
                    ViewState["GetDetail"] = false;

                    ViewState["GrossAmount"] = 0;
                    ViewState["TotalItemTCDAmount"] = 0;
                    ViewState["TotalItemDiscountAmount"] = 0;
                    ViewState["TotalAmount"] = 0;
                    ViewState["NetAmount"] = 0;
                    ViewState["BalanceAmount"] = 0;

                    ViewState["WarehouseID"] = 0;
                    ViewState["WarehouseCode"] = "";
                    ViewState["Warehouse"] = "";
                    ViewState["WHCalendarStartingDate"] = "";
                    ViewState["SysConfingIsfixed"] = false;
                    Set_Default_Value_In_Controls(true);
                    Set_Validator_Error_Message();

                    ActivateRelatedButtons();
                    SetGridColumn(true);
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DirectSaleReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDirectSaleReturn, null);
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, null);

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].Visible = true;
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Remark1].Visible = true;
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = true;
                    }
                    else
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Remark1].Visible = false;
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].Visible = false;
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;
                    }

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_PriceList].HeaderStyle.Font.Italic = true;
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_GroupTCD].HeaderStyle.Font.Italic = true;

                    }
                    else
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_PriceList].HeaderStyle.Font.Italic = false;
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_GroupTCD].HeaderStyle.Font.Italic = false;
                    }

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    Set_Operation_Button();
                    Set_Voucher_Information(true);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    // Set_Focus_To_Next_Control(txtOrganizationUnitCode);

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtDirectSaleNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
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


        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out int varDirectSaleID, object sender)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Account = new WS_DentaSoft.WS_Account();

            string varTransactionnumberout = "";
            varDirectSaleID = 0;
            int varError_Number = 0;
            DateTime varInstrumentdate = Convert.ToDateTime(Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash) || (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit)) ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))));

            try
            {
                // *** Screen wise changes for parameters
                varError_Number = objWS_Account.RM_ACC_TDirectSaleReturn_Insert(
                            Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                            Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                            Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value),
                            Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
                            Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                            txtInvoiceNumber.Text.Trim(),
                            Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))),
                            txtReferenceEntryNumber.Text.Trim(),
                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                            Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value),
                            Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                            Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())),
                            Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                            Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                            Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue),
                            Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value),
                            Convert.ToInt32(hdfDirectSaleReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleReferenceID.Value),
                            Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                            txtCustomerName.Text.Trim(),
                            txtContactPerson.Text.Trim(),
                            txtContactNo.Text.Trim(),
                            Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue),
                            Convert.ToInt32(hdfSalesSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesSalesPersonID.Value),
                            Convert.ToInt32(hdfSalesReturnSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesReturnSalesPersonID.Value),
                            Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)),
                            Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text)),
                            Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text)),
                            Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                            Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemDiscountAmount.Text)),
                            Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)),
                            Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSuspenseAmount.Text)),
                            Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value),
                            Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)),
                            Convert.ToByte(cmbPenaltyType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyType.SelectedValue),
                            Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value),
                            Convert.ToDecimal(txtPenaltyAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenaltyAmount.Text)),
                            Convert.ToDateTime(dtpCreditDebitNoteDate.SelectedDate == null ? objLogin_Information.NullDate : dtpCreditDebitNoteDate.SelectedDate),
                            Convert.ToDecimal(txtCreditnoteamount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtCreditnoteamount.Text)),
                            Convert.ToInt32(cmbCreditNoteNumSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditNoteNumSystem.SelectedValue),
                            Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                            Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                            Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                            txtInstrumentNumber.Text.Trim(),
                            varInstrumentdate,
                            Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                            //Convert.ToDateTime(txtBankDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankDate.SelectedDate))),
                            Convert.ToDateTime(txtBankDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankDate.SelectedDate.ToString()))),
                            txtPayee.Text.Trim(),
                            txtRemark.Text.Trim(),
                            (bool)ViewState["AutomaticNumberingSystem"],
                            varFromAuthorized, (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet),
                            (Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet),
                            (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet).Copy(),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet).Copy()),
                            ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet)),
                            out varTransactionnumberout);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["DirectSalesReturnNo"] = varTransactionnumberout;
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);


                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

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
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Account = new WS_DentaSoft.WS_Account();
            DateTime varInstrumentdate = Convert.ToDateTime(Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash) || (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit)) ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))));

            int varError_Number = 0;
            try
            {
                varError_Number = objWS_Account.RM_ACC_TDirectSaleReturn_Update(
                            Convert.ToInt32(ViewState["DirectSaleReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]),
                            txtInvoiceNumber.Text.Trim(),
                            Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))),
                            txtReferenceEntryNumber.Text.Trim(),
                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                            Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value),
                            Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                            Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())),
                            Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                            Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                            Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue),
                            Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value),
                            Convert.ToInt32(hdfDirectSaleReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleReferenceID.Value),
                            Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                            txtCustomerName.Text.Trim(),
                            Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue),
                            txtContactPerson.Text.Trim(),
                            txtContactNo.Text.Trim(),
                            Convert.ToInt32(hdfSalesSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesSalesPersonID.Value),
                            Convert.ToInt32(hdfSalesReturnSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesReturnSalesPersonID.Value),
                            Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)),
                            Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text)),
                            Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text)),
                            Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                            Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemDiscountAmount.Text)),
                            Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)),
                            Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSuspenseAmount.Text)),
                            Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value),
                            Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)),
                            Convert.ToByte(cmbPenaltyType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyType.SelectedValue),
                            Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value),
                            Convert.ToDecimal(txtPenaltyAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPenaltyAmount.Text)),
                            Convert.ToDateTime(dtpCreditDebitNoteDate.SelectedDate == null ? objLogin_Information.NullDate : dtpCreditDebitNoteDate.SelectedDate),
                            Convert.ToDecimal(txtCreditnoteamount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtCreditnoteamount.Text)),
                            Convert.ToInt32(cmbCreditNoteNumSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditNoteNumSystem.SelectedValue),
                            Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                            Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                            Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                             txtInstrumentNumber.Text.Trim(),
                            varInstrumentdate,
                            Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                            //Convert.ToDateTime(txtBankDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankDate.Text))),
                            Convert.ToDateTime(txtBankDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankDate.SelectedDate.ToString()))),
                            txtPayee.Text.Trim(),
                            txtRemark.Text.Trim(),
                            (bool)ViewState["AutomaticNumberingSystem"],
                            (bool)ViewState["UpdateReferenceData"],
                            varFromAuthorized,
                            (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet),
                            (Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet),
                            (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet).Copy(),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet).Copy()),
                            ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet))
                        );

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        //Grid New Code
                        //$$$ If update suceesful then search for detail information again.
                        Set_Control_Value_From_DataSet((Session["RM_ACC_TDirectSalesReturn_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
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

        #region Cancel_Record

        protected void Cancel_Record(object sender)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), Convert.ToInt32(ViewState["DirectSaleReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled));
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        #endregion

        #region Reverse_Record

        protected void Reverse_Record(object sender)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string varOutputReversalTransactionNumber = "";
            int varError_Number = 0;

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, (short)BL_Common.Common.Enum_SoftwareSubComponent.OU_DirectSaleReturn_Reversal, 0, Convert.ToInt32(ViewState["DirectSaleReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet)));
            }
            else
            {
                varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, (short)BL_Common.Common.Enum_SoftwareSubComponent.WH_DirectSaleReturn_Reversal, 0, Convert.ToInt32(ViewState["DirectSaleReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] as DataSet)));
            }

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                txtReversalNumber.Text = varOutputReversalTransactionNumber;
                Set_Operation_Button();
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
            {
                ajxmngr.Alert(lblInvoiceNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
            }
            //else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
            //{
            //    ajxmngr.Alert(lblReversalDate.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
            //}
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
            switch (Convert.ToByte(cmbInvoice.SelectedValue))
            {
                case (byte)BL_Common.Common.Enum_Auto_MM_ReportType.Standard:
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TDirect_sale_return.rpt"));
                        if (objWS_Report.Direct_Sale_Return(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["DirectSaleReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectSaleReturnID"].ToString()), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()), (Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            return;
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_Auto_MM_ReportType.Sales_Return_Invoice:
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TDirectSaleReturn_Invoice.rpt"));
                        if (objWS_Report.Direct_Sale_Return_Invoice(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["DirectSaleReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectSaleReturnID"].ToString()), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()), (Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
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
            //Grid New Code
            if (Page.IsValid)
            {
                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0 && Convert.ToDecimal(ViewState["GrossAmount"]) != 0)
                {
                    if (Session["DirectSaleReturn_Invoice_TCD_DataSet"] == null || (Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                    {
                        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    }
                    btnCalculateTCD_Click(sender, e);
                }
                else
                {
                    txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["GrossAmount"].ToString());
                    txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["GrossAmount"].ToString());
                    txtTotalItemTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["TotalItemTCDAmount"].ToString());
                    txtTotalItemDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["TotalItemDiscountAmount"].ToString());
                    txtTCDAmount.Text = "";
                    txtAdjustmentAmount.Text = "";
                    txtDiscountAmount.Text = "";
                    txtSuspenseAmount.Text = "";
                    Session["DirectSaleReturn_Invoice_TCD_DataSet"] = null;
                }

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varDirectSaleID = 0;
                    int varError_Number = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(false, sender);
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
                                    varError_Number = Insert_Record(false, out varDirectSaleID, sender);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                Update_Record(true, sender);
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
                                Cancel_Record(sender);
                            }
                            break;
                    }
                }
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0 && Convert.ToDecimal(ViewState["GrossAmount"]) != 0)
                {
                    if (Session["DirectSaleReturn_Invoice_TCD_DataSet"] == null || (Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                    {
                        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    }
                    btnCalculateTCD_Click(sender, e);
                }
                else
                {
                    txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["GrossAmount"].ToString());
                    txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["GrossAmount"].ToString());
                    txtTotalItemTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["TotalItemTCDAmount"].ToString());
                    txtTotalItemDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["TotalItemDiscountAmount"].ToString());
                    txtTCDAmount.Text = "";
                    txtAdjustmentAmount.Text = "";
                    txtDiscountAmount.Text = "";
                    txtSuspenseAmount.Text = "";
                    Session["DirectSaleReturn_Invoice_TCD_DataSet"] = null;
                }

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varDirectSaleID = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true, sender);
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
                                varError_Number = Insert_Record(true, out varDirectSaleID, sender);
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
        }

        protected void cmbPenaltyType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetPenaltyTypeControl(true);
        }
        private void SetPenaltyTypeControl(bool varSetFocus)
        {
            if (Convert.ToByte(cmbPenaltyType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_SD_Penaltytype.Sales_Person))
            {
                if (Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value) == 0 && Convert.ToInt32(hdfSalesReturnSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesReturnSalesPersonID.Value) != 0)
                {
                    hdfPenaltySalesPersonID.Value = hdfSalesReturnSalesPersonID.Value;
                    txtPenaltySalesPersonCode.Text = txtSalesReturnSalesPersonCode.Text;
                    txtPenaltySalesPerson.Text = txtSalesReturnSalesPerson.Text;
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

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Account = new WS_DentaSoft.WS_Account();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.RM_ACC_TDirectSaleReturn_Search(Convert.ToInt16(Request.QueryString["SSCID"]), 0, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                        0, 0, 0, 0,
                        txtInvoiceNumber.Text.Trim(),
                        objLogin_Information.NullDate,
                        "", objLogin_Information.NullDate,
                        txtReversalNumber.Text, objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, "", "", "", 0, 0, 0, 0,
                        objLogin_Information.NullDate, 0, 0, 0, 0,
                        "", objLogin_Information.NullDate, 0, objLogin_Information.NullDate,
                        "", "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.RM_ACC_TDirectSaleReturn_Search(Convert.ToInt16(Request.QueryString["SSCID"]),
                            Convert.ToInt32(ViewState["DirectSaleReturnID"]),
                            Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                            Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                            Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value),
                            Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
                            Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                            txtInvoiceNumber.Text.Trim(),
                            Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))),
                            txtReferenceEntryNumber.Text.Trim(),
                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                            txtReversalNumber.Text, Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                            Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value),
                            Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                            Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                            Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                            Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue),
                            Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value),
                            Convert.ToInt32(hdfDirectSaleReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleReferenceID.Value),
                            Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                            txtCustomerName.Text.Trim(),
                            txtContactPerson.Text.Trim(),
                            txtContactNo.Text.Trim(),
                            Convert.ToInt32(hdfSalesSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesSalesPersonID.Value),
                            Convert.ToInt32(hdfSalesReturnSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesReturnSalesPersonID.Value),
                            Convert.ToByte(cmbPenaltyType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyType.SelectedValue),
                            Convert.ToInt32(hdfPenaltySalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenaltySalesPersonID.Value),
                            Convert.ToDateTime(dtpCreditDebitNoteDate.SelectedDate == null ? objLogin_Information.NullDate : dtpCreditDebitNoteDate.SelectedDate),
                            Convert.ToInt32(cmbCreditNoteNumSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditNoteNumSystem.SelectedValue),
                            Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                            Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                            Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                             txtInstrumentNumber.Text.Trim(),
                            Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInstrumentDate.SelectedDate.ToString())),
                            Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                            Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInstrumentDate.SelectedDate.ToString())),
                            txtPayee.Text.Trim(),
                            txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(),
                            out Sql_MyDataSet,
                        out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["RM_ACC_TDirectSalesReturn_DataSet"] = Sql_MyDataSet;
                    Session["RM_ACC_TDirectSalesReturn_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["RM_ACC_TDirectSalesReturn_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["RM_ACC_TDirectSalesReturn_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            if (hdfDirectSaleID.Value != "" && hdfDirectSaleID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                DataRow My_DataRow;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, txtDirectSaleNumber.Text.Trim(), false, true, txtDirectSaleNumber.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfDirectSaleID.Value), Convert.ToInt32(hdfDirectSaleReferenceID.Value), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtDirectSaleNumber.Text, BL_Common.Common.Enum_SituationID.Two, 0, 0);
                ViewState["ProperReference_GetDetail"] = true;
                ViewState["GetDetail"] = true;

                cmbCustomerType.SelectedValue = My_DataRow["OnetimeRegularID"].ToString();
                hdfCustomerID.Value = My_DataRow["CustomerID"].ToString();
                txtCustomerCode.Text = My_DataRow["CustomerCode"].ToString();
                txtCustomerDescription.Text = My_DataRow["Customer"].ToString();
                hdfCustomerBranchID.Value = My_DataRow["CustomerBranchID"].ToString();
                txtCustomerBranch.Text = My_DataRow["CustomerBranchCode"].ToString();
                txtCustomerBranchDescription.Text = My_DataRow["CustomerBranch"].ToString();
                txtCustomerName.Text = My_DataRow["CustomerName"].ToString();
                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["ExchangeRate"].ToString());


                hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
                cmbRoundingOffTo.SelectedValue = My_DataRow["RoundTypeID"].ToString();

                hdfSalesSalesPersonID.Value = My_DataRow["SalesPersonEmployeeID"].ToString();
                txtSalesSalesPersonCode.Text = My_DataRow["SalesPersonEmployeeCode"].ToString();
                txtSalesSalesPerson.Text = My_DataRow["SalesPersonEmployee"].ToString();

                hdfSalesReturnSalesPersonID.Value = My_DataRow["SalesPersonEmployeeID"].ToString();
                txtSalesReturnSalesPersonCode.Text = My_DataRow["SalesPersonEmployeeCode"].ToString();
                txtSalesReturnSalesPerson.Text = My_DataRow["SalesPersonEmployee"].ToString();

                hdfSaleTypeID.Value = My_DataRow["SalesTypeID"].ToString();
                txtSaleTypeCode.Text = My_DataRow["SalesTypeCode"].ToString();
                txtSaleTypeDescription.Text = My_DataRow["SalesType"].ToString();

                hdfCostAsBenchMark.Value = My_DataRow["CostAsBenchMark"].ToString();
                hdfPriceListAsBenchMark.Value = My_DataRow["PriceListAsBenchMark"].ToString();
                hdfParentPricelistID.Value = My_DataRow["ParentPriceListID"].ToString();
                hdfPriceListID.Value = My_DataRow["PriceListID"].ToString();

                ChangeCustomerType();
                Set_Customer_And_Branch_Readonly(false);
                DisableRefControls();
                Set_Penalty_RefdocWise();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DirectSaleReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

            }
        }

        protected void Set_Penalty_RefdocWise()
        {

            cmbPenaltyType.Enabled = true;
            cmbPenaltyType.SelectedValue = "";
            txtPenaltyAmount.Text = "";
            hdfPenaltySalesPersonID.Value = "";
            txtPenaltySalesPersonCode.Text = "";
            txtPenaltySalesPerson.Text = "";
            imgbtnPenaltySalesPersonCode.Enabled = false;
            txtPenaltySalesPersonCode.ReadOnly = true;
        }


        private void DisableRefControls()
        {
            if (Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value) != 0)
            {
                SetGridColumn(false);
                cmbCurrency.Enabled = false;
                txtExchangeRate.ReadOnly = true;
                txtSaleTypeCode.ReadOnly = true;
                imgbtnSaleTypeCode.Enabled = false;

                txtSalesSalesPersonCode.ReadOnly = true;
                imgbtnSalesSalesPerson.Enabled = false;

                //lblSalesSalesPersonID.Font.Bold = true;
                //rqfvSalesSalesPerson.Enabled = true;
            }
            else
            {
                cmbCurrency.Enabled = true;
                txtExchangeRate.ReadOnly = false;
                txtSaleTypeCode.ReadOnly = false;
                imgbtnSaleTypeCode.Enabled = true;

                txtSalesSalesPersonCode.ReadOnly = false;
                imgbtnSalesSalesPerson.Enabled = true;

                lblSalesSalesPersonID.Font.Bold = false;
                rqfvSalesSalesPerson.Enabled = false;

                SetGridColumn(true);
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet((Session["RM_ACC_TDirectSalesReturn_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);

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

                Set_Control_Value_From_DataSet((Session["RM_ACC_TDirectSalesReturn_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["RM_ACC_TDirectSalesReturn_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturn].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                    Set_Control_Value_From_DataSet((Session["RM_ACC_TDirectSalesReturn_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);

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

        protected void btnDeleteAll_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDetailDataset = new DataSet();
            Sql_MyDetailDataset = Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet;

            for (int i = 0; i < Sql_MyDetailDataset.Tables[0].Rows.Count; i++)
            {
                Sql_MyDetailDataset.Tables[0].Rows[i]["Delete"] = true;
            }
            Session["RM_ACC_TDirectSalesReturnDetail"] = Sql_MyDetailDataset;
            BL_Common.Grid_Common_Function.Set_Serial_Number((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0], pconst_grdDirectSaleReturn_Edit, pconst_grdDirectSaleReturn_Delete, pconst_grdDirectSaleReturn_SerialNo);
            ViewState["Set_Edit_Delete_Column"] = true;
            grdDirectSaleReturn.Rebind();
            PnlUnDeleteAll.Visible = true;
            PnlDeleteAll.Visible = false;
            btnUnDeleteAll.Enabled = true;

        }
        protected void btnUnDeleteAll_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDetailDataset = new DataSet();
            Sql_MyDetailDataset = Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet;

            for (int i = 0; i < Sql_MyDetailDataset.Tables[0].Rows.Count; i++)
            {
                Sql_MyDetailDataset.Tables[0].Rows[i]["Delete"] = false;
            }
            Session["RM_ACC_TDirectSalesReturnDetail"] = Sql_MyDetailDataset;
            ViewState["Set_Edit_Delete_Column"] = true;
            BL_Common.Grid_Common_Function.Set_Serial_Number((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0], pconst_grdDirectSaleReturn_Edit, pconst_grdDirectSaleReturn_Delete, pconst_grdDirectSaleReturn_SerialNo);
            grdDirectSaleReturn.Rebind();
            PnlUnDeleteAll.Visible = false;
            PnlDeleteAll.Visible = true;
            btnDeleteAll.Enabled = true;
        }

        //protected void CalculateAmount(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
        //    RadNumericTextBox txtQuantity = varGridEditableItem[pconst_grdDirectSaleReturn_ReturnUnits].Controls[0] as TextBox;
        //    RadNumericTextBox txtRate = varGridEditableItem[pconst_grdDirectSaleReturn_Rate].Controls[0] as TextBox;
        //    RadNumericTextBox txtAmount = varGridEditableItem[pconst_grdDirectSaleReturn_Amount].Controls[0] as RadNumericTextBox;

        //    txtAmount.Text = (Convert.ToDecimal(txtQuantity.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtQuantity.Text.Trim()) * Convert.ToDecimal(txtRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRate.Text.Trim())) + "";
        //}

        #region  Grid DirectSale

        protected void grdDirectSaleReturn_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdDirectSaleReturn.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdDirectSaleReturn, (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail], pconst_grdDirectSaleReturn_Edit, pconst_grdDirectSaleReturn_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet);
            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < grdDirectSaleReturn.Items.Count; i++)
                {
                    if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDirectSaleReturn_PenaltyAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDirectSaleReturn_PenaltyAmount]) > 0)
                    {
                        grdDirectSaleReturn.Items[i][pconst_grdDirectSaleReturn_PenaltyAmount].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        grdDirectSaleReturn.Items[i][pconst_grdDirectSaleReturn_PenaltyAmount].ForeColor = System.Drawing.Color.White;
                    }
                }
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdDirectSaleReturn,
              pconst_grdDirectSaleReturn_ReturnUnits,
              grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_AdhocRate].UniqueName,
              grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_NetSaleRate].UniqueName,
              pconst_grdDirectSaleReturn_Rate,
              pconst_grdDirectSaleReturn_CompareRate,
              pconst_grdDirectSaleReturn_PenaltyAmount,
              pconst_grdDirectSaleReturn_Amount,
              pconst_grdDirectSaleReturn_CreationDate,
              pconst_grdDirectSaleReturn_ModificationDate);
        }

        //Grid New Code
        //$$$ Rebinds the grid. And sets a falag to true so that the readonly or any previously deleted row information user gets as it is.

        //Grid New Code
        protected void grdDirectSaleReturn_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDirectSaleReturn.DataSource = (DataSet)Session["RM_ACC_TDirectSalesReturnDetail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdDirectSaleReturn_ItemDataBound(object sender, GridItemEventArgs e)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDirectSaleReturn, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDirectSaleReturn, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                int varModuleDetailID;
                GridEditableItem item = (GridEditableItem)e.Item;

                GridColumnChange();

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, (item[pconst_grdDirectSaleReturn_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdDirectSaleReturn_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdDirectSaleReturn_Rate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdDirectSaleReturn_PenaltyAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_NetSaleRate].UniqueName, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);

                (item[pconst_grdDirectSaleReturn_CompareRate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdDirectSaleReturn_PenaltyAmount].Controls[0] as TextBox).Enabled = false;

                if (grdDirectSaleReturn.MasterTableView.IsItemInserted == true)
                {
                    if (((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ItemNatureID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ItemNatureID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype); ;

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox);
                    }

                    if (hdfPricelist.Value != "" && hdfPricelist.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPricelist.Value;
                        ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox).Text = txtPricelist.Text;
                        ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).Text = txtPricelistDesc.Text;
                    }

                }

                if (Convert.ToInt32((item[pconst_grdDirectSaleReturn_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdDirectSaleReturn_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text) == 0)
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    DataSet Sql_MyDataSet = new DataSet();
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                    SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn_Reason, "", false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out SQL_MyDataAdapter, out Sql_MyDataSet);

                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        (item[pconst_grdDirectSaleReturn_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[0]["UserDefineTypeID"].ToString();
                        (item[pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[0]["Code"].ToString();
                        (item[pconst_grdDirectSaleReturn_ReasonUserDefineType].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[0]["Description"].ToString();
                    }
                    else
                    {
                        (item[pconst_grdDirectSaleReturn_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = "";
                        (item[pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode].Controls[0] as TextBox).Text = "";
                        (item[pconst_grdDirectSaleReturn_ReasonUserDefineType].Controls[0] as TextBox).Text = "";
                    }
                }
                if (Convert.ToByte((item[pconst_grdDirectSaleReturn_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_ItemID].UniqueName.Contains("#")) == false)
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_ItemID].UniqueName = pconst_grdDirectSaleReturn_ItemID;
                    }

                    if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName.Contains("#")))
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName = grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName.Remove(grdDirectSaleReturn.MasterTableView.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName.IndexOf("#"));
                    }
                    if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].UniqueName.Contains("#")))
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].UniqueName = pconst_grdDirectSaleReturn_Item1;
                    }

                    if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockStatusID].UniqueName.Contains("#")) == false)
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockStatusID].UniqueName = pconst_grdDirectSaleReturn_StockStatusID;
                    }

                    if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockTypeID].UniqueName.Contains("#")) == false)
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockTypeID].UniqueName = pconst_grdDirectSaleReturn_StockTypeID;
                    }

                    if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID].UniqueName.Contains("#")) == false)
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID].UniqueName = pconst_grdDirectSaleReturn_StockSubTypeID;
                    }

                    (item[pconst_grdDirectSaleReturn_Item.Remove(pconst_grdDirectSaleReturn_Item.IndexOf("#"))].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdDirectSaleReturn_Item.Remove(pconst_grdDirectSaleReturn_Item.IndexOf("#"))].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    if ((item[pconst_grdDirectSaleReturn_StockTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        (item[pconst_grdDirectSaleReturn_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                        (item[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox).Items.Clear();
                        BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping, (byte)objLogin_Information.LoginLanguageID, Convert.ToByte((item[pconst_grdDirectSaleReturn_StockTypeID].Controls[0] as RadComboBox).SelectedValue), false, true);
                        (item[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox).DataSource = dsStockSubType;
                        (item[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox).DataBind();

                        (item[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                    }
                    if ((item[pconst_grdDirectSaleReturn_StockStatusID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdDirectSaleReturn_StockStatusID].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        (item[pconst_grdDirectSaleReturn_StockStatusID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                    }

                    if (grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_AdhocRate].UniqueName.Contains("#"))
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_AdhocRate].UniqueName = pconst_grdDirectSaleReturn_AdhocRate;
                    }
                    (item[grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_AdhocRate].UniqueName].Controls[0] as TextBox).Enabled = false;

                }
                else if (Convert.ToByte((item[pconst_grdDirectSaleReturn_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                {
                    if (grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_ItemID].UniqueName.Contains("#"))
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_ItemID].UniqueName = grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_ItemID].UniqueName.Remove(grdDirectSaleReturn.MasterTableView.Columns[pconst_grdDirectSaleReturn_ColIndex_ItemID].UniqueName.IndexOf("#"));
                    }
                    if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName.Contains("#")) == false)
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName = pconst_grdDirectSaleReturn_Item;
                    }

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].UniqueName.Contains("#")) == false)
                        {
                            grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].UniqueName = pconst_grdDirectSaleReturn_Item1Comp;
                        }
                    }
                    else
                    {
                        if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].UniqueName.Contains("#")) == true)
                        {
                            grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].UniqueName = pconst_grdDirectSaleReturn_Item1;
                        }
                    }

                    if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockStatusID].UniqueName.Contains("#")))
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockStatusID].UniqueName = grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockStatusID].UniqueName.Remove(grdDirectSaleReturn.MasterTableView.Columns[pconst_grdDirectSaleReturn_ColIndex_StockStatusID].UniqueName.IndexOf("#"));
                    }

                    if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockTypeID].UniqueName.Contains("#")))
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockTypeID].UniqueName = grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockTypeID].UniqueName.Remove(grdDirectSaleReturn.MasterTableView.Columns[pconst_grdDirectSaleReturn_ColIndex_StockTypeID].UniqueName.IndexOf("#"));
                    }

                    if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID].UniqueName.Contains("#")))
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID].UniqueName = grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID].UniqueName.Remove(grdDirectSaleReturn.MasterTableView.Columns[pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID].UniqueName.IndexOf("#"));
                    }

                    (item[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (item[pconst_grdDirectSaleReturn_Item].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdDirectSaleReturn_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    (item[pconst_grdDirectSaleReturn_StockTypeID.Remove(pconst_grdDirectSaleReturn_StockTypeID.IndexOf("#"))].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (item[pconst_grdDirectSaleReturn_StockSubTypeID.Remove(pconst_grdDirectSaleReturn_StockSubTypeID.IndexOf("#"))].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (item[pconst_grdDirectSaleReturn_StockStatusID.Remove(pconst_grdDirectSaleReturn_StockStatusID.IndexOf("#"))].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                    if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_AdhocRate].UniqueName.Contains("#")) == false)
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_AdhocRate].UniqueName = pconst_grdDirectSaleReturn_AdhocRateComp;
                    }
                    (item[pconst_grdDirectSaleReturn_AdhocRateComp].Controls[0] as TextBox).Enabled = true;
                }
                else
                {
                    (item[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName.Contains("#")) == false)
                    {
                        (item[pconst_grdDirectSaleReturn_Item.Remove(pconst_grdDirectSaleReturn_Item.IndexOf("#"))].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdDirectSaleReturn_Item.Remove(pconst_grdDirectSaleReturn_Item.IndexOf("#"))].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    }
                    else
                    {
                        (item[pconst_grdDirectSaleReturn_Item].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdDirectSaleReturn_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }
                }

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdDirectSaleReturn_GroupTCD].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdDirectSaleReturn_GroupTCD].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (item[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                else
                {
                    (item[pconst_grdDirectSaleReturn_GroupTCD].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdDirectSaleReturn_GroupTCD].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    (item[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }

                (item[pconst_grdDirectSaleReturn_Amount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdDirectSaleReturn_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdDirectSaleReturn, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox), (item[pconst_grdDirectSaleReturn_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdDirectSaleReturn, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox), (item[pconst_grdDirectSaleReturn_Remark].Controls[0] as TextBox));
                }

                varModuleDetailID = Convert.ToInt32((item[pconst_grdDirectSaleReturn_DirectSaleReturnDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdDirectSaleReturn_DirectSaleReturnDetailID].Controls[0] as RadNumericTextBox).Text);

                if (Convert.ToInt32(varModuleDetailID) != 0)
                {
                    ViewState["grdDirectSaleReturn_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }
                else
                {
                    ViewState["grdDirectSaleReturn_ItemsCount"] = grdDirectSaleReturn.Items.Count;
                }
                //imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdDirectSaleReturn_ItemsCount"].ToString() + ", false, 0)");
                //imgbtnLanguage.Attributes.Add("onkeydown", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdDirectSaleReturn_ItemsCount"].ToString() + ", false, 0)");

                if (Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value) != 0 && Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == true)
                {
                    (item[pconst_grdDirectSaleReturn_ItemNatureID].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    (item[grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdDirectSaleReturn_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdDirectSaleReturn_UOM].Controls[0] as TextBox).ReadOnly = true;
                    (item[grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    (item[grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    (item[grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    (item[grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_AdhocRate].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    DataSet Sql_MyDataSet = new DataSet();
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                    SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn_Reason, "", false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out SQL_MyDataAdapter, out Sql_MyDataSet);

                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        (item[pconst_grdDirectSaleReturn_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[0]["UserDefineTypeID"].ToString();
                        (item[pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[0]["Code"].ToString();
                        (item[pconst_grdDirectSaleReturn_ReasonUserDefineType].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[0]["Description"].ToString();
                    }
                    else
                    {
                        (item[pconst_grdDirectSaleReturn_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = "";
                        (item[pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode].Controls[0] as TextBox).Text = "";
                        (item[pconst_grdDirectSaleReturn_ReasonUserDefineType].Controls[0] as TextBox).Text = "";
                    }

                    //(item[pconst_grdDirectSaleReturn_ReturnUnits].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).ReadOnly = true;
                    //(item[grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_AdhocRate].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdDirectSaleReturn_Rate].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdDirectSaleReturn_CompareRate].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdDirectSaleReturn_PenaltyAmount].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdDirectSaleReturn_Amount].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdDirectSaleReturn_GroupTCDCode].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdDirectSaleReturn_GroupTCD].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdDirectSaleReturn_Cost].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    //(item[pconst_grdDirectSaleReturn_StorageLocationCode].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdDirectSaleReturn_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdDirectSaleReturn_StorageSectionCode].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdDirectSaleReturn_StorageSection].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdDirectSaleReturn_StorageBinCode].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdDirectSaleReturn_StorageBin].Controls[0] as TextBox).ReadOnly = true;
                }

                if (Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value) != 0 && Convert.ToDecimal((item[pconst_grdDirectSaleReturn_Rate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdDirectSaleReturn_Rate].Controls[0] as TextBox).Text)) == 0)
                {
                    (item[pconst_grdDirectSaleReturn_Rate].Controls[0] as TextBox).Enabled = false;
                }

                (item[pconst_grdDirectSaleReturn_PenaltyAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdDirectSaleReturn_PenaltyAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdDirectSaleReturn_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdDirectSaleReturn_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdDirectSaleReturn_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdDirectSaleReturn_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdDirectSaleReturn,
               pconst_grdDirectSaleReturn_ReturnUnits,
               grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_AdhocRate].UniqueName,
               grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_NetSaleRate].UniqueName,
               pconst_grdDirectSaleReturn_Rate,
               pconst_grdDirectSaleReturn_CompareRate,
               pconst_grdDirectSaleReturn_PenaltyAmount,
               pconst_grdDirectSaleReturn_Amount,
               pconst_grdDirectSaleReturn_CreationDate,
               pconst_grdDirectSaleReturn_ModificationDate);
            }
            //if (e.Item is GridCommandItem)
            //{
            //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);  
            //       hdfFixedColumnText1.Value = pconst_grdDirectSaleReturn_ItemCode + "," + pconst_grdDirectSaleReturn_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //}
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdDirectSaleReturn_ItemCreated(object sender, GridItemEventArgs e)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdDirectSaleReturn_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;


                ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDirectSaleReturn.ID);

                ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ItemNatureID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ItemNatureID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbItemNature_SelectedIndexChanged);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDirectSaleReturn.ID);

                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPricelistgrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_PriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDirectSaleReturn.ID);

                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_GroupTCDCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_GroupTCDCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGroupTCDgrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_GroupTCDCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_GroupTCDCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDirectSaleReturn.ID);

                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageLocationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_StorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDirectSaleReturn.ID);

                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageSectionCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageSectionCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageSection_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageSectionCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_StorageSectionCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDirectSaleReturn.ID);


                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageBinCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageBinCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageBin_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageBinCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_StorageBinCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDirectSaleReturn.ID);

                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtReasonType_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDirectSaleReturn.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDirectSaleReturn.ID);

                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).TextChanged += new EventHandler(txtPricelistgrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_PriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDirectSaleReturn.ID);

                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_GroupTCD].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_GroupTCD].Controls[0] as TextBox).TextChanged += new EventHandler(txtGroupTCDgrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_GroupTCD].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_GroupTCDCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDirectSaleReturn.ID);

                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageLocation].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageLocation].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageLocation].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_StorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDirectSaleReturn.ID);

                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageSection].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageSection].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageSection_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageSection].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_StorageSectionCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDirectSaleReturn.ID);

                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageBin].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageBin].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageBin_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageBin].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_StorageBinCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDirectSaleReturn.ID);

                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReasonUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReasonUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtReasonType_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReasonUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_ReasonUserDefineType.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDirectSaleReturn.ID);

                }
                if (Convert.ToByte((item[pconst_grdDirectSaleReturn_ItemNatureID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdDirectSaleReturn_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StockTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StockTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockType_SelectedIndexChanged);

                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StockStatusID].Controls[0] as RadComboBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StockStatusID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockStatus_SelectedIndexChanged);

                }
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReturnUnits].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_Rate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdDirectSaleReturn_Amount].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdDirectSaleReturn, grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_AdhocRate].UniqueName, pconst_grdDirectSaleReturn_CompareRate, grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_NetSaleRate].UniqueName);
            }
        }

        //Grid New Code
        protected void grdDirectSaleReturn_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";

            if (BL_Common.Form_Common_Method.Check_For_Grid_Operation_AllowedOrNot(e, Convert.ToByte(ViewState["StatusID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StatusID"].ToString()), ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                e.Canceled = true;
                return;
            }
            if (Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value) != 0)
            {
                if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                {
                    //*** Common Message Will come 
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                    return;
                }
            }

            if (hdfCompanyID.Value == "" || hdfCompanyID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                e.Canceled = true;
                return;
            }

            if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            {
                if ((hdfOrganizationUnitID.Value == "" || hdfOrganizationUnitID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfWarehouseID.Value == "" || hdfWarehouseID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    e.Canceled = true;
                    return;
                }
            }

            if (Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value) == 0)
            {
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                e.Canceled = true;
                return;
            }

            if (Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value) == 0)
            {
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                e.Canceled = true;
                return;
            }

            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0], pconst_grdDirectSaleReturn_Edit, pconst_grdDirectSaleReturn_Delete, pconst_grdDirectSaleReturn_SerialNo);
                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["RM_ACC_TDirectSalesReturnDetail"] = null;
                Session["RM_ACC_TDirectSalesReturnDetail"] = (Session["RM_ACC_TDirectSalesReturnDetail_Original"] as DataSet).Copy();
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
                    if (Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value) != 0)
                    {
                        ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SeventyTwo]["Description"].ToString());
                        e.Canceled = true;
                    }
                    else
                    {
                        if (grdDirectSaleReturn.EditItems.Count != 0 || grdDirectSaleReturn.MasterTableView.IsItemInserted == true)
                        {
                            e.Canceled = true;
                        }
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["RM_ACC_TDirectSalesReturnDetail"];
                Session["RM_ACC_TDirectSalesReturnDetail"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void grdDirectSaleReturn_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalNetAmount = 0;
            double varItemWiseTotalTCDAmount = 0;
            double varItemwiseTotalDiscountAmount = 0;
            double varTotalCreditAmount = 0;
            if ((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdDirectSaleReturn_Delete]) == false)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDouble(row[pconst_grdDirectSaleReturn_Amount]);
                        varItemWiseTotalTCDAmount = varItemWiseTotalTCDAmount + Convert.ToDouble(row[pconst_grdDirectSaleReturn_ItemTCDAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdDirectSaleReturn_ItemTCDAmount]);
                        varItemwiseTotalDiscountAmount = varItemwiseTotalDiscountAmount + Convert.ToDouble(row[pconst_grdDirectSaleReturn_ItemDiscountAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdDirectSaleReturn_ItemDiscountAmount]);

                        if (Convert.ToByte(row[pconst_grdDirectSaleReturn_ReplacementModeID.Remove(pconst_grdDirectSaleReturn_ReplacementModeID.IndexOf("#"))]) == Convert.ToByte(BL_Common.Common.Enum_Auto_sd_replacementmode.Credit_Note))
                        {
                            varTotalCreditAmount = varTotalCreditAmount + Convert.ToDouble(row[pconst_grdDirectSaleReturn_Amount]);
                            ViewState["TotalCreditAmount"] = varTotalCreditAmount;
                        }
                    }
                }

                if (e.Column.UniqueName == pconst_grdDirectSaleReturn_Amount)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalNetAmount.ToString());
                    ViewState["GrossAmount"] = varTotalNetAmount.ToString();

                    if (hdfOtherGroupTCDID.Value != "" && hdfOtherGroupTCDID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        lnkbtnOtherTCD.Enabled = true;
                        lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + "," + Convert.ToInt32(ViewState["DirectSaleReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpInvoiceDate.SelectedDate.ToString() + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");
                    }
                    else
                    {
                        lnkbtnOtherTCD.Enabled = false;
                        lnkbtnOtherTCD.Attributes.Remove("onclick");
                    }

                }
                if (e.Column.UniqueName == pconst_grdDirectSaleReturn_ItemTCDAmount)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varItemWiseTotalTCDAmount.ToString());
                    ViewState["TotalItemTCDAmount"] = varItemWiseTotalTCDAmount.ToString();
                }
                if (e.Column.UniqueName == pconst_grdDirectSaleReturn_ItemDiscountAmount)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varItemwiseTotalDiscountAmount.ToString());
                    ViewState["TotalItemDiscountAmount"] = varItemWiseTotalTCDAmount.ToString();
                }
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["RM_ACC_TDirectSalesReturnDetail"];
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
                            ViewState["Detail_Info_Changed"] = true;
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdDirectSaleReturn_Delete] = false;
                                DataSet_Row[pconst_grdDirectSaleReturn_DirectSaleReturnDetailID] = 0;
                                //DataSet_Row[pconst_grdDirectSaleReturn_ActualRate] = grdDirectSaleReturn.Items[e.Item.ItemIndex][pconst_grdDirectSaleReturn_ActualRate].ToString();

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["RM_ACC_TDirectSalesReturnDetail"] = SQL_MyDataSet_Detail_Information;
                                grdDirectSaleReturn.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdDirectSaleReturn_Edit] = true;
                                Session["RM_ACC_TDirectSalesReturnDetail"] = SQL_MyDataSet_Detail_Information;
                            }
                            if (Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value) == 0 && Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                            {
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdDirectSaleReturn.Items.Count + " );", true);
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["RM_ACC_TDirectSalesReturnDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdDirectSaleReturn_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdDirectSaleReturn_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdDirectSaleReturn_Delete].ToString()));
                    Session["RM_ACC_TDirectSalesReturnDetail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }


        #region Display_Message_For_Compulsary_Column

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (varColumnUniqueName == pconst_grdDirectSaleReturn_ItemNatureID)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_ItemNatureID, false);
                }

                if (varColumnUniqueName == pconst_grdDirectSaleReturn_ItemID)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_ItemCode, false);
                }

                if (varColumnUniqueName == pconst_grdDirectSaleReturn_Item)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_Item, false);
                }
                if (varColumnUniqueName == pconst_grdDirectSaleReturn_Item1)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].UniqueName, false);
                }

                if (varColumnUniqueName == pconst_grdDirectSaleReturn_UOMID)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_UOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_UOM, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdDirectSaleReturn_ReturnUnits)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_ReturnUnits, false);
                }
                if (varColumnUniqueName == pconst_grdDirectSaleReturn_NetSaleRateComp)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SeventySeven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_NetSaleRateComp, false);
                }
                if (varColumnUniqueName == pconst_grdDirectSaleReturn_Rate)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_Rate, false);
                }

                if (varColumnUniqueName == pconst_grdDirectSaleReturn_StockTypeID)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_StockTypeID, false);
                }

                if (varColumnUniqueName == pconst_grdDirectSaleReturn_StockSubTypeID)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_StockSubTypeID, false);
                }

                if (varColumnUniqueName == pconst_grdDirectSaleReturn_StockStatusID)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_StockStatusID, false);
                }

                if (varColumnUniqueName == pconst_grdDirectSaleReturn_StorageLocationID)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_StorageLocationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_StorageLocation, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdDirectSaleReturn_StorageSectionIDComp)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_StorageSectionCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_StorageSection, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdDirectSaleReturn_StorageBinIDComp)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_StorageBinCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_StorageBin, false);
                    }
                }

                //if (varColumnUniqueName == pconst_grdDirectSaleReturn_ReasonUserDefineTypeID)
                //{
                //    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyNine]["Description"].ToString());
                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode, false);
                //    }
                //    else
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_ReasonUserDefineType, false);
                //    }
                //}

                if (varColumnUniqueName == pconst_grdDirectSaleReturn_AdhocRateComp)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SeventyOne]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, varItemIndex, pconst_grdDirectSaleReturn_AdhocRateComp, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDirectSaleReturn);
            }
        }
        #endregion

        #endregion

        #region Text Change

        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            statusChanged();
            btnLanguage.Attributes.Remove("onclick");
            btnLanguage_Top.Attributes.Remove("onclick");

            Set_Focus_To_Next_Control(cmbStatus);
        }

        private void statusChanged()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                {
                    pnlReversalInfo.Enabled = true;
                    lblReversalDate.Font.Bold = true;
                    rqfvReversalDate.Enabled = true;
                }
                else
                {
                    pnlReversalInfo.Enabled = false;
                    lblReversalDate.Font.Bold = false;
                    rqfvReversalDate.Enabled = false;

                    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)))
                    {
                        btnGetDetail.Enabled = false;
                    }
                    else
                    {
                        btnGetDetail.Enabled = true;
                    }
                }
            }
            else
            {
                pnlReversalInfo.Enabled = true;
                lblReversalDate.Font.Bold = false;
                rqfvReversalDate.Enabled = false;
            }
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            currencyChange();
            Set_Focus_To_Next_Control(sender as Control);

            hdfBankID.Value = "";
            hdfCashID.Value = "";
            txtBankCashCode.Text = "";
            txtBankCashDescription.Text = "";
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

        protected void cmbRoundingOffTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Decimal varRoundingValue = BL_Common.Form_Common_Method.Get_RoundingValue(Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue), Convert.ToDecimal(ViewState["NetAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ViewState["NetAmount"].ToString())));
            txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varRoundingValue.ToString());
            txtAdjustmentAmount.Text = Convert.ToString(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)) - Convert.ToDecimal(ViewState["NetAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ViewState["NetAmount"].ToString())));
        }
        protected void txtSalesOrganizationCode_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
            {

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrganizationCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtSalesOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

                hdfSalesOrganizationID.Value = My_DataRow["ID"].ToString();
                txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSalesOrganization.Text = My_DataRow["Description"].ToString();

                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                Set_Focus_To_Next_Control(sender as Control);

                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }

        }

        protected void txtDistributionChannelCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            if (Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value) != 0)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDistributionChannelCode.ID, out My_DataRow, txtDistributionChannelCode.Text.Trim(), 0, Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), BL_Common.Common.Enum_SituationID.None);
                ViewState["ImageButtonClicked"] = false;
                hdfDistributionChannelID.Value = My_DataRow["ID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["Code"].ToString();
                txtDistributionChannel.Text = My_DataRow["Description"].ToString();
                Set_Focus_To_Next_Control(txtDistributionChannelCode);
            }
            else
            {
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
            {
                DataRow My_DataRow;
                //sudhir
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);

                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomerDescription.Text = My_DataRow["Description"].ToString();
                hdfCustomerBranchID.Value = My_DataRow["BranchID"].ToString();
                txtCustomerBranch.Text = My_DataRow["BranchCode"].ToString();
                txtCustomerBranchDescription.Text = My_DataRow["Branch"].ToString();

                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString();
                hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
                hdfPriceListID.Value = My_DataRow["ParentPriceListID"].ToString();
                txtPricelist.Text = My_DataRow["ParentPriceListCode"].ToString();
                txtPricelistDesc.Text = My_DataRow["ParentPriceListDescription"].ToString();
                txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();

                if (hdfCustomerBranchID.Value != "")
                {
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", Convert.ToDateTime(txtInvoiceDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, txtInvoiceDate.Text))), BL_Common.Common.Enum_SituationID.Two);

                    //hdfPricelist.Value = My_DataRow["PriceListID"].ToString();
                    //txtPricelist.Text = My_DataRow["ParentPriceListCode"].ToString();
                    //txtPricelistDesc.Text = My_DataRow["ParentPriceList"].ToString();

                    if (Convert.ToInt32(hdfPricelist.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPricelist.Value) != 0)
                    {
                        txtPricelist.ReadOnly = true;
                        imgbtnPricelist.Enabled = false;
                    }
                    else
                    {
                        txtPricelist.ReadOnly = false;
                        imgbtnPricelist.Enabled = true;
                    }
                    //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPricelist.ID, (sender as Control).ID, true);
                    //if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) == 0)
                    //{
                    //hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                    //txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                    //txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
                    //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);
                    //}
                    //txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                }
                else
                {
                    txtPricelist.ReadOnly = false;
                    imgbtnPricelist.Enabled = true;

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPricelist.ID, (sender as Control).ID, true);
                }

                currencyChange();
                Set_Focus_To_Next_Control(sender as Control);
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                txtCustomerCode.Text = "";
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        protected void txtCustomerBranch_TextChanged(object sender, EventArgs e)
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) == 0)
            {
                txtCustomerBranch.Text = "";
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                return;
            }

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranch.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranch.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, txtCustomerBranch.Text.Trim(), txtInvoiceDate.Text, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerBranch.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranch.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtCustomerBranch.Text.Trim(), 0, false, 0, true);
            hdfCustomerBranchID.Value = My_DataRow["ID"].ToString();
            txtCustomerBranch.Text = My_DataRow["Code"].ToString();
            txtCustomerBranchDescription.Text = My_DataRow["Description"].ToString();
            cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString();
            hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
            txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
            txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
            hdfPriceListID.Value = My_DataRow["ParentPriceListID"].ToString();
            txtPricelist.Text = My_DataRow["ParentPriceListCode"].ToString();
            txtPricelistDesc.Text = My_DataRow["ParentPriceListDescription"].ToString();

            if (hdfCustomerBranchID.Value != "")
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), BL_Common.Common.Enum_SituationID.Two);

                hdfPricelist.Value = My_DataRow["PriceListID"].ToString();
                txtPricelist.Text = My_DataRow["ParentPriceListCode"].ToString();
                txtPricelistDesc.Text = My_DataRow["ParentPriceList"].ToString();

                if (Convert.ToInt32(hdfPricelist.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPricelist.Value) != 0)
                {
                    txtPricelist.ReadOnly = true;
                    imgbtnPricelist.Enabled = false;
                }
                else
                {
                    txtPricelist.ReadOnly = false;
                    imgbtnPricelist.Enabled = true;
                }
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPricelist.ID, (sender as Control).ID, true);

                hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);

                txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
            }
            else
            {
                txtPricelist.ReadOnly = false;
                imgbtnPricelist.Enabled = true;

                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPricelist.ID, (sender as Control).ID, true);
            }

            Set_Focus_To_Next_Control(txtCustomerBranch);
            ViewState["ImageButtonClicked"] = false;
        }


        protected void txtPricelist_TextChanged(object sender, EventArgs e)
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtPricelist.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPricelist.ID, out My_DataRow, 0, 0, txtPricelist.Text.Trim(), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), 0, 0, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales), 0, false, false, BL_Common.Common.Enum_SituationID.None);
            hdfPricelist.Value = My_DataRow["ID"].ToString();
            txtPricelist.Text = My_DataRow["Code"].ToString();
            txtPricelistDesc.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(txtPricelist);
        }

        protected void txtGroupTCD_TextChanged(object sender, EventArgs e)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCD.ID, out My_DataRow, 0, txtGroupTCD.Text.Trim(), true, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCD.ID, out My_DataRow);
            hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtGroupTCD.Text = My_DataRow["Code"].ToString();
            txtGroupTCDDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(txtGroupTCD);
        }

        protected void txtSalesSalesPersonCode_TextChanged(object sender, EventArgs e)
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (hdfOrganizationUnitID.Value == "" && hdfWarehouseID.Value == "")
            {
                txtSalesSalesPersonCode.Text = "";
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SeventyEight]["Description"].ToString());
                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesSalesPersonCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesSalesPersonCode.ID, out My_DataRow);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesSalesPersonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesSalesPersonCode.ID, out My_DataRow, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, txtSalesSalesPersonCode.Text.Trim(), 0, 0, Convert.ToDateTime(txtInvoiceDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, txtInvoiceDate.Text))), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
            hdfSalesSalesPersonID.Value = My_DataRow["ID"].ToString();
            txtSalesSalesPersonCode.Text = My_DataRow["Code"].ToString();
            txtSalesSalesPerson.Text = My_DataRow["Description"].ToString();
            Set_Focus_To_Next_Control(sender as Control);
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtSalesReturnSalesPersonCode_TextChanged(object sender, EventArgs e)
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (hdfOrganizationUnitID.Value == "" && hdfWarehouseID.Value == "")
            {
                txtSalesReturnSalesPersonCode.Text = "";
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SeventyEight]["Description"].ToString());
                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            //sudhir
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesReturnSalesPersonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesReturnSalesPersonCode.ID, out My_DataRow, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, txtSalesReturnSalesPersonCode.Text.Trim(), 0, 0, Convert.ToDateTime(txtInvoiceDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, txtInvoiceDate.Text))), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesReturnSalesPersonCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesReturnSalesPersonCode.ID, out My_DataRow);

            hdfSalesReturnSalesPersonID.Value = My_DataRow["ID"].ToString();
            txtSalesReturnSalesPersonCode.Text = My_DataRow["Code"].ToString();
            txtSalesReturnSalesPerson.Text = My_DataRow["Description"].ToString();
            Set_Focus_To_Next_Control(sender as Control);
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtPenaltySalesPersonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;

            if (hdfOrganizationUnitID.Value == "" && hdfWarehouseID.Value == "")
            {
                txtPenaltySalesPersonCode.Text = "";
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SeventyEight]["Description"].ToString());
                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtPenaltySalesPersonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPenaltySalesPersonCode.ID, out My_DataRow, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, txtPenaltySalesPersonCode.Text.Trim(), 0, 0, Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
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


        protected void txtSaleTypeCode_TextChanged(object sender, EventArgs e)
        {
            bool varValid = true;

            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn))
            {
                if (hdfOrganizationUnitID.Value == "")
                {
                    varValid = false;
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn))
            {
                if (hdfCompanyID.Value == "")
                {
                    varValid = false;
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
            }

            if (varValid == true)
            {
                if (dtpInvoiceDate.SelectedDate == null)
                {
                    txtSaleTypeCode.Text = "";
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                    return;
                }
                else
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, txtSaleTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleTypeCode.ID, out My_DataRow, 0, txtSaleTypeCode.Text.Trim(), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));


                    ViewState["ImageButtonClicked"] = false;
                    hdfSaleTypeID.Value = My_DataRow["ID"].ToString();
                    txtSaleTypeCode.Text = My_DataRow["Code"].ToString();
                    txtSaleTypeDescription.Text = My_DataRow["Description"].ToString();
                    if (hdfSaleTypeID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesSalesPersonCode);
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
        }

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, Convert.ToInt16(Request.QueryString["SSCID"]), txtReversalNumber.Text.Trim(), true, true, txtReversalNumber.ID, out My_DataRow, Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, Convert.ToInt32(objLogin_Information.LoginReferenceID), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), txtReversalNumber.Text, BL_Common.Common.Enum_SituationID.Ten);
            if (My_DataRow["ID"].ToString() != "")
            {
                hdfRevarsalDirectSaleReturnID.Value = My_DataRow["ID"].ToString();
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

        protected void txtReasonType_TextChanged(object sender, EventArgs e)
        {

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode.ToString()), out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn_Reason, (sender as TextBox).Text.ToString(), false, true, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdDirectSaleReturn_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdDirectSaleReturn_ReasonUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();


            if ((varGridEditableItem[pconst_grdDirectSaleReturn_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_Remark].Controls[0] as TextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_ReasonUserDefineType].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtOtherGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            //if (hdfOtherGroupTCDID.Value != "" && hdfOtherGroupTCDID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfOtherGroupTCDAmount.Value != "" && hdfOtherGroupTCDAmount.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFour]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_OtherTCD"] = true;
            //    return;
            //}
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtOtherGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOtherGroupTCDCode.ID, out My_DataRow, 0, txtOtherGroupTCDCode.Text.Trim(), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            hdfOtherGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtOtherGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtOtherGroupTCDDescription.Text = My_DataRow["Description"].ToString();
            ViewState["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text;

            txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["GrossAmount"].ToString());
            if (txtOtherGroupTCDDescription.Text != "" && txtGrossAmount.Text != "" && Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtGrossAmount.Text)) != 0)
            {
                lnkbtnOtherTCD.Enabled = true;
                lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + "," + Convert.ToInt32(ViewState["DirectSaleReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpInvoiceDate.SelectedDate + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnOtherTCD);
            }
            else
            {
                lnkbtnOtherTCD.Enabled = false;
                lnkbtnOtherTCD.Attributes.Remove("onclick");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
            }
        }

        protected void txtGroupTCDgrid_TextChanged(object sender, EventArgs e)
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_GroupTCDCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdDirectSaleReturn_GroupTCDID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdDirectSaleReturn_GroupTCDCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdDirectSaleReturn_GroupTCD].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";

            if (((varGridEditableItem[pconst_grdDirectSaleReturn_GroupTCDID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocationCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocation].Controls[0] as TextBox));
                    }
                }
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_StorageSectionCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_StorageSection].Controls[0] as TextBox));
                    }
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtPricelistgrid_TextChanged(object sender, EventArgs e)
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            if (Convert.ToByte((varGridEditableItem[pconst_grdDirectSaleReturn_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_PriceListCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.Trim(), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), Convert.ToInt32((varGridEditableItem[pconst_grdDirectSaleReturn_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdDirectSaleReturn_ItemID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdDirectSaleReturn_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdDirectSaleReturn_UOMID].Controls[0] as RadNumericTextBox).Text), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales), Convert.ToDecimal((varGridEditableItem[pconst_grdDirectSaleReturn_ReturnUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (varGridEditableItem[pconst_grdDirectSaleReturn_ReturnUnits].Controls[0] as TextBox).Text)), false, false, BL_Common.Common.Enum_SituationID.None);
                (varGridEditableItem[pconst_grdDirectSaleReturn_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                hdfSearchComponent.Value = "";

                if (((varGridEditableItem[pconst_grdDirectSaleReturn_PriceListID].Controls[0] as RadNumericTextBox).Text) != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_Rate].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        private void set_DefaultStorageLocationForItem(GridEditableItem varGridEditableItem, bool varGetDefaultStorageLocation)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (varGetDefaultStorageLocation == true)
            {
                if (Convert.ToByte((varGridEditableItem[pconst_grdDirectSaleReturn_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    DataRow My_DataRow;
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (varGridEditableItem[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), Convert.ToByte(BL_Common.Common.Enum_Auto_MM_StockStatus.Accepted), Convert.ToInt32((varGridEditableItem[pconst_grdDirectSaleReturn_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdDirectSaleReturn_ItemID].Controls[0] as RadNumericTextBox).Text), (varGridEditableItem[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).Text, false, false, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Eight));
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, (varGridEditableItem[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), (short)BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdDirectSaleReturn_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdDirectSaleReturn_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);

                    (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                    (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                    (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocationID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocationCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocation].Controls[0] as TextBox).Text = "";

                //(varGridEditableItem[pconst_grdDirectSaleReturn_StorageSectionID.Remove(pconst_grdDirectSaleReturn_StorageSectionID.IndexOf("#"))].Controls[0] as RadNumericTextBox).Text = "";
                //(varGridEditableItem[pconst_grdDirectSaleReturn_StorageSectionCode].Controls[0] as TextBox).Text = "";
                //(varGridEditableItem[pconst_grdDirectSaleReturn_StorageSection].Controls[0] as TextBox).Text = "";
                //(varGridEditableItem[pconst_grdDirectSaleReturn_StorageBinID].Controls[0] as RadNumericTextBox).Text = "";
                //(varGridEditableItem[pconst_grdDirectSaleReturn_StorageBinCode].Controls[0] as TextBox).Text = "";
                //(varGridEditableItem[pconst_grdDirectSaleReturn_StorageBin].Controls[0] as TextBox).Text = "";
            }
        }

        private void set_DefaultStorageSectionBinForItem(GridEditableItem varGridEditableItem, bool varGetDefaultStorageSectionBin)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            if (varGetDefaultStorageSectionBin == true)
            {
                if (Convert.ToByte((varGridEditableItem[pconst_grdDirectSaleReturn_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (varGridEditableItem[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), Convert.ToByte(BL_Common.Common.Enum_Auto_MM_StockStatus.Accepted), Convert.ToInt32((varGridEditableItem[pconst_grdDirectSaleReturn_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdDirectSaleReturn_ItemID].Controls[0] as RadNumericTextBox).Text), (varGridEditableItem[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).Text, false, false, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Eight));
                    (varGridEditableItem[pconst_grdDirectSaleReturn_StorageSectionIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageSectionID"].ToString();
                    (varGridEditableItem[pconst_grdDirectSaleReturn_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["StorageSectionCode"].ToString();
                    (varGridEditableItem[pconst_grdDirectSaleReturn_StorageSection].Controls[0] as TextBox).Text = My_DataRow["StorageSection"].ToString();
                    (varGridEditableItem[pconst_grdDirectSaleReturn_StorageBinIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageBinID"].ToString();
                    (varGridEditableItem[pconst_grdDirectSaleReturn_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["StorageBinCode"].ToString();
                    (varGridEditableItem[pconst_grdDirectSaleReturn_StorageBin].Controls[0] as TextBox).Text = My_DataRow["StorageBin"].ToString();
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdDirectSaleReturn_StorageSectionIDComp].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdDirectSaleReturn_StorageSectionCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdDirectSaleReturn_StorageSection].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdDirectSaleReturn_StorageBinIDComp].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdDirectSaleReturn_StorageBinCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdDirectSaleReturn_StorageBin].Controls[0] as TextBox).Text = "";

                //(varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocationID.Remove(pconst_grdDirectSaleReturn_StorageLocationID.IndexOf("#"))].Controls[0] as RadNumericTextBox).Text = "";
                //(varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocationCode].Controls[0] as TextBox).Text = "";
                //(varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocation].Controls[0] as TextBox).Text = "";
            }
        }

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Four);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Twenty);
            }


            (varGridEditableItem[pconst_grdDirectSaleReturn_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdDirectSaleReturn_Item.Remove(pconst_grdDirectSaleReturn_Item.IndexOf("#"))].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdDirectSaleReturn_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["SalesUOMID"].ToString();
            (varGridEditableItem[pconst_grdDirectSaleReturn_UOMCode].Controls[0] as TextBox).Text = My_DataRow["SalesUOMCode"].ToString();
            (varGridEditableItem[pconst_grdDirectSaleReturn_UOM].Controls[0] as TextBox).Text = My_DataRow["SalesUOM"].ToString();
            (varGridEditableItem[pconst_grdDirectSaleReturn_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());
            hdfSearchComponent.Value = "";

            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdDirectSaleReturn_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdDirectSaleReturn_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            if ((varGridEditableItem[pconst_grdDirectSaleReturn_ItemID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_ReturnUnits].Controls[0] as TextBox));
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    set_DefaultStorageLocationForItem(varGridEditableItem, true);
                }
                else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    set_DefaultStorageSectionBinForItem(varGridEditableItem, true);
                }

                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdDirectSaleReturn, (varGridEditableItem[grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
            }
            else
            {
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    set_DefaultStorageLocationForItem(varGridEditableItem, false);
                }
                else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    set_DefaultStorageSectionBinForItem(varGridEditableItem, false);
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox));
            }

        }


        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            int varItemID;
            if (Convert.ToByte(((varGridEditableItem[pconst_grdDirectSaleReturn_ItemNatureID].Controls[0]) as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                varItemID = Convert.ToInt32((varGridEditableItem[pconst_grdDirectSaleReturn_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdDirectSaleReturn_ItemID].Controls[0] as RadNumericTextBox).Text);
            }
            else
            {
                varItemID = 0;
            }

            if (Convert.ToByte(((varGridEditableItem[pconst_grdDirectSaleReturn_ItemNatureID].Controls[0]) as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular) && varItemID == 0)
            {
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox));
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_UOMCode.ToString()), out My_DataRow, (sender as TextBox).Text, varItemID, false, true, BL_Common.Common.Enum_SituationID.None);
                (varGridEditableItem[pconst_grdDirectSaleReturn_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdDirectSaleReturn_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdDirectSaleReturn_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                (varGridEditableItem[pconst_grdDirectSaleReturn_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? false : My_DataRow["DecimalAllowed"]);

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdDirectSaleReturn_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdDirectSaleReturn_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                if ((varGridEditableItem[pconst_grdDirectSaleReturn_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    if (varItemID != 0 && Convert.ToInt32((varGridEditableItem[pconst_grdDirectSaleReturn_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdDirectSaleReturn_UOMID].Controls[0] as RadNumericTextBox).Text) != 0)
                    {
                        if (Convert.ToInt32(hdfPricelist.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPricelist.Value) == 0)
                        {
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                            (varGridEditableItem[pconst_grdDirectSaleReturn_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PriceListID"].ToString();
                            (varGridEditableItem[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["PriceListCode"].ToString();
                            (varGridEditableItem[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).Text = My_DataRow["PriceList"].ToString();
                        }
                        else
                        {
                            if (txtPricelist.ReadOnly == false)
                            {
                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.Eight);

                                if (My_DataRow["PricelistIsFix"].ToString() == "" ? false : Convert.ToBoolean(My_DataRow["PricelistIsFix"].ToString()) == true)
                                {
                                    (varGridEditableItem[pconst_grdDirectSaleReturn_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PriceListID"].ToString();
                                    (varGridEditableItem[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["PriceListCode"].ToString();
                                    (varGridEditableItem[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).Text = My_DataRow["PriceList"].ToString();
                                }
                                else
                                {
                                    (varGridEditableItem[pconst_grdDirectSaleReturn_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPricelist.Value;
                                    (varGridEditableItem[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox).Text = txtPricelist.Text;
                                    (varGridEditableItem[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).Text = txtPricelistDesc.Text;
                                }
                            }
                            else
                            {
                                (varGridEditableItem[pconst_grdDirectSaleReturn_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPricelist.Value;
                                (varGridEditableItem[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox).Text = txtPricelist.Text;
                                (varGridEditableItem[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).Text = txtPricelistDesc.Text;
                            }
                        }
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_ReturnUnits].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_UOMCode].Controls[0] as TextBox));
                }
            }
        }

        protected void txtStorageLocation_TextChanged(object sender, EventArgs e)
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_StorageLocationCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.ToString(), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if (((varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_Remark].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
        }

        protected void txtStorageSection_TextChanged(object sender, EventArgs e)
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_StorageSectionCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.Trim(), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false, true, false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdDirectSaleReturn_StorageSectionIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdDirectSaleReturn_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdDirectSaleReturn_StorageSection].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if (((varGridEditableItem[pconst_grdDirectSaleReturn_StorageSectionIDComp].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_StorageBinCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_StorageBin].Controls[0] as TextBox));

                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }

        }

        protected void txtStorageBin_TextChanged(object sender, EventArgs e)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            if (Convert.ToInt32((varGridEditableItem[pconst_grdDirectSaleReturn_StorageSectionIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdDirectSaleReturn_StorageSectionIDComp].Controls[0] as RadNumericTextBox).Text) == 0)
            {
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_StorageSectionCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_StorageSection].Controls[0] as TextBox));
                }
                (sender as TextBox).Text = "";
                return;
            }


            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_StorageBinCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.Trim(), (varGridEditableItem[pconst_grdDirectSaleReturn_StorageSectionIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdDirectSaleReturn_StorageSectionIDComp].Controls[0] as RadNumericTextBox).Text, false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdDirectSaleReturn_StorageBinIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdDirectSaleReturn_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdDirectSaleReturn_StorageBin].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if (((varGridEditableItem[pconst_grdDirectSaleReturn_StorageBinIDComp].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_Remark].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }

        }


        private void SetGridColumn(bool varNetSaleReturnRateVisible)
        {
            if (varNetSaleReturnRateVisible == true)
            {
                grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_NetSaleRate].Visible = true;
                grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_NetSaleRate].HeaderStyle.Font.Bold = true;
                grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_NetSaleRate].UniqueName = pconst_grdDirectSaleReturn_NetSaleRateComp;
            }
            else
            {
                grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_NetSaleRate].Visible = false;
                grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_NetSaleRate].UniqueName = pconst_grdDirectSaleReturn_NetSaleRate;

            }
        }
        protected void txtDirectSaleNumber_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0 || Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
            {
                if (hdfSalesOrganizationID.Value != "" && hdfSalesOrganizationID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    if (hdfDistributionChannelID.Value != "" && hdfDistributionChannelID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                        ViewState["ProperReference_GetDetail"] = false;
                        DataRow My_DataRow = null;

                        if (hdfDirectSaleID.Value != "" && grdDirectSaleReturn.Items.Count > 0)
                        {
                            BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                            ViewState["ConfirmationPostBack_DirectSaleNumber"] = true;
                            return;
                        }

                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, txtDirectSaleNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDirectSaleNumber.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, Convert.ToInt32(objLogin_Information.LoginReferenceID), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtDirectSaleNumber.Text, BL_Common.Common.Enum_SituationID.None, 0, 0);

                        //if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        //{
                        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSale, txtDirectSaleNumber.Text.Trim(), true, true, txtDirectSaleNumber.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSale, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, Convert.ToInt32(objLogin_Information.LoginReferenceID), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtDirectSaleNumber.Text, BL_Common.Common.Enum_SituationID.None, 0, 0);
                        //}
                        //else
                        //{
                        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSale, txtDirectSaleNumber.Text.Trim(), true, true, txtDirectSaleNumber.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSale, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, Convert.ToInt32(objLogin_Information.LoginReferenceID), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtDirectSaleNumber.Text, BL_Common.Common.Enum_SituationID.None, 0, 0);
                        //}
                        ViewState["ImageButtonClicked"] = false;
                        hdfDirectSaleID.Value = My_DataRow["ID"].ToString();
                        hdfDirectSaleReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                        txtDirectSaleNumber.Text = My_DataRow["Transactionnumber"].ToString();
                        txtDirectSaleDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(My_DataRow["Transactiondate"].ToString() == "" ? objLogin_Information.NullDate.ToString() : My_DataRow["Transactiondate"]).ToShortDateString());
                        //txtDirectSaleDate.Text = (txtDirectSaleDate.Text == objLogin_Information.NullDate ? null : txtDirectSaleDate.Text);

                        ViewState["DirectSaleNumber"] = txtDirectSaleNumber.Text;

                        if (Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value) != 0)
                        {
                            SetGridColumn(false);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                        }
                        else
                        {
                            SetGridColumn(true);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDirectSaleNumber);
                        }

                        //   Set_Focus_To_Next_Control(txtDirectSaleNumber);
                        ViewState["ImageButtonClicked"] = false;
                    }
                    else
                    {
                        txtDirectSaleNumber.Text = "";
                        ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                    }
                }
                else
                {
                    txtDirectSaleNumber.Text = "";
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                }

            }
            else
            {
                if (Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn) == Convert.ToInt16(Request.QueryString["SSCID"]))
                {
                    txtDirectSaleNumber.Text = "";
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    txtDirectSaleNumber.Text = "";
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                }

            }
        }

        protected void cmbPaymentRoute_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtBankCashCode.Text = "";
            txtBankCashDescription.Text = "";
            hdfBankID.Value = "";
            hdfCashID.Value = "";

            Set_Atribute_For_Search_Component_And_Link_Window_BankCash();
            cmbPaymentMode.Items.Clear();
            paymentMode(true);
            SetPaymentModeControls(true);


            Set_Focus_To_Next_Control(sender as Control);
        }

        private void SetPaymentModeControls(bool varSetFocus)
        {
            if (cmbPaymentMode.SelectedValue != "" && cmbPaymentMode.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash))
                {
                    rqfvInstrumentNumber.Enabled = false;
                    rqfvInstrumentDate.Enabled = false;

                    lblInstrumentNumber.Font.Bold = false;
                    lblInstrumentDate.Font.Bold = false;
                    //lblAmount.Font.Bold = true;
                    txtInstrumentNumber.Text = "";
                    dtpInstrumentDate.SelectedDate = null;
                    txtInstrumentNumber.ReadOnly = true;
                    dtpInstrumentDate.Enabled = true;

                    if (varSetFocus == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                    }
                }
                else
                {

                    if (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                    {
                        rqfvInstrumentNumber.Enabled = false;
                        rqfvInstrumentDate.Enabled = false;
                        lblInstrumentNumber.Font.Bold = false;
                        lblInstrumentDate.Font.Bold = false;
                        txtInstrumentNumber.ReadOnly = true;
                        dtpInstrumentDate.Enabled = true;
                        txtAdjustmentAmount.Text = "";
                    }
                    else
                    {
                        rqfvInstrumentNumber.Enabled = true;
                        rqfvInstrumentDate.Enabled = true;
                        lblInstrumentNumber.Font.Bold = true;
                        lblInstrumentDate.Font.Bold = true;
                        txtInstrumentNumber.ReadOnly = false;
                        dtpInstrumentDate.Enabled = true;
                        txtAdjustmentAmount.Text = "";
                    }


                    //Set_MultiLanguage_Attribute(Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.InvoicePaymentReceipt_PaymentMode));
                    if (varSetFocus == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                    }

                }
            }
            else
            {
                rqfvInstrumentNumber.Enabled = false;
                rqfvInstrumentDate.Enabled = false;

                lblInstrumentNumber.Font.Bold = false;
                lblInstrumentDate.Font.Bold = false;
                //lblAmount.Font.Bold = false;
                txtInstrumentNumber.Text = "";
                dtpInstrumentDate.SelectedDate = null;
                txtAmount.Text = "";
                txtInstrumentNumber.ReadOnly = true;
                dtpInstrumentDate.Enabled = true;
                txtAdjustmentAmount.Text = "";
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
            }
        }


        private void paymentMode(bool varClear)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Set_Atribute_For_Search_Component_And_Link_Window();
            if (cmbPaymentRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && varClear == true && cmbPaymentMode.Items.Count == 0)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
            }
            if (Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue) == 0)
            {
                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    cmbPaymentMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque));
                }
                else if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
                {
                    cmbPaymentMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash));
                }
                else
                {
                    cmbPaymentMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }
            }
        }


        protected void cmbPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtInstrumentNumber.Text = "";
            dtpInstrumentDate.SelectedDate = null;

            SetPaymentModeControls(true);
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
            if (txtCustomerName.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAddress);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
            }

        }

        protected void txtBankCashCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue) == 0)
            {
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                txtBankCashCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                return;
            }

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (cmbPaymentRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, 0, txtBankCashCode.Text.Trim(), false, false, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), BL_Common.Common.Enum_SituationID.None);

                    hdfBankID.Value = My_DataRow["ID"].ToString();
                    txtBankCashCode.Text = My_DataRow["Code"].ToString();
                    txtBankCashDescription.Text = My_DataRow["Description"].ToString();
                }
                else
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, txtBankCashCode.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), BL_Common.Common.Enum_SituationID.None);

                    hdfCashID.Value = My_DataRow["ID"].ToString();
                    txtBankCashCode.Text = My_DataRow["Code"].ToString();
                    txtBankCashDescription.Text = My_DataRow["Description"].ToString();
                }

                Set_Focus_To_Next_Control(sender as Control);
            }
            else
            {
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            if (grdDirectSaleReturn.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Company"] = true;
                return;
            }
            else
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), txtCompanyCode.Text.Trim(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.Three);
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                hdfCompanyID.Value = My_DataRow["ID"].ToString();
                txtCompanyCode.Text = My_DataRow["Code"].ToString();
                txtCompany.Text = My_DataRow["Description"].ToString();
                hdfLocalCurrencyID.Value = My_DataRow["CurrencyID"].ToString();

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    cmbCurrency.SelectedValue = hdfLocalCurrencyID.Value;
                }
                else
                {
                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.ReadOnly = true;
                ViewState["CompanyCode"] = txtCompanyCode.Text;


                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOUCalendarStartingDate.Value = "";
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtOrganizationUnitCode.ID, (sender as Control).ID, true);

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {

                    cmbNumberingSystem.Items.Clear();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                        Set_Operation_Button();
                    }
                    else
                    {
                        cmbNumberingSystem.Items.Clear();
                        txtNumberingSystem.Text = "";
                    }
                }
                else
                {

                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";

                }
                SetWHSystemConfigurationInfo(Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), (sender as Control));
                SetDefaultReceiptInformation();
                hdfSaleTypeID.Value = "";
                txtSaleTypeCode.Text = "";
                txtSaleTypeDescription.Text = "";
            }
            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(sender as Control);
        }


        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
            {
                if (grdDirectSaleReturn.Items.Count != 0)
                {
                    BL_Common.Error_Message.ShowConfirm((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_OU_WH"] = true;
                    return;
                }

                DataRow My_DataRow = null;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;

                ViewState["ImageButtonClicked"] = false;
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    cmbNumberingSystem.Items.Clear();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                        Set_Operation_Button();
                    }
                    else
                    {
                        cmbNumberingSystem.Items.Clear();
                        txtNumberingSystem.Text = "";
                    }

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, true, txtSalesOrganizationCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);

                    hdfSalesOrganizationID.Value = My_DataRow["ID"].ToString();
                    txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                    txtSalesOrganization.Text = My_DataRow["Description"].ToString();
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSalesOrganizationCode.ID, (sender as Control).ID, true);

                    hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                    txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                    txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtDistributionChannelCode.ID, (sender as Control).ID, true);

                    //hdfWarehouseID.Value = "";
                    //txtWareHouseCode.Text = "";
                    //txtWareHouse.Text = "";
                    //hdfWarehouseCalendarStartingDate.Value = "";
                    //hdfStockIsManagedInSubDivision.Value = "";
                    //ViewState["SockIsManagedInSubDivision"] = false;
                    //txtWareHouseCode.ReadOnly = true;
                    //imgbtnWareHouseCode.Enabled = false;
                    //rqfvWarehouseCode.Enabled = false;
                    //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtWareHouseCode.ID, (sender as Control).ID, true);

                    //GridColumnChange();
                    //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, grdDirectSaleReturn.ID, (sender as Control).ID, true);
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";

                    hdfSalesOrganizationID.Value = "";
                    txtSalesOrganizationCode.Text = "";
                    txtSalesOrganization.Text = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSalesOrganizationCode.ID, (sender as Control).ID, true);

                    hdfDistributionChannelID.Value = "";
                    txtDistributionChannelCode.Text = "";
                    txtDistributionChannel.Text = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtDistributionChannelCode.ID, (sender as Control).ID, true);

                    //txtWareHouseCode.ReadOnly = false;
                    //imgbtnWareHouseCode.Enabled = true;
                    //rqfvWarehouseCode.Enabled = true;
                    //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtWareHouseCode.ID, (sender as Control).ID, true);

                    //GridColumnChange();
                    //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, grdDirectSaleReturn.ID, (sender as Control).ID, true);
                }

                hdfSaleTypeID.Value = "";
                txtSaleTypeCode.Text = "";
                txtSaleTypeDescription.Text = "";
                SetOUSystemConfigurationInfo(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (sender as Control));
                SetSystemConfigurationInfoForDefaultSaleType(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                SetDefaultReceiptInformation();
            }
            else
            {
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
        }

        protected void txtWareHouseCode_TextChanged(object sender, EventArgs e)
        {
            if (grdDirectSaleReturn.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_WH"] = true;
                return;
            }
            else
            {

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne]["Description"].ToString());
                    return;
                }
                DataRow My_DataRow = null;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWareHouseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtWareHouseCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), txtWareHouseCode.Text.Trim(), 0, false, true, false, true, BL_Common.Common.Enum_SituationID.None);

                hdfWarehouseID.Value = My_DataRow["ID"].ToString();
                txtWareHouseCode.Text = My_DataRow["Code"].ToString();
                txtWareHouse.Text = My_DataRow["Description"].ToString();
                hdfWarehouseCalendarStartingDate.Value = My_DataRow["WHCalendarStartingDate"].ToString();
                hdfStockIsManagedInSubDivision.Value = My_DataRow["StockIsManagedInSubDivison"].ToString();
                ViewState["SockIsManagedInSubDivision"] = hdfStockIsManagedInSubDivision.Value;
                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    SetWHSystemConfigurationInfo(Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), (sender as Control));
                    SetDefaultReceiptInformation();
                    cmbNumberingSystem.Items.Clear();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                        Set_Operation_Button();
                    }
                    else
                    {
                        cmbNumberingSystem.Items.Clear();
                        txtNumberingSystem.Text = "";
                    }

                    //hdfOrganizationUnitID.Value = "";
                    //txtOrganizationUnitCode.Text = "";
                    //txtOrganizationUnit.Text = "";
                    //hdfOUCalendarStartingDate.Value = "";

                    //txtOrganizationUnitCode.ReadOnly = true;
                    //imgbtnOrganizationUnit.Enabled = false;
                    //rqfvOrganizationUnitCode.Enabled = false;
                    //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtOrganizationUnitCode.ID, (sender as Control).ID, true);
                    //GridColumnChange();
                    //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, grdDirectSaleReturn.ID, (sender as Control).ID, true);
                }
                else
                {
                    //if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                    //{
                    //    lblWareHouse.Font.Bold = false;
                    //    lblOrganizationUnit.Font.Bold = false;
                    //}

                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";

                    //rqfvOrganizationUnitCode.Enabled = true;
                    ////txtOrganizationUnitCode.ReadOnly = false;
                    ////imgbtnOrganizationUnit.Enabled = true;
                    //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtOrganizationUnitCode.ID, (sender as Control).ID, true);
                    //GridColumnChange();
                    //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, grdDirectSaleReturn.ID, (sender as Control).ID, true);
                }

                hdfSaleTypeID.Value = "";
                txtSaleTypeCode.Text = "";
                txtSaleTypeDescription.Text = "";
            }
            Set_Focus_To_Next_Control(txtWareHouseCode);
            ViewState["ImageButtonClicked"] = false;
        }

        protected void cmbItemNature_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_ItemID].UniqueName.Contains("#")) == false)
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_ItemID].UniqueName = pconst_grdDirectSaleReturn_ItemID;
                }

                if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName.Contains("#")))
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName = grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName.Remove(grdDirectSaleReturn.MasterTableView.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName.IndexOf("#"));
                }
                if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].UniqueName.Contains("#")))
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].UniqueName = pconst_grdDirectSaleReturn_Item1;
                }

                if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockStatusID].UniqueName.Contains("#")) == false)
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockStatusID].UniqueName = pconst_grdDirectSaleReturn_StockStatusID;
                }

                if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockTypeID].UniqueName.Contains("#")) == false)
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockTypeID].UniqueName = pconst_grdDirectSaleReturn_StockTypeID;
                }

                if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID].UniqueName.Contains("#")) == false)
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID].UniqueName = pconst_grdDirectSaleReturn_StockSubTypeID;
                }

                (varGridEditableItem[pconst_grdDirectSaleReturn_Item.Remove(pconst_grdDirectSaleReturn_Item.IndexOf("#"))].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].UniqueName].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdDirectSaleReturn_UOMID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdDirectSaleReturn_UOMCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdDirectSaleReturn_UOM].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                (varGridEditableItem[pconst_grdDirectSaleReturn_Item.Remove(pconst_grdDirectSaleReturn_Item.IndexOf("#"))].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdDirectSaleReturn_Item.Remove(pconst_grdDirectSaleReturn_Item.IndexOf("#"))].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (varGridEditableItem[pconst_grdDirectSaleReturn_StockTypeID].Controls[0] as RadComboBox).Enabled = true;
                (varGridEditableItem[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox).Enabled = true;
                (varGridEditableItem[pconst_grdDirectSaleReturn_StockStatusID].Controls[0] as RadComboBox).Enabled = true;

                if ((varGridEditableItem[pconst_grdDirectSaleReturn_StockTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (varGridEditableItem[pconst_grdDirectSaleReturn_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                    (varGridEditableItem[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox).Items.Clear();
                    BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping, (byte)objLogin_Information.LoginLanguageID, Convert.ToByte((varGridEditableItem[pconst_grdDirectSaleReturn_StockTypeID].Controls[0] as RadComboBox).SelectedValue), false, true);
                    (varGridEditableItem[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox).DataSource = dsStockSubType;
                    (varGridEditableItem[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox).DataBind();

                    (varGridEditableItem[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                }
                if ((varGridEditableItem[pconst_grdDirectSaleReturn_StockStatusID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdDirectSaleReturn_StockStatusID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (varGridEditableItem[pconst_grdDirectSaleReturn_StockStatusID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                }

                grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_AdhocRate].UniqueName = pconst_grdDirectSaleReturn_AdhocRate;

                (varGridEditableItem[pconst_grdDirectSaleReturn_AdhocRate].Controls[0] as RadNumericTextBox).Enabled = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox));
            }
            else if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
            {
                if (grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_ItemID].UniqueName.Contains("#"))
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_ItemID].UniqueName = grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_ItemID].UniqueName.Remove(grdDirectSaleReturn.MasterTableView.Columns[pconst_grdDirectSaleReturn_ColIndex_ItemID].UniqueName.IndexOf("#"));
                }
                if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName.Contains("#")) == false)
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName = pconst_grdDirectSaleReturn_Item;
                }

                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].UniqueName.Contains("#")) == false)
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].UniqueName = pconst_grdDirectSaleReturn_Item1Comp;
                    }
                }
                else
                {
                    if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].UniqueName.Contains("#")) == true)
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].UniqueName = pconst_grdDirectSaleReturn_Item1;
                    }
                }


                if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockStatusID].UniqueName.Contains("#")))
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockStatusID].UniqueName = grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockStatusID].UniqueName.Remove(grdDirectSaleReturn.MasterTableView.Columns[pconst_grdDirectSaleReturn_ColIndex_StockStatusID].UniqueName.IndexOf("#"));
                }

                if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockTypeID].UniqueName.Contains("#")))
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockTypeID].UniqueName = grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockTypeID].UniqueName.Remove(grdDirectSaleReturn.MasterTableView.Columns[pconst_grdDirectSaleReturn_ColIndex_StockTypeID].UniqueName.IndexOf("#"));
                }

                if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID].UniqueName.Contains("#")))
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID].UniqueName = grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID].UniqueName.Remove(grdDirectSaleReturn.MasterTableView.Columns[pconst_grdDirectSaleReturn_ColIndex_StockSubTypeID].UniqueName.IndexOf("#"));
                }

                (varGridEditableItem[pconst_grdDirectSaleReturn_ItemID.Remove(pconst_grdDirectSaleReturn_ItemID.IndexOf("#"))].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdDirectSaleReturn_Item].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item1].UniqueName].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdDirectSaleReturn_UOMID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdDirectSaleReturn_UOMCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdDirectSaleReturn_UOM].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (varGridEditableItem[pconst_grdDirectSaleReturn_Item].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdDirectSaleReturn_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                (varGridEditableItem[pconst_grdDirectSaleReturn_StockTypeID.Remove(pconst_grdDirectSaleReturn_StockTypeID.IndexOf("#"))].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdDirectSaleReturn_StockSubTypeID.Remove(pconst_grdDirectSaleReturn_StockSubTypeID.IndexOf("#"))].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdDirectSaleReturn_StockStatusID.Remove(pconst_grdDirectSaleReturn_StockStatusID.IndexOf("#"))].Controls[0] as RadComboBox).Enabled = false;


                (varGridEditableItem[pconst_grdDirectSaleReturn_StockTypeID.Remove(pconst_grdDirectSaleReturn_StockTypeID.IndexOf("#"))].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (varGridEditableItem[pconst_grdDirectSaleReturn_StockSubTypeID.Remove(pconst_grdDirectSaleReturn_StockSubTypeID.IndexOf("#"))].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (varGridEditableItem[pconst_grdDirectSaleReturn_StockStatusID.Remove(pconst_grdDirectSaleReturn_StockStatusID.IndexOf("#"))].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_AdhocRate].UniqueName = pconst_grdDirectSaleReturn_AdhocRateComp;

                (varGridEditableItem[pconst_grdDirectSaleReturn_AdhocRateComp].Controls[0] as TextBox).Enabled = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_Item].Controls[0] as TextBox));
            }
            else
            {
                (varGridEditableItem[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName.Contains("#")) == false)
                {
                    (varGridEditableItem[pconst_grdDirectSaleReturn_Item.Remove(pconst_grdDirectSaleReturn_Item.IndexOf("#"))].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdDirectSaleReturn_Item.Remove(pconst_grdDirectSaleReturn_Item.IndexOf("#"))].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                else
                {
                    (varGridEditableItem[pconst_grdDirectSaleReturn_Item].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdDirectSaleReturn_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_ItemNatureID].Controls[0] as RadComboBox));
            }

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                set_DefaultStorageLocationForItem(varGridEditableItem, false);
            }
            else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
            {
                set_DefaultStorageSectionBinForItem(varGridEditableItem, false);
            }
        }

        protected void cmbStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue != "" && (sender as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                (varGridEditableItem[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox).Items.Clear();
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping, (byte)objLogin_Information.LoginLanguageID, Convert.ToByte((sender as RadComboBox).SelectedValue), false, true);
                (varGridEditableItem[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox).DataSource = dsStockSubType;
                (varGridEditableItem[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox).DataBind();
                (varGridEditableItem[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox));
            }
            else
            {
                (varGridEditableItem[pconst_grdDirectSaleReturn_StockSubTypeID].Controls[0] as RadComboBox).Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_StockTypeID].Controls[0] as RadComboBox));
            }
        }

        protected void cmbStockStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (Convert.ToByte((varGridEditableItem[pconst_grdDirectSaleReturn_StockStatusID].Controls[0] as RadComboBox).SelectedValue) != 0)
            {
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, "", false, true, HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), (short)BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdDirectSaleReturn_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdDirectSaleReturn_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);
                    (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                    (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                    (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();

                    if (Convert.ToInt32((varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != 0)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocationCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_StorageLocation].Controls[0] as TextBox));
                        }
                    }
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDirectSaleReturn_StockStatusID].Controls[0] as RadComboBox));
            }
        }


        #endregion

        private void GridColumnChange()
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User) && Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                || objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageSectionID].UniqueName = pconst_grdDirectSaleReturn_StorageSectionID;
                grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinID].UniqueName = pconst_grdDirectSaleReturn_StorageBinID;


                if (grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageSectionID].UniqueName.Contains("#"))
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageSectionID].UniqueName = grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageSectionID].UniqueName.Remove(grdDirectSaleReturn.MasterTableView.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageSectionID].UniqueName.IndexOf("#"));
                }

                //if (grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinID].UniqueName.Contains("#"))
                //{
                //    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinID].UniqueName = grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinID].UniqueName.Remove(grdDirectSaleReturn.MasterTableView.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinID].UniqueName.IndexOf("#"));
                //}

                if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageLocationID].UniqueName.Contains("#")) == false)
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageLocationID].UniqueName = pconst_grdDirectSaleReturn_StorageLocationID;
                }

                grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinCode].Visible = false;
                grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBin].Visible = false;
                grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageSectionCode].Visible = false;
                grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageSection].Visible = false;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageLocationCode].Visible = true;
                }
                else
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageLocationCode].Visible = false;
                }

                grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageLocation].Visible = true;
            }
            else if ((objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User) && Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                || objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            {
                if (grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageLocationID].UniqueName.Contains("#"))
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageLocationID].UniqueName = grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageLocationID].UniqueName.Remove(grdDirectSaleReturn.MasterTableView.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageLocationID].UniqueName.IndexOf("#"));
                }

                if (Convert.ToBoolean(ViewState["SockIsManagedInSubDivision"]) == true)
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageSectionID].UniqueName = pconst_grdDirectSaleReturn_StorageSectionIDComp;
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinID].UniqueName = pconst_grdDirectSaleReturn_StorageBinIDComp;



                    //if ((grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinID].UniqueName.Contains("#")) == false)
                    //{
                    //    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinID].UniqueName = pconst_grdDirectSaleReturn_StorageBinID;
                    //}

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinCode].Visible = true;
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageSectionCode].Visible = true;
                    }
                    else
                    {
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinCode].Visible = false;
                        grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageSectionCode].Visible = false;
                    }

                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBin].Visible = true;
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageSection].Visible = true;
                }
                else
                {
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageSectionID].UniqueName = pconst_grdDirectSaleReturn_StorageSectionID;
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinID].UniqueName = pconst_grdDirectSaleReturn_StorageBinID;

                    //if (grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinID].UniqueName.Contains("#"))
                    //{
                    //    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinID].UniqueName = grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinID].UniqueName.Remove(grdDirectSaleReturn.MasterTableView.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinID].UniqueName.IndexOf("#"));
                    //}
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBinCode].Visible = false;
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageBin].Visible = false;
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageSectionCode].Visible = false;
                    grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageSection].Visible = false;
                }
                grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageLocationCode].Visible = false;
                grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_StorageLocation].Visible = false;
            }

        }

        protected void cmbCreditNoteNumSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCreditNoteNumSystem.Items.Count > 0)
            {
                txtCreditNoteNumSystem.Text = (cmbCreditNoteNumSystem.Items[cmbCreditNoteNumSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCreditDebitNoteDate);
            }
        }

        protected void cmbCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeCustomerType();
            Set_Focus_To_Next_Control(cmbCustomerType);
            btnLanguage.Attributes.Remove("onclick");
            btnLanguage_Top.Attributes.Remove("onclick");

        }

        private void ChangeCustomerType()
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                hdfCustomerID.Value = "";
                hdfCustomerBranchID.Value = "";
                lblCustomerCode.Font.Bold = false;
                lblCustomerBranch.Font.Bold = false;
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                txtCustomerBranchDescription.Text = "";
                txtCustomerBranchDescription.Text = "";

                txtCustomerCode.ReadOnly = true;
                txtCustomerBranch.ReadOnly = true;
                imgbtnCustomerCode.Enabled = false;
                imgbtnCustomerBranch.Enabled = false;
                txtCustomerName.ReadOnly = false;
                txtContactNo.ReadOnly = false;

                rqfvCustomerName.Enabled = true;
                lblCustomerName.Font.Bold = true;
                imgbtnCustomerName.Enabled = true;

                rqvfCustomerCode.Enabled = false;

                cmbAddress.Enabled = true;
                txtContactPerson.ReadOnly = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, Convert.ToInt32(ViewState["DirectSaleReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, true, false, true);

                if (cmbAddress.SelectedValue != "" && cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    btnAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + "," + Convert.ToInt32(cmbAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["DirectSaleReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectSaleReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                    btnAddressDetail.Enabled = true;
                }
                else
                {
                    btnAddressDetail.Enabled = false;
                    btnAddressDetail.Attributes.Remove("onclick");
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
            }
            else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                lblCustomerCode.Font.Bold = true;
                txtCustomerName.Text = "";
                txtContactNo.Text = "";

                txtCustomerCode.ReadOnly = false;
                txtCustomerBranch.ReadOnly = false;
                imgbtnCustomerCode.Enabled = true;
                imgbtnCustomerBranch.Enabled = true;
                txtCustomerName.ReadOnly = true;
                txtContactNo.ReadOnly = true;
                txtContactPerson.ReadOnly = false;
                rqvfCustomerCode.Enabled = true;

                rqfvCustomerName.Enabled = false;
                lblCustomerName.Font.Bold = false;
                imgbtnCustomerName.Enabled = false;
                cmbAddress.Enabled = false;
                cmbAddress.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
            else
            {
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfCustomerID.Value = "";
                txtCustomerName.Text = "";
                txtCustomerBranch.Text = "";
                txtCustomerBranchDescription.Text = "";
                hdfCustomerBranchID.Value = "";
                cmbAddress.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtCustomerName.ReadOnly = true;
                txtContactNo.ReadOnly = true;

                txtCustomerCode.ReadOnly = true;
                imgbtnCustomerCode.Enabled = false;
                rqvfCustomerCode.Enabled = false;
                imgbtnCustomerBranch.Enabled = false;
                txtCustomerBranch.ReadOnly = true;

                lblCustomerCode.Font.Bold = false;
                txtContactPerson.ReadOnly = true;
                rqfvCustomerName.Enabled = false;
                lblCustomerName.Font.Bold = false;
                imgbtnCustomerName.Enabled = false;
                cmbAddress.Enabled = false;
                cmbAddress.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
            Address_Change();
        }

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }

        protected void cmbAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            Address_Change();
        }

        protected void Address_Change()
        {
            if (cmbAddress.SelectedValue != "" && cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                btnAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + "," + Convert.ToInt32(cmbAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["DirectSaleReturnID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectSaleReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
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

        #region set_Focus_To_Next_Control

        protected void Set_Focus_To_Next_Control(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (sender == txtCompanyCode || sender == imgbtnCompanyCode)
            {
                if (txtCompanyCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbNumberingSystem);
                }

            }
            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                {
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                }
                else if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    Set_Focus_To_Next_Control(txtWareHouseCode);
                }
            }
            else if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationUnit)
            {
                if (txtOrganizationUnit.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtSalesOrganizationCode);
                }
            }
            else if (sender == txtWareHouseCode || sender == imgbtnWareHouseCode)
            {
                if (txtWareHouseCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtSalesOrganizationCode);
                }
            }
            else if (sender == txtSalesOrganizationCode || sender == imgbtnSalesOrganization)
            {
                if (txtSalesOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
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
                    Set_Focus_To_Next_Control(txtInvoiceNumber);
                }
            }
            else if (sender == txtInvoiceNumber || sender == imgbtnInvoiceNumber)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtInvoiceNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNumber);
                }
                else if (dtpInvoiceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbStatus);
                }
            }
            else if (sender == dtpInvoiceDate)
            {
                if (dtpInvoiceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbStatus);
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
                else
                {
                    Set_Focus_To_Next_Control(txtSaleTypeCode);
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
                    Set_Focus_To_Next_Control(txtSaleTypeCode);
                }
            }
            else if (sender == txtSaleTypeCode || sender == imgbtnSaleTypeCode)
            {
                if (txtSaleTypeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtSalesSalesPersonCode);
                }
            }
            else if (sender == txtSalesSalesPersonCode || sender == imgbtnSalesSalesPerson)
            {
                if (txtSalesSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesSalesPersonCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtSalesReturnSalesPersonCode);
                }
            }
            else if (sender == txtSalesReturnSalesPersonCode || sender == imgbtnSalesReturnSalesPerson)
            {
                if (txtSalesReturnSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesReturnSalesPersonCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCustomerType);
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
            else if (sender == txtCustomerCode || sender == imgbtnCustomerCode)
            {
                if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtCustomerBranch);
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
                    Set_Focus_To_Next_Control(cmbAddress);
                }
            }
            else if (sender == txtCustomerBranch || sender == imgbtnCustomerBranch)
            {
                if (txtCustomerBranch.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranch);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCurrency);
                }
            }
            else if (sender == cmbAddress)
            {
                if (cmbAddress.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAddress);
                }
                else if (txtContactNo.Text == "")
                {
                    Set_Focus_To_Next_Control(txtContactNo);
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDirectSaleReturn);
                }
            }
            else if (sender == txtPricelist || sender == imgbtnPricelist)
            {
                if (txtPricelist.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelist);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDirectSaleReturn);
                }
            }
            else if (sender == cmbRoundingOffTo)
            {

                if (cmbRoundingOffTo.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRoundingOffTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculateTCD);
                }
            }
            else if (sender == txtOtherGroupTCDCode || sender == imgbtnOtherGroupTCD)
            {
                if (txtOtherGroupTCDCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbPaymentRoute);
                }
            }
            else if (sender == cmbPaymentRoute)
            {

                if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtBankCashCode);
                }
            }
            else if (sender == txtBankCashCode)
            {
                if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else
                {
                    if (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);

                    }
                }
            }
            else if (sender == cmbCreditNoteNumSystem)
            {
                if (cmbCreditNoteNumSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCreditNoteNumSystem);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCreditDebitNoteDate);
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

        #endregion

        protected void Set_Customer_And_Branch_Readonly(bool FromClearScreen)
        {
            if (Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value) != 0)
            {
                cmbCustomerType.Enabled = false;
                txtCustomerCode.ReadOnly = true;
                imgbtnCustomerCode.Enabled = false;
                txtCustomerBranch.ReadOnly = true;
                imgbtnCustomerBranch.Enabled = false;
                txtCustomerName.ReadOnly = true;
                txtSaleTypeCode.ReadOnly = true;
                imgbtnSaleTypeCode.Enabled = false;
            }


            if ((bool)FromClearScreen == true)
            {
                cmbCustomerType.Enabled = true;
                txtCustomerCode.ReadOnly = false;
                imgbtnCustomerCode.Enabled = true;
                txtCustomerBranch.ReadOnly = false;
                imgbtnCustomerBranch.Enabled = true;
                txtCustomerName.ReadOnly = true;
                txtSaleTypeCode.ReadOnly = false;
                imgbtnSaleTypeCode.Enabled = true;
            }
        }

        #region btnSearchComponent_Click

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                ViewState["SearchComponentButtonClicked"] = true;
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDirectSaleReturn_Row"];
                GridItemEventArgs e2 = (GridItemEventArgs)Session["grdDirectSaleReturnReceipt_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                {
                    txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox), e);
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOMCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOM].Controls[0] as TextBox), e);

                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageLocationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageLocation].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageSection_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageSectionCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageSection_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageSection].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageBin_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageBinCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageBin_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageBin].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtPricelistgrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtPricelistgrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtGroupTCDgrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_GroupTCDCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtGroupTCDgrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_GroupTCD].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtReasonType_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtReasonType_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReasonUserDefineType].Controls[0] as TextBox), e);
                    }
                }
            }
        }
        #endregion


        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem(bool varFromOU)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (varFromOU == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);

            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                Set_Focus_To_Next_Control(txtCompanyCode);


            }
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

        #region btnrdwinClose_Click

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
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

                        if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem(true);
                        }
                        else if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                        {
                            Search_For_NumberingSystem(false);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(Request.QueryString["SSCID"]), (Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                                txtInvoiceNumber.Text = ViewState["DirectSalesReturnNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["DirectSalesReturnNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["DirectSalesReturnNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["DirectSalesReturnNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["DirectSalesReturnNo"];
                                }
                            }
                            ViewState["DirectSalesReturnNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Company"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false, 0);
                                txtCompanyCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtCompanyCode.Text = ViewState["CompanyCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtCompanyCode);
                            ViewState["ConfirmationPostBack_Company"] = false;
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCompanyCode.ID.ToString(), false);
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false, 0);
                                txtOrganizationUnit_TextChanged(sender, e);
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_OU"] = false;

                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID.ToString(), false);
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_WH"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false, 0);
                                txtWareHouseCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtWareHouseCode.Text = ViewState["WareHouseCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtWareHouseCode);
                            ViewState["ConfirmationPostBack_WH"] = false;
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtWareHouseCode.ID.ToString(), false);
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_DirectSaleNumber"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtDirectSaleNumber.ID, false);
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdDirectSaleReturn.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["UpdateReferenceData"] = true;
                                }
                                //(Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0].Rows.Clear();
                                //grdDirectSaleReturn.Rebind();
                                // txtDirectSaleNumber_TextChanged(sender, e);
                                hdfDirectSaleID.Value = "";
                                hdfDirectSaleReferenceID.Value = "";
                                txtDirectSaleNumber.Text = "";
                                txtDirectSaleDate.Text = "";
                            }
                            else
                            {
                                txtDirectSaleNumber.Text = ViewState["DirectSaleNumber"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDirectSaleNumber);
                            }

                            ViewState["ConfirmationPostBack_DirectSaleNumber"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        //if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OtherTCD"]) == true)
                        //{
                        //    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                        //    {
                        //        hdfOtherGroupTCDAmount.Value = "";
                        //        Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn)] = null;
                        //        txtOtherGroupTCDCode_TextChanged(sender, e);
                        //    }
                        //    else
                        //    {
                        //        txtOtherGroupTCDCode.Text = ViewState["OtherGroupTCDCode"].ToString();
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
                        //    }
                        //    ViewState["ConfirmationPostBack_OtherTCD"] = false;
                        //    hdfSoftwareSubComponentID.Value = "";
                        //    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOtherGroupTCDCode.ID.ToString(), false);
                        //}

                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn:
                                    {
                                        if (varSearchComponent[2].ToString() == txtInvoiceNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfInvoiceNumber);
                                            varControlArrayList.Add(txtInvoiceNumber);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtInvoiceNumber.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                Set_Focus_To_Next_Control(txtInvoiceNumber);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRevarsalDirectSaleReturnID);
                                            varControlArrayList.Add(txtReversalNumber);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                            if (hdfRevarsalDirectSaleReturnID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                Set_Focus_To_Next_Control(txtReversalNumber);
                                            }
                                        }
                                    }

                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale:
                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSale:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDirectSaleNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDirectSaleID);
                                            varControlArrayList.Add(hdfDirectSaleReferenceID);
                                            varControlArrayList.Add(txtDirectSaleNumber);
                                            varControlArrayList.Add(txtDirectSaleDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                            ViewState["ProperReference_GetDetail"] = false;
                                            // txtDirectSaleDate.Text = (txtDirectSaleDate.Text == objLogin_Information.NullDate ? null : txtDirectSaleDate.Text);
                                            Set_Focus_To_Next_Control(txtDirectSaleNumber);
                                            ViewState["DirectSaleNumber"] = txtDirectSaleNumber.Text;
                                            if (Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value) != 0)
                                            {
                                                SetGridColumn(false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                SetGridColumn(true);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDirectSaleNumber);
                                            }
                                        }
                                    }

                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtWareHouseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfWarehouseID);
                                            varControlArrayList.Add(txtWareHouseCode);
                                            varControlArrayList.Add(txtWareHouse);
                                            varControlArrayList.Add(hdfWarehouseCalendarStartingDate);
                                            varControlArrayList.Add(hdfStockIsManagedInSubDivision);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                            ViewState["SockIsManagedInSubDivision"] = hdfStockIsManagedInSubDivision.Value;
                                            if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                                            {
                                                SetWHSystemConfigurationInfo(Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), (sender as Control));
                                                SetDefaultReceiptInformation();
                                                cmbNumberingSystem.Items.Clear();
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    Set_Numbering_System_ViewState();
                                                    Set_Operation_Button();
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                }

                                                //hdfOrganizationUnitID.Value = "";
                                                //txtOrganizationUnitCode.Text = "";
                                                //txtOrganizationUnit.Text = "";
                                                //hdfOUCalendarStartingDate.Value = "";

                                                //txtOrganizationUnitCode.ReadOnly = true;
                                                //imgbtnOrganizationUnit.Enabled = false;
                                                //rqfvOrganizationUnitCode.Enabled = false;
                                                //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtOrganizationUnitCode.ID, (sender as Control).ID, true);
                                                //GridColumnChange();
                                                //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, grdDirectSaleReturn.ID, (sender as Control).ID, true);
                                            }
                                            else
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingSystem.Text = "";
                                                //txtOrganizationUnitCode.ReadOnly = false;
                                                //imgbtnOrganizationUnit.Enabled = true;
                                                //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtOrganizationUnitCode.ID, (sender as Control).ID, true);
                                                //GridColumnChange();
                                                //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, grdDirectSaleReturn.ID, (sender as Control).ID, true);
                                            }

                                            hdfSaleTypeID.Value = "";
                                            txtSaleTypeCode.Text = "";
                                            txtSaleTypeDescription.Text = "";

                                            ViewState["WareHouseCode"] = txtWareHouseCode.Text;
                                            Set_Focus_To_Next_Control(txtWareHouseCode);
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

                                            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                            {

                                                cmbNumberingSystem.Items.Clear();
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    Set_Numbering_System_ViewState();
                                                    Set_Operation_Button();
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                }


                                                DataRow My_DataRow;
                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, true, txtSalesOrganizationCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);

                                                hdfSalesOrganizationID.Value = My_DataRow["ID"].ToString();
                                                txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                                                txtSalesOrganization.Text = My_DataRow["Description"].ToString();
                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSalesOrganizationCode.ID, (sender as Control).ID, true);

                                                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                                                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                                                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtDistributionChannelCode.ID, (sender as Control).ID, true);

                                                //hdfWarehouseID.Value = "";
                                                //txtWareHouseCode.Text = "";
                                                //txtWareHouse.Text = "";
                                                //hdfWarehouseCalendarStartingDate.Value = "";
                                                //hdfStockIsManagedInSubDivision.Value = "";
                                                //ViewState["SockIsManagedInSubDivision"] = false;
                                                //txtWareHouseCode.ReadOnly = true;
                                                //imgbtnWareHouseCode.Enabled = false;
                                                //rqfvWarehouseCode.Enabled = false;
                                                //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtWareHouseCode.ID, (sender as Control).ID, true);

                                                //GridColumnChange();
                                                //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, grdDirectSaleReturn.ID, (sender as Control).ID, true);
                                            }
                                            else
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingSystem.Text = "";

                                                hdfSalesOrganizationID.Value = "";
                                                txtSalesOrganizationCode.Text = "";
                                                txtSalesOrganization.Text = "";
                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSalesOrganizationCode.ID, (sender as Control).ID, true);

                                                hdfDistributionChannelID.Value = "";
                                                txtDistributionChannelCode.Text = "";
                                                txtDistributionChannel.Text = "";
                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtDistributionChannelCode.ID, (sender as Control).ID, true);

                                                //txtWareHouseCode.ReadOnly = false;
                                                //imgbtnWareHouseCode.Enabled = true;
                                                //rqfvWarehouseCode.Enabled = true;
                                                //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtWareHouseCode.ID, (sender as Control).ID, true);

                                                //GridColumnChange();
                                                //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, grdDirectSaleReturn.ID, (sender as Control).ID, true);
                                            }

                                            hdfSaleTypeID.Value = "";
                                            txtSaleTypeCode.Text = "";
                                            txtSaleTypeDescription.Text = "";

                                            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                            SetOUSystemConfigurationInfo(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (sender as Control));
                                            SetSystemConfigurationInfoForDefaultSaleType(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                                            SetDefaultReceiptInformation();
                                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanyCode);
                                            varControlArrayList.Add(txtCompany);
                                            varControlArrayList.Add(hdfLocalCurrencyID);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            ViewState["CompanyCode"] = txtCompanyCode.Text;

                                            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                                            {
                                                cmbCurrency.SelectedValue = hdfLocalCurrencyID.Value;
                                            }
                                            else
                                            {
                                                cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                                            }
                                            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                                            txtExchangeRate.ReadOnly = true;
                                            hdfOrganizationUnitID.Value = "";
                                            txtOrganizationUnitCode.Text = "";
                                            txtOrganizationUnit.Text = "";
                                            hdfOUCalendarStartingDate.Value = "";
                                            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtOrganizationUnitCode.ID, txtCompanyCode.ID, true);

                                            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    Set_Numbering_System_ViewState();
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                }
                                            }
                                            else
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingSystem.Text = "";
                                            }

                                            hdfSaleTypeID.Value = "";
                                            txtSaleTypeCode.Text = "";
                                            txtSaleTypeDescription.Text = "";

                                            Set_Focus_To_Next_Control(txtCompanyCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSaleTypeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSaleTypeID);
                                            varControlArrayList.Add(txtSaleTypeCode);
                                            varControlArrayList.Add(txtSaleTypeDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSaleTypeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesSalesPersonCode);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSalesOrganizationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSalesOrganizationID);
                                            varControlArrayList.Add(txtSalesOrganizationCode);
                                            varControlArrayList.Add(txtSalesOrganization);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtSalesOrganizationCode);
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDistributionChannelCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDistributionChannelID);
                                            varControlArrayList.Add(txtDistributionChannelCode);
                                            varControlArrayList.Add(txtDistributionChannel);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtDistributionChannelCode);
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
                                            varControlArrayList.Add(txtPricelist);
                                            varControlArrayList.Add(txtPricelistDesc);
                                            varControlArrayList.Add(txtContactPerson);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_17, varSearchComponent.Length);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            if (hdfCustomerBranchID.Value != "")
                                            {
                                                //DataRow My_DataRow;
                                                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", Convert.ToDateTime(txtInvoiceDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, txtInvoiceDate.Text))), BL_Common.Common.Enum_SituationID.Two);
                                                //hdfPricelist.Value = My_DataRow["PriceListID"].ToString();
                                                //txtPricelist.Text = My_DataRow["ParentPriceListCode"].ToString();
                                                //txtPricelistDesc.Text = My_DataRow["ParentPriceList"].ToString();

                                                if (Convert.ToInt32(hdfPricelist.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPricelist.Value) != 0)
                                                {
                                                    txtPricelist.ReadOnly = true;
                                                    imgbtnPricelist.Enabled = false;
                                                }
                                                else
                                                {
                                                    txtPricelist.ReadOnly = false;
                                                    imgbtnPricelist.Enabled = true;
                                                }
                                                //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPricelist.ID, (sender as Control).ID, true);
                                                //if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) == 0)
                                                //{
                                                //    hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                                                //    txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                                                //    txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
                                                //    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);
                                                //}
                                                //txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                                            }
                                            else
                                            {
                                                txtPricelist.ReadOnly = false;
                                                imgbtnPricelist.Enabled = true;

                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPricelist.ID, (sender as Control).ID, true);
                                            }
                                            currencyChange();
                                            Set_Focus_To_Next_Control(txtCustomerCode);
                                        }

                                        if (varSearchComponent[2].ToString() == txtCustomerName.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCustomerName);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtCustomerName);
                                            ViewState["CustomerName"] = txtCustomerName.Text.ToString();
                                            if (txtCustomerName.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAddress);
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
                                        if (varSearchComponent[2].ToString() == txtCustomerBranch.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerBranchID);
                                            varControlArrayList.Add(txtCustomerBranch);
                                            varControlArrayList.Add(txtCustomerBranchDescription);
                                            varControlArrayList.Add(cmbCurrency);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(hdfGroupTCDID);
                                            varControlArrayList.Add(txtGroupTCD);
                                            varControlArrayList.Add(txtGroupTCDDescription);
                                            varControlArrayList.Add(hdfPriceListID);
                                            varControlArrayList.Add(txtPricelist);
                                            varControlArrayList.Add(txtPricelistDesc);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfCustomerBranchID.Value != "")
                                            {
                                                DataRow My_DataRow;

                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), BL_Common.Common.Enum_SituationID.Two);

                                                if (Convert.ToInt32(hdfPricelist.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPricelist.Value) != 0)
                                                {
                                                    txtPricelist.ReadOnly = true;
                                                    imgbtnPricelist.Enabled = false;
                                                }
                                                else
                                                {
                                                    txtPricelist.ReadOnly = false;
                                                    imgbtnPricelist.Enabled = true;
                                                }
                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPricelist.ID, (sender as Control).ID, true);

                                                hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                                                txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                                                txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);

                                                txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                                            }
                                            else
                                            {
                                                txtPricelist.ReadOnly = false;
                                                imgbtnPricelist.Enabled = true;

                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPricelist.ID, (sender as Control).ID, true);
                                            }
                                            Set_Focus_To_Next_Control(txtCustomerBranch);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSalesSalesPersonCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSalesSalesPersonID);
                                            varControlArrayList.Add(txtSalesSalesPersonCode);
                                            varControlArrayList.Add(txtSalesSalesPerson);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtSalesSalesPersonCode);
                                        }
                                        if (varSearchComponent[2].ToString() == txtSalesReturnSalesPersonCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSalesReturnSalesPersonID);
                                            varControlArrayList.Add(txtSalesReturnSalesPersonCode);
                                            varControlArrayList.Add(txtSalesReturnSalesPerson);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtSalesReturnSalesPersonCode);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (varSearchComponent_Grid[2] == grdDirectSaleReturn.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDirectSaleReturn_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdDirectSaleReturn_ItemCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ItemID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_Item.Remove(pconst_grdDirectSaleReturn_Item.IndexOf("#"))].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOMID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOMCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOM].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_DecimalAllowed].Controls[0] as CheckBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_Cost].Controls[0] as RadNumericTextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdDirectSaleReturn_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                if (((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ItemID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReturnUnits].Controls[0] as TextBox));
                                                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                                    {
                                                        set_DefaultStorageLocationForItem((e1.Item as GridEditableItem), true);
                                                    }
                                                    else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                                                    {
                                                        set_DefaultStorageSectionBinForItem((e1.Item as GridEditableItem), true);
                                                    }
                                                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdDirectSaleReturn, ((e1.Item as GridEditableItem)[grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdDirectSaleReturn.Columns[pconst_grdDirectSaleReturn_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ItemCode].Controls[0] as TextBox));
                                                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                                    {
                                                        set_DefaultStorageLocationForItem((e1.Item as GridEditableItem), false);
                                                    }
                                                    else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                                                    {
                                                        set_DefaultStorageSectionBinForItem((e1.Item as GridEditableItem), false);
                                                    }
                                                }

                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdDirectSaleReturn_Row"] = null;
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    {
                                        if (varSearchComponent_Grid[2] == grdDirectSaleReturn.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDirectSaleReturn_Row"];
                                            DataRow My_DataRow = null;
                                            int varItemID = 0;

                                            if (varSearchComponent[2].ToString() == pconst_grdDirectSaleReturn_UOMCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOMID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOMCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOM].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_DecimalAllowed].Controls[0] as CheckBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdDirectSaleReturn_ReturnUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                if (((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (varItemID != 0 && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOMID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                    {
                                                        if (Convert.ToInt32(hdfPricelist.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPricelist.Value) == 0)
                                                        {
                                                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                                                            ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PriceListID"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["PriceListCode"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).Text = My_DataRow["PriceList"].ToString();
                                                        }
                                                        else
                                                        {
                                                            if (txtPricelist.ReadOnly == false)
                                                            {
                                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDirectSaleReturn_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.Eight);

                                                                if (My_DataRow["PricelistIsFix"].ToString() == "" ? false : Convert.ToBoolean(My_DataRow["PricelistIsFix"].ToString()) == true)
                                                                {
                                                                    ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PriceListID"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["PriceListCode"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).Text = My_DataRow["PriceList"].ToString();
                                                                }
                                                                else
                                                                {
                                                                    ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPricelist.Value;
                                                                    ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox).Text = txtPricelist.Text;
                                                                    ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).Text = txtPricelistDesc.Text;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPricelist.Value;
                                                                ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox).Text = txtPricelist.Text;
                                                                ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox).Text = txtPricelistDesc.Text;
                                                            }
                                                        }
                                                    }
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReturnUnits].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_UOMCode].Controls[0] as TextBox));
                                                }

                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdDirectSaleReturn_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdDirectSaleReturn.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDirectSaleReturn_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdDirectSaleReturn_PriceListCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if ((((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_Rate].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceListCode].Controls[0] as TextBox);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_PriceList].Controls[0] as TextBox);
                                                        }
                                                    }
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdDirectSaleReturn_Row"] = null;
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtPricelist.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPricelist);
                                            varControlArrayList.Add(txtPricelist);
                                            varControlArrayList.Add(txtPricelistDesc);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtPricelist);
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location:
                                    {
                                        if (varSearchComponent_Grid[2] == grdDirectSaleReturn.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDirectSaleReturn_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdDirectSaleReturn_StorageLocationCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageLocationID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageLocationCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageLocation].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageLocationCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageLocation].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_Remark].Controls[0] as TextBox));
                                                }
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdDirectSaleReturn_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection:
                                    {
                                        if (varSearchComponent_Grid[2] == grdDirectSaleReturn.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDirectSaleReturn_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdDirectSaleReturn_StorageSectionCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageSectionIDComp].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageSectionCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageSection].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageSectionIDComp].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageSectionCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageSection].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageBinCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageBin].Controls[0] as TextBox));
                                                    }
                                                }
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdDirectSaleReturn_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin:
                                    {
                                        if (varSearchComponent_Grid[2] == grdDirectSaleReturn.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDirectSaleReturn_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdDirectSaleReturn_StorageBinCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageBinIDComp].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageBinCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageBin].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageBinIDComp].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageBinCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageBin].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_Remark].Controls[0] as TextBox);
                                                }
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdDirectSaleReturn_Row"] = null;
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdDirectSaleReturn.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDirectSaleReturn_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReasonUserDefineType].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if (((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReasonUserDefineTypeCode].Controls[0] as TextBox);
                                                        }
                                                        else
                                                        {

                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_ReasonUserDefineType].Controls[0] as TextBox);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_Remark].Controls[0] as TextBox);
                                                    }
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdDirectSaleReturn_Row"] = null;
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdDirectSaleReturn.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDirectSaleReturn_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdDirectSaleReturn_GroupTCDCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_GroupTCDID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_GroupTCDCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_GroupTCD].Controls[0] as TextBox);

                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if ((((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_GroupTCDID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        if (Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn))
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageLocationCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageLocation].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageSectionCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_StorageSection].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_GroupTCDCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDirectSaleReturn_GroupTCD].Controls[0] as TextBox));
                                                        }
                                                    }

                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdDirectSaleReturn_Row"] = null;
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtGroupTCD.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGroupTCDID);
                                            varControlArrayList.Add(txtGroupTCD);
                                            varControlArrayList.Add(txtGroupTCDDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtGroupTCD);
                                        }

                                        if (varSearchComponent[2].ToString() == txtOtherGroupTCDCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOtherGroupTCDID);
                                            varControlArrayList.Add(txtOtherGroupTCDCode);
                                            varControlArrayList.Add(txtOtherGroupTCDDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            ViewState["OtherGroupTCDID"] = hdfOtherGroupTCDID.Value;
                                            ViewState["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text;
                                            ViewState["OtherGroupTCDDescription"] = txtOtherGroupTCDDescription.Text;
                                            if (txtOtherGroupTCDDescription.Text != "" && txtGrossAmount.Text != "" && Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtGrossAmount.Text)) != 0)
                                            {
                                                lnkbtnOtherTCD.Enabled = true;
                                                lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn) + "," + Convert.ToInt32(ViewState["DirectSaleReturnID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpInvoiceDate.SelectedDate.ToString() + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnOtherTCD);
                                            }
                                            else
                                            {
                                                lnkbtnOtherTCD.Enabled = false;
                                                lnkbtnOtherTCD.Attributes.Remove("onclick");
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
                                            }
                                        }

                                    }
                                    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;
            }
        }

        #endregion

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, e.Argument.ToString(), "", true);
        }
        //>>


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
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, 0, 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    Session["DirectSaleReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["DirectSaleReturn_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, Convert.ToInt32(ViewState["DirectSaleReturnID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    Session["DirectSaleReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["DirectSaleReturn_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
                    grdInvoiceTCD.DataSource = (Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    grdInvoiceTCD.DataBind();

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
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
        }

        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            hdfSearchComponent.Value = "";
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
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, item, grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
                //(item[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            }
        }

        //Change
        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalAmount = 0;
            double varDiscountAmount = 0;
            double varSuspenseAmount = 0;
            if ((Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToByte(row["TCDTypeID"]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount && Convert.ToBoolean(row["HasEffectOnNetRate"]) == true)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDouble(row[pconst_grdDirectSaleReturn_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdDirectSaleReturn_Amount].ToString());
                    }
                    if (Convert.ToByte(row["TCDTypeID"]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                    {
                        varDiscountAmount = varDiscountAmount + Convert.ToDouble(row[pconst_grdDirectSaleReturn_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdDirectSaleReturn_Amount].ToString());
                    }
                    if (Convert.ToBoolean(row["HasEffectOnNetRate"]) == false)
                    {
                        varSuspenseAmount = varSuspenseAmount + Convert.ToDouble(row[pconst_grdDirectSaleReturn_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdDirectSaleReturn_Amount].ToString());
                    }

                }
                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                    txtTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                    txtDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varDiscountAmount.ToString());
                    txtSuspenseAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varSuspenseAmount.ToString());
                    txtNetAmount.Text = objWS_General.Compute_Net_Amount_New(0, Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), (Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
                    ViewState["NetAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtNetAmount.Text);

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
            ViewState["SearchComponentButtonClicked"] = false;
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CheckForSupplierIsMandatory()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet);
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierIsMandatory]) == true && SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    //ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString() + (i + 1).ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }

        protected void btnGetPaymentAmount_Click(object sender, EventArgs e)
        {
            btnCalculateTCD_Click(sender, e);
            GetPaymentAmount(true, false);
        }

        protected void GetPaymentAmount(bool varClear, bool varSuppress)
        {
            if (Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)) != 0)
            {
                if (hdfDirectSaleID.Value != "" && hdfDirectSaleID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, txtDirectSaleNumber.Text.Trim(), false, true, txtDirectSaleNumber.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfDirectSaleID.Value), Convert.ToInt32(hdfDirectSaleReferenceID.Value), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtDirectSaleNumber.Text, BL_Common.Common.Enum_SituationID.Two, 0, 0);
                    ViewState["BalanceAmount"] = My_DataRow["BalanceAmount"].ToString();
                }

                // reference of direct sale is not compulsory.... so in that case zero will be deducted from net amount..
                txtAmount.Text = (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)) - Convert.ToDecimal(ViewState["BalanceAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ViewState["BalanceAmount"].ToString()))).ToString();
                txtAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtAmount.Text.Trim());
            }
            else
            {
                if (varSuppress == false)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SeventySix]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNetAmount);
                    return;
                }
            }
            Set_Voucher_Information(varClear);
        }

        protected void Set_Voucher_Information(bool varClear)
        {
            if (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) != Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                //rqfvPayee.Enabled = true;
                //lblPayee.Font.Bold = true;

                rqfvPaymentRoute.Enabled = true;
                lblPaymentRoute.Font.Bold = true;

                rqfvPaymentMode.Enabled = true;
                lblPaymentMode.Font.Bold = true;

                rqfvBankCashCode.Enabled = true;
                lblBankCash.Font.Bold = true;

                if (Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue) == 0)
                {
                    cmbPaymentRoute.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute);
                }

                Set_Atribute_For_Search_Component_And_Link_Window_BankCash();

                paymentMode(varClear);

            }
            else
            {
                rqfvPayee.Enabled = false;
                lblPayee.Font.Bold = false;

                rqfvPaymentRoute.Enabled = false;
                lblPaymentRoute.Font.Bold = false;

                rqfvPaymentMode.Enabled = false;
                lblPaymentMode.Font.Bold = false;

                rqfvBankCashCode.Enabled = false;
                lblBankCash.Font.Bold = false;

                //cmbPaymentRoute.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbPaymentMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }

            SetPaymentModeControls(false);

        }
        protected void btnCalculateTCD_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();

            txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["GrossAmount"].ToString());
            txtTotalItemTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["TotalItemTCDAmount"].ToString());
            txtTotalItemDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["TotalItemDiscountAmount"].ToString());

            if (txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TCDCalculation_Amount_Zero]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculateTCD);
                return;
            }
            if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
            {
                if (Session["DirectSaleReturn_Invoice_TCD_DataSet"] == null || (Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                }
                if (objWS_General.Update_Into_TCD_Detail_DataSet_New((Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["DirectSaleReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), 0, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_Slab_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    grdInvoiceTCD.Rebind();
                    CalculateTCDAmountAndGeneratePenalty((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet), Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text)), Convert.ToDecimal(ViewState["GrossAmount"]), Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text)));
                    grdDirectSaleReturn.Rebind();
                }
            }
            else
            {
                if (Session["DirectSaleReturn_Invoice_TCD_DataSet"] != null)
                {
                    txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), (Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString());
                }
                else
                {
                    txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtGrossAmount.Text);
                }
                ViewState["NetAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text);
            }

            if ((txtExchangeRate.Text != "") && (txtExchangeRate.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                txtNetAmountIncludingOH.Text = Convert.ToString(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)) + (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) / Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text))));

                txtNetAmountIncludingOH.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtNetAmountIncludingOH.Text.Trim());

                //if (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) != 0)
                //{
                //    txtNetAmountIncludingOH.Text = Convert.ToString(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) + (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) / Convert.ToDecimal(txtExchangeRate.Text)));
                //}
                //else
                //{
                //    txtNetAmountIncludingOH.Text = "";
                //}
            }
            else
            {
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                return;
            }
        }

        protected void btnGeneratePenalty_Click(object sender, EventArgs e)
        {
            if ((hdfSaleTypeID.Value == "" || hdfSaleTypeID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                return;
            }

            GeneratePenalty();

        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful GeneratePenalty()
        {
            txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ViewState["GrossAmount"].ToString());

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[0], pconst_grdDirectSaleReturn_ReturnUnits, pconst_grdDirectSaleReturn_Delete, false) == false)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDirectSaleReturn);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdDirectSaleReturn, false) == false)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                if (Convert.ToDecimal(ViewState["GrossAmount"]) == 0 && Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightySeven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToDecimal(ViewState["GrossAmount"]) == 0 && (Convert.ToDecimal(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value) != 0 || Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) != 0))
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightyEight]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                objWS_General = new WS_DentaSoft.WS_General();
                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    if (Session["DirectSaleReturn_Invoice_TCD_DataSet"] == null || (Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                    {
                        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    }
                    if (objWS_General.Update_Into_TCD_Detail_DataSet_New((Session["DirectSaleReturn_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Session["DirectSaleReturn_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                        objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(ViewState["GrossAmount"]), 0, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_Slab_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                        grdInvoiceTCD.Rebind();

                    }
                }
                if (CalculateTCDAmountAndGeneratePenalty((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet), Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text)), Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ViewState["GrossAmount"].ToString())), Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CalculateTCDAmountAndGeneratePenalty(DataSet SQL_MyDataSet_Detail_Information, decimal varInvoiceTCDAmount, decimal varGrossAmount, decimal varTotalDiscount)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            // zero value sale validation

            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn))
            {
                byte varReturnVal = 0;
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                varReturnVal = (objWS_Admin.Check_ZeroValue_Purchase_Sale(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0,
                Convert.ToByte(BL_Common.Common.Enum_SituationID.One)));

                if (varReturnVal != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    for (int j = 0; j < (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows.Count; j++)
                    {
                        if (varReturnVal == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two) && Convert.ToBoolean((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[j][pconst_grdDirectSaleReturn_Delete]) == false && Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[j][pconst_grdDirectSaleReturn_Rate]) == 0)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ZeroValueSale_NotAllowedToLoginUser]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, j, pconst_grdDirectSaleReturn_Rate, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        else if (varReturnVal == Convert.ToByte(BL_Common.Common.Enum_SituationID.One) && Convert.ToBoolean((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[j][pconst_grdDirectSaleReturn_Delete]) == false && Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[j][pconst_grdDirectSaleReturn_Rate]) == 0)
                        {
                            ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightyFive]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, j, pconst_grdDirectSaleReturn_Rate, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
            }
            else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn))
            {
                byte varReturnVal = 0;
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                varReturnVal = (objWS_Admin.Check_ZeroValue_Purchase_Sale(0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                    Convert.ToByte(BL_Common.Common.Enum_SituationID.One)));
                if (varReturnVal != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    for (int j = 0; j < (Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows.Count; j++)
                    {
                        if (varReturnVal == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two) && Convert.ToBoolean((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[j][pconst_grdDirectSaleReturn_Delete]) == false && Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[j][pconst_grdDirectSaleReturn_Rate]) == 0)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ZeroValueSale_NotAllowedToLoginUser]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, j, pconst_grdDirectSaleReturn_Rate, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        else if (varReturnVal == Convert.ToByte(BL_Common.Common.Enum_SituationID.One) && Convert.ToBoolean((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[j][pconst_grdDirectSaleReturn_Delete]) == false && Convert.ToDecimal((Session["RM_ACC_TDirectSalesReturnDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[j][pconst_grdDirectSaleReturn_Rate]) == 0)
                        {
                            ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightySix]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, j, pconst_grdDirectSaleReturn_Rate, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
            }

            if (Session["ItemLevelTCDAmount"] != null)
            {
                hdfOtherGroupTCDAmount.Value = Session["ItemLevelTCDAmount"].ToString();
            }
            if (txtExchangeRate.Text == "" || txtExchangeRate.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value) == 0)
            {
                if (GetSalesTypeRelatedInformation(Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFive]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            if (hdfCostAsBenchMark.Value == "" || hdfPriceListAsBenchMark.Value == "" || hdfParentPricelistID.Value == "" || hdfPriceListID.Value == "")
            {
                ajxmngr.Alert((Session["RM_ACC_TDirectSalesReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFive]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            decimal varItemPenaltyAmount = 0;
            decimal varTotalPenaltyAmount = 0;
            decimal varItemCost = 0;
            decimal varNetSaleReturnRate = 0;
            decimal varRate = 0, varNetSaleReturnRateLocal = 0, varBaseUOMUnits, varNetSaleReturnRateExcludingOtherGroupTCD = 0, varSalesmanNetRate = 0;
            int varCostingReferenceID = 0;
            decimal varExchangeRate = 0;
            varExchangeRate = Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim()));

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_Delete]) == false)
                {
                    decimal varAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_Amount]);
                    decimal varUnits = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_ReturnUnits.Remove(pconst_grdDirectSaleReturn_ReturnUnits.IndexOf("#"))]);
                    varRate = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_Rate]);
                    varBaseUOMUnits = objWS_MaterialManagement.MM_MUOM_Get_BaseUOMUnits(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_ItemID.Remove(pconst_grdDirectSaleReturn_ItemID.IndexOf("#"))]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_UOMID.Remove(pconst_grdDirectSaleReturn_UOMID.Length - 1)]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    if (varBaseUOMUnits == 0)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_UOMCode, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        else
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_UOM, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    decimal varMinimumRate = 0, varMaximumRate = 0;
                    bool varIsValid;
                    int varValidPriceListID;
                    byte varOutPutSituationID;
                    if (varGrossAmount != 0)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_TCDAmount] = ((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_ItemDiscountAmount] = (((varAmount * varTotalDiscount) / varGrossAmount));
                    }
                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDirectSaleReturn_ItemNatureID.Remove(pconst_grdDirectSaleReturn_ItemNatureID.IndexOf("#"))]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular) && (Convert.ToBoolean(hdfCostAsBenchMark.Value == "" ? false.ToString() : hdfCostAsBenchMark.Value) == true) && (Convert.ToBoolean(hdfPriceListAsBenchMark.Value == "" ? false.ToString() : hdfPriceListAsBenchMark.Value) == false))
                    {
                        if (objWS_MaterialManagement.MM_MItem_Get_ItemCost(Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_ItemID.Remove(pconst_grdDirectSaleReturn_ItemID.IndexOf("#"))]), varUnits, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out varItemCost, out varCostingReferenceID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            varNetSaleReturnRate = CalculateSellingPriceAfterDiscountFreeUnits(Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())), varRate, varAmount, varTotalDiscount, varUnits, 0, varGrossAmount, Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value), varBaseUOMUnits, varInvoiceTCDAmount, out varNetSaleReturnRateLocal, out varNetSaleReturnRateExcludingOtherGroupTCD, out varSalesmanNetRate);

                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_NetSaleReturnRate] = Math.Round(varNetSaleReturnRate, 4).ToString();

                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_Edit] = true;
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_CompareRate] = Math.Round((varItemCost * varBaseUOMUnits), 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_BaseUOMUnits] = varBaseUOMUnits;
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_NetSaleReturnRateExcludingOtherGroupTCD] = varNetSaleReturnRateExcludingOtherGroupTCD;
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_BaseUOMUnitsRate] = Math.Round((varNetSaleReturnRate / varBaseUOMUnits), 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_NetSaleReturnRateInLocal] = varNetSaleReturnRateLocal;

                            //<<<<<<<<<<<<<<<<<

                            if (Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value) != 0)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_CompareRate] = Math.Round(varItemCost, 4).ToString();
                                varItemPenaltyAmount = SetPenaltyAmount(varNetSaleReturnRate, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_NetSaleRate]), i, varUnits);
                            }
                            else
                            {
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_CompareRate] = Math.Round(varItemCost, 4).ToString();
                                varItemPenaltyAmount = SetPenaltyAmount(varNetSaleReturnRate, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_NetSaleRate]), i, varUnits);

                            }
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_PenaltyAmount] = Math.Round(varItemPenaltyAmount, 4).ToString();
                            //>>>>>>>>>>>>>
                            varTotalPenaltyAmount = varTotalPenaltyAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_PenaltyAmount]);
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemCost_Zero]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_ItemCode, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    else if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDirectSaleReturn_ItemNatureID.Remove(pconst_grdDirectSaleReturn_ItemNatureID.IndexOf("#"))]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular) && (Convert.ToBoolean(hdfCostAsBenchMark.Value == "" ? false.ToString() : hdfCostAsBenchMark.Value) == false) && (Convert.ToBoolean(hdfPriceListAsBenchMark.Value == "" ? false.ToString() : hdfPriceListAsBenchMark.Value) == true))
                    {
                        // PriceListRelatedChecking

                        objWS_SalesDistribution.Check_SD_MPricelist_Valid_New(Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), 0, 0, 0,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        0,
                        Convert.ToInt32(hdfParentPricelistID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPricelistID.Value),
                        Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value),
                        Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(cmbCurrency.SelectedValue),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_ItemID.Remove(pconst_grdDirectSaleReturn_ItemID.IndexOf("#"))]),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_UOMID.Remove(pconst_grdDirectSaleReturn_UOMID.IndexOf("#"))]),
                        Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_ReturnUnits.Remove(pconst_grdDirectSaleReturn_ReturnUnits.IndexOf("#"))]),
                        Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_Rate]),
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
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Five:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Units_Mismatch]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_ReturnUnits, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Six:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_FixRate]["Description"].ToString() + varMinimumRate);
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDirectSaleReturn, i, pconst_grdDirectSaleReturn_Rate, true);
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
                            varNetSaleReturnRate = CalculateSellingPriceAfterDiscountFreeUnits(Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())), varRate, varAmount, varTotalDiscount, varUnits, 0, varGrossAmount, Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value), varBaseUOMUnits, varInvoiceTCDAmount, out varNetSaleReturnRateLocal, out varNetSaleReturnRateExcludingOtherGroupTCD, out varSalesmanNetRate);

                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_NetSaleReturnRate] = Math.Round(varNetSaleReturnRate, 4).ToString();

                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_Edit] = true;
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_CompareRate] = Math.Round((varMinimumRate * varExchangeRate), 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_BaseUOMUnits] = varBaseUOMUnits;
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_NetSaleReturnRateExcludingOtherGroupTCD] = varNetSaleReturnRateExcludingOtherGroupTCD;
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_BaseUOMUnitsRate] = Math.Round((varNetSaleReturnRate / varBaseUOMUnits), 4).ToString();
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_NetSaleReturnRateInLocal] = varNetSaleReturnRateLocal;

                            //<>>>>>>>>>>>
                            if (Convert.ToInt32(hdfDirectSaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectSaleID.Value) != 0)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_CompareRate] = Math.Round(varMinimumRate, 4).ToString();
                                varItemPenaltyAmount = SetPenaltyAmount(varNetSaleReturnRate, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_NetSaleRate]), i, varUnits);

                            }
                            else
                            {
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_CompareRate] = Math.Round(varMinimumRate, 4).ToString();
                                varItemPenaltyAmount = SetPenaltyAmount(varNetSaleReturnRate, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_NetSaleRate]), i, varUnits);
                            }
                            //>>>>>>>>>>>>>>>>

                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_PenaltyAmount] = Math.Round(varItemPenaltyAmount, 4).ToString();

                            varTotalPenaltyAmount = varTotalPenaltyAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_PenaltyAmount]);

                        }
                    }
                    else if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDirectSaleReturn_ItemNatureID.Remove(pconst_grdDirectSaleReturn_ItemNatureID.IndexOf("#"))]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                    {
                        varNetSaleReturnRate = CalculateSellingPriceAfterDiscountFreeUnits(Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())), varRate, varAmount, varTotalDiscount, varUnits, 0, varGrossAmount, Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value), varBaseUOMUnits, varInvoiceTCDAmount, out varNetSaleReturnRateLocal, out varNetSaleReturnRateExcludingOtherGroupTCD, out varSalesmanNetRate);

                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_NetSaleReturnRate] = Math.Round(varNetSaleReturnRate, 4).ToString();
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_Edit] = true;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_CompareRate] = Math.Round((Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_AdhocRate]) * varExchangeRate), 4).ToString();
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_BaseUOMUnits] = varBaseUOMUnits;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_NetSaleReturnRateExcludingOtherGroupTCD] = varNetSaleReturnRateExcludingOtherGroupTCD;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_BaseUOMUnitsRate] = Math.Round((varNetSaleReturnRate / varBaseUOMUnits), 4).ToString();
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_NetSaleReturnRateInLocal] = varNetSaleReturnRateLocal;

                        //<<<<<<<<
                        varItemPenaltyAmount = SetPenaltyAmount(varNetSaleReturnRate, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_NetSaleRate]), i, varUnits);
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_CompareRate] = Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_AdhocRate]), 4).ToString();
                        //>>>>>>>>>>>
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_PenaltyAmount] = Math.Round(varItemPenaltyAmount, 4).ToString();

                        varTotalPenaltyAmount = varTotalPenaltyAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TDirectSalesReturnDetail].Rows[i][pconst_grdDirectSaleReturn_PenaltyAmount]);

                    }
                }
            }
            grdDirectSaleReturn.Rebind();
            txtPenaltyAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Math.Round(varTotalPenaltyAmount, 4).ToString());
            Session["RM_ACC_TDirectSalesReturnDetail"] = SQL_MyDataSet_Detail_Information;
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        private decimal CalculateSellingPriceAfterDiscountFreeUnits(decimal varExchangeRate, decimal varRate, decimal varAmount, decimal varInvoiceDiscount, decimal varUnits, decimal varFreeUnits, decimal varInvoiceGrossAmount, decimal varOtherTCDAmount, decimal varBaseUOMUnits, decimal varInvoiceTCDAmount, out decimal varNetSaleReturnRateLocal, out decimal varNetSaleReturnRateExcludingOtherGroupTCD, out decimal varSalesmanNetRate)
        {
            return BL_Common.Form_Common_Method.GetItemSellingPrice(varExchangeRate, varRate, varAmount, varInvoiceDiscount, varUnits, varFreeUnits, varInvoiceGrossAmount, varOtherTCDAmount, varBaseUOMUnits, varInvoiceTCDAmount, out varNetSaleReturnRateLocal, out varNetSaleReturnRateExcludingOtherGroupTCD, out varSalesmanNetRate);
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful GetSalesTypeRelatedInformation(int varSalesTypeID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, txtSaleTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleTypeCode.ID, out My_DataRow, varSalesTypeID, txtSaleTypeCode.Text.Trim(), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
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

        private decimal SetPenaltyAmount(decimal varNetSaleReturnRate, decimal varNetSaleRate, int varItemIndex, decimal varUnits)
        {
            decimal varItemPenaltyAmount = 0;
            if (varNetSaleRate != 0)
            {
                if (varNetSaleReturnRate > varNetSaleRate)
                {
                    return varItemPenaltyAmount = (varUnits * (varNetSaleReturnRate - varNetSaleRate));
                }
                else
                {
                    return varItemPenaltyAmount = 0;
                }
            }
            else
            {
                return varItemPenaltyAmount = varNetSaleReturnRate;
            }


        }

        #endregion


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
        //protected void calInstrumentDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceInstrumentDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calInstrumentDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtInstrumentDate);
        //}

        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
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
        //    else if ((sender as TextBox).ID == txtInstrumentDate.ID)
        //    {
        //        calInstrumentDate.VisibleDate = varDate;
        //        calInstrumentDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtReversalDate.ID)
        //    {
        //        calReversalDate.VisibleDate = varDate;
        //        calReversalDate.SelectedDate = varDate;
        //    }


        //}

    }
}
