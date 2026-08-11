using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;


namespace BL_ProductionPlanning
{
    public class ProductionPlanning
    {


        #region Property_Variable_Declaration

        private static PP_TQuality_Assurance varClsPP_TQualityAssurance;
        private static PP_TJobReceivedForProcessing varClsPP_TJobReceivedForProcessing;
        private static PP_TJobIssueForProcessing varClsPP_TJobIssueForProcessing;
        private static PP_MCustomer_AccountInformation varClsPP_MCustomer_AccountInformation;
        private static PP_MSupplier_AccountInformation varClsPP_MSupplier_AccountInformation;
        private static PP_TComments varClsPP_TComments;
        private static PP_TJobDelivery varClsPP_TJobDelivery;
        private static PP_TCaseEntry_Completed varClsPP_TCaseEntry_Com;
        private static PP_TJobDispatch varClsPP_TJobDispatch;
        private static PP_Articulator varClsPP_Articulator;
        private static PP_MFeedback varClsPP_MFeedback;
        private static PP_MShade varClsPP_MShade;
        private static PP_MProductCategory varClsPP_MProductCategory;
        private static PP_MDepartment varClsPP_MDeparment;
        private static PP_MThirdPartyLab varClsPP_MThirdPartyLab;
        private static PP_MDeliveryZone varClsPP_MDeliveryZone;
        private static PP_MSalesZone varClsPP_MSalesZone;
        private static PP_MCustomer_Tax varClsPP_MCustomer_Tax;
        private static PP_TJobEntry_Preference varClsPP_TJobEntry_Preference;
        //================================================================
        private static PP_MCustomer_AllowWeight_AWMapping varClsPP_MCustomer_AllowWeight_AWMapping;
        //=========================================================
        private static PP_MTax varClsPP_MTax;
        private static PP_MCustomerGroup varClsPP_MCustomerGroup;
        private static PP_MAlloy varClsPP_MAlloy;
        private static PP_MSendMessage varClsPP_MSendMessage;
        private static PP_MCustomerStatementNote varClsPP_MCustomerStatementNote;
        private static PP_MMaterial varClsPP_MMaterial;
        private static PP_MProcess varClsPP_MProcess;
        private static PP_MJobStage varClsPP_MJobStage;
        private static PP_MShadeGuide varClsPP_MShadeGuide;
        private static PP_MCustomer varClsPP_MCustomer;
        private static PP_MCustomerContactProfile varClsPP_MCustomerContactProfile;
        private static PP_MProspect varClsPP_MProspect;
        private static PP_MDayWiseColorCoding varClsPP_MDayWiseColorCoding;
        private static PP_MProduct varClsPP_MProduct;
        private static PP_MTeethNumberingSystem varClsPP_MTeethNumberingSystem;
        private static PP_MGroupTCD varClsPP_MGroupTCD;
        private static PP_MPayTerm varClsPP_MPayTerm;
        private static PP_MPriceList varClsPP_MPriceList;
        private static PP_MEmployee varClsPP_MEmployee;
        private static PP_MEmployee_Attendance varClsPP_MEmployee_Attendance;
        private static PP_MProductGroup varClsPP_MProductGroup;
      

        private static PP_MProductBrand varClsPP_MProductBrand;
        private static PP_MEvents varClsPP_MEvents;
        private static PP_MReason varClsPP_MReason;
        private static PP_MJobDesign varClsPP_MJobDesign;
        private static PP_MProcessPlan varClsPP_MProcessPlan;
        private static PP_MSystemConfiguration_OU varClsPP_MSystemConfiguration_OU;
        private static PP_MPurchaseType varClsPP_MPurchaseType;
        private static PP_TSetNumberingSystem varClsPP_TSetNumberingSystem;
        private static PP_TMiscellaneousPurchase varClsPP_TMiscellaneousPurchase;
        private static PP_TJobIn varClsPP_TJobIn;
        private static PP_TJobOut varClsPP_TJobOut;
        private static PP_TJobProcess varClsPP_TJobProcess;
        private static PP_TJobEntry varClsPP_TJobEntry;
        private static PP_MCustomerTerritory varClsPP_MCustomerTerritory;
        private static PP_MCustomerArea varClsPP_MCustomerArea;
        private static PP_MQualityCode varClsPP_MQualityCode;
        private static PP_TAlloyRate varClsPP_TAlloyRate;
        private static PP_MCustomerCredit varClsPP_MCustomerCredit;
        private static PP_TCustomerInvoice varClsPP_TCustomerInvoice;
        private static PP_TCustomerInvoice_ClientService varClsPP_TCustomerInvoice_ClientService;

        private static PP_TMaterial_OpeningInformation varClsPP_TMaterial_OpeningInformation;
        private static PP_MSupplier varClsPP_MSupplier;
        private static PP_MEmployee_FAMI_SPDate varClsPP_MEmployee_FAMI_SPDate;
        private static PP_MEmployee_ID_Lang varClsPP_MEmployee_ID_Lang;
        private static PP_MEmployee_Qual_Exp_Training varClsPP_MEmployee_Qual_Exp_Training;
        private static PP_MCustomer_PortalInformation varClsPP_MCustomer_PortalInformation;
        private static PP_MSupplier_PortalInformation varClsPP_MSupplier_PortalInformation;
        private static PP_MScanDocumentSetting varClsPP_MScanDocumentSetting;
        private static PP_MSearchScanDocumentDetail varClsPP_MSearchScanDocumentDetail;
        private static PP_TCustomerReferenceMapping varClsPP_TCustomerReferenceMapping;
        private static PP_MCourier varClsPP_MCourier;
        private static PP_MCreditProfile varClsPP_MCreditProfile;
        private static PP_TJobInquiry varClsPP_TJobInquiry;
        private static PP_MUploadScanDocument varClsPP_MUploadScanDocument;
        private static PP_MSupplier_Branch_Info varClsPP_MSupplier_Branch_Info;
        private static PP_MProspect_Branch_Info varClsPP_MProspect_Branch_Info;
        private static PP_MCustomer_Branch_Info varClsPP_MCustomer_Branch_Info;
        private static PP_TJobEntryProgressdetail varClsPP_TJobEntryProgressdetail;
        private static PP_TJobEntryJobInOutMovement varClsPP_TJobEntryJobInOutMovement;
        private static PP_MCustomer_JobPreference varClsPP_MCustomer_JobPreference;
        private static PP_Common_ImageDetail varClsPP_Common_ImageDetail;
        private static PP_TReceivingRowJob varClsPP_TReceivingRowJob;
        private static PP_MCustomer_ParentBranchMapping varClsPP_MCustomer_ParentBranchMapping;
        private static PP_MDownloadInformation varClsPP_MDownloadInformation;
        private static PP_MChangePassword varClsPP_MChangePassword;
        private static PP_TStageConfiguration varClsPP_TStageConfiguration;
        private static PP_MCustomerRequestType varClsPP_MCustomerRequestType;
        private static PP_TReceiveFinishedJob varClsPP_TReceiveFinishedJob;
        private static PP_Common_Reports varClsPP_Common_Reports;
        private static PP_TOpeningBalanceDocument varClsPP_TOpeningBalanceDocument;
        private static PP_MDownload varClsPP_MDownload;
        private static PP_TProductRate varClsPP_TProductRate;
        private static PP_TBulkDelivery varClsPP_TBulkDelivery;
        private static PP_TBulkInvoice varClsPP_TPP_TBulkInvoice;
        private static PP_MCustomerPortal_Branch varclsCustomerPortal_Branch;
        private static PP_TCreateInvoice varclsCreateInvoice;
        private static PP_TGenerateBarcodeForImpression varclsGenerateBarcodeForImpression;
        private static PP_MCustomer_Coupon varclsGenerateCouponForCustomer;
        private static HR_MShift varClsHR_MShift;
        private static HR_MLocation varClsHR_MLocation;
        private static PP_TCreditCases varClsPP_TCreditCases;
        private static PP_MShipmentRateSheet varClsPP_MShipmentRateSheet;
        private static PP_TCourierRegister varClsPP_TCourierRegister;
        private static PP_TCheckSMSEmailStatus varClspp_TCheckSMSEmailStatus;
        private static PP_MSaleType varClsPP_MSaleType;
        private static PP_TSupply varClsPP_TSupply;
        private static PP_TScanRx varClsPP_TScanRx;
        private static PP_MCustomer_AddAdditionalInformation varClsPP_MCustomer_AddAdditionalInformation;
        private static PP_MMaterialUsedproject varClsPP_MMaterialUsedproject;
        private static PP_CustomerAnalysis_New_Attempts varClsPP_CustomerAnalysis_New_Attempts;
        private static PP_CustomerFeedback_Portal varClsPP_CustomerFeedback_Portal;
        private static PP_LabguruRequirements varClspp_LabguruRequirements;
        private static PP_TPickUp varClsPP_TPickUp;
        private static PP_MCity varClspp_MCity;
        private static PP_MStation varClspp_MStation;
        private static PP_TerritoryCity_Mapping varClspp_TerritoryCity_Mapping;
        private static PP_TWarrantyCard_Configuration varClspp_WarrantyCard_Configuration;
        private static PP_MEmployeeGroup varClspp_MEmployeeGroup;
        private static PP_TApplyCoupons varClsPP_TApplyCoupons;
        private static PP_Product_Details varClspp_Product_Details;
        private static PP_Product_ItemMapping varClspp_Product_Item_mapping;
        private static PP_PriceList_AddAdditionalInformation varClsPP_PriceList_AddAdditionalInformation;//AdDed bY vIvEk
        private static PP_TDataArchive varClsPP_TDataArchive;
        private static PP_TSupplierWarrantyInformation varClsPP_TSupplierWarrantyInformation;//Srinivas
        private static PP_MPriceListCategory varClsPP_MPriceListCategory;
        private static pg_pp_MProduct_PricelstCategroy_Mapping varClsPP_MProduct_PricelstCategroy_Mapping;
        private static PP_MProcessTargetUnits varClspp_MProcessTargetUnits;
        private static PP_MSaleTypeGroup varClsPP_MSaleTypeGroup;
        private static PP_MProductType varClsPP_MProductType;
        private static Chat_MTag varClsChat_MTag;
        private static PP_TInternalRedo varClsPP_TInternalRedo;

