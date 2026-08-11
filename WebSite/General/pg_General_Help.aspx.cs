using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DentaSoft.General
{
    public partial class pg_General_Help : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString != null)
            {
                switch (Convert.ToInt16(Request.QueryString["SoftwareSubComponentID"]))
                {
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/Admin_MOrganization.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/Admin_MCalendar.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/Admin_MClassAttribute.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/Admin_MClassManagement.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/Admin_MCompany.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/Admin_MOrganizationUnit.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/Admin_MRole.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRolePrivilege:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/Admin_MRolePrivilege.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/Admin_MUser.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/Common_NumberingSystem.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/Common_Userdefinetype.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/CC_MRequiredCustomerConfirmation.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_ACC_MAccountGroup.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_ACC_MGeneralLedgerAccount.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Company_Configuration:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_ACC_MGeneralLedgerAccount_Company_Configuration.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_ACC_MBankCashAccountDefinition.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_ACC_MChartOfAccount.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_ACC_MGroupTCD.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_Acc_MSupplierGroupAccountDefination.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_ACC_MPayTerm.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPurchaseAccountDefination:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_Acc_MPurchaseAccountDefination.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_Acc_MCustomerGroupAccountDefination.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_ACC_MTCDAccountDefination.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_ACC_MTCD.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDSlab:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_ACC_MTCDSlab.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MVoucherSetting:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_ACC_MVoucherSetting.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TContra:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_Acc_TContra.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_ACC_TInitialbalance.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_ACC_TVoucher.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TYearEndProcess:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/FI_ACC_TYearEndProcess.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCommon_AvailiblityRule:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MCommon_AvailiblityRule.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Material_Info:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/Common_Material_Info.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.General_Material_Summary:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/General_Material_Summary.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MScanClassDetailInformation:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/Admin_MScanClassDetailInformation.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_TUploadScannedImage:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/Admin_TUploadScannedImage.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MAlloy.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MCourier.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MCustomer.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Account_Information:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MCustomer_Account_Information.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MCustomer_Branch_Info.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerChangeLoginType:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MCustomerChangeLoginType.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_JobPreference:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MCustomer_JobPreference.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_ParentBranchMapping:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MCustomer_ParentBranchMapping.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Portal_Info:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MCustomer_Portal_Info.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MCustomerArea.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerCredit:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MCustomerCredit.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerGroup:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MCustomerGroup.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerRequestType:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MCustomerRequestType.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerTerritory:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MCustomerTerritory.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MDepartment.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownload:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MDownload.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MEmployee.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_FamilyAndSpecialDates:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MEmployee_FamilyAndSpecialDates.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Identification_Lang:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MEmployee_Identification_Lang.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Qual_Exp_Training:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MEmployee_Qual_Exp_Training.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MFeedback.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TJobDelivery.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MJobDesign.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobStage:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MJobStage.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MMaterial.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MPriceList.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MProcess.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MProcessPlan.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MProduct.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MProductCategory.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductGroup:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MProductGroup.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MPurchaseType.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TQualityAssurance:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TQualityAssurance.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MQualityCode:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MQualityCode.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MReason.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MScanDocumentSetting:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MScanDocumentSetting.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSearchScanDocumentDetail:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MSearchScanDocumentDetail.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MShade.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShadeGuide:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MShadeGuide.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MSupplier.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Account_Information:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MSupplier_Account_Information.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MSupplier_Branch_Info.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Portal_Info:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MSupplier_Portal_Info.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSystemConfiguration_OU:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MSystemConfiguration_OU.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MTeethNumberingSystem:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MTeethNumberingSystem.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MRxUploader:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MRxUploader.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloyRate:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MAlloyRate.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkDelivery:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TBulkDelivery.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkInvoice:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TBulkInvoice.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TComments.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TCustomerInvoice.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerReferenceMapping:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TCustomerReferenceMapping.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MDownloadInformation.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TJobDelivery_Customer.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TJobEntry.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TJobIn.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TJobInquiry.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TJobIssueForProcessing.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TJobProcess.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TMaterialOpeningInformation:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TMaterialOpeningInformation.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TMiscellaneousPurchase:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TMiscellaneousPurchase.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TOpeningBalanceDocument:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TOpeningBalanceDocument.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.pp_TProgressDetail:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/pp_TProgressDetail.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TReceiveFinishedJob.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TReceivingRowJob.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TJobReceivedForProcessing.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseTypeDetail:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_MPurchaseTypeDetail.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TStageandTeethConfiguration:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TStageandTeethConfiguration.flv";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut:
                        {
                            FlashVideo1.VideoURL = "../Help_Document/PP_TJobOut.flv";
                        }
                        break;
                }
                FlashVideo1.EolasFixEnabled = true;                
                FlashVideo1.AutoPlay = true;
                FlashVideo1.Parent.Focus();
            }
        }
        

    }
}
