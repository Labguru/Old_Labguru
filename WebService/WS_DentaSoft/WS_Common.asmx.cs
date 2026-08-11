using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;

namespace WS_DentaSoft
{
    /// <summary>
    /// Summary description for WS_Common
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class WS_Common : System.Web.Services.WebService
    {
        public byte Saving_Validation(
            BL_Common.Common.Enum_GridType enumGridType,
            BL_Common.Common.Enum_SoftwareSubComponent enumSoftwareSubComponent,
            DataTable objMyDT,
            bool varScreenInEditMode,
            DateTime varTransactionDate,
            byte varCurrencyID,
            int varReferenceID,
            int varSalesTypeID,
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varCustomerBranchID,
            int varSalesOrganizationID,
            int varDistributionChannelID,
            int varShippingOrganizationUnitID,
            int varShippingWarehouseID,
            int varReceivingOrganizationUnitID,
            int varReceivingWarehouseID,
            byte varItemTypeSituationID,
            bool varConsiderScreenInEditModeFlag,
            out int varOutputRowCounter,
            out decimal varMaximumRate,
            out decimal varMinimumRate)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
           // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();
           // BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
           // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MStorageSection();
           // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MStorageBin();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemLossInTransit();
            //BL_Account.Account.Initialize_ClsFI_AA_TAssetAssignment();
           // BL_Account.Account.Initialize_ClsFI_AA_MAssetInformation();
           // BL_Account.Account.Initialize_ClsFI_ACC_MAssetAccountDefinition();
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TOpeningStock();
            //BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            //BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_TStockIssue();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varOutputRowCounter = 0;
                varMinimumRate = 0;
                varMaximumRate = 0;
                bool varValidInformation = false;
                for (int varRowCounter = 0; varRowCounter < objMyDT.Rows.Count; varRowCounter++)
                {
                    ///////////////MM_MItem_SalesInfo
                    if (varConsiderScreenInEditModeFlag == true)
                    {
                        if (varScreenInEditMode == true)
                        {
                            if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
                            {
                                varValidInformation = (Convert.ToBoolean(objMyDT.Rows[varRowCounter]["Delete"]) == false ? true : false);
                            }
                            else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
                            {
                                varValidInformation = Convert.ToBoolean(objMyDT.Rows[varRowCounter]["Select"]);
                            }
                            if (varValidInformation == true)
                            {
                                if (
                                    enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote //||
                                   //enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote
                                    )
                                {
                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["GeneralLedgerAccountID"]) != 0)
                                    {
                                        if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_ACC_MGeneralLedgerAccount_deactivate(objLogin_Information.LoginCompanyID, Convert.ToInt32(objMyDT.Rows[varRowCounter]["GeneralLedgerAccountID"])) == true)
                                        {
                                            varOutputRowCounter = varRowCounter;
                                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_General_Ledger_Account;
                                        }
                                    }
                                }
                            }

                            if (
                                enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemSalesInformation
                            )
                            {
                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["OrganizationUnitID"]) != Convert.ToInt32(objMyDT.Rows[varRowCounter]["OrganizationUnitID_Old"]))
                                {
                                    if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(Convert.ToInt32(objMyDT.Rows[varRowCounter]["OrganizationUnitID"])) == true)
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
                                    }
                                }
                            }
                            if (
                                enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemSalesInformation
                            )
                            {
                                //if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ParentPriceListID"]) != Convert.ToInt32(objMyDT.Rows[varRowCounter]["ParentPriceListID_Old"]))
                                //{
                                //    if (BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_mpricelist_parent_Deactivated(Convert.ToInt32(objMyDT.Rows[varRowCounter]["ParentPriceListID"]), 0) == true)
                                //    {
                                //        varOutputRowCounter = varRowCounter;
                                //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
                                //    }
                                //}
                            }
                        }
                        else
                        {
                            if (
                                enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemSalesInformation
                            )
                            {
                                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(Convert.ToInt32(objMyDT.Rows[varRowCounter]["OrganizationUnitID"])) == true)
                                {
                                    varOutputRowCounter = varRowCounter;
                                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
                                }
                            }
                            if (
                                enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemSalesInformation
                            )
                            {
                                //if (BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_mpricelist_parent_Deactivated(Convert.ToInt32(objMyDT.Rows[varRowCounter]["ParentPriceListID"]), 0) == true)
                                //{
                                //    varOutputRowCounter = varRowCounter;
                                //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
                                //}
                            }
                        }
                        ///////////////MM_MItem_SalesInfo
                    }
                    else
                    {
                        if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
                        {
                            varValidInformation = (Convert.ToBoolean(objMyDT.Rows[varRowCounter]["Delete"]) == false ? true : false);
                        }
                        else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
                        {
                            varValidInformation = Convert.ToBoolean(objMyDT.Rows[varRowCounter]["Select"]);
                        }
                        if (varValidInformation == true)
                        {
                            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock)
                            {
                                if (BL_MaterialManagement.MaterialManagement.ClsMM_TOpeningStock.check_MM_topeningstock_Entry_Exists(varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, Convert.ToByte(objMyDT.Rows[varRowCounter]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockStatusID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["StorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["StorageLocationID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["StorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["StorageSectionID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["StorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["StorageBinID"])) == true)
                                {
                                    varOutputRowCounter = varRowCounter;
                                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
                                }
                            }

                            if (
                                   enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TGateEntry
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectPurchase
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn

                                )
                            {
                                //Item deactivated
                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                {
                                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, varItemTypeSituationID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item;
                                    }
                                }
                            }
                            if (
                                   enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectPurchase
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TGateEntry
                                )
                            {
                                // item Authorization Group
                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                {
                                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, varItemTypeSituationID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item;
                                    }
                                }
                            }

                            if (
                                   enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectPurchase
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockIssue_Reversal
                                )
                            {
                                //For Item Lockin
                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                {
                                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, varItemTypeSituationID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked;
                                    }
                                }
                            }
                            if (
                                   enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectPurchase
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TGateEntry

                               )
                            {
                                if (varOrganizationUnitID != 0)
                                {
                                    //For Item Availability Rule For OU
                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                    {
                                        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, varItemTypeSituationID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
                                        {
                                            varOutputRowCounter = varRowCounter;
                                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit;
                                        }
                                    }
                                }
                            }

                            if (
                                   enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt
                               )
                            {
                                if (varShippingOrganizationUnitID != 0)
                                {
                                    //For Item Availability Rule For Shipping OU
                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                    {
                                        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, varCompanyID, varShippingOrganizationUnitID, varShippingWarehouseID, varTransactionDate, varItemTypeSituationID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
                                        {
                                            varOutputRowCounter = varRowCounter;
                                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ShippingOrgUnit;
                                        }
                                    }
                                }
                            }

                            if (
                                   enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt
                               )
                            {
                                if (varReceivingOrganizationUnitID != 0)
                                {
                                    //For Item Availability Rule For Receiving OU
                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                    {
                                        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, varCompanyID, varReceivingOrganizationUnitID, varReceivingWarehouseID, varTransactionDate, varItemTypeSituationID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
                                        {
                                            varOutputRowCounter = varRowCounter;
                                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ReceivingOrgUnit;
                                        }
                                    }
                                }
                            }

                            if (
                                   enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceipt
                               )
                            {
                                if (varWarehouseID != 0)
                                {
                                    //For Item Availability Rule For WH
                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                    {
                                        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, varItemTypeSituationID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Six)) == false)
                                        {
                                            varOutputRowCounter = varRowCounter;
                                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse;
                                        }
                                    }
                                }
                            }


                            if (
                                   enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt
                               )
                            {
                                if (varShippingWarehouseID != 0)
                                {
                                    //For Item Availability Rule For Shipping WH
                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                    {
                                        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, varCompanyID, varShippingOrganizationUnitID, varShippingWarehouseID, varTransactionDate, varItemTypeSituationID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Six)) == false)
                                        {
                                            varOutputRowCounter = varRowCounter;
                                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ShippingWarehouse;
                                        }
                                    }
                                }
                            }


                            if (
                                   enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt
                               )
                            {
                                if (varReceivingWarehouseID != 0)
                                {
                                    //For Item Availability Rule For Receiving WH
                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                    {
                                        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, varCompanyID, varReceivingOrganizationUnitID, varReceivingWarehouseID, varTransactionDate, varItemTypeSituationID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Six)) == false)
                                        {
                                            varOutputRowCounter = varRowCounter;
                                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ReceivingWarehouse;
                                        }
                                    }
                                }
                            }
                            if (
                                    enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock
                               )
                            {
                                //For Allow Negative Stock
                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                {
                                    if (Convert.ToDecimal(objMyDT.Rows[varRowCounter]["OpeningUnits"]) < 0)
                                    {
                                        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, varItemTypeSituationID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                                        {
                                            varOutputRowCounter = varRowCounter;
                                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                                        }
                                    }
                                }
                            }

                            if (
                                    enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment
                               )
                            {
                                //For Allow Negative Stock
                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                {
                                    if (Convert.ToDecimal(objMyDT.Rows[varRowCounter]["ActualStock"]) < 0)
                                    {
                                        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, varItemTypeSituationID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                                        {
                                            varOutputRowCounter = varRowCounter;
                                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                                        }
                                    }
                                }
                            }

                            if (
                                    enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip
                               )
                            {
                                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                                decimal varTotalStock = 0;
                                decimal varCostPerItem = 0;

                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                {
                                    SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, Convert.ToInt32(objMyDT.Rows[varRowCounter]["OrganizationUnitID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["WarehouseID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["StorageLocationID"]), 0, 0, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockStatusID"]), out varTotalStock, out varCostPerItem);
                                    //For Allow Negative Stock
                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        if ((Convert.ToDecimal(objMyDT.Rows[varRowCounter]["PackSlipUnits"]) * BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_BaseUOMUnits(Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]))) > varTotalStock)
                                        {
                                            if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, varCompanyID, Convert.ToInt32(objMyDT.Rows[varRowCounter]["OrganizationUnitID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["WarehouseID"]), varTransactionDate, varItemTypeSituationID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                                            {
                                                varOutputRowCounter = varRowCounter;
                                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
                                    }
                                }
                            }
                            if (
                                    enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectPurchase
                               )
                            {
                                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                                decimal varTotalStock = 0;
                                decimal varCostPerItem = 0;

                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                {
                                    SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, Convert.ToInt32(objMyDT.Rows[varRowCounter]["OrganizationUnitID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["WarehouseID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["StorageLocationID"]), 0, 0, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockStatusID"]), out varTotalStock, out varCostPerItem);
                                    //For Allow Negative Stock
                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        if ((Convert.ToDecimal(objMyDT.Rows[varRowCounter]["Units"]) * BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_BaseUOMUnits(Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]))) > varTotalStock)
                                        {
                                            if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, varCompanyID, Convert.ToInt32(objMyDT.Rows[varRowCounter]["OrganizationUnitID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["WarehouseID"]), varTransactionDate, varItemTypeSituationID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                                            {
                                                varOutputRowCounter = varRowCounter;
                                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
                                    }



                                    //if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, 0, 0, 0, 0, varCurrencyID, Convert.ToByte(objMyDT.Rows[varRowCounter]["ItemNatureid"]), varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                                    //{
                                    //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix;
                                    //}

                                }
                            }

                            if (
                                    enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TGateEntry
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectPurchase

                                )
                            {
                                // UOm deactivation
                                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                                {
                                    varOutputRowCounter = varRowCounter;
                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure;
                                }
                            }
                            if (
                                   enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TGateEntry
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectPurchase

                                )
                            {
                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                {
                                    //base uom conversation exists
                                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible;
                                    }
                                }

                            }
                            if (
                                   enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectPurchase
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockIssue_Reversal
                                )
                            {
                                
                            }

                            if (
                                   enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceipt
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockIssue_Reversal
                               )
                            {

                                
                            }
                            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TGateEntry)
                            {
                                if (BL_MaterialManagement.MaterialManagement.ClsMM_TGateEntry.Check_MM_TGateentry(Convert.ToInt16(objMyDT.Rows[varRowCounter]["RefDocSoftwareSubComponentID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocReferenceID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocDetailID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["ReceivedUnits"]), (byte)BL_Common.Common.Enum_SituationID.Two) != (byte)BL_Common.Common.Enum_SituationID.None)
                                {
                                    varOutputRowCounter = varRowCounter;
                                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine;
                                }
                            }


                            //if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock)
                            //{
                            //    if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, varWarehouseID, varOrganizationUnitID,Convert.ToByte( Convert.ToByte (objLogin_Information.LocalCurrencyID)), (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.Regular, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                            //    {
                            //        varOutputRowCounter = varRowCounter;
                            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item;
                            //    }
                            //}


                            if (
                                    enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer
                                )
                            {
                                if (varShippingOrganizationUnitID != 0)
                                {
                                    
                                }

                                if (varReceivingOrganizationUnitID != 0)
                                {
                                     
                                }
                            }

                            

                            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectPurchase
                                 )
                            {
                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["OrganizationUnitID"]) != 0)
                                {
                                    if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(Convert.ToInt32(objMyDT.Rows[varRowCounter]["OrganizationUnitID"])) == true)
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                                    }
                                }

                            }                           
                           
                            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn
                           )
                            {
                                BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseReturn();
                                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocDetailID"]) != 0)
                                {
                                    bool varIsValid = false;
                                    byte varOutPutSituationID = 0;

                                    SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseReturn.Check_MM_TPurchaseReturn(Session, 0, 0, Convert.ToInt16(objMyDT.Rows[varRowCounter]["RefDocSoftwaresubcomponentID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocReferenceID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocDetailID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]), Convert.ToDecimal(objMyDT.Rows[varRowCounter]["ReturnUnits"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out varIsValid, out varOutPutSituationID);

                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        varOutputRowCounter = varRowCounter;

                                        switch (varOutPutSituationID)
                                        {
                                            case (byte)BL_Common.Common.Enum_SituationID.One:
                                                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;

                                        }
                                    }
                                    else
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
                                    }
                                    if (Convert.ToInt16(objMyDT.Rows[varRowCounter]["RefDocSoftwaresubcomponentID"]) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion))
                                    {
                                        SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseReturn.Check_MM_TPurchaseReturn(Session, 0, 0, Convert.ToInt16(objMyDT.Rows[varRowCounter]["RefDocSoftwaresubcomponentID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocReferenceID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocDetailID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]), Convert.ToDecimal(objMyDT.Rows[varRowCounter]["ReturnUnits"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), out varIsValid, out varOutPutSituationID);

                                        if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                        {
                                            varOutputRowCounter = varRowCounter;

                                            switch (varOutPutSituationID)
                                            {
                                                case (byte)BL_Common.Common.Enum_SituationID.Two:
                                                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;

                                            }
                                        }
                                        else
                                        {
                                            varOutputRowCounter = varRowCounter;
                                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
                                        }
                                    }
                                }

                                decimal varTotalStock = 0;
                                decimal varCostPerItem = 0;

                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                {
                                    SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, Convert.ToInt32(objMyDT.Rows[varRowCounter]["OrganizationUnitID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["WarehouseID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["StorageLocationID"]), 0, 0, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockStatusID"]), out varTotalStock, out varCostPerItem);
                                    //For Allow Negative Stock
                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        if (Convert.ToDecimal(objMyDT.Rows[varRowCounter]["ReturnUnits"]) > varTotalStock)
                                        {
                                            if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, varCompanyID, Convert.ToInt32(objMyDT.Rows[varRowCounter]["OrganizationUnitID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["WarehouseID"]), varTransactionDate, varItemTypeSituationID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                                            {
                                                varOutputRowCounter = varRowCounter;
                                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
                                    }
                                }
                            }
                           

                            if (
                               enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main
                            || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main
                            || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement
                            || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest
                            )
                            {
                                if (Convert.ToDateTime(objMyDT.Rows[varRowCounter]["RequiredDate"] == DBNull.Value ? objLogin_Information.NullDate : objMyDT.Rows[varRowCounter]["RequiredDate"]) != objLogin_Information.NullDate)
                                {
                                    if (Convert.ToDateTime(objMyDT.Rows[varRowCounter]["RequiredDate"]).Date < varTransactionDate.Date)
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main
                                            || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main)
                                        {
                                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive;
                                        }
                                        if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement)
                                        {
                                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
                                        }
                                        if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest)
                                        {
                                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                                        }
                                    }
                                }
                            }

                            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest)
                            {
                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["RequisitionerEmployeeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["RequisitionerEmployeeID"]) != 0)
                                {
                                    byte return_val = 0;// Saving_Validation_For_Employee(Convert.ToInt32(objMyDT.Rows[varRowCounter]["RequisitionerEmployeeID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["RequisitionerEmployeeID"]), varCompanyID, varOrganizationUnitID, 0, 0, 0, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                                    switch (return_val)
                                    {
                                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                            {
                                                varOutputRowCounter = varRowCounter;
                                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated;
                                            }
                                    }

                                    return_val = 0;// Saving_Validation_For_Employee(Convert.ToInt32(objMyDT.Rows[varRowCounter]["RequisitionerEmployeeID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["RequisitionerEmployeeID"]), varCompanyID, varOrganizationUnitID, 0, 0, 0, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
                                    switch (return_val)
                                    {
                                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                            {
                                                varOutputRowCounter = varRowCounter;
                                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned;
                                            }
                                    }
                                }
                            }

                            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit)
                            {
                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                {
                                    if (BL_MaterialManagement.MaterialManagement.ClsMM_TItemLossInTransit.Check_For_Valid_ItemLossInTransit(0, 0, Convert.ToInt16(objMyDT.Rows[varRowCounter]["RefDocSoftwaresubcomponentID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocReferenceID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocDetailID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]), Convert.ToDecimal(objMyDT.Rows[varRowCounter]["LostUnits"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
                                    }


                                }
                            }

                            
                            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit
                                || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit)
                            {

                                //if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, varWarehouseID, varOrganizationUnitID, varCurrencyID, Convert.ToByte(objMyDT.Rows[varRowCounter]["ItemNatureID"]), varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Material_Lost_In_Transit), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                //{
                                //    varOutputRowCounter = varRowCounter;
                                //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
                                //}

                                if (Convert.ToInt16(objMyDT.Rows[varRowCounter]["RefDocSoftwareSubComponentID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)
                                {
                                    //if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, varWarehouseID, varOrganizationUnitID, varCurrencyID, Convert.ToByte(objMyDT.Rows[varRowCounter]["ItemNatureID"]), varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.COGS_Account_Credit), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                    //{
                                    //    varOutputRowCounter = varRowCounter;
                                    //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item_COGSAccount;
                                    //}
                                }

                            }

                            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)
                            {
                                if (Convert.ToInt16(objMyDT.Rows[varRowCounter]["ModuleSoftwareSubComponentID"]) != 0)
                                {
                                    if (BL_MaterialManagement.MaterialManagement.ClsMM_TDirectStockTransfer.Check_MM_TDirectStockTransfer(Session, 0, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["ModuleReferenceID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["ModuleDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["ModuleDetailID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]), Convert.ToDecimal(objMyDT.Rows[varRowCounter]["ReceivedUnits"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["ReceivedUnits"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
                                    }
                                }
                            }

                            //if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company)
                            //{
                            //    if (Convert.ToInt16(objMyDT.Rows[varRowCounter]["RefDocSoftwareSubComponentID"]) != 0)
                            //    {
                            //        if (BL_MaterialManagement.MaterialManagement.ClsWM_TStockIssue.Check_For_TStockIssue(0, 0, Convert.ToInt16(objMyDT.Rows[varRowCounter]["RefDocSoftwareSubComponentID"]), 0, Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocReferenceID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocDetailID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["ItemNatureID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["ItemID"]) == 0 ? Convert.ToString(objMyDT.Rows[varRowCounter]["Item"]) : "", Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockTypeID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockSubTypeID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockStatusID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["StockStatusID"]), Convert.ToDecimal(objMyDT.Rows[varRowCounter]["IssueUnits"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["IssueUnits"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.Three)) == false)
                            //        {
                            //            varOutputRowCounter = varRowCounter;
                            //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree;
                            //        }
                            //    }
                            //}

                            //if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company)
                            //{
                            //    if (Convert.ToInt16(objMyDT.Rows[varRowCounter]["RefDocSoftwareSubComponentID"]) != 0)
                            //    {
                            //        if (BL_MaterialManagement.MaterialManagement.ClsWM_TStockIssue.Check_For_TStockIssue(0, 0, Convert.ToInt16(objMyDT.Rows[varRowCounter]["RefDocSoftwareSubComponentID"]), 0, Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocReferenceID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["RefDocDetailID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["ItemNatureID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["ItemID"]) == 0 ? Convert.ToString(objMyDT.Rows[varRowCounter]["Item"]) : "", Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockTypeID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockSubTypeID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockStatusID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["StockStatusID"]), Convert.ToDecimal(objMyDT.Rows[varRowCounter]["IssueUnits"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter]["IssueUnits"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                            //        {
                            //            varOutputRowCounter = varRowCounter;
                            //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight;
                            //        }
                            //    }
                            //}

                            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company)
                            {
                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                {
                                    //if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, varWarehouseID, varOrganizationUnitID, varCurrencyID, Convert.ToByte(objMyDT.Rows[varRowCounter]["ItemNatureID"]), varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                    //{
                                    //    varOutputRowCounter = varRowCounter;
                                    //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item;
                                    //}

                                    if (Convert.ToInt16(objMyDT.Rows[varRowCounter]["RefDocSoftwareSubComponentID"]) != 0)
                                    {
                                        //if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, varWarehouseID, varOrganizationUnitID, varCurrencyID, Convert.ToByte(objMyDT.Rows[varRowCounter]["ItemNatureID"]), varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Pending_Stock_Issue), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                        //{
                                        //    varOutputRowCounter = varRowCounter;
                                        //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
                                        //}
                                    }
                                }
                            }


                            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion)
                            {
                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                {

                                    if (Convert.ToByte(objMyDT.Rows[varRowCounter]["FromStockConversionStatusID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter]["ToStockConversionStatusID"]))
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
                                    }
                                }

                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ReasonUserDefineTypeID"]) != 0)
                                {
                                    if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion_Reason), Convert.ToInt32(objMyDT.Rows[varRowCounter]["ReasonUserDefineTypeID"])) == true)
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
                                    }
                                }

                                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                                decimal varTotalStock = 0;
                                decimal varCostPerItem = 0;

                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]) != 0)
                                {
                                    SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, Convert.ToInt32(objMyDT.Rows[varRowCounter]["StorageLocationID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["StorageSectionID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["StorageBinID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter]["FromStockConversionStatusID"]), out varTotalStock, out varCostPerItem);
                                    //For Allow Negative Stock
                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        if (Convert.ToDecimal(objMyDT.Rows[varRowCounter]["ConvertedUnits"]) > varTotalStock)
                                        {
                                            if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, varItemTypeSituationID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                                            {
                                                varOutputRowCounter = varRowCounter;
                                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                                            }
                                            else
                                            {
                                                if (varCostPerItem == 0)
                                                {
                                                    varOutputRowCounter = varRowCounter;
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Item_Cost_Zero;
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
                                    }
                                }

                            }

                            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation
                             || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder
                             || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder
                             || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder
                             || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract
                             || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement
                             || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation
                             || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectPurchase)
                            {
                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["PriceListID"]) != 0)
                                {
                                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                                    bool varIsValid = false;
                                    int varValidPriceListID = 0;
                                    byte varOutPutSituationID = 0;
                                    BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
                                    SearchResult = BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Check_SD_MPricelist_Valid_New(varCustomerBranchID, varSalesTypeID, varSalesOrganizationID, varDistributionChannelID, varOrganizationUnitID, varWarehouseID, 0, Convert.ToInt32(objMyDT.Rows[varRowCounter]["PriceListID"]), varTransactionDate, varCurrencyID, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]), Convert.ToDecimal(objMyDT.Rows[varRowCounter]["Units"]), Convert.ToDecimal(objMyDT.Rows[varRowCounter]["Rate"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), out varIsValid, out varValidPriceListID, out varOutPutSituationID, out varMaximumRate, out varMinimumRate);

                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        if (varIsValid == true)
                                        {
                                            objMyDT.Rows[varRowCounter]["PriceListID"] = varValidPriceListID;
                                        }
                                        else
                                        {
                                            switch (varOutPutSituationID)
                                            {
                                                case (byte)BL_Common.Common.Enum_SituationID.One:
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List;
                                                case (byte)BL_Common.Common.Enum_SituationID.Two:
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Currency_Mismatch;
                                                case (byte)BL_Common.Common.Enum_SituationID.Three:
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_TransactionDate_Mismatch;
                                                case (byte)BL_Common.Common.Enum_SituationID.Four:
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Item_UOM_Mismatch;
                                                case (byte)BL_Common.Common.Enum_SituationID.Five:
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Units_Mismatch;
                                                case (byte)BL_Common.Common.Enum_SituationID.Six:
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_FixRate;
                                                case (byte)BL_Common.Common.Enum_SituationID.Seven:
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Rate_Slab_Mismatch;
                                                case (byte)BL_Common.Common.Enum_SituationID.Eight:
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Fixed;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
                                    }
                                }
                            }
                            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn)
                            {
                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter]["PriceListID"]) != 0)
                                {
                                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                                    bool varIsValid = false;
                                    int varValidPriceListID = 0;
                                    byte varOutPutSituationID = 0;

                                    SearchResult = BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Check_SD_MPricelist_Valid_New(varCustomerBranchID, varSalesTypeID, varSalesOrganizationID, varDistributionChannelID, varOrganizationUnitID, varWarehouseID, 0, Convert.ToInt32(objMyDT.Rows[varRowCounter]["PriceListID"]), varTransactionDate, varCurrencyID, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter]["UOMID"]), Convert.ToDecimal(objMyDT.Rows[varRowCounter]["ReturnUnits"]), Convert.ToDecimal(objMyDT.Rows[varRowCounter]["Rate"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), out varIsValid, out varValidPriceListID, out varOutPutSituationID, out varMaximumRate, out varMinimumRate);

                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        if (varIsValid == true)
                                        {
                                            objMyDT.Rows[varRowCounter]["PriceListID"] = varValidPriceListID;
                                        }
                                        else
                                        {
                                            switch (varOutPutSituationID)
                                            {
                                                case (byte)BL_Common.Common.Enum_SituationID.One:
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List;
                                                case (byte)BL_Common.Common.Enum_SituationID.Two:
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Currency_Mismatch;
                                                case (byte)BL_Common.Common.Enum_SituationID.Three:
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_TransactionDate_Mismatch;
                                                case (byte)BL_Common.Common.Enum_SituationID.Four:
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Item_UOM_Mismatch;
                                                case (byte)BL_Common.Common.Enum_SituationID.Five:
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Units_Mismatch;
                                                case (byte)BL_Common.Common.Enum_SituationID.Six:
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_FixRate;
                                                case (byte)BL_Common.Common.Enum_SituationID.Seven:
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Rate_Slab_Mismatch;
                                                case (byte)BL_Common.Common.Enum_SituationID.Eight:
                                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Fixed;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        varOutputRowCounter = varRowCounter;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return 0;
        }
        public byte Saving_Validation_For_Customer
           (
               BL_Common.Common.Enum_SoftwareSubComponent enumSoftwareSubComponent,
               int varCustomerID,
               int varCompanyID,
               int varOrganizationUnitID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            bool varValid = true;
            byte varOutPutSituationID = 0;
            bool varDeactivate = false;
            bool varOrderBlock = false;
            bool varDeliveryBlock = false;
            bool varBillingBlock = false;

            SearchResult = BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Check_SD_MCustomer_Valid(Session, varCustomerID, varCompanyID, varOrganizationUnitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), out varValid, out varOutPutSituationID, out varDeactivate, out varOrderBlock, out varDeliveryBlock, out varBillingBlock);
            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (varValid == true)
                {
                    if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder
                     || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder
                     || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder
                      )
                    {
                        if (varOrderBlock == true)
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Order_Block;
                        }
                    }

                    if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)
                    {
                        if (varDeliveryBlock == true)
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Delivery_Block;
                        }
                    }

                    if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote
                     || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice
                     || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)
                    {
                        if (varBillingBlock == true)
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Billing_Block;
                        }
                    }
                }
                else
                {
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer;
                    }

                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights;
                    }

                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Unavailable_OrgUnit;
                    }
                }

            }
            else
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
            }

            return 0;
        }
        public byte Saving_Validation_For_Supplier
            (
                BL_Common.Common.Enum_SoftwareSubComponent enumSoftwareSubComponent,
                int varSupplierID,
                int varCompanyID,
                int varOrganizationUnitID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            bool varValid = true;
            byte varOutPutSituationID = 0;
            bool varDeactivate = false;
            bool varBlockPayment = false;
            bool varIndividualPayment = false;

            SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Valid(Session, varSupplierID, varCompanyID, varOrganizationUnitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), out varValid, out varOutPutSituationID, out varDeactivate, out varIndividualPayment, out varBlockPayment);
            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (varValid == true)
                {
                    if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment
                     || enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)
                    {
                        if (varBlockPayment == true)
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Payment_Block;
                        }
                    }
                }
                else
                {
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier;
                    }
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights;
                    }
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit;
                    }
                }
            }
            else
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
            }

            return 0;
        }

    //    public byte Saving_Validation_For_Allow_Negative_Stock
    //        (
    //            BL_Common.Common.Enum_GridType enumGridType,
    //            BL_Common.Common.Enum_SoftwareSubComponent enumSoftwareSubComponent,
    //            DataTable objMyDT,
    //            int varReferenceID,
    //            int varCompanyID,
    //            int varOrganizationUnitID,
    //            int varWarehouseID,
    //            DateTime varTransactionDate,
    //            out int varRowCounter
    //        )
    //    {
    //        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
    //        BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
    //        bool varValidInformation_1 = false;
    //        bool varValidInformation_2 = false;

    //        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    //        objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

    //        if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote)
    //        {
    //            for (int varRowCounter_1 = 0; varRowCounter_1 < objMyDT.Rows.Count; varRowCounter_1++)
    //            {
    //                if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
    //                {
    //                    varValidInformation_1 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Delete"]) == false ? true : false);
    //                }
    //                else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
    //                {
    //                    varValidInformation_1 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Select"]);
    //                }

    //                if (varValidInformation_1 == true)
    //                {
    //                    if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["ItemNatureID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
    //                    {
    //                        decimal varItemTotalStock = 0;
    //                        for (int varRowCounter_2 = 0; varRowCounter_2 < objMyDT.Rows.Count; varRowCounter_2++)
    //                        {
    //                            if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
    //                            {
    //                                varValidInformation_2 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Delete"]) == false ? true : false);
    //                            }
    //                            else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
    //                            {
    //                                varValidInformation_2 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Select"]);
    //                            }

    //                            if (varValidInformation_2 == true)
    //                            {
    //                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]))
    //                                {
    //                                    if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockTypeID"]))
    //                                    {
    //                                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockSubTypeID"]))
    //                                        {
    //                                            if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockStatusID"]))
    //                                            {
    //                                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageLocationID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageLocationID"]))
    //                                                {
    //                                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageSectionID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageSectionID"]))
    //                                                    {
    //                                                        if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageBinID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageBinID"]))
    //                                                        {
    //                                                            varItemTotalStock += Convert.ToDecimal(objMyDT.Rows[varRowCounter_2]["TransferUnits"]) * BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_BaseUOMUnits(Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["UOMID"]));
    //                                                        }
    //                                                    }
    //                                                }
    //                                            }
    //                                        }
    //                                    }
    //                                }
    //                            }

    //                        }
    //                        decimal varTotalStock = 0;
    //                        decimal varCostPerItem = 0;

    //                        SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageLocationID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageSectionID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageBinID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]), out varTotalStock, out varCostPerItem);
    //                        //For Allow Negative Stock
    //                        if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
    //                        {
    //                            if (varItemTotalStock > varTotalStock)
    //                            {
    //                                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
    //                                {
    //                                    varRowCounter = varRowCounter_1;
    //                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
    //                                }
    //                                else
    //                                {
    //                                    if (varCostPerItem == 0)
    //                                    {
    //                                        varRowCounter = varRowCounter_1;
    //                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Item_Cost_Zero;
    //                                    }
    //                                }
    //                            }
    //                        }
    //                        else
    //                        {
    //                            varRowCounter = varRowCounter_1;
    //                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
    //                        }
    //                    }
    //                }

    //            }
    //        }

    //        if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt_Reversal)
    //        {
    //            for (int varRowCounter_1 = 0; varRowCounter_1 < objMyDT.Rows.Count; varRowCounter_1++)
    //            {
    //                if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
    //                {
    //                    varValidInformation_1 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Delete"]) == false ? true : false);
    //                }
    //                else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
    //                {
    //                    varValidInformation_1 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Select"]);
    //                }

    //                if (varValidInformation_1 == true)
    //                {
    //                    if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["ItemNatureID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
    //                    {
    //                        decimal varItemTotalStock = 0;
    //                        for (int varRowCounter_2 = 0; varRowCounter_2 < objMyDT.Rows.Count; varRowCounter_2++)
    //                        {
    //                            if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
    //                            {
    //                                varValidInformation_2 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Delete"]) == false ? true : false);
    //                            }
    //                            else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
    //                            {
    //                                varValidInformation_2 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Select"]);
    //                            }

    //                            if (varValidInformation_2 == true)
    //                            {
    //                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]))
    //                                {
    //                                    if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockTypeID"]))
    //                                    {
    //                                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockSubTypeID"]))
    //                                        {
    //                                            if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockStatusID"]))
    //                                            {
    //                                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageLocationID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageLocationID"]))
    //                                                {
    //                                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageSectionID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageSectionID"]))
    //                                                    {
    //                                                        if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageBinID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageBinID"]))
    //                                                        {
    //                                                            varItemTotalStock += Convert.ToDecimal(objMyDT.Rows[varRowCounter_2]["TransferUnits"]) * BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_BaseUOMUnits(Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["UOMID"]));
    //                                                        }
    //                                                    }
    //                                                }
    //                                            }
    //                                        }
    //                                    }
    //                                }
    //                            }

    //                        }
    //                        decimal varTotalStock = 0;
    //                        decimal varCostPerItem = 0;

    //                        SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageLocationID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageSectionID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageBinID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]), out varTotalStock, out varCostPerItem);
    //                        //For Allow Negative Stock
    //                        if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
    //                        {
    //                            if (varItemTotalStock > varTotalStock)
    //                            {
    //                                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
    //                                {
    //                                    varRowCounter = varRowCounter_1;
    //                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
    //                                }
    //                                else
    //                                {
    //                                    if (varCostPerItem == 0)
    //                                    {
    //                                        varRowCounter = varRowCounter_1;
    //                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Item_Cost_Zero;
    //                                    }
    //                                }
    //                            }
    //                        }
    //                        else
    //                        {
    //                            varRowCounter = varRowCounter_1;
    //                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
    //                        }
    //                    }
    //                }

    //            }
    //        }

    //        if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)
    //        {

    //            for (int varRowCounter_1 = 0; varRowCounter_1 < objMyDT.Rows.Count; varRowCounter_1++)
    //            {
    //                if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
    //                {
    //                    varValidInformation_1 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Delete"]) == false ? true : false);
    //                }
    //                else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
    //                {
    //                    varValidInformation_1 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Select"]);
    //                }

    //                if (varValidInformation_1 == true)
    //                {
    //                    if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["ItemNatureID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
    //                    {
    //                        decimal varItemTotalStock = 0;
    //                        for (int varRowCounter_2 = 0; varRowCounter_2 < objMyDT.Rows.Count; varRowCounter_2++)
    //                        {
    //                            if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
    //                            {
    //                                varValidInformation_2 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Delete"]) == false ? true : false);
    //                            }
    //                            else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
    //                            {
    //                                varValidInformation_2 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Select"]);
    //                            }

    //                            if (varValidInformation_2 == true)
    //                            {
    //                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]))
    //                                {
    //                                    if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockTypeID"]))
    //                                    {
    //                                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockSubTypeID"]))
    //                                        {
    //                                            if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockStatusID"]))
    //                                            {
    //                                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ShippingStorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ShippingStorageLocationID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["ShippingStorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["ShippingStorageLocationID"]))
    //                                                {
    //                                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ShippingStorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ShippingStorageSectionID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["ShippingStorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["ShippingStorageSectionID"]))
    //                                                    {
    //                                                        if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ShippingStorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ShippingStorageBinID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["ShippingStorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["ShippingStorageBinID"]))
    //                                                        {
    //                                                            varItemTotalStock += Convert.ToDecimal(objMyDT.Rows[varRowCounter_2]["ReceivedUnits"]) * BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_BaseUOMUnits(Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["UOMID"]));
    //                                                        }
    //                                                    }
    //                                                }
    //                                            }
    //                                        }
    //                                    }
    //                                }
    //                            }

    //                        }
    //                        decimal varTotalStock = 0;
    //                        decimal varCostPerItem = 0;

    //                        SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ShippingStorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ShippingStorageLocationID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ShippingStorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ShippingStorageSectionID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ShippingStorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ShippingStorageBinID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]), out varTotalStock, out varCostPerItem);
    //                        //For Allow Negative Stock
    //                        if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
    //                        {
    //                            if (varItemTotalStock > varTotalStock)
    //                            {
    //                                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
    //                                {
    //                                    varRowCounter = varRowCounter_1;
    //                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
    //                                }
    //                                else
    //                                {
    //                                    if (varCostPerItem == 0)
    //                                    {
    //                                        varRowCounter = varRowCounter_1;
    //                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Item_Cost_Zero;
    //                                    }
    //                                }
    //                            }
    //                        }
    //                        else
    //                        {
    //                            varRowCounter = varRowCounter_1;
    //                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
    //                        }
    //                    }
    //                }

    //            }
    //        }

    //        if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectStockTransfer_Reversal)
    //        {

    //            for (int varRowCounter_1 = 0; varRowCounter_1 < objMyDT.Rows.Count; varRowCounter_1++)
    //            {
    //                if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
    //                {
    //                    varValidInformation_1 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Delete"]) == false ? true : false);
    //                }
    //                else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
    //                {
    //                    varValidInformation_1 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Select"]);
    //                }

    //                if (varValidInformation_1 == true)
    //                {
    //                    if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["ItemNatureID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
    //                    {
    //                        decimal varItemTotalStock = 0;
    //                        for (int varRowCounter_2 = 0; varRowCounter_2 < objMyDT.Rows.Count; varRowCounter_2++)
    //                        {
    //                            if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
    //                            {
    //                                varValidInformation_2 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Delete"]) == false ? true : false);
    //                            }
    //                            else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
    //                            {
    //                                varValidInformation_2 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Select"]);
    //                            }

    //                            if (varValidInformation_2 == true)
    //                            {
    //                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]))
    //                                {
    //                                    if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockTypeID"]))
    //                                    {
    //                                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockSubTypeID"]))
    //                                        {
    //                                            if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockStatusID"]))
    //                                            {
    //                                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ReceivingStorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ReceivingStorageLocationID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["ReceivingStorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["ReceivingStorageLocationID"]))
    //                                                {
    //                                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ReceivingStorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ReceivingStorageSectionID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["ReceivingStorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["ReceivingStorageSectionID"]))
    //                                                    {
    //                                                        if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ReceivingStorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ReceivingStorageBinID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["ReceivingStorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["ReceivingStorageBinID"]))
    //                                                        {
    //                                                            varItemTotalStock += Convert.ToDecimal(objMyDT.Rows[varRowCounter_2]["ReceivedUnits"]) * BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_BaseUOMUnits(Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["UOMID"]));
    //                                                        }
    //                                                    }
    //                                                }
    //                                            }
    //                                        }
    //                                    }
    //                                }
    //                            }

    //                        }
    //                        decimal varTotalStock = 0;
    //                        decimal varCostPerItem = 0;

    //                        SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ReceivingStorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ReceivingStorageLocationID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ReceivingStorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ReceivingStorageSectionID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ReceivingStorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ReceivingStorageBinID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]), out varTotalStock, out varCostPerItem);
    //                        //For Allow Negative Stock
    //                        if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
    //                        {
    //                            if (varItemTotalStock > varTotalStock)
    //                            {
    //                                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
    //                                {
    //                                    varRowCounter = varRowCounter_1;
    //                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
    //                                }
    //                                else
    //                                {
    //                                    if (varCostPerItem == 0)
    //                                    {
    //                                        varRowCounter = varRowCounter_1;
    //                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Item_Cost_Zero;
    //                                    }
    //                                }
    //                            }
    //                        }
    //                        else
    //                        {
    //                            varRowCounter = varRowCounter_1;
    //                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
    //                        }
    //                    }
    //                }

    //            }
    //        }

    //        if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company)
    //        {
    //            for (int varRowCounter_1 = 0; varRowCounter_1 < objMyDT.Rows.Count; varRowCounter_1++)
    //            {
    //                if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
    //                {
    //                    varValidInformation_1 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Delete"]) == false ? true : false);
    //                }
    //                else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
    //                {
    //                    varValidInformation_1 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Select"]);
    //                }

    //                if (varValidInformation_1 == true)
    //                {
    //                    if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["ItemNatureID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
    //                    {
    //                        decimal varItemTotalStock = 0;
    //                        for (int varRowCounter_2 = 0; varRowCounter_2 < objMyDT.Rows.Count; varRowCounter_2++)
    //                        {
    //                            if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
    //                            {
    //                                varValidInformation_2 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Delete"]) == false ? true : false);
    //                            }
    //                            else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
    //                            {
    //                                varValidInformation_2 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Select"]);
    //                            }

    //                            if (varValidInformation_2 == true)
    //                            {
    //                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]))
    //                                {
    //                                    if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockTypeID"]))
    //                                    {
    //                                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockSubTypeID"]))
    //                                        {
    //                                            if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockStatusID"]))
    //                                            {
    //                                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageLocationID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageLocationID"]))
    //                                                {
    //                                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageSectionID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageSectionID"]))
    //                                                    {
    //                                                        if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageBinID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageBinID"]))
    //                                                        {
    //                                                            varItemTotalStock += Convert.ToDecimal(objMyDT.Rows[varRowCounter_2]["IssueUnits"]) * BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_BaseUOMUnits(Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["UOMID"]));
    //                                                        }
    //                                                    }
    //                                                }
    //                                            }
    //                                        }
    //                                    }
    //                                }
    //                            }

    //                        }
    //                        decimal varTotalStock = 0;
    //                        decimal varCostPerItem = 0;

    //                        SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageLocationID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageSectionID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageBinID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]), out varTotalStock, out varCostPerItem);
    //                        //For Allow Negative Stock
    //                        if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
    //                        {
    //                            if (varItemTotalStock > varTotalStock)
    //                            {
    //                                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
    //                                {
    //                                    varRowCounter = varRowCounter_1;
    //                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
    //                                }
    //                                else
    //                                {
    //                                    if (varCostPerItem == 0)
    //                                    {
    //                                        varRowCounter = varRowCounter_1;
    //                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Item_Cost_Zero;
    //                                    }
    //                                }
    //                            }
    //                        }
    //                        else
    //                        {
    //                            varRowCounter = varRowCounter_1;
    //                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
    //                        }
    //                    }
    //                }

    //            }
    //        }

    //        if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceipt)
    //        {
    //            for (int varRowCounter_1 = 0; varRowCounter_1 < objMyDT.Rows.Count; varRowCounter_1++)
    //            {
    //                if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
    //                {
    //                    varValidInformation_1 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Delete"]) == false ? true : false);
    //                }
    //                else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
    //                {
    //                    varValidInformation_1 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Select"]);
    //                }

    //                if (varValidInformation_1 == true)
    //                {
    //                    if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["ItemNatureID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
    //                    {
    //                        decimal varItemTotalStock = 0;
    //                        for (int varRowCounter_2 = 0; varRowCounter_2 < objMyDT.Rows.Count; varRowCounter_2++)
    //                        {
    //                            if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
    //                            {
    //                                varValidInformation_2 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Delete"]) == false ? true : false);
    //                            }
    //                            else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
    //                            {
    //                                varValidInformation_2 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Select"]);
    //                            }

    //                            if (varValidInformation_2 == true)
    //                            {
    //                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]))
    //                                {
    //                                    if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockTypeID"]))
    //                                    {
    //                                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockSubTypeID"]))
    //                                        {
    //                                            if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockStatusID"]))
    //                                            {
    //                                                if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageLocationID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageLocationID"]))
    //                                                {
    //                                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageSectionID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageSectionID"]))
    //                                                    {
    //                                                        if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageBinID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageBinID"]))
    //                                                        {
    //                                                            varItemTotalStock += Convert.ToDecimal(objMyDT.Rows[varRowCounter_2]["ReceiptUnits"]) * BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_BaseUOMUnits(Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["UOMID"]));
    //                                                        }
    //                                                    }
    //                                                }
    //                                            }
    //                                        }
    //                                    }
    //                                }
    //                            }

    //                        }
    //                        decimal varTotalStock = 0;
    //                        decimal varCostPerItem = 0;

    //                        SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageLocationID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageLocationID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageSectionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageSectionID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageBinID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageBinID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]), out varTotalStock, out varCostPerItem);
    //                        //For Allow Negative Stock
    //                        if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
    //                        {
    //                            if (varItemTotalStock > varTotalStock)
    //                            {
    //                                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
    //                                {
    //                                    varRowCounter = varRowCounter_1;
    //                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
    //                                }
    //                                else
    //                                {
    //                                    if (varCostPerItem == 0)
    //                                    {
    //                                        varRowCounter = varRowCounter_1;
    //                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Item_Cost_Zero;
    //                                    }
    //                                }
    //                            }
    //                        }
    //                        else
    //                        {
    //                            varRowCounter = varRowCounter_1;
    //                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
    //                        }
    //                    }
    //                }

    //            }
    //        }

    //        varRowCounter = 0;
    //        return 0;
    //    }

    //    public byte Saving_Validation_For_Employee
    //       (
    //        int varEmployeeID,
    //        int varCompanyID,
    //        int varOrganizationUnitID,
    //        int varWarehouseID,
    //        int varSalesOrganizationID,
    //        int varCustomerID,
    //        int varCustomerBranchID,
    //        DateTime varTransactionDate,
    //        byte varSituationID
    //       )
    //    {
    //        BL_HR.HR.Initialize_ClsHR_MEmployee();
    //        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

    //        bool varValid = true;
    //        byte varOutPutSituationID = 0;

    //        SearchResult = BL_HR.HR.ClsHR_MEmployee.Check_HR_MEmployee_Valid(Session, varEmployeeID, varCompanyID, varOrganizationUnitID, varWarehouseID, varSalesOrganizationID, varCustomerID, varCustomerBranchID, varTransactionDate, varSituationID, out varValid, out varOutPutSituationID);
    //        if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
    //        {
    //            if (varValid == false)
    //            {
    //                switch (varOutPutSituationID)
    //                {
    //                    case (byte)BL_Common.Common.Enum_SituationID.One:
    //                        {
    //                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated;
    //                        }
    //                    case (byte)BL_Common.Common.Enum_SituationID.Two:
    //                        {
    //                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned;
    //                        }
    //                    case (byte)BL_Common.Common.Enum_SituationID.Three:
    //                        {
    //                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman;
    //                        }
    //                    case (byte)BL_Common.Common.Enum_SituationID.Four:
    //                        {
    //                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer;
    //                        }
    //                }

    //            }
    //            else
    //            {
    //                return 0;
    //            }

    //        }
    //        else
    //        {
    //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
    //        }
    //        return 0;
    //    }

    //    public byte Saving_Validation_For_Building
    //        (
    //          int varBuildingID,
    //          byte varSituationID
    //        )
    //    {
    //        BL_RealEstate.RealEstate.Initialize_ClsRE_MBuilding();
    //        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

    //        bool varDeactivate = false;

    //        SearchResult = BL_RealEstate.RealEstate.ClsRE_MBuilding.Check_RE_MBuilding(Session, varBuildingID, varSituationID, out varDeactivate);

    //        if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
    //        {
    //            if (varDeactivate == true)
    //            {
    //                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Building;
    //            }
    //        }
    //        else
    //        {
    //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
    //        }

    //        return 0;
    //    }

    //    public byte Saving_Validation_For_Apartment
    //        (
    //          int varApartmentID,
    //          byte varSituationID
    //        )
    //    {
    //        BL_RealEstate.RealEstate.Initialize_ClsRE_MApartment();
    //        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

    //        bool varDeactivate = false;
    //        bool varVacant = false;

    //        SearchResult = BL_RealEstate.RealEstate.ClsRE_MApartment.Check_RE_MApartment(Session, varApartmentID, varSituationID, out varDeactivate, out varVacant);

    //        if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
    //        {
    //            if (varDeactivate == true)
    //            {
    //                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Apartment;
    //            }
    //            if (varVacant == false)
    //            {
    //                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Vacant_Apartment;
    //            }
    //        }
    //        else
    //        {
    //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
    //        }

    //        return 0;
    //    }

    //    public byte Saving_Validation_For_RealEstate(
    //        BL_Common.Common.Enum_GridType enumGridType,
    //        BL_Common.Common.Enum_SoftwareSubComponent enumSoftwareSubComponent,
    //        DataTable objMyDT,
    //        bool varConsiderScreenInEditModeFlag,
    //        out int varOutputRowCounter)
    //    {
    //        BL_RealEstate.RealEstate.Initialize_ClsRE_MBuilding();
    //        BL_RealEstate.RealEstate.Initialize_ClsRE_MApartment();

    //        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    //        objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
    //        try
    //        {
    //            varOutputRowCounter = 0;
    //            bool varValidInformation = false;
    //            bool varDeactivate;

    //            for (int varRowCounter = 0; varRowCounter < objMyDT.Rows.Count; varRowCounter++)
    //            {
    //                varOutputRowCounter = varRowCounter;

    //                if (varConsiderScreenInEditModeFlag == true)
    //                {
    //                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
    //                }
    //                else
    //                {
    //                    if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
    //                    {
    //                        varValidInformation = (Convert.ToBoolean(objMyDT.Rows[varRowCounter]["Delete"]) == false ? true : false);
    //                    }
    //                    else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
    //                    {
    //                        varValidInformation = Convert.ToBoolean(objMyDT.Rows[varRowCounter]["Select"]);
    //                    }

    //                    if (varValidInformation == true)
    //                    {
    //                        if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract)
    //                        {
    //                            if (BL_RealEstate.RealEstate.ClsRE_MBuilding.Check_RE_MBuilding(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["BuildingID"]), (byte)BL_Common.Common.Enum_SituationID.One, out varDeactivate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
    //                            {
    //                                if (varDeactivate == true)
    //                                {
    //                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Building;
    //                                }
    //                            }
    //                        }
    //                        if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract)
    //                        {
    //                            bool varVacant;
    //                            if (BL_RealEstate.RealEstate.ClsRE_MApartment.Check_RE_MApartment(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter]["ApartmentID"]), (byte)BL_Common.Common.Enum_SituationID.One, out varDeactivate, out varVacant) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
    //                            {
    //                                if (varDeactivate == true)
    //                                {
    //                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Apartment;
    //                                }
    //                                if (varVacant == false)
    //                                {
    //                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Vacant_Apartment;
    //                                }
    //                            }
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //        return 0;
    //    }
        public byte Saving_Validation_For_Employee
          (
           int varEmployeeID,
           int varCompanyID,
           int varOrganizationUnitID,
           int varWarehouseID,
           int varSalesOrganizationID,
           int varCustomerID,
           int varCustomerBranchID,
           DateTime varTransactionDate,
           byte varSituationID
          )
        {
            //BL_HR.HR.Initialize_ClsHR_MEmployee();
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            //bool varValid = true;
            //byte varOutPutSituationID = 0;

            //SearchResult = BL_HR.HR.ClsHR_MEmployee.Check_HR_MEmployee_Valid(Session, varEmployeeID, varCompanyID, varOrganizationUnitID, varWarehouseID, varSalesOrganizationID, varCustomerID, varCustomerBranchID, varTransactionDate, varSituationID, out varValid, out varOutPutSituationID);
            //if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //{
            //    if (varValid == false)
            //    {
            //        switch (varOutPutSituationID)
            //        {
            //            case (byte)BL_Common.Common.Enum_SituationID.One:
            //                {
            //                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated;
            //                }
            //            case (byte)BL_Common.Common.Enum_SituationID.Two:
            //                {
            //                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned;
            //                }
            //            case (byte)BL_Common.Common.Enum_SituationID.Three:
            //                {
            //                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman;
            //                }
            //            case (byte)BL_Common.Common.Enum_SituationID.Four:
            //                {
            //                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer;
            //                }
            //        }

            //    }
            //    else
            //    {
            //        return 0;
            //    }

            //}
            //else
            //{
            //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
            //}
            return 0;
        }
    //    public byte Check_Customer_Credit_Allowed(
    //       int varCompanyID,
    //       int varCustomerID,
    //       int varCustomerBranchID,
    //       int varSalesOrganizationID,
    //       int varDistributionChannelID,
    //       byte varCurrencyID,
    //       decimal varExchangeRate,
    //       decimal varAmount,
    //       byte varSituationID,
    //       out bool varValid,
    //       out decimal varAvaialableAmount,
    //       out byte varOutPutSituationID)
    //    {
    //        BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDirectInvoice();

    //        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
    //        objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
    //        try
    //        {
    //            return BL_Account.Account.ClsRM_ACC_TCustomerDirectInvoice.Check_Customer_Credit_Allowed(Session, varCompanyID, varCustomerID, varCustomerBranchID, varSalesOrganizationID, varDistributionChannelID, varCurrencyID, varExchangeRate, varAmount, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), out varValid, out varAvaialableAmount, out varOutPutSituationID);
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //        finally
    //        {

    //        }
    //    }
        public byte Check_Customer_Credit_Allowed(
          int varCompanyID,
          int varCustomerID,
          int varCustomerBranchID,
          int varSalesOrganizationID,
          int varDistributionChannelID,
          byte varCurrencyID,
          decimal varExchangeRate,
          decimal varAmount,
          byte varSituationID,
          out bool varValid,
          out decimal varAvaialableAmount,
          out byte varOutPutSituationID)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDirectInvoice();
            varAvaialableAmount = 0;
            varValid = false;
            varOutPutSituationID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                return  BL_Account.Account.ClsRM_ACC_TCustomerDirectInvoice.Check_Customer_Credit_Allowed(Session, varCompanyID, varCustomerID, varCustomerBranchID, varSalesOrganizationID, varDistributionChannelID, varCurrencyID, varExchangeRate, varAmount, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), out varValid, out varAvaialableAmount, out varOutPutSituationID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }

        public bool Check_Single_Transaction_Credit_Allowed(
           int varCustomerID,
           int varOrganizationUnitID,
           decimal varExchangeRate,
           decimal varAmount,
           byte varCreditDocumentTypeID,
           out bool varValid,
           out byte varOutPutSituationID,
           out decimal varAvaialableAmount)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_MCreditTerm();
            varAvaialableAmount = 0;
            varValid = false;
            varOutPutSituationID = 0;
            try
            {
                return BL_Account.Account.ClsRM_ACC_MCreditTerm.Check_Single_Transaction_Credit_Allowed(varCustomerID, varOrganizationUnitID, varExchangeRate, varAmount, varCreditDocumentTypeID, out varValid, out varOutPutSituationID, out varAvaialableAmount);
            }
            catch (Exception ex)
            {
                throw ex;
                
            }
            finally
            {

            }
           // return false;
        }

    //    [WebMethod]
    //    public int Check_Common_I18N_fieldvalue_Description_Exists
    //        (
    //           int varCostCenterID,
    //            int varCompanyID,
    //            int varControllingAreaID,
    //            DateTime varTransactionDate,
    //            DateTime varFromDate,
    //            DateTime varToDate,
    //            short varRefDocSoftwaresubcomponentID,
    //            int varRefDocID,
    //            int varRefDocReferenceID,
    //            byte varSituationID,
    //            out Boolean varValid,
    //            out string varCostCenterCode,
    //            out string varCostCenter
    //        )
    //    {
    //        BL_Controlling.Controlling.Initialize_ClsCtrl_MCostCenter();
    //        return BL_Controlling.Controlling.ClsCtrl_MCostCenter.Check_CTRL_MCostCenter(Session, varCostCenterID,
    //            varCompanyID,
    //            varControllingAreaID,
    //            varTransactionDate,
    //            varFromDate,
    //            varToDate,
    //            varRefDocSoftwaresubcomponentID,
    //            varRefDocID,
    //            varRefDocReferenceID,
    //            varSituationID,
    //            out varValid,
    //            out varCostCenterCode,
    //            out varCostCenter);
    //    }

    //    [WebMethod]
    //    public bool Check_Common_I18N_fieldvalue_Description_Exists
    //        (
    //           BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
    //            byte varSituationID,
    //            int varModuleID,
    //            int varModuleReferenceID,
    //            string varDescription
    //        )
    //    {
    //        bool retValue;
    //        BL_Common.Common.Initialize_ClsMultilanguage();
    //        retValue = BL_Common.Common.ClsMultilanguage.Check_Common_I18N_fieldvalue_Description_Exists(Session, Convert.ToInt16(varSoftwareSubComponentID), varSituationID, varModuleID, varModuleReferenceID, varDescription);
    //        return retValue;
    //    }

        public byte Saving_Validation_For_Allow_Negative_Stock
           (
               BL_Common.Common.Enum_GridType enumGridType,
               BL_Common.Common.Enum_SoftwareSubComponent enumSoftwareSubComponent,
               DataTable objMyDT,
               int varReferenceID,
               int varCompanyID,
               int varOrganizationUnitID,
               int varWarehouseID,
               DateTime varTransactionDate,
               out int varRowCounter
           )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            bool varValidInformation_1 = false;
            bool varValidInformation_2 = false;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote)
            {
                for (int varRowCounter_1 = 0; varRowCounter_1 < objMyDT.Rows.Count; varRowCounter_1++)
                {
                    if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
                    {
                        varValidInformation_1 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Delete"]) == false ? true : false);
                    }
                    else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
                    {
                        varValidInformation_1 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Select"]);
                    }

                    if (varValidInformation_1 == true)
                    {
                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["ItemNatureID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                        {
                            decimal varItemTotalStock = 0;
                            for (int varRowCounter_2 = 0; varRowCounter_2 < objMyDT.Rows.Count; varRowCounter_2++)
                            {
                                if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
                                {
                                    varValidInformation_2 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Delete"]) == false ? true : false);
                                }
                                else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
                                {
                                    varValidInformation_2 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Select"]);
                                }

                                if (varValidInformation_2 == true)
                                {
                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]))
                                    {
                                        if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StockTypeID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["StockTypeID"]))
                                        {
                                            if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockSubTypeID"]))
                                            {
                                                if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockStatusID"]))
                                                {
                                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageLocationID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["StorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageLocationID"]))
                                                    {
                                                        if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageSectionID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["StorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageSectionID"]))
                                                        {
                                                            if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageBinID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["StorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageBinID"]))
                                                            {
                                                                varItemTotalStock += Convert.ToDecimal(objMyDT.Rows[varRowCounter_2]["TransferUnits"]) * BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_BaseUOMUnits(Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["UOMID"]));
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                            }
                            decimal varTotalStock = 0;
                            decimal varCostPerItem = 0;

                            SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageLocationID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageSectionID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageBinID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]), out varTotalStock, out varCostPerItem);
                            //For Allow Negative Stock
                            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                if (varItemTotalStock > varTotalStock)
                                {
                                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                                    {
                                        varRowCounter = varRowCounter_1;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                                    }
                                    else
                                    {
                                        if (varCostPerItem == 0)
                                        {
                                            varRowCounter = varRowCounter_1;
                                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Item_Cost_Zero;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                varRowCounter = varRowCounter_1;
                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
                            }
                        }
                    }

                }
            }

            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt_Reversal)
            {
                for (int varRowCounter_1 = 0; varRowCounter_1 < objMyDT.Rows.Count; varRowCounter_1++)
                {
                    if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
                    {
                        varValidInformation_1 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Delete"]) == false ? true : false);
                    }
                    else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
                    {
                        varValidInformation_1 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Select"]);
                    }

                    if (varValidInformation_1 == true)
                    {
                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["ItemNatureID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                        {
                            decimal varItemTotalStock = 0;
                            for (int varRowCounter_2 = 0; varRowCounter_2 < objMyDT.Rows.Count; varRowCounter_2++)
                            {
                                if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
                                {
                                    varValidInformation_2 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Delete"]) == false ? true : false);
                                }
                                else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
                                {
                                    varValidInformation_2 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Select"]);
                                }

                                if (varValidInformation_2 == true)
                                {
                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]))
                                    {
                                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockTypeID"]))
                                        {
                                            if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockSubTypeID"]))
                                            {
                                                if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockStatusID"]))
                                                {
                                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageLocationID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageLocationID"]))
                                                    {
                                                        if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageSectionID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageSectionID"]))
                                                        {
                                                            if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageBinID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageBinID"]))
                                                            {
                                                                varItemTotalStock += Convert.ToDecimal(objMyDT.Rows[varRowCounter_2]["TransferUnits"]) * BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_BaseUOMUnits(Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["UOMID"]));
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                            }
                            decimal varTotalStock = 0;
                            decimal varCostPerItem = 0;

                            SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageLocationID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageSectionID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageBinID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]), out varTotalStock, out varCostPerItem);
                            //For Allow Negative Stock
                            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                if (varItemTotalStock > varTotalStock)
                                {
                                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                                    {
                                        varRowCounter = varRowCounter_1;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                                    }
                                    else
                                    {
                                        if (varCostPerItem == 0)
                                        {
                                            varRowCounter = varRowCounter_1;
                                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Item_Cost_Zero;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                varRowCounter = varRowCounter_1;
                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
                            }
                        }
                    }

                }
            }

            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)
            {

                for (int varRowCounter_1 = 0; varRowCounter_1 < objMyDT.Rows.Count; varRowCounter_1++)
                {
                    if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
                    {
                        varValidInformation_1 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Delete"]) == false ? true : false);
                    }
                    else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
                    {
                        varValidInformation_1 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Select"]);
                    }

                    if (varValidInformation_1 == true)
                    {
                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["ItemNatureID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                        {
                            decimal varItemTotalStock = 0;
                            for (int varRowCounter_2 = 0; varRowCounter_2 < objMyDT.Rows.Count; varRowCounter_2++)
                            {
                                if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
                                {
                                    varValidInformation_2 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Delete"]) == false ? true : false);
                                }
                                else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
                                {
                                    varValidInformation_2 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Select"]);
                                }

                                if (varValidInformation_2 == true)
                                {
                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]))
                                    {
                                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockTypeID"]))
                                        {
                                            if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockSubTypeID"]))
                                            {
                                                if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockStatusID"]))
                                                {
                                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ShippingStorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ShippingStorageLocationID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ShippingStorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["ShippingStorageLocationID"]))
                                                    {
                                                        if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ShippingStorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ShippingStorageSectionID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ShippingStorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["ShippingStorageSectionID"]))
                                                        {
                                                            if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ShippingStorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ShippingStorageBinID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ShippingStorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["ShippingStorageBinID"]))
                                                            {
                                                                varItemTotalStock += Convert.ToDecimal(objMyDT.Rows[varRowCounter_2]["ReceivedUnits"]) * BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_BaseUOMUnits(Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["UOMID"]));
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                            }
                            decimal varTotalStock = 0;
                            decimal varCostPerItem = 0;

                            SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ShippingStorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ShippingStorageLocationID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ShippingStorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ShippingStorageSectionID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ShippingStorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ShippingStorageBinID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]), out varTotalStock, out varCostPerItem);
                            //For Allow Negative Stock
                            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                if (varItemTotalStock > varTotalStock)
                                {
                                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                                    {
                                        varRowCounter = varRowCounter_1;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                                    }
                                    else
                                    {
                                        if (varCostPerItem == 0)
                                        {
                                            varRowCounter = varRowCounter_1;
                                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Item_Cost_Zero;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                varRowCounter = varRowCounter_1;
                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
                            }
                        }
                    }

                }
            }

            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectStockTransfer_Reversal)
            {

                for (int varRowCounter_1 = 0; varRowCounter_1 < objMyDT.Rows.Count; varRowCounter_1++)
                {
                    if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
                    {
                        varValidInformation_1 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Delete"]) == false ? true : false);
                    }
                    else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
                    {
                        varValidInformation_1 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Select"]);
                    }

                    if (varValidInformation_1 == true)
                    {
                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["ItemNatureID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                        {
                            decimal varItemTotalStock = 0;
                            for (int varRowCounter_2 = 0; varRowCounter_2 < objMyDT.Rows.Count; varRowCounter_2++)
                            {
                                if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
                                {
                                    varValidInformation_2 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Delete"]) == false ? true : false);
                                }
                                else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
                                {
                                    varValidInformation_2 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Select"]);
                                }

                                if (varValidInformation_2 == true)
                                {
                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]))
                                    {
                                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockTypeID"]))
                                        {
                                            if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockSubTypeID"]))
                                            {
                                                if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockStatusID"]))
                                                {
                                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ReceivingStorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ReceivingStorageLocationID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ReceivingStorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["ReceivingStorageLocationID"]))
                                                    {
                                                        if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ReceivingStorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ReceivingStorageSectionID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ReceivingStorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["ReceivingStorageSectionID"]))
                                                        {
                                                            if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ReceivingStorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ReceivingStorageBinID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ReceivingStorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["ReceivingStorageBinID"]))
                                                            {
                                                                varItemTotalStock += Convert.ToDecimal(objMyDT.Rows[varRowCounter_2]["ReceivedUnits"]) * BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_BaseUOMUnits(Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["UOMID"]));
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                            }
                            decimal varTotalStock = 0;
                            decimal varCostPerItem = 0;

                            SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ReceivingStorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ReceivingStorageLocationID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ReceivingStorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ReceivingStorageSectionID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ReceivingStorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["ReceivingStorageBinID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]), out varTotalStock, out varCostPerItem);
                            //For Allow Negative Stock
                            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                if (varItemTotalStock > varTotalStock)
                                {
                                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                                    {
                                        varRowCounter = varRowCounter_1;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                                    }
                                    else
                                    {
                                        if (varCostPerItem == 0)
                                        {
                                            varRowCounter = varRowCounter_1;
                                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Item_Cost_Zero;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                varRowCounter = varRowCounter_1;
                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
                            }
                        }
                    }

                }
            }

            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company)
            {
                for (int varRowCounter_1 = 0; varRowCounter_1 < objMyDT.Rows.Count; varRowCounter_1++)
                {
                    if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
                    {
                        varValidInformation_1 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Delete"]) == false ? true : false);
                    }
                    else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
                    {
                        varValidInformation_1 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Select"]);
                    }

                    if (varValidInformation_1 == true)
                    {
                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["ItemNatureID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                        {
                            decimal varItemTotalStock = 0;
                            for (int varRowCounter_2 = 0; varRowCounter_2 < objMyDT.Rows.Count; varRowCounter_2++)
                            {
                                if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
                                {
                                    varValidInformation_2 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Delete"]) == false ? true : false);
                                }
                                else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
                                {
                                    varValidInformation_2 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Select"]);
                                }

                                if (varValidInformation_2 == true)
                                {
                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]))
                                    {
                                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockTypeID"]))
                                        {
                                            if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockSubTypeID"]))
                                            {
                                                if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockStatusID"]))
                                                {
                                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageLocationID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["StorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageLocationID"]))
                                                    {
                                                        if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageSectionID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["StorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageSectionID"]))
                                                        {
                                                            if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageBinID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["StorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageBinID"]))
                                                            {
                                                                varItemTotalStock += Convert.ToDecimal(objMyDT.Rows[varRowCounter_2]["IssueUnits"]) * BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_BaseUOMUnits(Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["UOMID"]));
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                            }
                            decimal varTotalStock = 0;
                            decimal varCostPerItem = 0;

                            SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageLocationID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageSectionID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageBinID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]), out varTotalStock, out varCostPerItem);
                            //For Allow Negative Stock
                            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                if (varItemTotalStock > varTotalStock)
                                {
                                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                                    {
                                        varRowCounter = varRowCounter_1;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                                    }
                                    else
                                    {
                                        if (varCostPerItem == 0)
                                        {
                                            varRowCounter = varRowCounter_1;
                                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Item_Cost_Zero;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                varRowCounter = varRowCounter_1;
                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
                            }
                        }
                    }

                }
            }

            if (enumSoftwareSubComponent == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceipt)
            {
                for (int varRowCounter_1 = 0; varRowCounter_1 < objMyDT.Rows.Count; varRowCounter_1++)
                {
                    if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
                    {
                        varValidInformation_1 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Delete"]) == false ? true : false);
                    }
                    else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
                    {
                        varValidInformation_1 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_1]["Select"]);
                    }

                    if (varValidInformation_1 == true)
                    {
                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["ItemNatureID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                        {
                            decimal varItemTotalStock = 0;
                            for (int varRowCounter_2 = 0; varRowCounter_2 < objMyDT.Rows.Count; varRowCounter_2++)
                            {
                                if (enumGridType == BL_Common.Common.Enum_GridType.EditDelete)
                                {
                                    varValidInformation_2 = (Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Delete"]) == false ? true : false);
                                }
                                else if (enumGridType == BL_Common.Common.Enum_GridType.Select)
                                {
                                    varValidInformation_2 = Convert.ToBoolean(objMyDT.Rows[varRowCounter_2]["Select"]);
                                }

                                if (varValidInformation_2 == true)
                                {
                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]))
                                    {
                                        if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockTypeID"]))
                                        {
                                            if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockSubTypeID"]))
                                            {
                                                if (Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]) == Convert.ToByte(objMyDT.Rows[varRowCounter_2]["StockStatusID"]))
                                                {
                                                    if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageLocationID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["StorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageLocationID"]))
                                                    {
                                                        if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageSectionID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["StorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageSectionID"]))
                                                        {
                                                            if (Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageBinID"]) == Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["StorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_2]["StorageBinID"]))
                                                            {
                                                                varItemTotalStock += Convert.ToDecimal(objMyDT.Rows[varRowCounter_2]["ReceiptUnits"]) * BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_BaseUOMUnits(Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_2]["UOMID"]));
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                            }
                            decimal varTotalStock = 0;
                            decimal varCostPerItem = 0;

                            SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageLocationID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageSectionID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["StorageBinID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : objMyDT.Rows[varRowCounter_1]["StorageBinID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["UOMID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockSubTypeID"]), Convert.ToByte(objMyDT.Rows[varRowCounter_1]["StockStatusID"]), out varTotalStock, out varCostPerItem);
                            //For Allow Negative Stock
                            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                if (varItemTotalStock > varTotalStock)
                                {
                                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, Convert.ToInt32(objMyDT.Rows[varRowCounter_1]["ItemID"]), varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                                    {
                                        varRowCounter = varRowCounter_1;
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                                    }
                                    else
                                    {
                                        if (varCostPerItem == 0)
                                        {
                                            varRowCounter = varRowCounter_1;
                                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Item_Cost_Zero;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                varRowCounter = varRowCounter_1;
                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
                            }
                        }
                    }

                }
            }

            varRowCounter = 0;
            return 0;
        }

    }





}