        #endregion

        #region Property_Declaration

        public static PP_TCourierRegister ClsPP_TCourierRegister
        {
            get
            {
                return varClsPP_TCourierRegister;
            }
        }


        public static PP_TCheckSMSEmailStatus Clspp_TCheckSMSEmailStatus
        {
            get
            {
                return varClspp_TCheckSMSEmailStatus;
            }
        }
        public static PP_MSaleType ClsPP_MSaleType
        {
            get
            {
                return varClsPP_MSaleType;
            }
        }

        public static PP_MMaterialUsedproject ClsPP_MMaterialUsedproject
        {
            get
            {
                return varClsPP_MMaterialUsedproject;
            }
        }

        public static PP_MShipmentRateSheet ClsPP_MShipmentRateSheet
        {
            get
            {
                return varClsPP_MShipmentRateSheet;
            }
        }

        public static PP_TCreditCases ClsPP_TCreditCases
        {
            get
            {
                return varClsPP_TCreditCases;
            }
        }

        public static HR_MLocation ClsHR_MLocation
        {
            get
            {
                return varClsHR_MLocation;
            }
        }
        public static HR_MShift ClsHR_MShift
        {
            get
            {
                return varClsHR_MShift;
            }
        }
        public static PP_TGenerateBarcodeForImpression ClsPP_TGenerateBarcodeForImpression
        {
            get
            {
                return varclsGenerateBarcodeForImpression;
            }
        }

        public static PP_MCustomer_Coupon ClsPP_GenerateCouponForCustomer
        {
            get
            {
                return varclsGenerateCouponForCustomer;
            }
        }

        public static PP_TCreateInvoice ClsPP_TCreateInvoice
        {
            get
            {
                return varclsCreateInvoice;
            }
        }

        public static PP_MCustomerPortal_Branch ClsPP_MCustomerPortal_Branch
        {
            get
            {
                return varclsCustomerPortal_Branch;
            }
        }
        public static PP_TQuality_Assurance ClsPP_TQualityAssurance
        {
            get
            {
                return varClsPP_TQualityAssurance;
            }
        }
        public static PP_TReceiveFinishedJob ClsPP_TReceiveFinishedJob
        {
            get
            {
                return varClsPP_TReceiveFinishedJob;
            }
        }

        public static PP_TJobIssueForProcessing ClsPP_TJobIssueForProcessing
        {
            get
            {
                return varClsPP_TJobIssueForProcessing;
            }
        }

        public static PP_MCustomer_AccountInformation ClsPP_MCustomer_AccountInformation
        {
            get
            {
                return varClsPP_MCustomer_AccountInformation;
            }
        }

        public static PP_MSupplier_AccountInformation ClsPP_MSupplier_AccountInformation
        {
            get
            {
                return varClsPP_MSupplier_AccountInformation;
            }
        }


        public static PP_TJobReceivedForProcessing ClsPP_TJobReceivedForProcessing
        {
            get
            {
                return varClsPP_TJobReceivedForProcessing;
            }
        }

        public static PP_TStageConfiguration ClsPP_TStageConfiguration
        {
            get
            {
                return varClsPP_TStageConfiguration;
            }
        }


        public static PP_MCustomer_Branch_Info ClsPP_MCustomer_Branch_Info
        {
            get
            {
                return varClsPP_MCustomer_Branch_Info;
            }
        }

        public static PP_MProspect_Branch_Info ClsPP_MProspect_Branch_Info
        {
            get
            {
                return varClsPP_MProspect_Branch_Info;
            }
        }

        public static PP_MSupplier_Branch_Info ClsPP_MSupplier_Branch_Info
        {
            get
            {
                return varClsPP_MSupplier_Branch_Info;
            }
        }


        public static PP_TComments ClsPP_TComments
        {
            get
            {
                return varClsPP_TComments;
            }
        }

        public static PP_TJobDelivery ClsPP_TJobDelivery
        {
            get
            {
                return varClsPP_TJobDelivery;
            }
        }

        public static PP_TCaseEntry_Completed ClsPP_TCaseEntry_Com
        {
            get
            {
                return varClsPP_TCaseEntry_Com;
            }
        }
        public static PP_TJobDispatch ClsPP_TJobDispatch
        {
            get
            {
                return varClsPP_TJobDispatch;
            }
        }

        public static PP_Articulator ClsPP_Articulator
        {
            get
            {
                return varClsPP_Articulator;
            }
        }

        public static PP_MFeedback ClsPP_MFeedback
        {
            get
            {
                return varClsPP_MFeedback;
            }
        }

        public static PP_TJobEntry ClsPP_TJobEntry
        {
            get
            {
                return varClsPP_TJobEntry;
            }
        }

