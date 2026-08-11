using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_MaterialManagement
{
    public class MaterialManagement
    {
        #region Property_Variable_Declaration

        private static LO_TPhysicalInventoryPlan varClsLO_TPhysicalInventoryPlan;
        private static LO_TPhysicalInventoryCount varClsLO_TPhysicalInventoryCount;
        private static LO_TStockTransferReceipt varClsLO_TStockTransferReceipt;
        private static MM_MPointScoring varClsMM_MPointScoring;
        private static MM_MStorageLocation varClsMM_MStorageLocation;
        private static MM_MPurchasingOrganization varClsMM_MPurchasingOrganization;
        private static MM_MPurchasingGroup varClsMM_MPurchasingGroup;
        private static MM_MProcedure varClsMM_MProcedure;
        private static MM_MUOMGroup varClsMM_MUOMGroup;
        private static MM_MItemCategory varClsMM_MItemCategory;
        private static MM_MItemType_NumberingSystem varClsMM_MItemType_NumberingSystem;
        private static MM_MUOM varClsMM_MUOM;
        private static MM_MSupplier varClsMM_MSupplier;
        private static MM_MItem_Purchase_Info varClsMM_MItem_Purchase_Info;
        private static MM_MItem varClsMM_MItem;
        private static MM_MPurchasingValueKeys varClsMM_MPurchasingValueKeys;
        private static MM_MItem_SalesInformation varClsMM_MItem_SalesInformation;
        private static MM_TItemRequest varClsMM_TItemRequest;
        private static MM_MItem_OrganizationLevel varClsMM_MItem_OrganizationLevel;
        private static MM_TTransferRequest varClsMM_TTransferRequest;
        private static MM_TStockTransferOrder varClsMM_TStockTransferOrder;
        private static MM_TStockAdjustment varClsMM_TStockAdjustment;
        private static MM_TDirectStockTransfer varClsMM_TDirectStockTransfer;
        private static MM_TStockReturn varClsMM_TStockReturn;
        private static MM_MNote varClsMM_MNote;
        private static MM_TStockIssue varClsMM_TStockIssue;
        private static MM_MItem_SalesGeneralOrganizationUnit varClsMM_MItem_SalesGeneralOrganizationUnit;
        private static MM_MSupplier_CorrespondenceAccounting varClsMM_MSupplier_CorrespondenceAccounting;
        private static MM_MSupplier_PaymentControl varClsMM_MSupplier_PaymentControl;
        private static MM_MAssignPurchasingOrganizationToCompany varClsMM_MAssignPurchasingOrganizationToCompany;
        private static MM_TOpeningStock varClsMM_TOpeningStock;
        private static MM_MItemGroup varClsMM_MItemGroup;
        private static MM_MSupplier_AccountingInformation varClsMM_MSupplier_AccountingInformation;
        private static MM_MSupplier_Branch_Info varClsMM_MSupplier_Branch_Info;
        private static MM_MSupplier_Purchasing_Info varClsMM_MSupplier_Purchasing_Info;
        private static MM_MSupplier_PortalInformation varClsMM_MSupplier_PortalInformation;
        private static MM_MAssignWarehouseToCompany varClsMM_MAssignWarehouseToCompany;
        private static MM_MAssignPurchasingOrganizationToOrganizationUnit varClsMM_MAssignPurchasingOrganizationToOrganizationUnit;
        private static MM_TContract varClsMM_TContract;
        private static MM_MSupplier_BankDetail varClsMM_MSupplier_BankDetail;
        private static MM_MSupplier_Control_Info varClsMM_MSupplier_Control_Info;
        private static MM_MSupplierEvaluationWeighting varClsMM_MSupplierEvaluationWeighting;
        private static MM_MSupplierItemInformation varClsMM_MSupplierItemInformation;
        private static MM_TOpeningBalanceDocument varClsMM_TOpeningBalanceDocument;
        // private static MM_MItemAttributeDetail varClsMM_MItemAttributeDetail;
        private static MM_MItem_OUConfiguration varClsMM_MItem_OUConfiguration;
        private static MM_MItem_CompanyConfiguration varClsMM_MItem_CompanyConfiguration;
        private static MM_MItem_Inherit varClsMM_MItem_Inherit;
        private static MM_TVisitorpass varClsMM_TVisitorpass;
        private static MM_TGateEntry varClsMM_TGateEntry;
        private static MM_TGateExit varClsMM_TGateExit;
        private static MM_TReleaseSlip varClsMM_TReleaseSlip;
        private static MM_TGoodsReceipt varClsMM_TGoodsReceipt;
        private static MM_TRequestForQuotation varClsMM_TRequestForQuotation;
        private static MM_MDefaultStorage varClsMM_MDefaultStorage;
        private static MM_TPurchaseQuotation varClsMM_TPurchaseQuotation;
        private static MM_TPurchaseOrder varClsMM_TPurchaseOrder;
        private static MM_TRequest varClsMM_TRequest;
        private static MM_TSubContractOrder varClsMM_TSubContractOrder;
        private static MM_TStockStatusConversion varClsMM_TStockStatusConversion;
        private static MM_MSubcontractBOM varClsMM_MSubcontractBOM;
        private static MM_TMaterialRequestProcess varClsMM_TMaterialRequestProcess;
        private static MM_TLotCombineSplit varClsMM_TLotCombineSplit;
        private static MM_TItem_Locking varClsMM_TItem_Locking;
        private static MM_MSupplierGroup varClsMM_MSupplierGroup;
        private static MM_MSupplierCategory varClsMM_MSupplierCategory;
        private static MM_TSchedulingAgreement varClsMM_TSchedulingAgreement;
        private static MM_MItemType varClsMM_MItemType;
        private static MM_TProcessMapping varClsMM_TProcessMapping;
        private static MM_TPackSlip varClsMM_TPackslip;
        private static MM_TItemLossInTransit varClsMM_TItemLossInTransit;
        private static MM_MItem_InquireStock varClsMM_MItem_InquireStock;
        private static MM_TStockTransferNote varClsMM_TStockTransferNote;
        private static MM_MItem_ReorderConfiguration varClsMM_MItem_ReorderConfiguration;
        private static MM_MItem_Configuration varClsMM_MItem_Configuration;
        private static MM_TPurchaseReturn varClsMM_TPurchaseReturn;
        private static MM_MPurchaseCategory varClsMM_MPurchaseCategory;
        private static MM_MPurchaseTypeGroup varClsMM_MPurchaseTypeGroup;
        private static WM_TStockIssue varClsWM_TStockIssue;
        private static WM_TStockReceipt varClsWM_TStockReceipt;
        private static WM_TStockReturn varClsWM_TStockReturn;
        private static SD_MPriceList varClsSD_MPriceList;
        private static MM_TConsumption varClsMM_TConsumption;
        private static MM_TItemConsumptionReturn varClsMM_TItemConsumptionReturn;
        private static MM_TMiscellaneousOutward varClsMM_TMiscellaneousOutward; 
        private static MM_CommonValidations varClsMM_CommonValidations;
        private static MM_TGoodsReceipt_TCD varClsMM_TGoodsReceipt_TCD;
        private static MM_TDirectPurchase varClsMM_TDirectPurchase;
        private static MM_TDirectSale varClsMM_TDirectSale;
        private static MM_TDirectSaleInvoice varClsMM_TDirectSaleInvoice;
        private static MM_TAssets varClsMM_TAssets;
        private static MM_TGenerateItemKit varClsMM_TGenerateItemKit;
        private static MM_TItemKitReturn varClsMM_TItemKitReturn;
        private static MM_MDivision varClsMM_MDivision;
        private static MM_MItemSubCategory varClsMM_MItemSubCategory;
        private static MM_TProduceItem varClsMM_TProduceItem;


        #endregion

        #region Property_Declaration

        public static MM_TAssets ClsMM_TAssets
        {
            get
            {
                return varClsMM_TAssets;
            }
        }
        public static MM_TDirectPurchase ClsMM_TDirectPurchase
        {
            get
            {
                return varClsMM_TDirectPurchase;
            }
        }
        public static MM_TDirectSale ClsMM_TDirectSale
        {
            get
            {
                return varClsMM_TDirectSale;
            }
        }
        public static MM_TDirectSaleInvoice ClsMM_TDirectSaleInvoice
        {
            get
            {
                return varClsMM_TDirectSaleInvoice;
            }
        }

        public static MM_TGoodsReceipt_TCD ClsMM_TGoodsReceipt_TCD
        {
            get
            {
                return varClsMM_TGoodsReceipt_TCD;
            }
        }

        public static MM_CommonValidations ClsMM_CommonValidations
        {
            get
            {
                return varClsMM_CommonValidations;
            }
        }
        public static MM_TConsumption ClsMM_TConsumption
        {
            get
            {
                return varClsMM_TConsumption;
            }
        }

        public static MM_TItemConsumptionReturn ClsMM_TItemConsumptionReturn
        {
            get
            {
                return varClsMM_TItemConsumptionReturn;
            }
        }

        
        public static MM_TMiscellaneousOutward ClsMM_TMiscellaneousOutward
        {
            get
            {
                return varClsMM_TMiscellaneousOutward;
            }
        }
        
        public static SD_MPriceList ClsSD_SD_MPriceList
        {
            get
            {
                return varClsSD_MPriceList;
            }
        }

        public static WM_TStockIssue ClsWM_TStockIssue
        {
            get
            {
                return varClsWM_TStockIssue;
            }
        }

        public static WM_TStockReceipt ClsWM_TStockReceipt
        {
            get
            {
                return varClsWM_TStockReceipt;
            }
        }

        public static WM_TStockReturn ClsWM_TStockReturn
        {
            get
            {
                return varClsWM_TStockReturn;
            }
        }
        public static LO_TPhysicalInventoryPlan ClsLO_TPhysicalInventoryPlan
        {
            get
            {
                return varClsLO_TPhysicalInventoryPlan;
            }
        }

        public static LO_TPhysicalInventoryCount ClsLO_TPhysicalInventoryCount
        {
            get
            {
                return varClsLO_TPhysicalInventoryCount;
            }
        }
        public static LO_TStockTransferReceipt ClsLO_TStockTransferReceipt
        {
            get
            {
                return varClsLO_TStockTransferReceipt;
            }
        }
        public static MM_MItem_InquireStock ClsMM_MItem_InquireStock
        {
            get
            {
                return varClsMM_MItem_InquireStock;
            }
        }
        public static MM_TPackSlip ClsMM_TPackslip
        {
            get
            {
                return varClsMM_TPackslip;
            }
        }
        public static MM_MItemType ClsMM_MItemType
        {
            get
            {
                return varClsMM_MItemType;
            }
        }

        public static MM_TProcessMapping ClsMM_TProcessMapping
        {
            get
            {
                return varClsMM_TProcessMapping;
            }
        }


        public static MM_MSupplierCategory ClsMM_MSupplierCategory
        {
            get
            {
                return varClsMM_MSupplierCategory;
            }
        }

        public static MM_TLotCombineSplit ClsMM_TLotCombineSplit
        {
            get
            {
                return varClsMM_TLotCombineSplit;
            }
        }

        public static MM_MSupplierGroup ClsMM_MSupplierGroup
        {
            get
            {
                return varClsMM_MSupplierGroup;
            }
        }

        public static MM_TMaterialRequestProcess ClsMM_TMaterialRequestProcess
        {
            get
            {
                return varClsMM_TMaterialRequestProcess;
            }
        }

        public static MM_TStockStatusConversion ClsMM_TStockStatusConversion
        {
            get
            {
                return varClsMM_TStockStatusConversion;
            }
        }

        public static MM_MSubcontractBOM ClsMM_MSubcontractBOM
        {
            get
            {
                return varClsMM_MSubcontractBOM;
            }
        }

        public static MM_TSubContractOrder ClsMM_TSubContractOrder
        {
            get
            {
                return varClsMM_TSubContractOrder;
            }
        }

        public static MM_TPurchaseQuotation ClsMM_TPurchaseQuotation
        {
            get
            {
                return varClsMM_TPurchaseQuotation;
            }
        }

        public static MM_TRequest ClsMM_TRequest
        {
            get
            {
                return varClsMM_TRequest;
            }
        }

        public static MM_TPurchaseOrder ClsMM_TPurchaseOrder
        {
            get
            {
                return varClsMM_TPurchaseOrder;
            }
        }

        public static MM_TReleaseSlip ClsMM_TReleaseSlip
        {
            get
            {
                return varClsMM_TReleaseSlip;
            }
        }

        public static MM_TGateEntry ClsMM_TGateEntry
        {
            get
            {
                return varClsMM_TGateEntry;
            }
        }

        public static MM_MPointScoring ClsMM_MPointScoring
        {
            get
            {
                return varClsMM_MPointScoring;
            }
        }

        public static MM_MAssignPurchasingOrganizationToOrganizationUnit ClsMM_MAssignPurchasingOrganizationToOrganizationUnit
        {
            get
            {
                return varClsMM_MAssignPurchasingOrganizationToOrganizationUnit;
            }
        }

        public static MM_MStorageLocation ClsMM_MStorageLocation
        {
            get
            {
                return varClsMM_MStorageLocation;
            }
        }

        public static MM_MPurchasingOrganization ClsMM_MPurchasingOrganization
        {
            get
            {
                return varClsMM_MPurchasingOrganization;
            }
        }

        public static MM_MPurchasingGroup ClsMM_MPurchasingGroup
        {
            get
            {
                return varClsMM_MPurchasingGroup;
            }
        }

        public static MM_MProcedure ClsMM_MProcedure
        {
            get
            {
                return varClsMM_MProcedure;
            }
        }

        public static MM_MUOMGroup ClsMM_MUOMGroup
        {
            get
            {
                return varClsMM_MUOMGroup;
            }
        }

        public static MM_MItemCategory ClsMM_MItemCategory
        {
            get
            {
                return varClsMM_MItemCategory;
            }
        }

        public static MM_MItemType_NumberingSystem ClsMM_MItemType_NumberingSystem
        {
            get
            {
                return varClsMM_MItemType_NumberingSystem;
            }
        }

        public static MM_MUOM ClsMM_MUOM
        {
            get
            {
                return varClsMM_MUOM;
            }
        }

        public static MM_MSupplier ClsMM_MSupplier
        {
            get
            {
                return varClsMM_MSupplier;
            }
        }

        public static MM_MItem_Purchase_Info ClsMM_MItem_Purchase_Info
        {
            get
            {
                return varClsMM_MItem_Purchase_Info;
            }
        }

        public static MM_MItem ClsMM_MItem
        {
            get
            {
                return varClsMM_MItem;
            }
        }

        public static MM_TVisitorpass ClsMM_TVisitorpass
        {
            get
            {
                return varClsMM_TVisitorpass;
            }
        }

        public static MM_MPurchasingValueKeys ClsMM_MPurchasingValueKeys
        {
            get
            {
                return varClsMM_MPurchasingValueKeys;
            }
        }

        public static MM_MItem_SalesInformation ClsMM_MItem_SalesInformation
        {
            get
            {
                return varClsMM_MItem_SalesInformation;
            }
        }

        public static MM_TItemRequest ClsMM_TItemRequest
        {
            get
            {
                return varClsMM_TItemRequest;
            }
        }

        public static MM_MItem_OrganizationLevel ClsMM_MItem_OrganizationLevel
        {
            get
            {
                return varClsMM_MItem_OrganizationLevel;
            }
        }

        public static MM_TStockAdjustment ClsMM_TStockAdjustment
        {
            get
            {
                return varClsMM_TStockAdjustment;
            }
        }

        public static MM_TTransferRequest ClsMM_TTransferRequest
        {
            get
            {
                return varClsMM_TTransferRequest;
            }
        }

        public static MM_TStockTransferOrder ClsMM_TStockTransferOrder
        {
            get
            {
                return varClsMM_TStockTransferOrder;
            }
        }

        public static MM_TStockTransferNote ClsMM_TStockTransferNote
        {
            get
            {
                return varClsMM_TStockTransferNote;
            }
        }


        public static MM_MItem_ReorderConfiguration ClsMM_MItem_ReorderConfiguration
        {
            get
            {
                return varClsMM_MItem_ReorderConfiguration;
            }
        }


        public static MM_MItem_Configuration ClsMM_MItem_Configuration
        {
            get
            {
                return varClsMM_MItem_Configuration;
            }
        }


        public static MM_TDirectStockTransfer ClsMM_TDirectStockTransfer
        {
            get
            {
                return varClsMM_TDirectStockTransfer;
            }
        }

        public static MM_TStockReturn ClsMM_TStockReturn
        {
            get
            {
                return varClsMM_TStockReturn;
            }
        }

        public static MM_MNote ClsMM_MNote
        {
            get
            {
                return varClsMM_MNote;
            }
        }

        public static MM_TStockIssue ClsMM_TStockIssue
        {
            get
            {
                return varClsMM_TStockIssue;
            }
        }

        public static MM_MItem_SalesGeneralOrganizationUnit ClsMM_MItem_SalesGeneralOrganizationUnit
        {
            get
            {
                return varClsMM_MItem_SalesGeneralOrganizationUnit;
            }
        }

        public static MM_MSupplier_CorrespondenceAccounting ClsMM_MSupplier_CorrespondenceAccounting
        {
            get
            {
                return varClsMM_MSupplier_CorrespondenceAccounting;
            }
        }

        public static MM_MSupplier_PaymentControl ClsMM_MSupplier_PaymentControl
        {
            get
            {
                return varClsMM_MSupplier_PaymentControl;
            }
        }

        public static MM_MAssignPurchasingOrganizationToCompany ClsMM_MAssignPurchasingOrganizationToCompany
        {
            get
            {
                return varClsMM_MAssignPurchasingOrganizationToCompany;
            }
        }

        public static MM_TOpeningStock ClsMM_TOpeningStock
        {
            get
            {
                return varClsMM_TOpeningStock;
            }
        }

        public static MM_MItemGroup ClsMM_MItemGroup
        {
            get
            {
                return varClsMM_MItemGroup;
            }
        }

        public static MM_MSupplier_AccountingInformation ClsMM_MSupplier_AccountingInformation
        {
            get
            {
                return varClsMM_MSupplier_AccountingInformation;
            }
        }

        public static MM_MSupplier_Branch_Info ClsMM_MSupplier_Branch_Info
        {
            get
            {
                return varClsMM_MSupplier_Branch_Info;
            }
        }

        public static MM_MSupplier_Purchasing_Info ClsMM_MSupplier_Purchasing_Info
        {
            get
            {
                return varClsMM_MSupplier_Purchasing_Info;
            }
        }

        public static MM_MSupplier_PortalInformation ClsMM_MSupplier_PortalInformation
        {
            get
            {
                return varClsMM_MSupplier_PortalInformation;
            }
        }

        public static MM_MAssignWarehouseToCompany ClsMM_MAssignWarehouseToCompany
        {
            get
            {
                return varClsMM_MAssignWarehouseToCompany;
            }
        }

        public static MM_TContract ClsMM_TContract
        {
            get
            {
                return varClsMM_TContract;
            }
        }

        public static MM_TSchedulingAgreement ClsMM_TSchedulingAgreement
        {
            get
            {
                return varClsMM_TSchedulingAgreement;
            }
        }
        public static MM_MSupplier_BankDetail ClsMM_MSupplier_BankDetail
        {
            get
            {
                return varClsMM_MSupplier_BankDetail;
            }
        }

        public static MM_MSupplier_Control_Info ClsMM_MSupplier_Control_Info
        {
            get
            {
                return varClsMM_MSupplier_Control_Info;
            }
        }

        public static MM_MSupplierEvaluationWeighting ClsMM_MSupplierEvaluationWeighting
        {
            get
            {
                return varClsMM_MSupplierEvaluationWeighting;
            }
        }

        public static MM_MSupplierItemInformation ClsMM_MSupplierItemInformation
        {
            get
            {
                return varClsMM_MSupplierItemInformation;
            }
        }

        public static MM_TOpeningBalanceDocument ClsMM_TOpeningBalanceDocument
        {
            get
            {
                return varClsMM_TOpeningBalanceDocument;
            }
        }

        //public static MM_MItemAttributeDetail ClsMM_MItemAttributeDetail
        //{
        //    get
        //    {
        //        return varClsMM_MItemAttributeDetail;
        //    }
        //}

        public static MM_MItem_OUConfiguration ClsMM_MItem_OUConfiguration
        {
            get
            {
                return varClsMM_MItem_OUConfiguration;
            }
        }
        public static MM_MItem_CompanyConfiguration ClsMM_MItem_CompanyConfiguration
        {
            get
            {
                return varClsMM_MItem_CompanyConfiguration;
            }
        }

        public static MM_MItem_Inherit ClsMM_MItem_Inherit
        {
            get
            {
                return varClsMM_MItem_Inherit;
            }
        }

        public static MM_TGateExit ClsMM_TGateExit
        {
            get
            {
                return varClsMM_TGateExit;
            }
        }

        public static MM_TGoodsReceipt ClsMM_TGoodsReceipt
        {
            get
            {
                return varClsMM_TGoodsReceipt;
            }
        }

        public static MM_TRequestForQuotation ClsMM_TRequestForQuotation
        {
            get
            {
                return varClsMM_TRequestForQuotation;
            }
        }


        public static MM_MDefaultStorage ClsMM_MDefaultStorage
        {
            get
            {
                return varClsMM_MDefaultStorage;
            }
        }

        public static MM_TItem_Locking ClsMM_TItem_Locking
        {
            get
            {
                return varClsMM_TItem_Locking;
            }
        }

        public static MM_TItemLossInTransit ClsMM_TItemLossInTransit
        {
            get
            {
                return varClsMM_TItemLossInTransit;
            }
        }

        public static MM_TPurchaseReturn ClsMM_TPurchaseReturn
        {
            get
            {
                return varClsMM_TPurchaseReturn;
            }
        }

        public static MM_MPurchaseCategory ClsMM_MPurchaseCategory
        {
            get
            {
                return varClsMM_MPurchaseCategory;
            }
        }

        public static MM_MPurchaseTypeGroup ClsMM_MPurchaseTypeGroup
        {
            get
            {
                return varClsMM_MPurchaseTypeGroup;
            }
        }

        public static MM_TGenerateItemKit ClsMM_TGenerateItemKit
        {
            get
            {
                return varClsMM_TGenerateItemKit;
            }
        }

        public static MM_TItemKitReturn ClsMM_TItemKitReturn
        {
            get
            {
                return varClsMM_TItemKitReturn;
            }
        }
        public static MM_MDivision ClsMM_MDivision
        {
            get
            {
                return varClsMM_MDivision;
            }
        }
        public static MM_MItemSubCategory ClsMM_MItemSubCategory
        {
            get
            {
                return varClsMM_MItemSubCategory;
            }
        }

        public static MM_TProduceItem ClsMM_TProduceItem
        {
            get
            {
                return varClsMM_TProduceItem;
            }
        }

        #endregion

        #region Class_Initialization

        public static void Initialize_ClsMM_TAssets()
        {
            varClsMM_TAssets = new MM_TAssets();
        }

        public static void Initialize_ClsMM_TDirectPurchase()
        {
            varClsMM_TDirectPurchase = new MM_TDirectPurchase();
        }

        public static void Initialize_ClsMM_TDirectSale()
        {
            varClsMM_TDirectSale = new MM_TDirectSale();
        }

        public static void Initialize_ClsMM_TDirectSaleInvoice()
        {
            varClsMM_TDirectSaleInvoice = new MM_TDirectSaleInvoice();
        }

        public static void Initialize_ClsMM_TGoodsReceipt_TCD()
        {
            varClsMM_TGoodsReceipt_TCD = new MM_TGoodsReceipt_TCD();
        }

        public static void Initialize_ClsMM_CommonValidations()
        {
            varClsMM_CommonValidations = new MM_CommonValidations();
        }

        public static void Initialize_ClsMM_TConsumption()
        {
            varClsMM_TConsumption = new MM_TConsumption();
        }

        public static void Initialize_ClsMM_TItemConsumptionReturn()
        {
            varClsMM_TItemConsumptionReturn = new MM_TItemConsumptionReturn();
        }

        public static void Initialize_ClsMM_TMiscellaneousOutward()
        {
            varClsMM_TMiscellaneousOutward = new MM_TMiscellaneousOutward();
        }

        public static void Initialize_SD_MPriceList()
        {
            varClsSD_MPriceList = new SD_MPriceList();
        }


        public static void Initialize_ClsMM_MItem_InquireStock()
        {
            varClsMM_MItem_InquireStock = new MM_MItem_InquireStock();
        }
        public static void Initialize_ClsMM_TPackslip()
        {
            varClsMM_TPackslip = new MM_TPackSlip();
        }

        public static void Initialize_ClsMM_MItemType()
        {
            varClsMM_MItemType = new MM_MItemType();
        }

        public static void Initialize_ClsMM_TProcessMapping()
        {
            varClsMM_TProcessMapping = new MM_TProcessMapping();
        }

        public static void Initialize_ClsMM_MSupplierCategory()
        {
            varClsMM_MSupplierCategory = new MM_MSupplierCategory();
        }

        public static void Initialize_ClsMM_TLotCombineSplit()
        {
            varClsMM_TLotCombineSplit = new MM_TLotCombineSplit();
        }

        public static void Initialize_ClsMM_MSupplierGroup()
        {
            varClsMM_MSupplierGroup = new MM_MSupplierGroup();
        }

        public static void Initialize_ClsMM_TMaterialRequestProcess()
        {
            varClsMM_TMaterialRequestProcess = new MM_TMaterialRequestProcess();
        }

        public static void Initialize_ClsMM_TStockStatusConversion()
        {
            varClsMM_TStockStatusConversion = new MM_TStockStatusConversion();
        }

        public static void Initialize_ClsMM_MSubcontractBOM()
        {
            varClsMM_MSubcontractBOM = new MM_MSubcontractBOM();
        }

        public static void Initialize_ClsMM_TSubContractOrder()
        {
            varClsMM_TSubContractOrder = new MM_TSubContractOrder();
        }

        public static void Initialize_ClsMM_TReleaseSlip()
        {
            varClsMM_TReleaseSlip = new MM_TReleaseSlip();
        }

        public static void Initialize_ClsMM_TPurchaseQuotation()
        {
            varClsMM_TPurchaseQuotation = new MM_TPurchaseQuotation();
        }

        public static void Initialize_ClsMM_TVisitorpass()
        {
            varClsMM_TVisitorpass = new MM_TVisitorpass();
        }

        public static void Initialize_ClsMM_MPointScoring()
        {
            varClsMM_MPointScoring = new MM_MPointScoring();
        }

        public static void Initialize_ClsMM_MStorageLocation()
        {
            varClsMM_MStorageLocation = new MM_MStorageLocation();
        }

        public static void Initialize_ClsMM_MPurchasingOrganization()
        {
            varClsMM_MPurchasingOrganization = new MM_MPurchasingOrganization();
        }

        public static void Initialize_ClsMM_MPurchasingGroup()
        {
            varClsMM_MPurchasingGroup = new MM_MPurchasingGroup();
        }

        public static void Initialize_ClsMM_MProcedure()
        {
            varClsMM_MProcedure = new MM_MProcedure();
        }

        public static void Initialize_ClsMM_MUOMGroup()
        {
            varClsMM_MUOMGroup = new MM_MUOMGroup();
        }

        public static void Initialize_ClsMM_MItemCategory()
        {
            varClsMM_MItemCategory = new MM_MItemCategory();
        }

        public static void Initialize_ClsMM_MItemType_NumberingSystem()
        {
            varClsMM_MItemType_NumberingSystem = new MM_MItemType_NumberingSystem();
        }

        public static void Initialize_ClsMM_MUOM()
        {
            varClsMM_MUOM = new MM_MUOM();
        }

        public static void Initialize_ClsMM_MSupplier()
        {
            varClsMM_MSupplier = new MM_MSupplier();
        }

        public static void Initialize_ClsMM_MItem_Purchase_Info()
        {
            varClsMM_MItem_Purchase_Info = new MM_MItem_Purchase_Info();
        }

        public static void Initialize_ClsMM_MItem()
        {
            varClsMM_MItem = new MM_MItem();
        }

        public static void Initialize_ClsMM_MPurchasingValueKeys()
        {
            varClsMM_MPurchasingValueKeys = new MM_MPurchasingValueKeys();
        }

        public static void Initialize_ClsMM_MItem_SalesInformation()
        {
            varClsMM_MItem_SalesInformation = new MM_MItem_SalesInformation();
        }

        public static void Initialize_ClsMM_TItemRequest()
        {
            varClsMM_TItemRequest = new MM_TItemRequest();
        }

        public static void Initialize_ClsMM_MItem_OrganizationLevel()
        {
            varClsMM_MItem_OrganizationLevel = new MM_MItem_OrganizationLevel();
        }

        public static void Initialize_ClsMM_TStockAdjustment()
        {
            varClsMM_TStockAdjustment = new MM_TStockAdjustment();
        }

        public static void Initialize_ClsMM_TTransferRequest()
        {
            varClsMM_TTransferRequest = new MM_TTransferRequest();
        }

        public static void Initialize_ClsMM_TStocktTransferOrder()
        {
            varClsMM_TStockTransferOrder = new MM_TStockTransferOrder();
        }

        public static void Initialize_ClsMM_TDirectStockTransfer()
        {
            varClsMM_TDirectStockTransfer = new MM_TDirectStockTransfer();
        }

        public static void Initialize_ClsMM_TStockReturn()
        {
            varClsMM_TStockReturn = new MM_TStockReturn();
        }

        public static void Initialize_ClsMM_MNote()
        {
            varClsMM_MNote = new MM_MNote();
        }

        public static void Initialize_ClsMM_TStockIssue()
        {
            varClsMM_TStockIssue = new MM_TStockIssue();
        }

        public static void Initialize_ClsMM_MItem_SalesGeneralOrganizationUnit()
        {
            varClsMM_MItem_SalesGeneralOrganizationUnit = new MM_MItem_SalesGeneralOrganizationUnit();
        }

        public static void Initialize_ClsMM_MSupplier_CorrespondenceAccounting()
        {
            varClsMM_MSupplier_CorrespondenceAccounting = new MM_MSupplier_CorrespondenceAccounting();
        }

        public static void Initialize_ClsMM_MSupplier_PaymentControl()
        {
            varClsMM_MSupplier_PaymentControl = new MM_MSupplier_PaymentControl();
        }

        public static void Initialize_ClsMM_MAssignPurchasingOrganizationToCompany()
        {
            varClsMM_MAssignPurchasingOrganizationToCompany = new MM_MAssignPurchasingOrganizationToCompany();
        }

        public static void Initialize_ClsMM_TOpeningStock()
        {
            varClsMM_TOpeningStock = new MM_TOpeningStock();
        }

        public static void Initialize_ClsMM_MItemGroup()
        {
            varClsMM_MItemGroup = new MM_MItemGroup();
        }

        public static void Initialize_ClsMM_MSupplier_AccountingInformation()
        {
            varClsMM_MSupplier_AccountingInformation = new MM_MSupplier_AccountingInformation();
        }

        public static void Initialize_ClsMM_MSupplier_Branch_Info()
        {
            varClsMM_MSupplier_Branch_Info = new MM_MSupplier_Branch_Info();
        }

        public static void Initialize_ClsMM_MSupplier_Purchasing_Info()
        {
            varClsMM_MSupplier_Purchasing_Info = new MM_MSupplier_Purchasing_Info();
        }

        public static void Initialize_ClsMM_MSupplier_PortalInformation()
        {
            varClsMM_MSupplier_PortalInformation = new MM_MSupplier_PortalInformation();
        }

        public static void Initialize_ClsMM_MAssignWarehouseToCompany()
        {
            varClsMM_MAssignWarehouseToCompany = new MM_MAssignWarehouseToCompany();
        }

        public static void Initialize_ClsMM_MAssignPurchasingOrganizationToOrganizationUnit()
        {
            varClsMM_MAssignPurchasingOrganizationToOrganizationUnit = new MM_MAssignPurchasingOrganizationToOrganizationUnit();
        }

        public static void Initialize_ClsMM_TContract()
        {
            varClsMM_TContract = new MM_TContract();
        }

        public static void Initialize_ClsMM_TSchedulingAgreement()
        {
            varClsMM_TSchedulingAgreement = new MM_TSchedulingAgreement();
        }

        public static void Initialize_ClsMM_MSupplier_BankDetail()
        {
            varClsMM_MSupplier_BankDetail = new MM_MSupplier_BankDetail();
        }

        public static void Initialize_ClsMM_MSupplier_Control_Info()
        {
            varClsMM_MSupplier_Control_Info = new MM_MSupplier_Control_Info();
        }

        public static void Initialize_ClsMM_MSupplierEvaluationWeighting()
        {
            varClsMM_MSupplierEvaluationWeighting = new MM_MSupplierEvaluationWeighting();
        }

        public static void Initialize_ClsMM_MSupplierItemInformation()
        {
            varClsMM_MSupplierItemInformation = new MM_MSupplierItemInformation();
        }
        public static void Initialize_ClsMM_TOpeningBalanceDocument()
        {
            varClsMM_TOpeningBalanceDocument = new MM_TOpeningBalanceDocument();
        }

        //public static void Initialize_ClsMM_MItemAttributeDetail()
        //{
        //    varClsMM_MItemAttributeDetail = new MM_MItemAttributeDetail();
        //}

        public static void Initialize_ClsMM_MItem_OUConfiguration()
        {
            varClsMM_MItem_OUConfiguration = new MM_MItem_OUConfiguration();
        }
        public static void Initialize_ClsMM_MItem_CompanyConfiguration()
        {
            varClsMM_MItem_CompanyConfiguration = new MM_MItem_CompanyConfiguration();
        }

        public static void Initialize_ClsMM_MItem_Inherit()
        {
            varClsMM_MItem_Inherit = new MM_MItem_Inherit();
        }

        public static void Initialize_ClsMM_TGateEntry()
        {
            varClsMM_TGateEntry = new MM_TGateEntry();
        }


        public static void Initialize_ClsMM_TGateExit()
        {
            varClsMM_TGateExit = new MM_TGateExit();
        }

        public static void Initialize_ClsMM_TGoodsReceipt()
        {
            varClsMM_TGoodsReceipt = new MM_TGoodsReceipt();
        }

        public static void Initialize_ClsMM_TRequestForQuotation()
        {
            varClsMM_TRequestForQuotation = new MM_TRequestForQuotation();
        }

        public static void Initialize_ClsMM_MDefaultStorage()
        {
            varClsMM_MDefaultStorage = new MM_MDefaultStorage();
        }

        public static void Initialize_ClsMM_TRequest()
        {
            varClsMM_TRequest = new MM_TRequest();
        }

        public static void Initialize_ClsMM_TPurchaseOrder()
        {
            varClsMM_TPurchaseOrder = new MM_TPurchaseOrder();
        }


        public static void Initialize_ClsMM_TItem_Locking()
        {
            varClsMM_TItem_Locking = new MM_TItem_Locking();
        }

        public static void Initialize_ClsMM_TItemLossInTransit()
        {
            varClsMM_TItemLossInTransit = new MM_TItemLossInTransit();
        }

        public static void Initialize_ClsMM_TStocktTransferNote()
        {
            varClsMM_TStockTransferNote = new MM_TStockTransferNote();
        }

        public static void Initialize_ClsMM_MItem_ReorderConfiguration()
        {
            varClsMM_MItem_ReorderConfiguration = new MM_MItem_ReorderConfiguration();
        }

        public static void Initialize_ClsMM_MItem_Configuration()
        {
            varClsMM_MItem_Configuration = new MM_MItem_Configuration();
        }

        public static void Initialize_ClsMM_TPurchaseReturn()
        {
            varClsMM_TPurchaseReturn = new MM_TPurchaseReturn();
        }

        public static void Initialize_ClsMM_MPurchaseCategory()
        {
            varClsMM_MPurchaseCategory = new MM_MPurchaseCategory();
        }

        public static void Initialize_ClsMM_MPurchaseTypeGroup()
        {
            varClsMM_MPurchaseTypeGroup = new MM_MPurchaseTypeGroup();
        }

        public static void Initialize_ClsLO_TPhysicalInventoryPlan()
        {
            varClsLO_TPhysicalInventoryPlan = new LO_TPhysicalInventoryPlan();
        }

        public static void Initialize_ClsLO_TPhysicalInventoryCount()
        {
            varClsLO_TPhysicalInventoryCount = new LO_TPhysicalInventoryCount();
        }
        public static void Initialize_ClsLO_TStockTransferReceipt()
        {
            varClsLO_TStockTransferReceipt = new LO_TStockTransferReceipt();
        }
        public static void Initialize_ClsWM_TStockIssue()
        {
            varClsWM_TStockIssue = new WM_TStockIssue();
        }

        public static void Initialize_ClsWM_TStockReceipt()
        {
            varClsWM_TStockReceipt = new WM_TStockReceipt();
        }

        public static void Initialize_ClsWM_TStockReturn()
        {
            varClsWM_TStockReturn = new WM_TStockReturn();
        }

        public static void Initialize_ClsMM_TGenerateItemKit()
        {
            varClsMM_TGenerateItemKit = new MM_TGenerateItemKit();
        }
        public static void Initialize_ClsMM_TItemKitReturn()
        {
            varClsMM_TItemKitReturn = new MM_TItemKitReturn();
        }

        public static void Initialize_ClsMM_MDivision()
        {
            varClsMM_MDivision = new MM_MDivision();
        }
        public static void Initialize_ClsMM_MItemSubCategory()
        {
            varClsMM_MItemSubCategory = new MM_MItemSubCategory();
        }
        public static void Initialize_ClsMM_TProduceItem()
        {
            varClsMM_TProduceItem = new MM_TProduceItem();
        }
       
        #endregion
    }
}
