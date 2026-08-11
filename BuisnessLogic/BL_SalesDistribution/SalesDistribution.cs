using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_SalesDistribution
{
    public static class SalesDistribution
    {
        #region Property_Variable_Declaration

            private static SD_MCustomer varClsSD_MCustomer;
            private static SD_MCustomerOpeningBalanceDocument varClsSD_MCustomerOpeningBalanceDocument;
            private static SD_MCustomerItemInformation varClsSD_MCustomerItemInformation;
            private static SD_MDistributionChannel varClsSD_MDistributionChannel;
            private static SD_MDivision varClsSD_MDivision;
            private static SD_MPriceList varClsSD_MPriceList;
            private static SD_MSaleArea varClsSD_MSaleArea;
            private static SD_MVolumeRebateGroup varClsSD_MVolumeRebateGroup;
            private static SD_MCustomerGroup varClsSD_MCustomerGroup;
            private static SD_MSalesOrganization varClsSD_MSalesOrganization;
            private static SD_MShippingPoint varClsSD_MShippingPoint;
            private static SD_TContractSaleOrder varClsSD_Tcontractsaleorder;
            private static SD_TCustomerComplaints varClsSD_TCustomerComplaints;
            private static SD_TDropShipReceipt varClsSD_TDropShipReceipt;
            private static SD_TDropshipSaleOrder varClsSD_TDropshipSaleOrder;
            private static SD_TCustomerInquiry varClsSD_TCustomerInquiry;
            private static SD_TSaleOrder varClsSD_TSaleOrder;
            private static SD_TSaleQuotation varClsSD_TSaleQuotation;
            private static SD_TSaleReturn varClsSD_TSaleReturn;
            private static SD_MCustomer_Branch_Info varClsSD_MCustomer_Branch_Info;
            private static SD_MCustomer_SalesOrganization_Mapping varClsSD_MCustomer_SalesOrganization_Mapping;
            private static SD_MCustomer_AccountInformation varClsSD_MCustomer_AccountingInformation;
            private static SD_MCustomer_PortalInformation varClsSD_MCustomer_PortalInformation;
            private static SD_MCustomer_CreditConfiguration varClsSD_MCustomer_CreditConfiguration;
            private static SD_MSalesTerritory varClsSD_MSalesTerritory;
            private static SD_MAssignSOToDistributionChannel varClsSD_MAssignSOToDistributionChannel;
            private static SD_MCustomerCategory varClsSD_MCustomerCategory;
            private static SD_MCustomer_SalesManMapping varClsSD_MCustomer_SalesManMapping;
            private static SD_MCommissionGroup varClsSD_MCommissionGroup;
            private static SD_TSalesTarget varClsSD_TSalesTarget;
            private static SD_TPackSlip varClsSD_TPackSlip;
           
            private static SD_MSaleType varClsSD_MSaleType;
            private static SD_TItemLossInTransit varClsSD_TItemLossInTransit;
            private static SD_MAssignCommissionGroupToSalesOrg varClsSD_MAssignCommissionGroupToSalesOrg;
            
            
            
        #endregion

        #region Property_Declaration

            public static SD_TPackSlip ClsSD_TPackSlip
            {
                get
                {
                    return varClsSD_TPackSlip;
                }
            }
            
            public static SD_MAssignCommissionGroupToSalesOrg ClsSD_MAssignCommissionGroupToSalesOrg
            {
                get
                {
                    return varClsSD_MAssignCommissionGroupToSalesOrg;
                }
            }
           

            public static SD_TItemLossInTransit ClsSD_TItemLossInTransit
            {
                get
                {
                    return varClsSD_TItemLossInTransit;
                }
            }

            public static SD_MCustomerCategory ClsSD_MCustomerCategory
            {
                get
                {
                    return varClsSD_MCustomerCategory;
                }
            }

            public static SD_MAssignSOToDistributionChannel ClsSD_MAssignSOToDistributionChannel
            {
                get
                {
                    return varClsSD_MAssignSOToDistributionChannel;
                }
            }

            public static SD_MCustomer_SalesOrganization_Mapping ClsSD_MCustomer_SalesOrganization_Mapping
            {
                get
                {
                    return varClsSD_MCustomer_SalesOrganization_Mapping;
                }
            }

            public static SD_MCustomer ClsSD_MCustomer
            {
                get
                {
                    return varClsSD_MCustomer;
                }
            }

            public static SD_MCustomerOpeningBalanceDocument ClsSD_MCustomerOpeningBalanceDocument
            {
                get
                {
                    return varClsSD_MCustomerOpeningBalanceDocument;
                }
            }

            public static SD_MCustomerItemInformation ClsSD_MCustomerItemInformation
            {
                get
                {
                    return varClsSD_MCustomerItemInformation;
                }
            }

            public static SD_MCustomer_AccountInformation ClsSD_MCustomer_AccountingInformation
            {
                get
                {
                    return varClsSD_MCustomer_AccountingInformation;
                }
            }

            public static SD_MDistributionChannel ClsSD_MDistributionChannel
            {
                get
                {
                    return varClsSD_MDistributionChannel;
                }
            }
            
            public static SD_MDivision ClsSD_MDivision
            {
                get
                {
                    return varClsSD_MDivision;
                }
            }

            public static SD_MPriceList ClsSD_SD_MPriceList
            {
                get
                {
                    return varClsSD_MPriceList;
                }
            }

            public static SD_MSaleArea clsMSalearea
            {
                get
                {
                    return varClsSD_MSaleArea;
                }
            }

            public static SD_MVolumeRebateGroup ClsSD_MVolumeRebateGroup
            {
                get
                {
                    return varClsSD_MVolumeRebateGroup;
                }
            }

            public static SD_MCustomerGroup ClsSD_MCustomerGroup
            {
                get
                {
                    return varClsSD_MCustomerGroup;
                }
            }

            public static SD_MSalesOrganization ClsSD_MSalesOrganization
            {
                get
                {
                    return varClsSD_MSalesOrganization;
                }
            }

            public static SD_MShippingPoint ClsSD_MShippingPoint
            {
                get
                {
                    return varClsSD_MShippingPoint;
                }
            }

            public static SD_TContractSaleOrder ClsSD_Tcontractsaleorder
            {
                get
                {
                    return varClsSD_Tcontractsaleorder;
                }
            }
            
            public static SD_TCustomerComplaints ClsSD_TCustomerComplaints
            {
                get
                {
                    return varClsSD_TCustomerComplaints;
                }
            }

            public static SD_TDropShipReceipt ClsSD_TDropShipReceipt
            {
                get
                {
                    return varClsSD_TDropShipReceipt;
                }
            }

            public static SD_TDropshipSaleOrder ClsSD_TDropshipSaleOrder
            {
                get
                {
                    return varClsSD_TDropshipSaleOrder;
                }
            }
            
            public static SD_TCustomerInquiry ClsSD_TCustomerInquiry
            {
                get
                {
                    return varClsSD_TCustomerInquiry;
                }
            }


            public static SD_TSaleOrder ClsSD_TSaleOrder
            {
                get
                {
                    return varClsSD_TSaleOrder;
                }
            }
            
            
            public static SD_TSaleQuotation ClsSD_TSaleQuotation
            {
                get
                {
                    return varClsSD_TSaleQuotation;
                }
            }

            public static SD_TSaleReturn ClsSD_TSaleReturn
            {
                get
                {
                    return varClsSD_TSaleReturn;
                }
            }

            public static SD_MCustomer_Branch_Info ClsSD_MCustomer_Branch_Info
            {
                get
                {
                    return varClsSD_MCustomer_Branch_Info;
                }
            }

            public static SD_MCustomer_PortalInformation ClsSD_MCustomer_PortalInformation
            {
                get
                {
                    return varClsSD_MCustomer_PortalInformation;
                }
            }

            public static SD_MCustomer_CreditConfiguration ClsSD_MCustomer_CreditConfiguration
            {
                get
                {
                    return varClsSD_MCustomer_CreditConfiguration;
                }
            }

            public static SD_MSalesTerritory ClsSD_MSalesTerritory
            {
                get
                {
                    return varClsSD_MSalesTerritory;
                }
            }

            public static SD_MCustomer_SalesManMapping ClsSD_MCustomer_SalesManMapping
            {
                get
                {
                    return varClsSD_MCustomer_SalesManMapping;
                }
            }

            public static SD_MCommissionGroup ClsSD_MCommissionGroup
            {
                get
                {
                    return varClsSD_MCommissionGroup;
                }
            }

            public static SD_TSalesTarget ClsSD_TSalesTarget
            {
                get
                {
                    return varClsSD_TSalesTarget;
                }
            }

            public static SD_MSaleType ClsSD_MSaleType
            {
                get
                {
                    return varClsSD_MSaleType;
                }
            }

            
            
        #endregion

        #region Class_Initialization

            public static void Initialize_ClsSD_TPackSlip()
            {
                varClsSD_TPackSlip = new SD_TPackSlip();
            }
            
            public static void Initialize_ClsSD_MAssignCommissionGroupToSalesOrg()
            {
                varClsSD_MAssignCommissionGroupToSalesOrg = new SD_MAssignCommissionGroupToSalesOrg();
            }
 
            public static void Initialize_ClsSD_TItemLossInTransit()
            {
                varClsSD_TItemLossInTransit = new SD_TItemLossInTransit();
            }
            public static void Initialize_ClsSD_MCustomerCategory()
            {
                varClsSD_MCustomerCategory = new SD_MCustomerCategory();
            }

            public static void Initialize_ClsSD_MAssignSOToDistributionChannel()
            {
                varClsSD_MAssignSOToDistributionChannel = new SD_MAssignSOToDistributionChannel();
            }

            public static void Initialize_ClsSD_MSalesTerritory()
            {
                varClsSD_MSalesTerritory = new SD_MSalesTerritory();
            }

            public static void Initialize_ClsSD_MCustomer()
            {
                varClsSD_MCustomer = new SD_MCustomer();
            }

            public static void Initialize_ClsSD_MCustomerOpeningBalanceDocument()
            {
                varClsSD_MCustomerOpeningBalanceDocument = new SD_MCustomerOpeningBalanceDocument();
            }
            
            
            public static void Initialize_ClsSD_MCustomerItemInformation()
            {
                varClsSD_MCustomerItemInformation = new SD_MCustomerItemInformation();
            }

            public static void Initialize_MDistributionChannel()
            {
                varClsSD_MDistributionChannel = new SD_MDistributionChannel();
            }

            public static void Initialize_ClsSD_MDivision()
            {
                varClsSD_MDivision = new SD_MDivision();
            }
            
            public static void Initialize_SD_MPriceList()
            {
                varClsSD_MPriceList = new SD_MPriceList();
            }

            public static void Initialize_ClsSD_MVolumeRebateGroup()
            {
                varClsSD_MVolumeRebateGroup = new SD_MVolumeRebateGroup();
            }

            public static void Initialize_MSalearea()
            {
                varClsSD_MSaleArea = new SD_MSaleArea();
            }
            public static void Initialize_ClsSD_MCustomerGroup()
            {
                varClsSD_MCustomerGroup = new SD_MCustomerGroup();
            }

            public static void Initialize_ClsSD_MCustomer_AccountingInformation()
            {
                varClsSD_MCustomer_AccountingInformation = new SD_MCustomer_AccountInformation();
            }


            public static void Initialize_SD_MSalesOrganization()
            {
                varClsSD_MSalesOrganization = new SD_MSalesOrganization();
            }
            
            public static void Initialize_MShippingPoint()
            {
                varClsSD_MShippingPoint = new SD_MShippingPoint();
            }

            public static void Initialize_SD_Tcontractsaleorder()
            {
                varClsSD_Tcontractsaleorder = new SD_TContractSaleOrder();
            }
            
            public static void Initialize_ClsSD_TCustomerComplaints()
            {
                varClsSD_TCustomerComplaints = new SD_TCustomerComplaints();
            }

            public static void Initialize_ClsSD_TDropShipReceipt()
            {
                varClsSD_TDropShipReceipt = new SD_TDropShipReceipt();
            }
            
            public static void Initialize_SD_TDropshipSaleOrder()
            {
                varClsSD_TDropshipSaleOrder = new SD_TDropshipSaleOrder();
            }
            

            public static void Initialize_ClsSD_TCustomerInquiry()
            {
                varClsSD_TCustomerInquiry = new SD_TCustomerInquiry();
            }

            public static void Initialize_ClsSD_TSaleOrder()
            {
                varClsSD_TSaleOrder = new SD_TSaleOrder();
            }
            
            public static void Initialize_SD_TSaleQuotation()
            {
                varClsSD_TSaleQuotation = new SD_TSaleQuotation();
            }

            public static void Initialize_ClsSD_TSaleReturn()
            {
                varClsSD_TSaleReturn = new SD_TSaleReturn();
            }

            public static void Initialize_ClsSD_MCustomer_Branch_Info()
            {
                varClsSD_MCustomer_Branch_Info = new SD_MCustomer_Branch_Info();
            }

            public static void Initialize_ClsSD_MCustomer_SalesOrganization_Mapping()
            {
                varClsSD_MCustomer_SalesOrganization_Mapping = new SD_MCustomer_SalesOrganization_Mapping();
            }

            public static void Initialize_ClsSD_MCustomer_PortalInformation()
            {
                varClsSD_MCustomer_PortalInformation = new SD_MCustomer_PortalInformation();
            }

            public static void Initialize_ClsSD_MCustomer_CreditConfiguration()
            {
                varClsSD_MCustomer_CreditConfiguration = new SD_MCustomer_CreditConfiguration();
            }

            public static void Initialize_ClsSD_MCustomer_SalesManMapping()
            {
                varClsSD_MCustomer_SalesManMapping = new SD_MCustomer_SalesManMapping();
            }

            public static void Initialize_ClsSD_MCommissionGroup()
            {
                varClsSD_MCommissionGroup = new SD_MCommissionGroup();
            }

            public static void Initialize_ClsSD_TSalesTarget()
            {
                varClsSD_TSalesTarget = new SD_TSalesTarget();
            }

            public static void Initialize_ClsSD_MSaleType()
            {
                varClsSD_MSaleType = new SD_MSaleType();
            }

            
            
        #endregion

    }
}