        public static PP_TJobProcess ClsPP_TJobProcess
        {
            get
            {
                return varClsPP_TJobProcess;
            }
        }

        public static PP_TJobIn ClsPP_TJobIn
        {
            get
            {
                return varClsPP_TJobIn;
            }
        }

        public static PP_TJobOut ClsPP_TJobOut
        {
            get
            {
                return varClsPP_TJobOut;
            }
        }

        public static PP_TMiscellaneousPurchase ClsPP_TMiscellaneousPurchase
        {
            get
            {
                return varClsPP_TMiscellaneousPurchase;
            }
        }

        public static PP_MPurchaseType ClsPP_MPurchaseType
        {
            get
            {
                return varClsPP_MPurchaseType;
            }
        }

        public static PP_TSetNumberingSystem ClsPP_TSetNumberingSystem
        {
            get
            {
                return varClsPP_TSetNumberingSystem;
            }
        }

        public static PP_MShade ClsPP_MShade
        {
            get
            {
                return varClsPP_MShade;
            }
        }
        public static PP_MProductCategory ClsPP_MProductCategory
        {
            get
            {
                return varClsPP_MProductCategory;
            }
        }

        public static PP_MDepartment ClsPP_MDepartment
        {
            get
            {
                return varClsPP_MDeparment;
            }
        }

        public static PP_MThirdPartyLab ClsPP_MThirdPartyLab
        {
            get
            {
                return varClsPP_MThirdPartyLab;
            }
        }

        public static PP_MDeliveryZone ClsPP_MDeliveryZone
        {
            get
            {
                return varClsPP_MDeliveryZone;
            }
        }
        //rupesh
        public static PP_MSalesZone ClsPP_MSalesZone
        {
            get
            {
                return varClsPP_MSalesZone;
            }
        }
        public static PP_MCustomer_Tax ClsPP_MCustomer_Tax
        {
            get
            {
                return varClsPP_MCustomer_Tax;
            }
        }
        public static PP_TJobEntry_Preference ClsPP_TJobEntry_Preference
        {
            get
            {
                return varClsPP_TJobEntry_Preference;
            }
        }

        //vishal

        public static PP_MCustomer_AllowWeight_AWMapping ClsPP_MCustomer_AllowWeight_AWMapping
        {
            get
            {
                return varClsPP_MCustomer_AllowWeight_AWMapping;
            }
        }

        //Vishal

        public static PP_MTax ClsPP_MTax
        {
            get
            {
                return varClsPP_MTax;
            }
        }

        public static PP_MCustomerGroup ClsPP_MCustomerGroup
        {
            get
            {
                return varClsPP_MCustomerGroup;
            }
        }

        public static PP_MAlloy ClsPP_MAlloy
        {
            get
            {
                return varClsPP_MAlloy;
            }
        }

        public static PP_MSendMessage ClsPP_MSendMessage
        {
            get
            {
                return varClsPP_MSendMessage;
            }
        }

        public static PP_MCustomerStatementNote ClsPP_MCustomerStatementNote
        {
            get
            {
                return varClsPP_MCustomerStatementNote;
            }
        }
        public static PP_MMaterial ClsPP_MMaterial
        {
            get
            {
                return varClsPP_MMaterial;
            }
        }

        public static PP_MProcess ClsPP_MProcess
        {
            get
            {
                return varClsPP_MProcess;
            }
        }

        public static PP_MJobStage ClsPP_MJobStage
        {
            get
            {
                return varClsPP_MJobStage;
            }
        }

        public static PP_MShadeGuide ClsPP_MShadeGuide
        {
            get
            {
                return varClsPP_MShadeGuide;
            }
        }

        public static PP_MCustomer ClsPP_MCustomer
        {
            get
            {
                return varClsPP_MCustomer;
            }
        }

        public static PP_MCustomerContactProfile ClsPP_MCustomerContactProfile
        {
            get
            {
                return varClsPP_MCustomerContactProfile;
            }
        }

        public static PP_MProspect ClsPP_MProspect
        {
            get
            {
                return varClsPP_MProspect;
            }
        }

        public static PP_MDayWiseColorCoding ClsPP_MDayWiseColorCoding
        {
            get
            {
                return varClsPP_MDayWiseColorCoding;
            }
        }

        public static PP_MProduct ClsPP_MProduct
        {
            get
            {
                return varClsPP_MProduct;
            }
        }

        public static PP_MTeethNumberingSystem ClsPP_MTeethNumberingSystem
        {
            get
            {
                return varClsPP_MTeethNumberingSystem;
            }
        }

        public static PP_MGroupTCD ClsPP_MGroupTCD
        {
            get
            {
                return varClsPP_MGroupTCD;
            }
        }

        public static PP_MPayTerm ClsPP_MPayTerm
        {
            get
            {
                return varClsPP_MPayTerm;
            }
        }

        public static PP_MPriceList ClsPP_MPriceList
        {
            get
            {
                return varClsPP_MPriceList;
            }
        }

        public static PP_MEmployee ClsPP_MEmployee
        {
            get
            {
                return varClsPP_MEmployee;
            }
        }

        public static PP_MEmployee_Attendance ClsPP_MEmployee_Attendance
        {
            get
            {
                return varClsPP_MEmployee_Attendance;
            }
        }

        public static PP_MProductGroup ClsPP_MProductGroup
        {
            get
            {
                return varClsPP_MProductGroup;
            }
        }

      



        public static PP_MProductType ClsPP_MProductType
        {
            get
            {
                return varClsPP_MProductType;
            }
        }


        public static Chat_MTag ClsChat_MTag 
        {
            get
            {
                return varClsChat_MTag;
            }
        }

        public static PP_MProductBrand ClsPP_MProductBrand
        {
            get
            {
                return varClsPP_MProductBrand;
            }
        }

        public static PP_MEvents ClsPP_MEvents
        {
            get
            {
                return varClsPP_MEvents;
            }
        }

        public static PP_MReason ClsPP_MReason
        {
            get
            {
                return varClsPP_MReason;
            }
        }

        public static PP_MJobDesign ClsPP_MJobDesign
        {
            get
            {
                return varClsPP_MJobDesign;
            }
        }

        public static PP_MPriceListCategory ClsPP_MPriceListCategory
        {
            get
            {
                return varClsPP_MPriceListCategory;
            }
        }

        public static pg_pp_MProduct_PricelstCategroy_Mapping ClsPP_MProduct_PricelstCategroy_Mapping
        {
            get
            {
                return varClsPP_MProduct_PricelstCategroy_Mapping;
            }
        }


        public static PP_MProcessPlan ClsPP_MProcessPlan
        {
            get
            {
                return varClsPP_MProcessPlan;
            }
        }

        public static PP_MSystemConfiguration_OU ClsPP_MSystemConfiguration_OU
        {
            get
            {
                return varClsPP_MSystemConfiguration_OU;
            }
        }

        public static PP_MCustomerTerritory ClsPP_MCustomerTerritory
        {
            get
            {
                return varClsPP_MCustomerTerritory;
            }
        }

        public static PP_MCustomerArea ClsPP_MCustomerArea
        {
            get
            {
                return varClsPP_MCustomerArea;
            }
        }

        public static PP_MQualityCode ClsPP_MQualityCode
        {
            get
            {
                return varClsPP_MQualityCode;
            }
        }

        public static PP_TAlloyRate ClsPP_TAlloyRate
        {
            get
            {
                return varClsPP_TAlloyRate;
            }
        }

        public static PP_MCustomerCredit ClsPP_MCustomerCredit
        {
            get
            {
                return varClsPP_MCustomerCredit;
            }
        }
        public static PP_TCustomerInvoice ClsPP_TCustomerInvoice
        {
            get
            {
                return varClsPP_TCustomerInvoice;
            }
        }
        public static PP_TCustomerInvoice_ClientService ClsPP_TCustomerInvoice_ClientService
        {
            get
            {
                return varClsPP_TCustomerInvoice_ClientService;
            }
        }

        public static PP_TMaterial_OpeningInformation ClsPP_TMaterial_OpeningInformation
        {
            get
            {
                return varClsPP_TMaterial_OpeningInformation;
            }
        }

        public static PP_MSupplier ClsPP_MSupplier
        {
            get
            {
                return varClsPP_MSupplier;
            }
        }

        public static PP_MEmployee_FAMI_SPDate ClsPP_MEmployee_FAMI_SPDate
        {
            get
            {
                return varClsPP_MEmployee_FAMI_SPDate;
            }
        }

        public static PP_MEmployee_ID_Lang ClsPP_MEmployee_ID_Lang
        {
            get
            {
                return varClsPP_MEmployee_ID_Lang;
            }
        }

        public static PP_MEmployee_Qual_Exp_Training ClsPP_MEmployee_Qual_Exp_Training
        {
            get
            {
                return varClsPP_MEmployee_Qual_Exp_Training;
            }
        }
        public static PP_MCustomer_PortalInformation ClsPP_MCustomer_PortalInformation
        {
            get
            {
                return varClsPP_MCustomer_PortalInformation;
            }
        }

        public static PP_MSupplier_PortalInformation ClsPP_MSupplier_PortalInformation
        {
            get
            {
                return varClsPP_MSupplier_PortalInformation;
            }
        }

        public static PP_MScanDocumentSetting ClsPP_MScanDocumentSetting
        {
            get
            {
                return varClsPP_MScanDocumentSetting;

            }
        }

        public static PP_MSearchScanDocumentDetail ClsPP_MSearchScanDocumentDetail
        {
            get
            {
                return varClsPP_MSearchScanDocumentDetail;

            }
        }


        public static PP_TCustomerReferenceMapping ClsPP_TCustomerReferenceMapping
        {
            get
            {
                return varClsPP_TCustomerReferenceMapping;

            }
        }

        public static PP_MCourier ClsPP_MCourier
        {
            get
            {
                return varClsPP_MCourier;

            }
        }

        public static PP_MCreditProfile ClsPP_MCreditProfile
        {
            get
            {
                return varClsPP_MCreditProfile;

            }
        }

        public static PP_TJobInquiry ClsPP_TJobInquiry
        {
            get
            {
                return varClsPP_TJobInquiry;

            }
        }
       
        public static PP_MUploadScanDocument ClsPP_MUploadScanDocument
        {
            get
            {
                return varClsPP_MUploadScanDocument;

            }
        }

        public static PP_TJobEntryProgressdetail ClsPP_TJobEntryProgressdetail
        {
            get
            {
                return varClsPP_TJobEntryProgressdetail;
            }
        }

        public static PP_TJobEntryJobInOutMovement ClsPP_TJobEntryJobInOutMovement
        {
            get
            {
                return varClsPP_TJobEntryJobInOutMovement;
            }
        }


        public static PP_MCustomer_JobPreference ClsPP_MCustomer_JobPreference
        {
            get
            {
                return varClsPP_MCustomer_JobPreference;

            }
        }

        public static PP_Common_ImageDetail ClsPP_Common_ImageDetail
        {
            get
            {
                return varClsPP_Common_ImageDetail;

            }
        }

        public static PP_TReceivingRowJob ClsPP_TReceivingRowJob
        {
            get
            {
                return varClsPP_TReceivingRowJob;

            }
        }
        public static PP_MCustomer_ParentBranchMapping ClsPP_MCustomer_ParentBranchMapping
        {
            get
            {
                return varClsPP_MCustomer_ParentBranchMapping;
            }
        }

        public static PP_MDownloadInformation ClsPP_MDownloadInformation
        {
            get
            {
                return varClsPP_MDownloadInformation;
            }
        }

        public static PP_MChangePassword ClsPP_MChangePassword
        {
            get
            {
                return varClsPP_MChangePassword;
            }
        }

        public static PP_MCustomerRequestType ClsPP_MCustomerRequestType
        {
            get
            {
                return varClsPP_MCustomerRequestType;
            }
        }

        public static PP_Common_Reports ClsPP_Common_Reports
        {
            get
            {
                return varClsPP_Common_Reports;
            }
        }

        public static PP_TOpeningBalanceDocument ClsPP_TOpeningBalanceDocument
        {
            get
            {
                return varClsPP_TOpeningBalanceDocument;
            }
        }

        public static PP_MDownload ClsPP_MDownload
        {
            get
            {
                return varClsPP_MDownload;
            }
        }

        public static PP_TProductRate ClsPP_TProductRate
        {
            get
            {
                return varClsPP_TProductRate;
            }
        }

        public static PP_TBulkDelivery ClsPP_TBulkDelivery
        {
            get
            {
                return varClsPP_TBulkDelivery;
            }
        }

        public static PP_TBulkInvoice ClsPP_TBulkInvoice
        {
            get
            {
                return varClsPP_TPP_TBulkInvoice;
            }
        }

        public static PP_TSupply ClsPP_TSupply
        {
            get
            {
                return varClsPP_TSupply;
            }
        }

        public static PP_TScanRx ClsPP_TScanRx
        {
            get
            {
                return varClsPP_TScanRx;
            }
        }

        public static PP_MCustomer_AddAdditionalInformation ClsPP_MCustomer_AddAdditionalInformation
        {
            get
            {
                return varClsPP_MCustomer_AddAdditionalInformation;
            }
        }


        public static PP_CustomerAnalysis_New_Attempts ClsPP_CustomerAnalysis_New_Attempts
        {
            get
            {
                return varClsPP_CustomerAnalysis_New_Attempts;
            }
        }

        public static PP_CustomerFeedback_Portal ClsPP_CustomerFeedback_Portal
        {
            get
            {
                return varClsPP_CustomerFeedback_Portal;
            }
        }

        //Vishal
        public static PP_LabguruRequirements ClsPP_LabguruRequirements
        {
            get
            {
                return varClspp_LabguruRequirements;
            }
        }
        //Vishal
        public static PP_TPickUp ClsPP_TPickUp
        {
            get
            {
                return varClsPP_TPickUp;
            }
        }

        public static PP_MCity ClsPP_MCity
        {
            get
            {
                return varClspp_MCity;
            }
        }

        public static PP_MStation ClsPP_MStation
        {
            get
            {
                return varClspp_MStation;
            }
        }

        public static PP_TerritoryCity_Mapping ClsPP_TerritoryCity_Mapping
        {
            get
            {
                return varClspp_TerritoryCity_Mapping;
            }
        }

        public static PP_TWarrantyCard_Configuration Clspp_WarrantyCard_Configuration
        {
            get
            {
                return varClspp_WarrantyCard_Configuration;
            }
        }

        public static PP_MEmployeeGroup Clspp_MEmployeeGroup
        {
            get
            {
                return varClspp_MEmployeeGroup;
            }
        }

        public static PP_TApplyCoupons ClsPP_TApplyCoupons
        {
            get
            {
                return varClsPP_TApplyCoupons;
            }
        }

        public static PP_Product_Details Clspp_Product_Details
        {
            get
            {
                return varClspp_Product_Details;
            }
        }

        public static PP_Product_ItemMapping Clspp_Product_Item_mapping
        {
            get
            {
                return varClspp_Product_Item_mapping;
            }
        }
        //AdDed bY vIvEk
        public static PP_PriceList_AddAdditionalInformation ClsPP_PriceList_AddAdditionalInformation
        {
            get
            {
                return varClsPP_PriceList_AddAdditionalInformation;
            }
        }
        //Start...Added by Srinivas
        public static PP_TDataArchive ClsPP_TDataArchive
        {
            get
            {
                return varClsPP_TDataArchive;
            }
        }

        public static PP_TSupplierWarrantyInformation ClsPP_TSupplierWarrantyInformation
        {
            get
            {
                return varClsPP_TSupplierWarrantyInformation;
            }
        }
        //End...Added by Srinivas


        public static PP_MProcessTargetUnits ClsPP_MProcessTargetUnits
        {
            get
            {
                return varClspp_MProcessTargetUnits;
            }
        }
        public static PP_MSaleTypeGroup ClsPP_MSaleTypeGroup
        {
            get
            {
                return varClsPP_MSaleTypeGroup;
            }
        }

        public static PP_TInternalRedo ClsPP_TInternalRedo
        {
            get
            {
                return varClsPP_TInternalRedo;
            }
        }

        #endregion

        #region Class_Initialization

        public static void Initialize_ClsPP_TCourierRegister()
        {
            varClsPP_TCourierRegister = new PP_TCourierRegister();
        }
        //Sudhir
        public static void Initialize_Clspp_TCheckSMSEmailStatus()
        {
            varClspp_TCheckSMSEmailStatus = new PP_TCheckSMSEmailStatus();
        }
        public static void Initialize_ClsPP_MSaleType()
        {
            varClsPP_MSaleType = new PP_MSaleType();
        }
        public static void Initialize_ClsPP_MMaterialUsedproject()
        {
            varClsPP_MMaterialUsedproject = new PP_MMaterialUsedproject();
        }
        

        //Sudhir        
        public static void Initialize_ClsPP_MShipmentRateSheet()
        {
            varClsPP_MShipmentRateSheet = new PP_MShipmentRateSheet();
        }

        public static void Initialize_ClsPP_TCreditCases()
        {
            varClsPP_TCreditCases = new PP_TCreditCases();
        }

        public static void Initialize_ClsHR_MLocation()
        {
            varClsHR_MLocation = new HR_MLocation();
        }

        public static void Initialize_ClsHR_MShift()
        {
            varClsHR_MShift = new HR_MShift();
        }
        public static void Initialize_ClsPP_TGenerateBarcodeForImpression()
        {
            varclsGenerateBarcodeForImpression = new PP_TGenerateBarcodeForImpression();
        }
        public static void Initialize_ClsPP_GenerateCouponForCustomer()
        {
            varclsGenerateCouponForCustomer = new PP_MCustomer_Coupon();
        }
        public static void Initialize_ClsPP_TCreateInvoice()
        {
            varclsCreateInvoice = new PP_TCreateInvoice();
        }

        public static void Initialize_ClsPP_MCustomerPortal_Branch()
        {
            varclsCustomerPortal_Branch = new PP_MCustomerPortal_Branch();
        }
        public static void Initialize_ClsPP_TQualityAssurance()
        {
            varClsPP_TQualityAssurance = new PP_TQuality_Assurance();
        }

        public static void Initialize_ClsPP_TReceiveFinishedJob()
        {
            varClsPP_TReceiveFinishedJob = new PP_TReceiveFinishedJob();
        }

        public static void Initialize_ClsPP_TStageConfiguration()
        {
            varClsPP_TStageConfiguration = new PP_TStageConfiguration();
        }

        public static void Initialize_ClsPP_MCustomer_Branch_Info()
        {
            varClsPP_MCustomer_Branch_Info = new PP_MCustomer_Branch_Info();
        }

        public static void Initialize_ClsPP_MProspect_Branch_Info()
        {
            varClsPP_MProspect_Branch_Info = new PP_MProspect_Branch_Info();
        }

        public static void Initialize_ClsPP_MSupplier_Branch_Info()
        {
            varClsPP_MSupplier_Branch_Info = new PP_MSupplier_Branch_Info();
        }


        public static void Initialize_ClsPP_TJobEntry()
        {
            varClsPP_TJobEntry = new PP_TJobEntry();
        }

        public static void Initialize_ClsPP_TMiscellaneousPurchase()
        {
            varClsPP_TMiscellaneousPurchase = new PP_TMiscellaneousPurchase();
        }

        public static void Initialize_ClsPP_MPurchaseType()
        {
            varClsPP_MPurchaseType = new PP_MPurchaseType();
        }

        public static void Initialize_ClsPP_TSetNumberingSystem()
        {
            varClsPP_TSetNumberingSystem = new PP_TSetNumberingSystem();
        }

        public static void Initialize_ClsPP_MShade()
        {
            varClsPP_MShade = new PP_MShade();
        }
        public static void Initialize_ClsPP_MProductCategory()
        {
            varClsPP_MProductCategory = new PP_MProductCategory();
        }

        public static void Initialize_ClsPP_MDepartment()
        {
            varClsPP_MDeparment = new PP_MDepartment();
        }

        public static void Initialize_ClsPP_MThirdPartyLab()
        {
            varClsPP_MThirdPartyLab = new PP_MThirdPartyLab();
        }

        public static void Initialize_ClsPP_MDeliveryZone()
        {
            varClsPP_MDeliveryZone = new PP_MDeliveryZone();
        }

        public static void Initialize_ClsPP_MSalesZone()
        {
            varClsPP_MSalesZone = new PP_MSalesZone();
        }
       
        public static void Initialize_ClsPP_MCustomer_Tax()
        {
            varClsPP_MCustomer_Tax = new PP_MCustomer_Tax();
        }
        public static void Initialize_ClsPP_TJobEntry_Preference()
        {
            varClsPP_TJobEntry_Preference = new PP_TJobEntry_Preference();
        }

        //Vishal
        public static void Initialize_ClsPP_MCustomer_AllowWeight_AWMapping()
        {
            varClsPP_MCustomer_AllowWeight_AWMapping = new PP_MCustomer_AllowWeight_AWMapping();
        }
        //Vishal

        public static void Initialize_ClsPP_MTax()
        {
            varClsPP_MTax = new PP_MTax();
        }

        public static void Initialize_ClsPP_MCustomerGroup()
        {
            varClsPP_MCustomerGroup = new PP_MCustomerGroup();
        }

        public static void Initialize_ClsPP_MAlloy()
        {
            varClsPP_MAlloy = new PP_MAlloy();
        }

        public static void Initialize_ClsPP_MSendMessage()
        {
            varClsPP_MSendMessage = new PP_MSendMessage();
        }

        public static void Initialize_ClsPP_MCustomerStatementNote()
        {
            varClsPP_MCustomerStatementNote = new PP_MCustomerStatementNote();
        }

        public static void Initialize_ClsPP_MMaterial()
        {
            varClsPP_MMaterial = new PP_MMaterial();
        }

        public static void Initialize_ClsPP_MProcess()
        {
            varClsPP_MProcess = new PP_MProcess();
        }

        public static void Initialize_ClsPP_MJobStage()
        {
            varClsPP_MJobStage = new PP_MJobStage();
        }

        public static void Initialize_ClsPP_MShadeGuide()
        {
            varClsPP_MShadeGuide = new PP_MShadeGuide();
        }

        public static void Initialize_ClsPP_MCustomer()
        {
            varClsPP_MCustomer = new PP_MCustomer();
        }

        public static void Initialize_ClsPP_MCustomerContactProfile()
        {
            varClsPP_MCustomerContactProfile = new PP_MCustomerContactProfile();
        }

        public static void Initialize_ClsPP_MProspect()
        {
            varClsPP_MProspect = new PP_MProspect();
        }

        public static void Initialize_ClsPP_MDayWiseColorCoding()
        {
            varClsPP_MDayWiseColorCoding = new PP_MDayWiseColorCoding();
        }

        public static void Initialize_ClsPP_MProduct()
        {
            varClsPP_MProduct = new PP_MProduct();
        }

        public static void Initialize_ClsPP_MTeethNumberingSystem()
        {
            varClsPP_MTeethNumberingSystem = new PP_MTeethNumberingSystem();
        }

        public static void Initialize_ClsPP_MGroupTCD()
        {
            varClsPP_MGroupTCD = new PP_MGroupTCD();
        }

        public static void Initialize_ClsPP_MPayTerm()
        {
            varClsPP_MPayTerm = new PP_MPayTerm();
        }

        public static void Initialize_ClsPP_MPriceList()
        {
            varClsPP_MPriceList = new PP_MPriceList();
        }

        public static void Initialize_ClsPP_MEmployee()
        {
            varClsPP_MEmployee = new PP_MEmployee();
        }

        public static void Initialize_ClsPP_MEmployee_Attendance()
        {
            varClsPP_MEmployee_Attendance = new PP_MEmployee_Attendance();
        }

        public static void Initialize_ClsPP_MProductGroup()
        {
            varClsPP_MProductGroup = new PP_MProductGroup();
        }
       

        public static void Initialize_ClsPP_MProductBrand()
        {
            varClsPP_MProductBrand = new PP_MProductBrand();
        }

        public static void Initialize_ClsPP_MEvents()
        {
            varClsPP_MEvents = new PP_MEvents();
        }

        public static void Initialize_ClsPP_MReason()
        {
            varClsPP_MReason = new PP_MReason();
        }

        public static void Initialize_ClsPP_MJobDesign()
        {
            varClsPP_MJobDesign = new PP_MJobDesign();
        }
        public static void Initialize_ClsPP_MPriceListCategory()
        {
            varClsPP_MPriceListCategory = new PP_MPriceListCategory();
        }
        public static void Initialize_ClsChat_MTag()
        {
            varClsChat_MTag = new Chat_MTag();
        }

        public static void Initialize_ClsPP_MProduct_PricelstCategroy_Mapping()
        {
            varClsPP_MProduct_PricelstCategroy_Mapping = new pg_pp_MProduct_PricelstCategroy_Mapping();
        }

        public static void Initialize_ClsPP_MProcessPlan()
        {
            varClsPP_MProcessPlan = new PP_MProcessPlan();
        }

        public static void Initialize_ClsPP_MSystemConfiguration_OU()
        {
            varClsPP_MSystemConfiguration_OU = new PP_MSystemConfiguration_OU();
        }

        public static void Initialize_ClsPP_TJobIn()
        {
            varClsPP_TJobIn = new PP_TJobIn();
        }

        public static void Initialize_ClsPP_TJobOut()
        {
            varClsPP_TJobOut = new PP_TJobOut();
        }

        public static void Initialize_ClsPP_TJobProcess()
        {
            varClsPP_TJobProcess = new PP_TJobProcess();
        }

        public static void Initialize_ClsPP_MCustomerTerritory()
        {
            varClsPP_MCustomerTerritory = new PP_MCustomerTerritory();
        }

        public static void Initialize_ClsPP_MCustomerArea()
        {
            varClsPP_MCustomerArea = new PP_MCustomerArea();
        }

        public static void Initialize_ClsPP_MQualityCode()
        {
            varClsPP_MQualityCode = new PP_MQualityCode();
        }

        public static void Initialize_ClsPP_TAlloyRate()
        {
            varClsPP_TAlloyRate = new PP_TAlloyRate();
        }

        public static void Initialize_ClsPP_MCustomerCredit()
        {
            varClsPP_MCustomerCredit = new PP_MCustomerCredit();
        }

        public static void Initialize_ClsPP_MFeedback()
        {
            varClsPP_MFeedback = new PP_MFeedback();
        }
        public static void Initialize_ClsPP_TCustomerInvoice()
        {
            varClsPP_TCustomerInvoice = new PP_TCustomerInvoice();
        }
        public static void Initialize_ClsPP_TCustomerInvoice_ClientService()
        {
            varClsPP_TCustomerInvoice_ClientService = new PP_TCustomerInvoice_ClientService();
        }

        public static void Initialize_ClsPP_TMaterial_OpeningInformation()
        {
            varClsPP_TMaterial_OpeningInformation = new PP_TMaterial_OpeningInformation();
        }

        public static void Initialize_ClsPP_MSupplier()
        {
            varClsPP_MSupplier = new PP_MSupplier();
        }

        public static void Initialize_ClsPP_MEmployee_FAMI_SPDate()
        {
            varClsPP_MEmployee_FAMI_SPDate = new PP_MEmployee_FAMI_SPDate();
        }

        public static void Initialize_ClsPP_MEmployee_ID_Lang()
        {
            varClsPP_MEmployee_ID_Lang = new PP_MEmployee_ID_Lang();
        }

        public static void Initialize_ClsPP_MEmployee_Qual_Exp_Training()
        {
            varClsPP_MEmployee_Qual_Exp_Training = new PP_MEmployee_Qual_Exp_Training();
        }

        public static void Initialize_ClsPP_MCustomer_PortalInformation()
        {
            varClsPP_MCustomer_PortalInformation = new PP_MCustomer_PortalInformation();
        }

        public static void Initialize_ClsPP_MSupplier_PortalInformation()
        {
            varClsPP_MSupplier_PortalInformation = new PP_MSupplier_PortalInformation();
        }

        public static void Initialize_ClsPP_MScanDocumentSetting()
        {
            varClsPP_MScanDocumentSetting = new PP_MScanDocumentSetting();
        }

        public static void Initialize_ClsPP_MSearchScanDocumentDetail()
        {
            varClsPP_MSearchScanDocumentDetail = new PP_MSearchScanDocumentDetail();
        }

        public static void Initialize_ClsPP_MChangePassword()
        {
            varClsPP_MChangePassword = new PP_MChangePassword();
        }

        public static void Initialize_ClsPP_TCustomerReferenceMapping()
        {
            varClsPP_TCustomerReferenceMapping = new PP_TCustomerReferenceMapping();
        }

        public static void Initialize_ClsPP_MCourier()
        {
            varClsPP_MCourier = new PP_MCourier();
        }

        public static void Initialize_ClsPP_MCreditProfile()
        {
            varClsPP_MCreditProfile = new PP_MCreditProfile();
        }

        public static void Initialize_ClsPP_TJobDelivery()
        {
            varClsPP_TJobDelivery = new PP_TJobDelivery();
        }

        public static void Initialize_ClsPP_TCaseEntry_Com()
        {
            varClsPP_TCaseEntry_Com = new PP_TCaseEntry_Completed();
        }

        public static void Initialize_ClsPP_TJobDispatch()
        {
            varClsPP_TJobDispatch = new PP_TJobDispatch();
        }
        public static void Initialize_ClsPP_Articulator()
        {
            varClsPP_Articulator = new PP_Articulator();
        }

        public static void Initialize_ClsPP_TComments()
        {
            varClsPP_TComments = new PP_TComments();
        }

        public static void Initialize_ClsPP_TApplyCoupons()
        {
            varClsPP_TApplyCoupons = new PP_TApplyCoupons();
        }

        public static void Initialize_ClsPP_TJobInquiry()
        {
            varClsPP_TJobInquiry = new PP_TJobInquiry();
        }

        public static void Initialize_ClsPP_MUploadScanDocument()
        {
            varClsPP_MUploadScanDocument = new PP_MUploadScanDocument();
        }

        public static void Initialize_ClsPP_TJobEntryProgressdetail()
        {
            varClsPP_TJobEntryProgressdetail = new PP_TJobEntryProgressdetail();
        }

        public static void Initialize_ClsPP_TJobEntryJobInOutMovement()
        {
            varClsPP_TJobEntryJobInOutMovement = new PP_TJobEntryJobInOutMovement();
        }

        public static void Initialize_ClsPP_MCustomer_JobPreference()
        {
            varClsPP_MCustomer_JobPreference = new PP_MCustomer_JobPreference();
        }

        public static void Initialize_ClsPP_Common_ImageDetail()
        {
            varClsPP_Common_ImageDetail = new PP_Common_ImageDetail();
        }

        public static void Initialize_ClsPP_TReceivingRowJob()
        {
            varClsPP_TReceivingRowJob = new PP_TReceivingRowJob();
        }
        public static void Initialize_ClsPP_MCustomer_ParentBranchMapping()
        {
            varClsPP_MCustomer_ParentBranchMapping = new PP_MCustomer_ParentBranchMapping();
        }

        public static void Initialize_ClsPP_MDownloadInformation()
        {
            varClsPP_MDownloadInformation = new PP_MDownloadInformation();
        }

        public static void Initialize_ClsPP_TJobReceivedForProcessing()
        {
            varClsPP_TJobReceivedForProcessing = new PP_TJobReceivedForProcessing();
        }

        public static void Initialize_ClsPP_TJobIssueForProcessing()
        {
            varClsPP_TJobIssueForProcessing = new PP_TJobIssueForProcessing();
        }

        public static void Initialize_ClsPP_MCustomer_AccountInformation()
        {
            varClsPP_MCustomer_AccountInformation = new PP_MCustomer_AccountInformation();
        }

        public static void Initialize_ClsPP_MSupplier_AccountInformation()
        {
            varClsPP_MSupplier_AccountInformation = new PP_MSupplier_AccountInformation();
        }

        public static void Initialize_ClsPP_MCustomerRequestType()
        {
            varClsPP_MCustomerRequestType = new PP_MCustomerRequestType();
        }

        public static void Initialize_ClsPP_Common_Reports()
        {
            varClsPP_Common_Reports = new PP_Common_Reports();
        }

        public static void Initialize_ClsPP_TOpeningBalanceDocument()
        {
            varClsPP_TOpeningBalanceDocument = new PP_TOpeningBalanceDocument();
        }

        public static void Initialize_ClsPP_MDownload()
        {
            varClsPP_MDownload = new PP_MDownload();
        }

        public static void Initialize_ClsPP_TProductRate()
        {
            varClsPP_TProductRate = new PP_TProductRate();
        }
        public static void Initialize_ClsPP_TBulkDelivery()
        {
            varClsPP_TBulkDelivery = new PP_TBulkDelivery();
        }
        public static void Initialize_ClsPP_TBulkInvoice()
        {
            varClsPP_TPP_TBulkInvoice = new PP_TBulkInvoice();
        }
        public static void Initialize_ClsPP_TSupply()
        {
            varClsPP_TSupply = new PP_TSupply();
        }
        public static void Initialize_ClsPP_TScanRx()
        {
            varClsPP_TScanRx = new PP_TScanRx();
        }
        public static void Initialize_ClsPP_MCustomer_AddAdditionalInformation()
        {
            varClsPP_MCustomer_AddAdditionalInformation = new PP_MCustomer_AddAdditionalInformation();
        }

        public static void Initialize_ClsPP_CustomerAnalysis_New_Attempts()
        {
            varClsPP_CustomerAnalysis_New_Attempts = new PP_CustomerAnalysis_New_Attempts();
        }
        public static void Initialize_ClsPP_CustomerFeedback_Portal()
        {
            varClsPP_CustomerFeedback_Portal = new PP_CustomerFeedback_Portal();
        }
        //vishal
        public static void Initialize_ClsPP_LabguruRequirements()
        {
            varClspp_LabguruRequirements = new PP_LabguruRequirements();
        }
        public static void Initialize_ClsPP_TPickUp()
        {
            varClsPP_TPickUp = new PP_TPickUp();
        }
        //vishal

        public static void Initialize_ClsPP_MCity()
        {
            varClspp_MCity = new PP_MCity();
        }

        public static void Initialize_ClsPP_MStation()
        {
            varClspp_MStation = new PP_MStation();
        }

        public static void Initialize_ClsPP_TerritoryCity_Mapping()
        {
            varClspp_TerritoryCity_Mapping = new PP_TerritoryCity_Mapping();
        }

        public static void Initialize_ClsPP_TWarrantyCard_Configuration()
        {
            varClspp_WarrantyCard_Configuration = new PP_TWarrantyCard_Configuration();
        }

        public static void Initialize_ClsPP_MEmployeeGroup()
        {
            varClspp_MEmployeeGroup = new PP_MEmployeeGroup();
        }

        public static void Initialize_ClsPP_Product_Details()
        {
            varClspp_Product_Details = new PP_Product_Details();
        }
        public static void Initialize_ClsPP_ItemMapping()
        {
            varClspp_Product_Item_mapping = new PP_Product_ItemMapping();
        }
        //AdDed bY vIvEk
        public static void Initialize_ClsPP_PriceList_AddAdditionalInformation()
        {
            varClsPP_PriceList_AddAdditionalInformation = new PP_PriceList_AddAdditionalInformation();
        }
        //Start..Added by Srinivas
        public static void Initialize_ClsPP_TDataArchive()
        {
            varClsPP_TDataArchive = new PP_TDataArchive();
        }

        public static void Initialize_ClsPP_TSupplierWarrantyInformation()
        {
            varClsPP_TSupplierWarrantyInformation = new PP_TSupplierWarrantyInformation();
        }
        //End..Added by Srinivas
        public static void Initialize_ClsPP_MProcessTargetUnits()
        {
            varClspp_MProcessTargetUnits = new PP_MProcessTargetUnits();
        }
        public static void Initialize_ClsPP_MSaleTypeGroup()
        {
            varClsPP_MSaleTypeGroup = new PP_MSaleTypeGroup();
        }

        public static void Initialize_ClsPP_MProductType()
        {
            varClsPP_MProductType = new PP_MProductType();
        }
        public static void Initialize_ClsPP_TInternalRedo()
        {
            varClsPP_TInternalRedo = new PP_TInternalRedo();
        }

        #endregion

        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_Reference_QuickSearch
              (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageId,
                byte varLoginRoleTypeId,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varLoginReferenceID,
                string varTransactionNumber,
                string varTrackingNo,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varGetInformationForID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
              )
        {
            SqlDataAdapter SQL_MyDataAdapter;
            SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                returnDataSet = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_list_pp_reference_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageId", varLoginLanguageId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TrackingNo", varTrackingNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GetInformationForID", varGetInformationForID);


                //<< New code for search component .......

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", objLogin_Information.CompanyFirstPhaseTo == 0 ? objLogin_Information.NullDate : objLogin_Information.ServerDate.AddDays(1 - objLogin_Information.CompanyFirstPhaseTo).Date);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", objLogin_Information.ServerDate.Date);

                //>>

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    // SQL_MyDataAdapter.SelectCommand.Parameters["@FromDate"].Value = objLogin_Information.NullDate;
                    //  returnDataAdapter = SQL_MyDataAdapter;
                    //  SQL_MyDataAdapter.Fill(returnDataSet);

                    // if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                    //{
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    // }
                    // else
                    // {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    // }
                }
            }
            catch(Exception ex)
            {
                returnDataSet = null;
                returnDataAdapter = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
        }

        public static DataSet PP_MProduct_Design
                 (short varSoftwareSubComponentID,
                    byte varOrganizationLanguageID,
                    byte varLoginLanguageid,
                    int varJobEntryID,
                    int varJobEntryReferenceID,
                    int varProductID,
                    string varCodeDescription
                 )
        {
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_list_PP_MProduct_Design";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return returnDataSet;
        }

        public static byte[] Get_Image
           (
            short varSoftwaresubcomponentID,
            int varModuleID,
            int varModuleReferenceID
           )
        {

            byte[] varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyCommand.CommandText = "select [dbo].[fn_Get_PP_Common_ImageDetail_Image] (" + varSoftwaresubcomponentID + "," + varModuleID + "," + varModuleReferenceID + ")";

                varRetValue = (SQL_MyCommand.ExecuteScalar() as byte[]);
            }
            catch (Exception)
            {
                varRetValue = null;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;

        }

        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful JobEntry_ModuleWise
                 (
                   System.Web.SessionState.HttpSessionState Session,
                   short varModuleSoftwaresubComponentID,
                    byte varOrganizationLanguageID,
                    byte varLoginLanguageid,
                    byte varLoginRoleTypeID,
                    int varLoginOrganizationUnitID,
                    int varLoginUserid,
                    int varReferenceID,
                    int varProcessID,
                    int varJobEntryID,
                    int varJobEntryReferenceID,
                    int varProductID,
                    int varJobDesignID,
                    short varRequiredForSSCID,
                    string varJobEntryNo,
                    string varCodeDescription,
                    int varCustomerID,
                    bool varIsGroupCustomer,
                    bool varShowAll,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter)
        {
            SqlDataAdapter SQL_MyDataAdapter;
            SQL_MyDataAdapter = new SqlDataAdapter();
            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {

                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_list_PP_TJobEntry_TransactionNumber_ModuleWise";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubComponentID", varModuleSoftwaresubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessID", varProcessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDesignID", varJobDesignID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RequiredForSSCID", varRequiredForSSCID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryNo", varJobEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsGroupCustomer", varIsGroupCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);

                //<< New code for search component .......

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", objLogin_Information.CompanyFirstPhaseTo == 0 ? objLogin_Information.NullDate : objLogin_Information.ServerDate.AddDays(1 - objLogin_Information.CompanyFirstPhaseTo).Date);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", objLogin_Information.ServerDate.Date);

                //>>


                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    //SQL_MyDataAdapter.SelectCommand.Parameters["@FromDate"].Value = objLogin_Information.NullDate;
                    //returnDataAdapter = SQL_MyDataAdapter;
                    //SQL_MyDataAdapter.Fill(returnDataSet);

                    //if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                    //{
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    //}
                    //else
                    //{
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                }
            }
            catch
            {
                returnDataSet = null;
                returnDataAdapter = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
        }
        //Start...Srinivas
        public static DataSet JobEntry_ModuleWise_New
                 (
                   System.Web.SessionState.HttpSessionState Session,
                   short varModuleSoftwaresubComponentID,
                    byte varOrganizationLanguageID,
                    byte varLoginLanguageid,
                    byte varLoginRoleTypeID,
                    int varLoginOrganizationUnitID,
                    short varLoginUserid,
                    int varReferenceID,
                    int varProcessID,
                    int varJobEntryID,
                    int varJobEntryReferenceID,
                    int varProductID,
                    int varJobDesignID,
                    short varRequiredForSSCID,
                    string varJobEntryNo,
                    string varCodeDescription,
                    int varCustomerID,
                    bool varIsGroupCustomer,
                    bool varShowAll
                   )
        {
            SqlDataAdapter SQL_MyDataAdapter;
            SQL_MyDataAdapter = new SqlDataAdapter();

            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {

                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_list_PP_TJobEntry_TransactionNumber_ModuleWise";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubComponentID", varModuleSoftwaresubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessID", varProcessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDesignID", varJobDesignID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RequiredForSSCID", varRequiredForSSCID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryNo", varJobEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsGroupCustomer", varIsGroupCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", objLogin_Information.CompanyFirstPhaseTo == 0 ? objLogin_Information.NullDate : objLogin_Information.ServerDate.AddDays(1 - objLogin_Information.CompanyFirstPhaseTo).Date);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", objLogin_Information.ServerDate.Date);

                SQL_MyDataAdapter.Fill(returnDataSet);


            }
            catch
            {
                returnDataSet = null;

            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnDataSet;
        }
        //End...Srinivas
        public static DataSet PP_MCustomer_Customer
                   (byte varOrganizationLanguageID,
                        byte varLoginLanguageid,
                        byte varLoginRoleTypeID,
                        int varLoginOrganizationUnitID,
                        int varLoginUserID,
                        int varLoginReferenceID,
                        string varCodeDescription)
        {
            DataSet returnDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_Customer";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch
            {
                returnDataSet = null;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return returnDataSet;
        }

        private static ProductionPlanning_Reports varClsProductionPlanning_Reports;

        public static ProductionPlanning_Reports ClsProductionPlanning_Reports
        {
            get
            {
                return varClsProductionPlanning_Reports;
            }
        }

        public static void Initialize_ClsProductionPlanning_Reports()
        {
            varClsProductionPlanning_Reports = new ProductionPlanning_Reports();
        }

        public static void Check_Customer_Account_Block(int varCustomerID, int varCompanyID,int varOrganizationUnitID, out bool varOrderBlock, out bool varDeliveryBlock, out bool varBillingBlock, out bool varAccountDefined)
        {
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "usp_check_PP_MCustomer_Account_Block";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                
                SQL_MyCommand.Parameters.Add(new SqlParameter("@OrderBlock", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@OrderBlock"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@DeliveryBlock", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@DeliveryBlock"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@BillingBlock", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@BillingBlock"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@AccountDefined", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@AccountDefined"].Direction = ParameterDirection.Output;

                SQL_MyCommand.ExecuteNonQuery();
                varOrderBlock = Convert.ToBoolean(SQL_MyCommand.Parameters["@OrderBlock"].Value);
                varDeliveryBlock = Convert.ToBoolean(SQL_MyCommand.Parameters["@DeliveryBlock"].Value);
                varBillingBlock = Convert.ToBoolean(SQL_MyCommand.Parameters["@BillingBlock"].Value);
                varAccountDefined = Convert.ToBoolean(SQL_MyCommand.Parameters["@AccountDefined"].Value);
            }

            catch (Exception)
            {
                varOrderBlock = true;
                varDeliveryBlock = true;
                varBillingBlock = true;
                varAccountDefined = true;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
        }
    }
}
