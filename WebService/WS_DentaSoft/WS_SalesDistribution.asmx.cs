using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;

namespace WS_MetaCube
{
    /// <summary>
    /// Summary description for WS_SalesDistribution
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]

    public class WS_SalesDistribution : System.Web.Services.WebService
    {
        #region Get_Screen_Initial_Information

        [WebMethod]
        public DataSet Get_Screen_Initial_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginLanguageID,
                int varLoginUserID,
                byte varRoleTypeID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Common.Common clsCommon = new BL_Common.Common();

            Sql_MyDataSet = clsCommon.Get_Screen_Initial_Information(Session, (short)varSoftwareSubComponentID,
                varLoginLanguageID,
                varLoginUserID,
                varRoleTypeID);
            return Sql_MyDataSet;
        }

        #endregion

        #region SD_MCustomer

        [WebMethod]
        public int SD_MCustomer_Insert
            (
                int varCustomerAccountDefinationID,
                int varCustomerAccountDefinationNumberingSystemID,
                int varcrmAccountID,
                int varcrmAccountReferenceID,
                int varCustomerGroupID,
                DateTime varCustomerWinDate,
                int varCustomerCategoryID,
                string varCode,
                string varDescription,
                string varCRNumber,
                int varParentCustomerID,
                int varSupplierID,
                byte varCustomerLanguageID,
                byte varNatureOfBusinessID,
                int varCreditTermID,
                bool varUseParentCreditTermAsBoundry,
                bool varIsGroupCustomer,
                int varCompanyID,
                int varAssetLocationID,
                int varCostCenterID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                out string varCustomerCode,
                out int varCustomerID,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Insert(Session, varCustomerAccountDefinationID, varCustomerAccountDefinationNumberingSystemID, varcrmAccountID, varcrmAccountReferenceID, varCustomerGroupID, varCustomerWinDate, varCustomerCategoryID, varCode, varDescription, varCRNumber, varParentCustomerID, varSupplierID, varCustomerLanguageID, varNatureOfBusinessID, varCreditTermID, varUseParentCreditTermAsBoundry, varIsGroupCustomer, varCompanyID, varAssetLocationID, varCostCenterID, varRemark, varAutomaticNumberingSystem, out varCustomerCode, out varCustomerID, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int SD_MCustomer_Update
            (
                int varCustomerID,
                int varCustomerAccountDefinationID,
                int varcrmAccountID,
                int varcrmAccountReferenceID,
                int varCustomerGroupID,
                DateTime varCustomerWinDate,
                int varCustomerCategoryID,
                string varCode,
                int varParentCustomerID,
                int varSupplierID,
                string varDescription,
                string varCRNumber,
                byte varCustomerLanguageID,
                byte varNatureOfBusinessID,
                int varCreditTermID,
                bool varUseParentCreditTermAsBoundry,
                bool varIsGroupCustomer,
                int varCompanyID,
                int varAssetLocationID,
                int varCostCenterID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Update(Session, varCustomerID, varCustomerAccountDefinationID, varcrmAccountID, varcrmAccountReferenceID, varCustomerGroupID, varCustomerWinDate, varCustomerCategoryID, varCode, varParentCustomerID, varSupplierID, varDescription, varCRNumber, varCustomerLanguageID, varNatureOfBusinessID, varCreditTermID, varUseParentCreditTermAsBoundry, varIsGroupCustomer, varCompanyID, varAssetLocationID, varCostCenterID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int SD_MCustomer_Delete
            (int varCustomerID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Delete(varCustomerID);
        }

        [WebMethod]
        public bool Check_Customer_IsMapped
            (
               int varCustomerID
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Check_Customer_IsMapped(varCustomerID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MCustomer_Search
            (
                int varCustomerAccountDefinationID,
                int varCRMAccountID,
                int varCRMAccountReferenceID,
                int varCustomerGroupID,
                DateTime varCustomerWinDate,
                int varCustomerCategoryID,
                string varCode,
                string varDescription,
                string varCRNumber,
                int varParentCustomerID,
                int varSupplierID,
                byte varCustomerLanguageID,
                byte varNatureOfBusinessID,
                int varCreditTermID,
                int varCompanyID,
                int varAssetLocationID,
                int varCostCenterID,
                string varRemark,
                bool varIsGroupCustomer,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Search(Session, varCustomerAccountDefinationID, varCRMAccountID, varCRMAccountReferenceID, varCustomerGroupID, varCustomerWinDate, varCustomerCategoryID, varCode, varDescription, varCRNumber, varParentCustomerID, varSupplierID, varCustomerLanguageID, varNatureOfBusinessID, varCreditTermID, varCompanyID, varAssetLocationID, varCostCenterID, varRemark, varIsGroupCustomer, varShowAll, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MCustomer_QuickSearch
            (
               int varLoginCompanyID,
            int varLoginOrganizationUnitID,
               byte varCustomerTypeID,
               string varCodeDescription,
               int varParentCustomerID,
               int varExcludeCustomerID,
               int varCustomerGroupID,
               int varCustomerCategoryID,
               bool varDeactivate,
               bool varShowAll,
               byte varSituationID,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter
            )
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.QuickSearch(Session, varLoginCompanyID, varLoginOrganizationUnitID, varCustomerTypeID, varCodeDescription,
                 varParentCustomerID, varExcludeCustomerID, varCustomerGroupID, varCustomerCategoryID, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_SD_MCustomer_Deactivate
            (
               int varCustomerID,
               int varCompanyID
            )
        {
            bool retValue;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            retValue = BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Check_SD_MCustomer_Deactivate(varCustomerID, varCompanyID);
            return retValue;
        }

        [WebMethod]
        public bool Check_GroupCustomer_Exists_ForCompany
            (int varCompanyID,
              int varExcludeModuleID
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Check_GroupCustomer_Exists_ForCompany(varCompanyID, varExcludeModuleID);
        }

        [WebMethod]
        public bool Check_Customer_Group_Company_Valid
            (int varCustomerID,
             int varCompanyID
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Check_Customer_Group_Company_Valid(varCustomerID, varCompanyID);
        }


        [WebMethod]
        public bool Check_Customer_CRNumber_UK
            (
                int varExcludeCustomerID,
                string varCRNumber
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Check_SD_MCustomer_CRNumber_UK(varExcludeCustomerID, varCRNumber);
        }

        #endregion

        #region SD_MCustomerOpeningBalanceDocument

        [WebMethod]
        public int SD_MCustomerOpeningBalanceDocument_Save_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varReferenceID,
                short varModuleSoftwareSubcomponentID,
                int varModuleID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerOpeningBalanceDocument();
            returnVal = BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerOpeningBalanceDocument.Save_Detail_Information(Session, (short)varSoftwareSubcomponentID, varReferenceID, varModuleSoftwareSubcomponentID, varModuleID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        [WebMethod]
        public DataSet SD_MCustomerOpeningBalanceDocument_Search_Detail_Information
        (
               int varReferenceID,
               short varModuleSoftwaresubcomponentID,
               int varModuleID,
               int varOpeningBalanceDocumentID
        )
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerOpeningBalanceDocument();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerOpeningBalanceDocument.Search_Detail_Information(Session, varReferenceID, varModuleSoftwaresubcomponentID, varModuleID, varOpeningBalanceDocumentID);
            return Sql_MyDataSet;
        }

        #endregion

        #region SD_MCustomerItemInformation

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MCustomerItemInformation_Search_Detail_Information
            (
                int varCustomerID,
                string varCustomerItemNumber,
                int varItemCategoryID,
                int varItemGroupID,
                int varItemTypeID,
                byte varMapUnmapID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerItemInformation();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerItemInformation.Search_Detail_Information(Session, varCustomerID, varCustomerItemNumber, varItemCategoryID, varItemGroupID, varItemTypeID, varMapUnmapID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public int SD_MCustomerItemInformation_Save_Detail_Information
           (

               int varCustomerID,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
            //SqlTransaction SQL_MyTran
            )
        {
            int returnVal;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerItemInformation();
            returnVal = BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerItemInformation.Save_Detail_Information(Session, varCustomerID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail);
            return returnVal;
        }

        [WebMethod]
        public byte SD_MCustomerItemInformation_SavingValidations
            (
               int varCustomerID,
               int varCompanyID
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();

            if (BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Check_SD_MCustomer_Deactivate(0, 0) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
            }
            return 0;
        }

        #endregion

        #region SD_MCustomer_AccountingInformation

        [WebMethod]
        public int SD_MCustomer_AccountingInformation_Insert
            (
                 short varSoftwareSubComponentID,
                int varCustomerID,
                int varCompanyID,
                bool varDeactivate,
                int varGeneralLedgerAccountID,
                int varAuthorizationGroupID,
                int varCashManagementGroupID,
                int varInterestIndicatorID,
                short varInterestFrequency,
                byte varInterestFrequencyDurationID,
                int varDunningProcedureID,
                short varStatementFrequency,
                byte varStatementFrequencyDurationID,
                int varPaymentToleranceGroupID,
                byte varCommissionOnID,
                bool varIsTrustedCustomer,
                bool varOrderBlock,
                bool varDeliveryBlock,
                bool varBillingBlock,
            bool varBlockSalesSupport,
                DateTime varCustomerWinDate
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_AccountingInformation();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_AccountingInformation.Insert(Session, varCustomerID, varCompanyID,
                varDeactivate, varGeneralLedgerAccountID, varAuthorizationGroupID, varCashManagementGroupID, varInterestIndicatorID, varInterestFrequency,
                varInterestFrequencyDurationID, varDunningProcedureID, varStatementFrequency, varStatementFrequencyDurationID, varPaymentToleranceGroupID,
                varCommissionOnID, varIsTrustedCustomer, varOrderBlock, varDeliveryBlock, varBillingBlock, varBlockSalesSupport, varCustomerWinDate);
        }

        [WebMethod]
        public int MM_MCustomer_AccountingInformation_Update
           (
                int varCustomerID,
                int varCompanyID,
                bool varDeactivate,
                int varGeneralLedgerAccountID,
                int varAuthorizationGroupID,
                int varCashManagementGroupID,
                int varInterestIndicatorID,
                short varInterestFrequency,
                byte varInterestFrequencyDurationID,
                int varDunningProcedureID,
                short varStatementFrequency,
                byte varStatementFrequencyDurationID,
                int varPaymentToleranceGroupID,
                byte varCommissionOnID,
                bool varIsTrustedCustomer,
                bool varOrderBlock,
                bool varDeliveryBlock,
                bool varBillingBlock,
                bool varBlockSalesSupport,
                DateTime varCustomerWinDate
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_AccountingInformation();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_AccountingInformation.Update(Session, varCustomerID,
                varCompanyID, varDeactivate, varGeneralLedgerAccountID, varAuthorizationGroupID, varCashManagementGroupID,
                varInterestIndicatorID, varInterestFrequency, varInterestFrequencyDurationID, varDunningProcedureID,
                varStatementFrequency, varStatementFrequencyDurationID, varPaymentToleranceGroupID, varCommissionOnID,
                varIsTrustedCustomer, varOrderBlock, varDeliveryBlock, varBillingBlock, varBlockSalesSupport, varCustomerWinDate);
        }

        [WebMethod]
        public int SD_MCustomer_AccountingInformation_Delete
            (int varSupplierID, int varReferenceID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_AccountingInformation();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_AccountingInformation.Delete(varSupplierID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MCustomer_AccountingInformation_Search
            (short varSoftwareSubComponentID,
                int varCustomerID,
                int varCompanyID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_AccountingInformation();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_AccountingInformation.Search(Session, varCustomerID, varCompanyID, out returnDataSet, out returnDataAdapter);
        }

        #endregion



        #region SD_MCustomer_PortalInformation

        [WebMethod]
        public int SD_MCustomer_PortalInformation_Insert
            (
                short varSoftwareSubComponentID,
                int varCustomerID,
                DataSet SQL_MyDataSet_DetailInformation
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_PortalInformation();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_PortalInformation.Save(Session, varCustomerID, SQL_MyDataSet_DetailInformation);
        }


        [WebMethod]
        public DataSet SD_MCustomer_PortalInformation_Search
            (
                short varSoftwareSubComponentID,
                int varCustomerPortalID,
                int varCustomerID)
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_PortalInformation();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_PortalInformation.Search_Detail_Information(Session, varCustomerPortalID, varCustomerID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int SD_MCustomer_PortalInformation_Delete
            (int varCustomerID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_PortalInformation();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_PortalInformation.Delete(varCustomerID);
        }

        #endregion



        #region SD_MCustomer_CreditConfiguration

        [WebMethod]
        public int SD_MCustomer_CreditConfiguration_Insert
            (
                short varSoftwareSubComponentID,
                int varCustomerID,
                DataSet SQL_MyDataSet_DetailInformation
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_CreditConfiguration();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_CreditConfiguration.Save(Session, varCustomerID, SQL_MyDataSet_DetailInformation);
        }


        [WebMethod]
        public DataSet SD_MCustomer_CreditConfiguration_Search
            (
                short varSoftwareSubComponentID,
                int varCustomerPortalID,
                int varCustomerID)
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_CreditConfiguration();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_CreditConfiguration.Search_Detail_Information(Session, varCustomerPortalID, varCustomerID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int SD_MCustomer_CreditConfiguration_Delete
            (int varCustomerID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_CreditConfiguration();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_CreditConfiguration.Delete(varCustomerID);
        }

        #endregion



        #region SD_MDivision

        [WebMethod]
        public int SD_MDivision_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                out string varDivisonCode)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MDivision();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MDivision.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, out varDivisonCode);
        }

        [WebMethod]
        public int SD_MDivision_Update
            (int varDivisonID,
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MDivision();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MDivision.Update(Session, varDivisonID, varCode, varDescription, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int SD_MDivision_Delete
            (int varDivisonID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MDivision();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MDivision.Delete(varDivisonID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MDivision_Search
            (
                string varCode,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MDivision();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MDivision.Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);

        }

        #endregion



        #region SD_MSalesTerritory

        [WebMethod]
        public int SD_MSalesTerritory_Insert
            (
                string varCode,
                string varDescription,
                int varParentSalesTerritoryID,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
                out string varSalesTerritoryCode,
             DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSalesTerritory();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MSalesTerritory.Insert(Session, varCode, varDescription, varParentSalesTerritoryID, varIsPrimary, varAutomaticNumberingSystem, out varSalesTerritoryCode, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int SD_MSalesTerritory_Update
            (
                int varSalesTerritoryID,
                string varCode,
                string varDescription,
                int varParentSalesTerritoryID,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSalesTerritory();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MSalesTerritory.Update(Session, varSalesTerritoryID, varCode, varDescription, varParentSalesTerritoryID, varIsPrimary, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int SD_MSalesTerritory_Delete
            (int varSalesTerritoryID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSalesTerritory();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MSalesTerritory.Delete(varSalesTerritoryID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MSalesTerritory_QuickSearch
            (
               string varCodeDescription,
               int varSalesTerritoryID,
               byte varSituationID,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSalesTerritory();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MSalesTerritory.QuickSearch(Session, varCodeDescription, varSalesTerritoryID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MSalesTerritory_Search
            (
                string varCode,
                string varDescription,
                int varParentSalesTerritoryID,
                bool varIsPrimary,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSalesTerritory();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MSalesTerritory.Search(Session, varCode, varDescription, varParentSalesTerritoryID, varIsPrimary, varShowAll, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public bool SD_MSalesTerritory_Check_SalesTerritory_IsMapped
            (
               int varSalesTerritoryID
            )
        {
            bool retValue;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSalesTerritory();
            retValue = BL_SalesDistribution.SalesDistribution.ClsSD_MSalesTerritory.Check_SalesTerritory_IsMapped(varSalesTerritoryID);
            return retValue;
        }


        #endregion



        #region SD_MPriceList

        [WebMethod]
        public int SD_MPriceList_Insert
            (

                byte varPriceListTypeID,
                byte varStatusID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                int varParentPriceListID,
                byte varVersionno,
                byte varCurrencyID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varAutomaticNumberingSystem,
                out string varPriceListCode,
                out int varPriceListID,
                out int varOutPutParentPriceListID,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAmend
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            return BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Insert(Session,
                varPriceListTypeID, varStatusID, varCode, varDescription, varDeactivate, varParentPriceListID, varVersionno, varCurrencyID, varEffectiveFrom, varEffectiveTo,
                varAutomaticNumberingSystem, out varPriceListCode, out varPriceListID, out varOutPutParentPriceListID,
                SQL_MyDataSet_Detail_Information, varIsAuthorize, SQL_MyDataSet_LanguageSetting_Information, varAmend);
        }

        [WebMethod]
        public int SD_MPriceList_Update
            (
                int varPriceListID,
                int varParentPriceListID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            return BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Update(Session, varPriceListID, varParentPriceListID, varCode, varDescription, varDeactivate, varEffectiveFrom, varEffectiveTo,
               varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int SD_MPriceList_Delete
            (int varPriceListID, int varParentPriceList)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            return BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Delete(varPriceListID, varParentPriceList);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MPriceList_Search
            (
                byte varPriceListTypeID,
                byte varStatusID,
                int varParentPriceListID,
                string varCode,
                string varDescription,
                byte varVersionNo,
                byte varCurrencyID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varVersionWise,
                bool varDeactivate,
                bool varShowAll,
                out DataSet returnDataset,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            return BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Search(Session, varPriceListTypeID, varStatusID, varParentPriceListID, varCode, varDescription,
            varVersionNo, varCurrencyID, varEffectiveFrom, varEffectiveTo, varVersionWise, varDeactivate, varShowAll, out returnDataset, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MPriceList_QuickSearch
            (
                int varParentPriceListID,
                int varPriceListID,
                string varCodeDescription,
            DateTime varTransactionDate,
                int varItemID,
                int varUOMID,
                byte varCurrencyID,
                byte varPriceListTypeID,
                decimal varQuantity,
                bool varDeactivate,
                bool varShowAll,
                BL_Common.Common.Enum_SituationID varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            return BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.QuickSearch(Session, varParentPriceListID, varPriceListID, varCodeDescription, varTransactionDate, varItemID, varUOMID, varCurrencyID, varPriceListTypeID, varQuantity, varDeactivate, varShowAll, (byte)varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet SD_MPriceList_Search_Detail_Information
            (

                int varParentPriceListID,
                int varPriceListID,
                byte varVersionno,
                bool varReferenceWise,
                decimal varPricingFactor,
                byte varRoundTypeID)
        {
            DataSet Sql_MyDataSet;

            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Search_Detail_Information(Session, varParentPriceListID, varPriceListID, varVersionno, varReferenceWise, varPricingFactor, varRoundTypeID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool Check_SD_mpricelist_parent_Deactivatee
            (
              int varParentPriceListID,
               int varPriceListID
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            return BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_mpricelist_parent_Deactivated(varParentPriceListID, varPriceListID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_SD_MPricelist_Valid_New
            (
                int varCustomerBranchID,
                int varSalesTypeID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varParentPriceListID,
                int varPriceListID,
                DateTime varTransactionDate,
                byte varCurrencyID,
                int varItemID,
                int varUOMID,
                decimal varUnits,
                decimal varRate,
                byte varSituationID,
                out bool varIsValid,
                out int varValidPriceListID,
                out byte varOutPutSituationID,
                out decimal varMaximumRate,
                out decimal varMinimumRate
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            return BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_MPricelist_Valid_New(varCustomerBranchID, varSalesTypeID, varSalesOrganizationID, varDistributionChannelID, varOrganizationUnitID, varWarehouseID, varParentPriceListID, varPriceListID, varTransactionDate, varCurrencyID, varItemID, varUOMID, varUnits, varRate, varSituationID, out varIsValid, out varValidPriceListID, out varOutPutSituationID, out varMaximumRate, out varMinimumRate);
        }

        public DataTable SD_MPricelist_Upload_Information
            (
                string varFileType, string varFilePath)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            return BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Upload_Information(Session, varFileType, varFilePath);
        }

        #endregion



        #region SD_MCommissionGroup

        [WebMethod]
        public int SD_MCommissionGroup_Insert
            (

                byte varStatusID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                int varParentCommissionGroupID,
                byte varVersionNo,
                bool varIsCommissionOnPercentage,
                decimal varFlatCommissionAmount,
                decimal varCommissionPercentage,
                byte varCommissionDependancyID,
                byte varCommissionTypeID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varIsCommissionOnCollection,
                bool varIsCommissionOfCollectionDaysWithDueDate,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Detail_Information_CommissionAssign,
                out string varCommissionGroupCode,
                out int varCommissionGroupID,
                out int varOutPutParentCommissionGroupID,
                bool varActivate,
                bool varVersion
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Insert(Session, varStatusID, varCode, varDescription, varDeactivate, varParentCommissionGroupID, varVersionNo, varIsCommissionOnPercentage, varFlatCommissionAmount, varCommissionPercentage, varCommissionDependancyID, varCommissionTypeID, varEffectiveFrom, varEffectiveTo, varIsCommissionOnCollection, varIsCommissionOfCollectionDaysWithDueDate, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information_CommissionAssign, out varCommissionGroupCode, out varCommissionGroupID, out varOutPutParentCommissionGroupID, varActivate, varVersion);
        }

        [WebMethod]
        public int SD_MCommissionGroup_Update
            (
                int varCommissionGroupID,
                int varParentCommissionGroupID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                bool varIsCommissionOnPercentage,
                decimal varFlatCommissionAmount,
                decimal varCommissionPercentage,
                byte varCommissionDependancyID,
                byte varCommissionTypeID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varIsCommissionOnCollection,
                bool varIsCommissionOfCollectionDaysWithDueDate,
                bool varAutomaticNumberingSystem,
                bool varActivate,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Detail_Information_CommissionAssign
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Update(Session, varCommissionGroupID, varParentCommissionGroupID, varCode, varDescription, varDeactivate, varIsCommissionOnPercentage, varFlatCommissionAmount, varCommissionPercentage, varCommissionDependancyID, varCommissionTypeID, varEffectiveFrom, varEffectiveTo, varIsCommissionOnCollection, varIsCommissionOfCollectionDaysWithDueDate, varAutomaticNumberingSystem, varActivate, varUpdateReferenceData, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information_CommissionAssign);
        }

        [WebMethod]
        public int SD_MCommissionGroup_Delete
            (int varCommissionGroupID, int varParentCommissionGroupID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Delete(varCommissionGroupID, varParentCommissionGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MCommissionGroup_Search
            (

                byte varStatusID,
                int varParentCommissionGroupID,
                string varCode,
                string varDescription,
                byte varVersionNo,
                bool varIsCommissionOnPercentage,
                byte varCommissionDependancyID,
                byte varCommissionTypeID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varIsCommissionOnCollection,
                bool varVersionNoWise,
                bool varDeactivate,
                bool varShowAll,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Search(Session, varStatusID, varParentCommissionGroupID, varCode, varDescription, varVersionNo, varIsCommissionOnPercentage, varCommissionDependancyID, varCommissionTypeID, varEffectiveFrom, varEffectiveTo, varIsCommissionOnCollection, varVersionNoWise, varDeactivate, varShowAll, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MCommissionGroup_QuickSearch
            (
                int varParentCommissionGroupID,
                int varCommissionGroupID,
                string varCodeDescription,
                DateTime varTransactionDate,
                int varDueDays,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.QuickSearch(Session, varParentCommissionGroupID, varCommissionGroupID, varCodeDescription, varTransactionDate, varDueDays, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }



        [WebMethod]
        //Admin_Muser_companyorganizationunit_search
        public DataSet SD_MCommissionGroup_Search_Detail_Information_CommissionAssign
            (
               int varCommissionGroupID
            )
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Search_Detail_Information_CommissionAssign(Session, varCommissionGroupID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        //Admin_Muser_companyorganizationunit_search
        public DataSet SD_MCommissionGroup_Search_Detail_Information_AccountDefination
            (
               int varCommissionGroupID
            )
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Search_Detail_Information_AccountDefination(Session, varCommissionGroupID);
            return Sql_MyDataSet;
        }

        #endregion



        #region SD_MSalearea

        [WebMethod]
        public int SD_MSalearea_Insert
            (
                string varCode,
                string varDescription,
                short varSalesOrganizationID,
                short varDistributionChannelID,
                short varSalesTerritoryID,
                short varCreditControlAreaID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varSaleAreaCode)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_MSalearea();
            return BL_SalesDistribution.SalesDistribution.clsMSalearea.Insert(Session,
            varCode, varDescription, varSalesOrganizationID, varDistributionChannelID, varSalesTerritoryID, varCreditControlAreaID,
            varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varSaleAreaCode);
        }

        [WebMethod]
        public int SD_MSalearea_Update
            (
                int varSaleAreaID,
                string varCode,
                string varDescription,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varSalesTerritoryID,
                int varCreditControlAreaID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_MSalearea();
            return BL_SalesDistribution.SalesDistribution.clsMSalearea.Update(Session, varSaleAreaID,
            varCode, varDescription, varSalesOrganizationID, varDistributionChannelID, varSalesTerritoryID,
            varCreditControlAreaID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int SD_MSalearea_Delete
            (int varSaleAreaID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_MSalearea();
            return BL_SalesDistribution.SalesDistribution.clsMSalearea.Delete(varSaleAreaID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MSalearea_Search
            (
                string varCode,
                string varDescription,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varSalesTerritoryID,
                int varCreditControlAreaID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_MSalearea();
            return BL_SalesDistribution.SalesDistribution.clsMSalearea.Search(Session,
             varCode, varDescription, varSalesOrganizationID, varDistributionChannelID, varSalesTerritoryID,
             varCreditControlAreaID, out returnDataSet, out returnDataAdapter);

        }

        #endregion



        #region SD_MVolumeRebate

        [WebMethod]
        public int SD_MVolumeRebate_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                out string varVolumeRebateGroupcode,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MVolumeRebateGroup();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MVolumeRebateGroup.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, out varVolumeRebateGroupcode, SQL_MyDataSet_LanguageSetting_Information);
        }


        [WebMethod]
        public int SD_MVolumeRebate_Update
            (
                int varVolumeRebateGroupID,
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MVolumeRebateGroup();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MVolumeRebateGroup.Update(Session, varVolumeRebateGroupID, varCode, varDescription, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int SD_MVolumeRebate_Delete
            (int varUOMGroupID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MVolumeRebateGroup();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MVolumeRebateGroup.Delete(varUOMGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MVolumeRebate_Search
             (
                 string varCode,
                 string varDescription,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MVolumeRebateGroup();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MVolumeRebateGroup.Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MVolumeRebate_QuickSearch
             (
                 string varCodeDescription,
                 byte varSituationID,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MVolumeRebateGroup();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MVolumeRebateGroup.QuickSearch(Session, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        #endregion



        #region SD_MCustomerGroup

        [WebMethod]
        public int SD_MCustomerGroup_Insert
            (
                string varCode,
                string varDescription,
                int varParentCustomerGroupID,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
                out string varCustomerGroupCode,
             DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerGroup();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerGroup.Insert(Session, varCode, varDescription, varParentCustomerGroupID, varIsPrimary, varAutomaticNumberingSystem, out varCustomerGroupCode, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int SD_MCustomerGroup_Update
            (
                int varCustomerGroupID,
                string varCode,
                string varDescription,
                int varParentCustomerGroupID,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerGroup();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerGroup.Update(Session, varCustomerGroupID, varCode, varDescription, varParentCustomerGroupID, varIsPrimary, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int SD_MCustomerGroup_Delete
            (int varCustomerGroupID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerGroup();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerGroup.Delete(varCustomerGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MCustomerGroup_Search
            (
                string varCode,
                string varDescription,
                int varParentCustomerGroupID,
                bool varIsPrimary,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerGroup();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerGroup.Search(Session, varCode, varDescription, varParentCustomerGroupID, varIsPrimary, varShowAll, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MCustomerGroup_QuickSearch
            (
                 string varCodeDescription,
                 int varCustomerGroupID,
                 byte varSituationID,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerGroup();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerGroup.SD_MCustomerGroup_QuickSearch(Session, varCodeDescription, varCustomerGroupID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_SD_MCustomerGroup_IsMapped
            (
               int varCustomerGroupID
            )
        {
            bool retValue;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerGroup();
            retValue = BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerGroup.Check_SD_MCustomerGroup_IsMapped(varCustomerGroupID);
            return retValue;
        }
        [WebMethod]
        public bool Check_SD_MCustomerGroup_Islast
            (
               int varCustomerGroupID
            )
        {
            bool retValue;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerGroup();
            retValue = BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerGroup.Check_SD_MCustomerGroup_Islast(varCustomerGroupID);
            return retValue;
        }
        #endregion



        #region SD_MCustomerCategory

        [WebMethod]
        public int SD_MCustomerCategory_Insert
            (
                string varCode,
                string varDescription,
                int varParentCustomerCategoryID,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
                out string varCustomerCategoryCode,
             DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerCategory();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerCategory.Insert(Session, varCode, varDescription, varParentCustomerCategoryID, varIsPrimary, varAutomaticNumberingSystem, out varCustomerCategoryCode, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int SD_MCustomerCategory_Update
            (
                int varCustomerCategoryID,
                string varCode,
                string varDescription,
                int varParentCustomerCategoryID,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerCategory();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerCategory.Update(Session, varCustomerCategoryID, varCode, varDescription, varParentCustomerCategoryID, varIsPrimary, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int SD_MCustomerCategory_Delete
            (int varCustomerCategoryID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerCategory();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerCategory.Delete(varCustomerCategoryID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MCustomerCategory_Search
            (
                string varCode,
                string varDescription,
                int varParentCustomerCategoryID,
                bool varIsPrimary,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerCategory();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerCategory.Search(Session, varCode, varDescription, varParentCustomerCategoryID, varIsPrimary, varShowAll, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MCustomerCategory_QuickSearch
            (
                 string varCodeDescription,
                 int varCustomerCategoryID,
                 byte varSituationID,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerCategory();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerCategory.SD_MCustomerCategory_QuickSearch(Session, varCodeDescription, varCustomerCategoryID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_SD_MCustomerCategory_IsMapped
            (
               int varCustomerCategoryID
            )
        {
            bool retValue;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerCategory();
            retValue = BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerCategory.Check_SD_MCustomerCategory_IsMapped(varCustomerCategoryID);
            return retValue;
        }

        [WebMethod]
        public bool Check_SD_MCustomerCategory_IsLast
            (
               int varCustomerCategoryID
            )
        {
            bool retValue;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomerCategory();
            retValue = BL_SalesDistribution.SalesDistribution.ClsSD_MCustomerCategory.Check_SD_MCustomerCategory_Islast(varCustomerCategoryID);
            return retValue;
        }
        #endregion



        #region SD_MShippingPoint

        [WebMethod]
        public int SD_MShippingPoint_Insert
            (

                string varCode,
                string varDescription,
                int varCalendarID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varShippingPointCode)
        {
            //BL_Admin.Admin.ClsAdmin_MRole.Insert
            BL_SalesDistribution.SalesDistribution.Initialize_MShippingPoint();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MShippingPoint.Insert(Session, varCode, varDescription, varCalendarID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varShippingPointCode);
        }

        [WebMethod]
        public int SD_MShippingPoint_Update
            (
                int varShippingPointID,
                string varCode,
                string varDescription,
                int varCalendarID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_MShippingPoint();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MShippingPoint.Update(Session, varShippingPointID, varCode, varDescription, varCalendarID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int SD_MShippingPoint_Delete
            (int varShippingPointID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_MShippingPoint();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MShippingPoint.Delete(varShippingPointID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MShippingPoint_Search
            (
                string varCode,
                string varDescription,
                int varCalendarID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_MShippingPoint();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MShippingPoint.Search(Session, varCode, varDescription, varCalendarID, out returnDataSet, out returnDataAdapter);

        }

        #endregion



        #region SD_MSalesOrganization

        [WebMethod]
        public int SD_MSalesOrganization_Insert
            (
                string varCode,
                string varDescription,
                bool varDeactivate,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_ClassManagementLanguage_Information,
                DataSet SQL_MyDataSet_Address_Information,
                out string varSalesOrganizationCode
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Insert(Session, varCode, varDescription, varDeactivate,
                                                                                        varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information,
                                                                                        SQL_MyDataSet_ClassManagementLanguage_Information, SQL_MyDataSet_Address_Information, out varSalesOrganizationCode);
        }

        [WebMethod]
        public int SD_MSalesOrganization_Update
            (

                int varSalesOrganizationID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Address_Information,
                DataSet SQL_MyDataSet_ClassManagementLanguage_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Update(Session, varSalesOrganizationID,
                                                                                        varCode, varDescription, varDeactivate,
                                                                                        varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Address_Information,
                                                                                        SQL_MyDataSet_ClassManagementLanguage_Information, SQL_MyDataSet_LanguageSetting_Information);

        }

        [WebMethod]
        public int SD_MSalesOrganization_Delete
            (int varSalesOrganizationID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Delete(varSalesOrganizationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MSalesOrganization_Search
            (
                int varSalesOrganizationID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Search(Session, varSalesOrganizationID, varCode, varDescription, varDeactivate, varShowAll, out returnDataSet, out returnDataAdapter);
        }

        //Grid New Code
        [WebMethod]
        public DataSet SD_MSalesOrganization_Search_Detail_Information
            (int varSalesOrganizationID)
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Search_Detail_Information(Session, varSalesOrganizationID);
            return Sql_MyDataSet;
        }
        //Grid New Code

        [WebMethod]
        public bool SD_MSalesOrganization_Check_SalesOrganization_IsMapped
            (
               int varSalesOrganizationID
            )
        {
            bool retValue;
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            retValue = BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SalesOrganization_IsMapped(varSalesOrganizationID);
            return retValue;
        }

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MSalesOrganization_WithUser_Search
        //    (
        //        int varOrganizationUnitID,
        //        int varSalesOrganizationID,
        //        string varCodeDescription,
        //        int varExcludeSalesOrganizationID,
        //        out DataSet returnDataSet,
        //        out SqlDataAdapter returnDataAdapter)
        //{
        //    BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
        //    return BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.SD_MSalesOrganization_WithUser_Search(Session, varOrganizationUnitID, varSalesOrganizationID, varCodeDescription, varExcludeSalesOrganizationID, out returnDataSet, out returnDataAdapter);
        //}

        [WebMethod]
        public bool SD_MSalesOrganization_check_SD_msalesorganization_distributionchannel_mapped
            (
                int varSalesOrganizationID,
                int varDistributionChannelID
            )
        {
            bool retValue;
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            retValue = BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_msalesorganization_distributionchannel_mapped(varSalesOrganizationID, varDistributionChannelID);
            return retValue;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MSalesOrganization_QuickSearch
            (
                 int varCompanyID,
                 int varOrganizationUnitID,
                 int varSalesOrganizationID,
                 string varCodeDescription,
                 bool varDeactivate,
                 bool varShowAll,
                 byte varSituationID,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.SD_MSalesOrgnaization_QuickSearch(Session, varCompanyID, varOrganizationUnitID, varSalesOrganizationID, varCodeDescription, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_SD_MSalesOrganization_Deactivate
            (
               int varSalesOrganizationID
            )
        {
            bool retValue;
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            retValue = BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID);
            return retValue;
        }

        #endregion



        #region SD_Tcontractsaleorder

        //[WebMethod]
        //public int SD_Tcontractsaleorder_Insert
        //    (
        //        int varOrganizationUnitID,
        //        byte varStatusID,
        //        int varNumberingsystemID,
        //        int varSalesOrganizationID,
        //        int varDistributionChannelID,
        //        byte varContracttypeID,
        //        string varTransactionnumber,
        //        byte varAmendmentNo,
        //        DateTime varTransactiondate,
        //        string varReferenceEntryNumber,
        //        DateTime varEntryDate,
        //        int varCustomerID,
        //        int varCustomerBranchID,
        //        string varContactPerson,
        //        string varCustomerPONo,
        //        DateTime varCustomerPODate,
        //        int varPayTermID,
        //        int varGroupTCDID,
        //        DateTime varPricingDate,
        //        byte varCurrencyID,
        //        decimal varExchangeRate,
        //        int varOpportunityID,
        //        int varOpportunityReferenceID,
        //        int varSalePersonEmployeeID,
        //        short varRefDocSoftwareSubComponentID,
        //        int varRefDocID,
        //        int varRefDocReferenceID,
        //        string varContractName,
        //        int varShortCloseReasonUserDefineTypeID,
        //        bool varChangeRateAtSO,
        //        string varRemark,
        //        bool varAutomaticNumberingSystem,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information,
        //        bool varAuthorize,
        //        bool varAmend,
        //        out string varContractSaleOrderTransactionNumber,
        //        out int varContractSaleOrderID,
        //        out int varContractSaleOrderReferenceID
        //    )
        //{
        //    BL_SalesDistribution.SalesDistribution.Initialize_SD_Tcontractsaleorder();
        //    return BL_SalesDistribution.SalesDistribution.ClsSD_Tcontractsaleorder.Insert(Session,
        //        varOrganizationUnitID, varStatusID, varNumberingsystemID, varSalesOrganizationID,
        //        varDistributionChannelID, varContracttypeID, varTransactionnumber, varAmendmentNo,
        //        varTransactiondate, varReferenceEntryNumber, varEntryDate, varCustomerID, varCustomerBranchID,
        //        varContactPerson, varCustomerPONo, varCustomerPODate, varPayTermID, varGroupTCDID, varPricingDate,
        //        varCurrencyID, varExchangeRate, varOpportunityID, varOpportunityReferenceID,
        //        varSalePersonEmployeeID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID,
        //        varContractName, varShortCloseReasonUserDefineTypeID, varChangeRateAtSO, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information,
        //        SQL_MyDataSet_LanguageSetting_Information, varAuthorize, varAmend,
        //        out varContractSaleOrderTransactionNumber, out varContractSaleOrderID,
        //        out varContractSaleOrderReferenceID);
        //}

        //[WebMethod]
        //public int SD_Tcontractsaleorder_Update
        //    (
        //        int varContractSaleOrderID,
        //        int varReferenceID,
        //        byte varContracttypeID,
        //        string varTransactionnumber,
        //        byte varAmendmentNo,
        //        DateTime varTransactiondate,
        //        string varReferenceEntryNumber,
        //        DateTime varEntryDate,
        //        int varCustomerID,
        //        int varCustomerBranchID,
        //        string varContactPerson,
        //        string varCustomerPONo,
        //        DateTime varCustomerPODate,
        //        int varPayTermID,
        //        int varGroupTCDID,
        //        DateTime varPricingDate,
        //        byte varCurrencyID,
        //        decimal varExchangeRate,
        //        int varOpportunityID,
        //        int varOpportunityReferenceID,
        //        int varSalePersonEmployeeID,
        //        string varContractName,
        //        bool varChangeRateAtSO,
        //        string varRemark,
        //        bool varAutomaticNumberingSystem,
        //        bool varAuthorize,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information
        //    )
        //{
        //    BL_SalesDistribution.SalesDistribution.Initialize_SD_Tcontractsaleorder();
        //    return BL_SalesDistribution.SalesDistribution.ClsSD_Tcontractsaleorder.Update(Session,
        //        varContractSaleOrderID, varReferenceID,
        //        varContracttypeID, varTransactionnumber, varAmendmentNo, varTransactiondate,
        //        varReferenceEntryNumber, varEntryDate, varCustomerID, varCustomerBranchID, varContactPerson,
        //        varCustomerPONo, varCustomerPODate, varPayTermID, varGroupTCDID, varPricingDate,
        //        varCurrencyID, varExchangeRate, varOpportunityID, varOpportunityReferenceID,
        //        varSalePersonEmployeeID, varContractName, varChangeRateAtSO, varRemark,
        //        varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_Detail_Information,
        //        SQL_MyDataSet_LanguageSetting_Information);
        //}

        //[WebMethod]
        //public int SD_Tcontractsaleorder_Delete
        //    (
        //    int varDropShipSaleOrderID,
        //    int varReferenceID

        //    )
        //{
        //    BL_SalesDistribution.SalesDistribution.Initialize_SD_Tcontractsaleorder();
        //    return BL_SalesDistribution.SalesDistribution.ClsSD_Tcontractsaleorder.Delete(varDropShipSaleOrderID, varReferenceID);
        //}

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_Tcontractsaleorder_Search
        //    (
        //        int varOrganizationUnitID,
        //        int varContractSaleOrderID,
        //        byte varStatusID,
        //        int varNumberingsystemID,
        //        int varSalesOrganizationID,
        //        int varDistributionChannelID,
        //        byte varContracttypeID,
        //        string varTransactionnumber,
        //        byte varAmendmentNo,
        //        bool varAmendmentWise,
        //        DateTime varTransactiondate,
        //        string varReferenceEntryNumber,
        //        DateTime varEntryDate,
        //        int varCustomerID,
        //        int varCustomerBranchID,
        //        string varContactPerson,
        //        string varCustomerPONo,
        //        DateTime varCustomerPODate,
        //        int varPayTermID,
        //        int varGroupTCDID,
        //        DateTime varPricingDate,
        //        byte varCurrencyID,
        //        int varOpportunityID,
        //        int varOpportunityReferenceID,
        //        int varSalePersonEmployeeID,
        //        short varRefDocSoftwareSubComponentID,
        //        int varRefDocID,
        //        int varRefDocReferenceID,
        //        string varContractName,
        //        int varShortCloseReasonUserDefineTypeID,
        //        string varRemark,
        //        out DataSet returnDataSet,
        //        out SqlDataAdapter returnDataAdapter
        //    )
        //{
        //    BL_SalesDistribution.SalesDistribution.Initialize_SD_Tcontractsaleorder();
        //    return BL_SalesDistribution.SalesDistribution.ClsSD_Tcontractsaleorder.Search(Session,
        //        varOrganizationUnitID, varContractSaleOrderID, varStatusID, varNumberingsystemID, varSalesOrganizationID,
        //        varDistributionChannelID, varContracttypeID, varTransactionnumber, varAmendmentNo,
        //        varAmendmentWise, varTransactiondate, varReferenceEntryNumber, varEntryDate, varCustomerID,
        //        varCustomerBranchID, varContactPerson, varCustomerPONo, varCustomerPODate, varPayTermID,
        //        varGroupTCDID, varPricingDate, varCurrencyID, varOpportunityID, varOpportunityReferenceID,
        //        varSalePersonEmployeeID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID,
        //        varContractName, varShortCloseReasonUserDefineTypeID, varRemark, out returnDataSet,
        //        out returnDataAdapter);
        //}

        //[WebMethod]
        //public DataSet SD_Tcontractsaleorder_Search_Detail_Information
        //    (
        //        int varContractSaleOrderDetailID,
        //        int varReferenceID,
        //        int varContractSaleOrderID,
        //        short varRefDocSoftwareSubComponentID,
        //        int varRefDocID,
        //        int varRefDocReferenceID)
        //{
        //    DataSet Sql_MyDataSet;
        //    BL_SalesDistribution.SalesDistribution.Initialize_SD_Tcontractsaleorder();
        //    Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_Tcontractsaleorder.Search_Detail_Information(Session, varContractSaleOrderDetailID, varReferenceID, varContractSaleOrderID,
        //        varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID);
        //    return Sql_MyDataSet;
        //}


        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_Tcontractsaleorder_QuickSearch
        //    (
        //        int varCompanyID,
        //        int varOrganizationUnitID,
        //        int varContractSaleOrderID,
        //        byte varStatusID,
        //        string varTransactionnumber,
        //        short varRefDocSoftwaresubcomponentID,
        //        byte varSituationID,
        //        out SqlDataAdapter returnDataAdapter,
        //        out DataSet returnDataSet
        //    )
        //{
        //    BL_SalesDistribution.SalesDistribution.Initialize_SD_Tcontractsaleorder();
        //    return BL_SalesDistribution.SalesDistribution.ClsSD_Tcontractsaleorder.QuickSearch(Session,
        //        varCompanyID, varOrganizationUnitID, varContractSaleOrderID,
        //        varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID,
        //        varSituationID, out returnDataAdapter, out returnDataSet);
        //}

        //[WebMethod]
        //public byte SD_Tcontractsaleorder_SavingValidation
        //    (
        //       int varOrganizationUnitID,
        //       int varSalesOrganizationID
        //    )
        //{
        //    BL_Logistic.Logistic.Initialize_ClsLO_MOrganizationUnit();
        //    BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();

        //    if (varOrganizationUnitID != 0)
        //    {
        //        if (BL_Logistic.Logistic.ClsLO_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
        //        }
        //    }
        //    if (varSalesOrganizationID != 0)
        //    {
        //        if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
        //        }
        //    }
        //    return 0;
        //}

        //[WebMethod]
        //public byte SD_Tcontractsaleorder_SavingValidationDetail
        //    (
        //       int varItemID,
        //       int varUOMID,
        //       int varCompanyID
        //    )
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
        //    BL_Finance.Finance.Initialize_ClsFI_MCompany();
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();

        //    if (varItemID != 0)
        //    {
        //        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_Item_IsDeactivated(varItemID, varCompanyID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
        //        }
        //    }
        //    if (varUOMID != 0)
        //    {
        //        if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM_Deactivate(varUOMID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
        //        }
        //    }
        //    return 0;
        //}


        //#endregion
        #endregion

        #region SD_Tcontractsaleorder

        [WebMethod]
        public int SD_Tcontractsaleorder_Insert
            (
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                byte varContracttypeID,
                string varTransactionnumber,
                byte varAmendmentNo,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCustomerID,
                int varCustomerBranchID,
                string varContactPerson,
                byte varCustomerRefDocTypeID,
                string varCustomerRefDocNo,
                DateTime varCustomerRefDocDate,
                string varCustRefDocDetail,
                int varPayTermID,
                int varGroupTCDID,
                DateTime varPricingDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varOpportunityID,
                int varOpportunityReferenceID,
                int varSalePersonEmployeeID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varContractName,
                int varShortCloseReasonUserDefineTypeID,
                bool varChangeRateAtSO,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize,
                bool varAmend,
                out string varContractSaleOrderTransactionNumber,
                out int varContractSaleOrderID,
                out int varContractSaleOrderReferenceID
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_Tcontractsaleorder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_Tcontractsaleorder.Insert(Session,
                varOrganizationUnitID, varStatusID, varNumberingsystemID, varSalesOrganizationID, varDistributionChannelID,
            varContracttypeID, varTransactionnumber, varAmendmentNo, varTransactiondate, varReferenceEntryNumber, varEntryDate,
            varCustomerID, varCustomerBranchID, varContactPerson, varCustomerRefDocTypeID, varCustomerRefDocNo, varCustomerRefDocDate,
            varCustRefDocDetail, varPayTermID, varGroupTCDID, varPricingDate, varCurrencyID, varExchangeRate, varOpportunityID,
            varOpportunityReferenceID, varSalePersonEmployeeID, varRefDocSoftwareSubComponentID, varRefDocID,
            varRefDocReferenceID, varContractName, varShortCloseReasonUserDefineTypeID, varChangeRateAtSO, varAmount, varTCDAmount,
            varItemTCDAmount, varTCDDiscountAmount, varItemTCDDiscountAmount, varAdjustmentAmount, varSuspenseAmount,
            varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information,
            SQL_MyDataSet_LanguageSetting_Information, varAuthorize, varAmend, out varContractSaleOrderTransactionNumber,
            out varContractSaleOrderID, out varContractSaleOrderReferenceID);
        }

        [WebMethod]
        public int SD_Tcontractsaleorder_Update
            (
                int varContractSaleOrderID,
                int varReferenceID,
                byte varContracttypeID,
                string varTransactionnumber,
                byte varAmendmentNo,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCustomerID,
                int varCustomerBranchID,
                string varContactPerson,
                int varPayTermID,
                int varGroupTCDID,
                DateTime varPricingDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varOpportunityID,
                int varOpportunityReferenceID,
                int varSalePersonEmployeeID,
                string varContractName,
                byte varCustomerRefDocTypeID,
                string varCustomerRefDocNo,
                DateTime varCustomerRefDocDate,
                string varCustRefDocDetail,
                bool varChangeRateAtSO,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_Tcontractsaleorder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_Tcontractsaleorder.Update(Session,
                varContractSaleOrderID, varReferenceID, varContracttypeID, varTransactionnumber, varAmendmentNo, varTransactiondate,
                varReferenceEntryNumber, varEntryDate, varCustomerID, varCustomerBranchID, varContactPerson,
                varPayTermID, varGroupTCDID, varPricingDate, varCurrencyID, varExchangeRate, varOpportunityID,
                varOpportunityReferenceID, varSalePersonEmployeeID, varContractName, varCustomerRefDocTypeID, varCustomerRefDocNo,
                varCustomerRefDocDate, varCustRefDocDetail, varChangeRateAtSO, varRefDocSoftwareSubComponentID,
                varRefDocID, varRefDocReferenceID, varAmount, varTCDAmount, varItemTCDAmount, varTCDDiscountAmount, varItemTCDDiscountAmount,
                varAdjustmentAmount, varSuspenseAmount, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, varAuthorize,
                SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int SD_Tcontractsaleorder_Delete
            (
            int varDropShipSaleOrderID,
            int varReferenceID

            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_Tcontractsaleorder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_Tcontractsaleorder.Delete(varDropShipSaleOrderID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_Tcontractsaleorder_Search
            (
                int varOrganizationUnitID,
                int varContractSaleOrderID,
                byte varStatusID,
                int varNumberingsystemID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                byte varContracttypeID,
                string varTransactionnumber,
                byte varAmendmentNo,
                bool varAmendmentWise,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCustomerID,
                int varCustomerBranchID,
                string varContactPerson,
                byte varCustomerRefDocTypeID,
                string varCustomerRefDocNo,
                DateTime varCustomerRefDocDate,
                string varCustRefDocDetail,
                int varPayTermID,
                int varGroupTCDID,
                DateTime varPricingDate,
                byte varCurrencyID,
                int varOpportunityID,
                int varOpportunityReferenceID,
                int varSalePersonEmployeeID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varContractName,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_Tcontractsaleorder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_Tcontractsaleorder.Search(Session,
                varOrganizationUnitID, varContractSaleOrderID, varStatusID, varNumberingsystemID, varSalesOrganizationID,
                varDistributionChannelID, varContracttypeID, varTransactionnumber, varAmendmentNo, varAmendmentWise,
                varTransactiondate, varReferenceEntryNumber, varEntryDate, varCustomerID, varCustomerBranchID,
                varContactPerson, varCustomerRefDocTypeID, varCustomerRefDocNo, varCustomerRefDocDate,
                varCustRefDocDetail, varPayTermID, varGroupTCDID, varPricingDate,
                varCurrencyID, varOpportunityID, varOpportunityReferenceID, varSalePersonEmployeeID, varRefDocSoftwareSubComponentID,
                varRefDocID, varRefDocReferenceID, varContractName, varShortCloseReasonUserDefineTypeID, varRemark,
                out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet SD_Tcontractsaleorder_Search_Detail_Information
            (
                int varContractSaleOrderDetailID,
                int varReferenceID,
                int varContractSaleOrderID
             )
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_SD_Tcontractsaleorder();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_Tcontractsaleorder.Search_Detail_Information(Session, varContractSaleOrderDetailID, varReferenceID, varContractSaleOrderID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_Tcontractsaleorder_QuickSearch
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varContractSaleOrderID,
                int varReferenceID,
                byte varStatusID,
                int varCustomerID,
                string varTransactionnumber,
                short varRefDocSoftwaresubcomponentID,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_Tcontractsaleorder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_Tcontractsaleorder.QuickSearch(Session,
                varCompanyID, varOrganizationUnitID, varSalesOrganizationID, varDistributionChannelID, varContractSaleOrderID, varReferenceID,
                varStatusID, varCustomerID, varTransactionnumber, varRefDocSoftwaresubcomponentID,
                varSituationID, out returnDataAdapter, out returnDataSet);
        }


        [WebMethod]
        public bool SD_Tcontractsaleorder_Check
            (
                int varContractSaleOrderID,
                int varContractSaleOrderReferenceID,
                string varTransactionNumber,
                int varItemID,
                int varUOMID,
                decimal varContractSaleOrderUnits,
                int varSituationID
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_Tcontractsaleorder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_Tcontractsaleorder.Check_SD_tcontractsaleorder(
                varContractSaleOrderID, varContractSaleOrderReferenceID, varTransactionNumber, varItemID, varUOMID, varContractSaleOrderUnits, varSituationID);
        }


        [WebMethod]
        public byte SD_Tcontractsaleorder_SavingValidation
            (
               int varOrganizationUnitID,
               int varSalesOrganizationID,
               int varGroupTCDID,
               int varPayTermID,
               DateTime varTransactionDate,
               byte varCurrencyID,
               decimal varExchangeRate,
               int varPriceListID
            )
        {
            //BL_Logistic.Logistic.Initialize_ClsLO_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            //BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            //BL_Account.Account.Initialize_ClsACC_MPayTerm();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPayTerm();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            //BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MExchangeRate();

            if (varOrganizationUnitID != 0)
            {
                //if (BL_Logistic.Logistic.ClsLO_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                }
            }
            if (varSalesOrganizationID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
                }
            }
            if (varGroupTCDID != 0)
            {
                //if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
                }
            }
            if (varPayTermID != 0)
            {
                //if (BL_Account.Account.ClsACC_MPayTerm.Check_Acc_mpayterm_Deactivated(0, varPayTermID) == true)
                if (BL_Finance.Finance.ClsFI_ACC_MPayTerm.Check_Acc_mpayterm_Deactivated(0, varPayTermID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight;
                }
            }
            if (varPriceListID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_mpricelist_parent_Deactivated(0, varPriceListID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List;
                }
            }
            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            //varError_Number = BL_Account.Account.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varTransactionDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);
            varError_Number = BL_Finance.Finance.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varTransactionDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent;
                    }
                }
            }

            return 0;
        }

        [WebMethod]
        public byte SD_Tcontractsaleorder_SavingValidationDetail
            (
               int varItemID,
               DateTime varTransactionDate,
               int varUOMID,
               int varCompanyID,
               int OUID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight;
            }
            if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive;
            }
            if (OUID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, objLogin_Information.LoginReferenceID, varCompanyID, OUID, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven;
                }
            }
            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) != true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour;
            }
            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine;
            }
            return 0;
        }


        #endregion


        #region SD_TCustomerComplaints

        [WebMethod]
        public int SD_TCustomerComplaints_Insert
            (

                int varOrganizationUnitID,
                int varSalesOrganizationID,
                int varNumberingsystemID,
                byte varStatusID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varOneTimeRegularID,
                string varCustomer,
                string varContactPerson,
                int varCustomerBranchID,
                int varCustomerID,
                int varAddressClassManagementID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferanceID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                out string varCustomerComplaintTransactionNumber
               )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TCustomerComplaints();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TCustomerComplaints.Insert(Session, varOrganizationUnitID, varSalesOrganizationID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber,
                 varEntryDate, varOneTimeRegularID, varCustomer, varContactPerson, varCustomerBranchID, varCustomerID, varAddressClassManagementID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferanceID, varRemark, varAutomaticNumberingSystem,
                 varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, out varCustomerComplaintTransactionNumber);
        }

        [WebMethod]
        public int SD_TCustomerComplaints_Update
            (
                int varCustomerComplaintID,
                int varReferenceID,
                int varSalesOrganizationID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varOneTimeRegularID,
                string varCustomer,
                string varContactPerson,
                int varCustomerBranchID,
                int varCustomerID,
                int varAddressClassManagementID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferanceID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information
                )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TCustomerComplaints();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TCustomerComplaints.Update(Session, varCustomerComplaintID, varReferenceID, varSalesOrganizationID, varTransactionnumber, varTransactiondate,
                 varReferenceEntryNumber, varEntryDate, varOneTimeRegularID, varCustomerID, varCustomer, varContactPerson, varCustomerBranchID, varAddressClassManagementID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferanceID,
                 varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information);
        }

        [WebMethod]
        public int SD_TCustomerComplaints_Delete
            (int varCustomerComplaintsID,
                int varReferenceID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TCustomerComplaints();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TCustomerComplaints.Delete(varCustomerComplaintsID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TCustomerComplaints_Search
            (
                int varOrganizationUnitID,
                int varCustomerComplaintID,
                int varSalesOrganizationID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                int varCustomerBranchID,
                string varContactPerson,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferanceID,
                string varRemark,
                 out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TCustomerComplaints();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TCustomerComplaints.Search(Session, varOrganizationUnitID, varCustomerComplaintID,
                varSalesOrganizationID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varOneTimeRegularID, varCustomerID,
                 varCustomer, varContactPerson, varCustomerBranchID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferanceID, varRemark, out  returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet SD_TCustomerComplaints_Search_Detail_Information
            (
                int varCustomerComplaintDetailID,
                int varReferenceID,
                int varCustomerComplaintID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varSituationID)
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TCustomerComplaints();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_TCustomerComplaints.Search_Detail_Information(Session, varCustomerComplaintDetailID, varReferenceID, varCustomerComplaintID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TCustomerComplaints_QuickSearch
         (
            int varOrganizationUnitID,
            int varCustomerComplaintID,
            int varReferenceID,
            byte varStatusID,
            string varTransactionnumber,
            byte varSituationID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet Sql_MyDataSet)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TCustomerComplaints();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TCustomerComplaints.QuickSearch(Session, varOrganizationUnitID, varCustomerComplaintID, varReferenceID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out Sql_MyDataSet);
        }


        [WebMethod]
        public byte SD_TCustomerComplaint_SavingValidations
            (
               int varOrganizationUnitID,
               int varSalesOrganizationID,
               int varAddressClassManagementID
            )
        {
            //BL_Logistic.Logistic.Initialize_ClsLO_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_TSaleQuotation();
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();

            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
            }

            if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
            {
                return 0;// (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization;
            }

            if (varAddressClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                if (BL_Admin.Admin.ClsAdmin_MClassManagement.Check_For_Admin_MClassManagement_Deactivate(varAddressClassManagementID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                }
            }

            return 0;
        }

        [WebMethod]
        public byte Check_SD_TCustomerComplaint
            (
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varRefDocDetailID,
                int varItemID,
                int varUOMID,
                decimal varCustomerComplaintUnits,
                byte varSituationID
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TCustomerComplaints();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TCustomerComplaints.Check_SD_TCustomerComplaint(varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varItemID,
                                varUOMID, varCustomerComplaintUnits, varSituationID);
        }

        #endregion

        #region SD_TDropShipReceipt

        [WebMethod]
        public int SD_TDropShipReceipt_Insert
            (
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varDropShipSaleOrderID,
                int varDropShipSaleOrderReferenceID,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSupplier,
                byte varCurrencyID,
                decimal varAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize,
                out string varDropShipReceiptTransactionNumber,
                out int varDropShipReceiptID,
                out int varDropShipReceiptReferenceID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TDropShipReceipt();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TDropShipReceipt.Insert(Session, varOrganizationUnitID, varStatusID,
            varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber,
            varEntryDate, varSalesOrganizationID, varDistributionChannelID, varDropShipSaleOrderID, varDropShipSaleOrderReferenceID, varOnetimeRegularID, varSupplierID, varSupplier, varCurrencyID, varAmount, varRemark,
            varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize, out varDropShipReceiptTransactionNumber,
            out varDropShipReceiptID, out varDropShipReceiptReferenceID);
        }

        [WebMethod]
        public int SD_TDropShipReceipt_Update
            (
                int varDropShipReceiptID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varDropShipSaleOrderID,
                int varDropShipSaleOrderReferenceID,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSupplier,
                byte varCurrencyID,
                decimal varAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateRefDocData,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
             ) //Grid New Code))
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TDropShipReceipt();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TDropShipReceipt.Update(Session, varDropShipReceiptID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varDropShipSaleOrderID, varDropShipSaleOrderReferenceID, varOnetimeRegularID, varSupplierID, varSupplier, varCurrencyID, varAmount, varRemark, varAutomaticNumberingSystem, varUpdateRefDocData, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TDropShipReceipt_Search
            (
                int varOrganizationUnitID,
                int varDropShipReceiptID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varDropShipSaleOrderID,
                int varDropShipSaleOrderReferenceID,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSupplier,
                byte varCurrencyID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TDropShipReceipt();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TDropShipReceipt.Search(Session, varOrganizationUnitID,
            varDropShipReceiptID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate,
            varReferenceEntryNumber, varEntryDate, varSalesOrganizationID, varDistributionChannelID, varDropShipSaleOrderID, varDropShipSaleOrderReferenceID, varOnetimeRegularID, varSupplierID, varSupplier, varCurrencyID,
            varRemark, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet SD_TDropShipReceipt_Search_Detail_Information
            (
               int varOrganizationUnitID,
                  int varDropshipReceiptDetailID,
                  int varDropshipReceiptID,
                  int varDropshipReceiptReferenceID,
                  int varDropshipSaleOrderID,
                  int varDropshipSaleOrderReferenceID,
                  int varSupplierID,
                  string varSupplierName,
                  byte varCurrencyID,
                  byte varSituationID
)
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TDropShipReceipt();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_TDropShipReceipt.Search_Detail_Information(Session, varOrganizationUnitID, varDropshipReceiptDetailID, varDropshipReceiptID, varDropshipReceiptReferenceID, varDropshipSaleOrderID, varDropshipSaleOrderReferenceID, varSupplierID, varSupplierName, varCurrencyID, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public byte SD_TDropShipReceipt_SavingValidations
            (
               int varOrganizationUnitID,
               int varSalesOrganizationID,
               int varSupplierID,
               int varReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate,
               int varDropShipSaleOrderID,
               int varDropShipSaleOrderReferenceID,
               short varRefDocSoftwaresubcomponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               DateTime varRefDocDate,
            int varPageOrganizationUnitID
            )
        {
            //BL_Logistic.Logistic.Initialize_ClsLO_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            //BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();

            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve;
            }
            if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen;
            }
            if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(0, varSupplierID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
            }

            if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination), Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Supplier_Suspense), varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour;
            }
            if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination), Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Trading_Stock), varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive;
            }

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            bool varIsValid = false;
            byte varOutPutSituationID = 0;

            SearchResult = BL_SalesDistribution.SalesDistribution.ClsSD_TDropShipReceipt.Check_SD_TDropshipReceipt(varDropShipSaleOrderID, varDropShipSaleOrderReferenceID, varTransactionDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out varOutPutSituationID, out varIsValid);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                switch (varOutPutSituationID)
                {
                    case (byte)BL_Common.Common.Enum_SituationID.One:
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;

                }
            }
            else
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
            }


            return 0;
        }


        [WebMethod]
        public byte SD_TDropShipReceipt_SavingValidations_Grid
            (
               int varReferenceID,
               int varCompanyID,
               int varItemID,
               int varUOMID,
               decimal varReceivedQuantity,
               decimal varPOQuantity,
               short varRefDocSoftwaresubcomponentID,
               byte varCurrencyID,
               byte varItemNatureID,
               DateTime varTransactionDate,
               byte varAccountDefinationUsageTypeID,
               int varPageOrganizationUnitID

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_CompanyConfiguration();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            //BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item;
            }

            //if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem_CompanyConfiguration.Check_For_MM_MITEM_CompanyConfiguration_Deactivate(varItemID, varCompanyID) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
            //}

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
            }
            //if (varItemID != 0)  COMMENTED AS WHEN ONE TIME ITEM PROVIDED ... ACCOUNT CHECKING WAS UNHANDLED..
            //{
            if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, varRefDocSoftwaresubcomponentID, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, varAccountDefinationUsageTypeID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return 0;// (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item_COGSAccount;
            }
            //}
            if (varReceivedQuantity == Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
            }
            if (varReceivedQuantity > varPOQuantity)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
            }



            return 0;
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TDropShipReceipt_QuickSearch
        (
                int varCompanyID,
                int varOrganizationUnitID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varDropshipReceipID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet Sql_MyDataSet)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TDropShipReceipt();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TDropShipReceipt.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varSalesOrganizationID, varDistributionChannelID, varDropshipReceipID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out Sql_MyDataSet);
        }


        #endregion

        #region SD_TDropshipSaleOrder

        [WebMethod]
        public int SD_TDropshipSaleOrder_Insert
            (
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varSalesPersonID,
                int varOrderTypeUserDefineTypeID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varCustomerRefDocTypeID,
                string varCustomerRefDocNo,
                DateTime varCustomerRefDocDate,
                string varCustRefDocDetail,
                byte varOnetimeRegularID,
                int varCustomerID,
                int varCustomerBranchID,
                string varCustomer,
                int varClassManagementID,
                string varContactPerson,
                int varPayTermID,
                byte varCurrencyID,
                decimal varExchangeRate,
                DateTime varPricingDate,
                int varGroupTCDID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                bool varAuthorize,
                out string varDropShipSaleOrderTransactionNumber,
                out int varDropShipSaleOrderID,
                out int varDropShipSaleOrderReferenceID
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_TDropshipSaleOrder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TDropshipSaleOrder.Insert(Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNo, varEntryDate, varSalesOrganizationID, varDistributionChannelID, varSalesPersonID, varOrderTypeUserDefineTypeID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varCustomerRefDocTypeID, varCustomerRefDocNo, varCustomerRefDocDate, varCustRefDocDetail, varOnetimeRegularID, varCustomerID, varCustomerBranchID, varCustomer, varClassManagementID, varContactPerson, varPayTermID, varCurrencyID, varExchangeRate, varPricingDate, varGroupTCDID, varAmount, varTCDAmount, varItemTCDAmount, varAdjustmentAmount, varSuspenseAmount, varTCDDiscountAmount, varItemTCDDiscountAmount, varShortCloseReasonUserDefineTypeID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, varAuthorize, out varDropShipSaleOrderTransactionNumber, out varDropShipSaleOrderID, out varDropShipSaleOrderReferenceID);
        }

        [WebMethod]
        public int SD_TDropshipSaleOrder_Update
            (
                int varDropShipSaleOrderID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varSalesPersonID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varOrderTypeUserDefineTypeID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varCustomerRefDocTypeID,
                string varCustomerRefDocNo,
                DateTime varCustomerRefDocDate,
                string varCustRefDocDetail,
                byte varOnetimeRegularID,
                int varCustomerID,
                int varCustomerBranchID,
                string varCustomer,
                int varClassManagementID,
                string varContactPerson,
                int varPayTermID,
                byte varCurrencyID,
                decimal varExchangeRate,
                DateTime varPricingDate,
                int varGroupTCDID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_TDropshipSaleOrder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TDropshipSaleOrder.Update(Session, varDropShipSaleOrderID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNo, varEntryDate, varSalesPersonID, varSalesOrganizationID, varDistributionChannelID, varOrderTypeUserDefineTypeID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varCustomerRefDocTypeID, varCustomerRefDocNo, varCustomerRefDocDate, varCustRefDocDetail, varOnetimeRegularID, varCustomerID, varCustomerBranchID, varCustomer, varClassManagementID, varContactPerson, varPayTermID, varCurrencyID, varExchangeRate, varPricingDate, varGroupTCDID, varAmount, varTCDAmount, varItemTCDAmount, varTCDDiscountAmount, varItemTCDDiscountAmount, varAdjustmentAmount, varSuspenseAmount, varRemark, varAutomaticNumberingSystem, varAuthorize, varUpdateReferenceData, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information);
        }

        [WebMethod]
        public int SD_TDropshipSaleOrder_Delete
            (
            int varDropShipSaleOrderID,
            int varReferenceID

            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_TDropshipSaleOrder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TDropshipSaleOrder.Delete(varDropShipSaleOrderID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TDropshipSaleOrder_Search
            (
                 int varOrganizationUnitID,
                int varDropShipSaleOrderID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varSalesPersonEmployeeID,
                int varOrderTypeUserDefineTypeID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varCustomerRefDocTypeID,
                string varCustomerRefDocNo,
                DateTime varCustomerRefDocDate,
                string varCustRefDocDetail,
                byte varOnetimeRegularID,
                int varCustomerID,
                int varCustomerBranchID,
                string varCustomer,
                string varContactPerson,
                int varPayTermID,
                byte varCurrencyID,
                DateTime varPricingDate,
                int varGroupTCDID,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_SalesDistribution.SalesDistribution.Initialize_SD_TDropshipSaleOrder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TDropshipSaleOrder.Search(Session, varOrganizationUnitID, varDropShipSaleOrderID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNo, varEntryDate, varSalesOrganizationID, varDistributionChannelID, varSalesPersonEmployeeID, varOrderTypeUserDefineTypeID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varCustomerRefDocTypeID, varCustomerRefDocNo, varCustomerRefDocDate, varCustRefDocDetail, varOnetimeRegularID, varCustomerID, varCustomerBranchID, varCustomer, varContactPerson, varPayTermID, varCurrencyID, varPricingDate, varGroupTCDID, varShortCloseReasonUserDefineTypeID, varRemark, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet SD_TDropshipSaleOrder_Search_Detail_Information
            (
                int varOrganizationUnitID,
                int varDropShipSaleOrderDetailID,
                int varReferenceID,
                int varDropShipSaleOrderID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varSituationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_SD_TDropshipSaleOrder();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_TDropshipSaleOrder.Search_Detail_Information(Session, varOrganizationUnitID, varDropShipSaleOrderDetailID, varReferenceID, varDropShipSaleOrderID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varSituationID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public byte SD_TDropshipSaleOrder_SavingValidations
            (
                int varOrganizationUnitID,
               int varSalesOrganizationID,
               int varCustomerID,
               int varDelAddressClassManagementID,
               int varBelAddressClassManagementID,
               int varPaytermID,
               int varPriceListID,
               int varGroupTCDID,
               DateTime varTransactionDate,
               byte varCurrencyID,
               decimal varExchangeRate,
               int varDropShipSaleOrderID,
               int varDropShipSaleOrderReferenceID,
               short varRefDocSoftwaresubcomponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               DateTime varRefDocDate

            )
        {
            //BL_Logistic.Logistic.Initialize_ClsLO_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_TSaleQuotation();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_TDropshipSaleOrder();

            //BL_Account.Account.Initialize_ClsACC_MPayTerm();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPayTerm();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            //BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            //BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MExchangeRate();
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();

            //if (BL_Logistic.Logistic.ClsLO_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine;
            //}
            //if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten;
            //}
            //if (BL_Account.Account.ClsACC_MPayTerm.Check_Acc_mpayterm_Deactivated(0, varPaytermID) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
            //}

            //if (BL_Logistic.Logistic.ClsLO_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
            }

            if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
            {
                return 0;// (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization;
            }

            if (varDelAddressClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                if (BL_Admin.Admin.ClsAdmin_MClassManagement.Check_For_Admin_MClassManagement_Deactivate(varDelAddressClassManagementID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive;
                }
            }
            if (varBelAddressClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                if (BL_Admin.Admin.ClsAdmin_MClassManagement.Check_For_Admin_MClassManagement_Deactivate(varBelAddressClassManagementID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix;
                }
            }
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            bool varIsValid = false;
            byte varOutPutSituationID = 0;

            SearchResult = BL_SalesDistribution.SalesDistribution.ClsSD_TDropshipSaleOrder.Check_SD_TDropShipSaleOrder(varDropShipSaleOrderID, varDropShipSaleOrderReferenceID, varTransactionDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out varOutPutSituationID, out varIsValid);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                switch (varOutPutSituationID)
                {
                    case (byte)BL_Common.Common.Enum_SituationID.One:
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree;
                    case (byte)BL_Common.Common.Enum_SituationID.Two:
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour;

                }
            }
            else
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
            }




            if (varPaytermID != 0)
            {
                //if (BL_Account.Account.ClsACC_MPayTerm.Check_Acc_mpayterm_Deactivated(0, varPaytermID) == true)
                if (BL_Finance.Finance.ClsFI_ACC_MPayTerm.Check_Acc_mpayterm_Deactivated(0, varPaytermID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_PayTerm;
                }
            }

            if (varGroupTCDID != 0)
            {
                //if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD;
                }
            }
            if (varPriceListID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_mpricelist_parent_Deactivated(0, varPriceListID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List;
                }
            }
            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            //varError_Number = BL_Account.Account.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varTransactionDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);
            varError_Number = BL_Finance.Finance.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varTransactionDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent;
                    }
                }
            }



            return 0;
        }


        [WebMethod]
        public byte SD_TDropshipSaleOrder_SavingValidations_Grid
            (
               System.Web.SessionState.HttpSessionState Session,
               DateTime varTransactionDate,
               int varReferenceID,
               byte varItemNatureID,
               int varCompanyID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varItemID,
               int varUOMID,
               int varPriceListID,
               int varParentPriceListID,
               double varRate,
               DateTime varItemNeedDate
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_CompanyConfiguration();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (varPriceListID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_mpricelist_parent_Deactivated(0, varPriceListID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List;
                }
            }

            if (varItemNeedDate.ToString() != objLogin_Information.NullDate.ToString() && varItemNeedDate < objLogin_Information.ServerDate)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
            }
            if (varItemID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked;
                }
                if (varOrganizationUnitID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit;
                    }
                }

            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure;
            }
            if (varItemID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible;
                }
            }

            return 0;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TDropshipSaleOrder_QuickSearch
        (
                int varOrganizationUnitID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varDropshipSaleOrderID,
                byte varStatusID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet Sql_MyDataSet)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_TDropshipSaleOrder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TDropshipSaleOrder.QuickSearch(Session, varOrganizationUnitID, varSalesOrganizationID, varDistributionChannelID, varDropshipSaleOrderID, varStatusID, varOneTimeRegularID, varCustomerID, varCustomer, varTransactionnumber, varSituationID, out returnDataAdapter, out Sql_MyDataSet);
        }


        #endregion

        //!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!//


        #region SD_TCustomerInquiry

        [WebMethod]
        public int SD_TCustomerInquiry_Insert
            (
                int varOrganizationUnitID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesOrganizationID,
                byte varStatusID,
                int varSalesPersonEmployeeID,
                int varCustomerBranchID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                string varContactPerson,
                string varCustomerReferenceNo,
                DateTime varCustomerReferenceDate,
                DateTime varCustomerInquiryValidTill,
                byte varCurrencyID,
                byte varCrosscorrespondencemodeID,
                string varParticulars,
                bool varAutomaticNumberingSystem,
                int varAddressClassID,
                int varcontactClassID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_AddressContactDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
            //DataSet SQL_MyDataSet_ClassManagementLanguage_Information,
            //DataSet SQL_MyDataSet_ItemAttribute_Information,
                bool varAuthorize,
                out string varCustomerInquiryTransactionNumber,
                out int varCustomerInquiryID,
                out int varCustomerInquiryReferenceID
            )
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TCustomerInquiry();

            return BL_SalesDistribution.SalesDistribution.ClsSD_TCustomerInquiry.Insert(Session,
            varOrganizationUnitID, varNumberingsystemID, varTransactionNumber,
            varTransactionDate, varReferenceEntryNumber, varEntryDate, varSalesOrganizationID, varStatusID, varSalesPersonEmployeeID, varCustomerBranchID,
            varOneTimeRegularID, varCustomerID, varCustomer, varContactPerson, varCustomerReferenceNo, varCustomerReferenceDate, varCustomerInquiryValidTill,
            varCurrencyID, varCrosscorrespondencemodeID, varParticulars,
            varAutomaticNumberingSystem, varAddressClassID, varcontactClassID, SQL_MyDataSet_Detail_Information,
            SQL_MyDataSet_AddressContactDetail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize, out  varCustomerInquiryTransactionNumber, out varCustomerInquiryID, out varCustomerInquiryReferenceID);

        }

        [WebMethod]
        public int SD_TCustomerInquiry_Update
                (

                    int varCustomerInquiryID,
                    int varReferenceID,
                    string varTransactionNumber,
                    DateTime varTransactionDate,
                    string varReferenceEntryNumber,
                    DateTime varEntryDate,
                    int varSalesOrganizationID,
                    int varSalesPersonEmployeeID,
                    byte varOneTimeRegularID,
                    int varCustomerID,
                    string varCustomer,
                    string varContactPerson,
                    int varCustomerBranchID,
                    string varCustomerReferenceNo,
                    DateTime varCustomerReferenceDate,
                    DateTime varCustomerInquiryValidTill,
                    byte varCurrencyID,
                    byte varCrosscorrespondencemodeID,
                    string varRemark,
                    bool varAutomaticNumberingSystem,
                    int varAddressClassID,
                    int varcontactClassID,
                    DataSet SQL_MyDataSet_Detail_Information,
                    DataSet SQL_MyDataSet_AddressContactDetail_Information,
                    DataSet SQL_MyDataSet_LanguageSetting_Information,
            //DataSet SQL_MyDataSet_ClassManagementLanguage_Information,
            //DataSet SQL_MyDataSet_ItemAttribute_Information,
                    bool varAuthorize)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TCustomerInquiry();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TCustomerInquiry.Update(Session, varCustomerInquiryID, varReferenceID, varTransactionNumber,
            varTransactionDate, varReferenceEntryNumber, varEntryDate, varSalesOrganizationID, varSalesPersonEmployeeID, varOneTimeRegularID,
            varCustomerID, varCustomer, varContactPerson, varCustomerBranchID, varCustomerReferenceNo, varCustomerReferenceDate, varCustomerInquiryValidTill,
            varCurrencyID, varCrosscorrespondencemodeID, varRemark, varAutomaticNumberingSystem, varAddressClassID, varcontactClassID,
            SQL_MyDataSet_Detail_Information, SQL_MyDataSet_AddressContactDetail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);

        }

        [WebMethod]
        public int SD_TCustomerInquiry_Delete
            (int varCustomerInquiryID, int varReferenceID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TCustomerInquiry();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TCustomerInquiry.Delete(varCustomerInquiryID, varReferenceID);

        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TCustomerInquiry_Search
            (
            int varOrganizationUnitID,
            int varCustomerInquiryID,
            int varNumberingsystemID,
            string varTransactionNumber,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            int varSalesOrganizationID,
            byte varStatusID,
            int varSalesPersonEmployeeID,
            int varCustomerBranchID,
            DateTime varEntryDate,
            byte varOneTimeRegularID,
            int varCustomerID,
            string varCustomer,
            string varContactPerson,
            string varCustomerReferenceNo,
            DateTime varCustomerReferenceDate,
            DateTime varCustomerInquiryValidTill,
            byte varCurrencyID,
            byte varCrosscorrespondencemodeID,
            string varParticulars,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TCustomerInquiry();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TCustomerInquiry.Search(Session,
           varOrganizationUnitID, varCustomerInquiryID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varSalesOrganizationID,
           varStatusID, varSalesPersonEmployeeID, varCustomerBranchID, varEntryDate, varOneTimeRegularID, varCustomerID, varCustomer, varContactPerson,
           varCustomerReferenceNo, varCustomerReferenceDate, varCustomerInquiryValidTill, varCurrencyID, varCrosscorrespondencemodeID,
           varParticulars, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet SD_TCustomerInquiry_Search_Detail_Information
            (
         int varRFQDetailID,
            int varReferenceID,
         int varCustomerInquiryID)
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TCustomerInquiry();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_TCustomerInquiry.Search_Detail_Information(Session, varRFQDetailID, varReferenceID, varCustomerInquiryID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public DataSet SD_TCustomerInquiry_Search_Scheduling_Information
            (
             int varModuleID,
             int varModuleReferenceID,
             bool varIncludeTCDDetail,
             int varGroupTCDID)
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TCustomerInquiry();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_TCustomerInquiry.Search_CostCenter_Scheduling_GroupTCDDetail_Information(Session, varModuleID, varModuleReferenceID, varIncludeTCDDetail, varGroupTCDID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TCustomerInquiry_QuickSearch
        (
                int varOrganizationUnitID,
                int varSalesOrganizationID,
                int varReferenceID,
                int varCustomerInquiryID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TCustomerInquiry();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TCustomerInquiry.QuickSearch(Session,
            varOrganizationUnitID, varSalesOrganizationID, varReferenceID, varCustomerInquiryID, varStatusID, varTransactionnumber, varSituationID, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public byte SD_TCustomerInquiry_SavingValidations
            (
               int varOrganizationUnitID,
               int varSalesOrganizationID,
               int varClassManagementAddressID,
               int varClassManagementContactID,
               int varCustomerID
            )
        {
            //BL_Logistic.Logistic.Initialize_ClsLO_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredTwentySix;
            }
            if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFortyOne;
            }
            if (varClassManagementAddressID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                if (BL_Admin.Admin.ClsAdmin_MClassManagement.Check_For_Admin_MClassManagement_Deactivate(varClassManagementAddressID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                }
            }
            if (varClassManagementContactID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                if (BL_Admin.Admin.ClsAdmin_MClassManagement.Check_For_Admin_MClassManagement_Deactivate(varClassManagementContactID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
                }
            }
            //if (varCustomerID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            //{
            //    if (BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Check_SD_MCustomer_Deactivate(varCustomerID, objLogin_Information.LoginCompanyID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
            //    }

            //}
            return 0;
        }


        [WebMethod]
        public byte SD_TCustomerInquiry_SavingValidations_Grid
            (
               System.Web.SessionState.HttpSessionState Session,
               DateTime varTransactionDate,
               int varReferenceID,
               int varOrganizationUnitID,
               byte varItemNatureID,
               int varCompanyID,
               int varItemID,
               int varUOMID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredThirtySix;
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftySix;
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftyEight;
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftySeven;
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredSixty;
                }

            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredThirtySeven;
            }


            return 0;
        }

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MSalesOrganization_QuickSearch
        //    (
        //     
        //        byte varOrganizationLanguageID,
        //        byte varLoginLanguageID,
        //        int varOrganizationUnitID,
        //        int varSalesOrganizationID,
        //        string varCodeDescription,
        //        out SqlDataAdapter returnDataAdapter,
        //        out DataSet returnDataSet
        //    )
        //{

        //    BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TCustomerInquiry();
        //    return BL_SalesDistribution.SalesDistribution.ClsSD_TCustomerInquiry.QuickSearch(varOrganizationLanguageID, varLoginLanguageID, varOrganizationUnitID, varSalesOrganizationID, varCodeDescription, out returnDataAdapter, out returnDataSet);
        //}

        #endregion



        #region SD_TSaleQuotation

        [WebMethod]
        public int SD_TSaleQuotation_Insert
            (
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                byte varAmendmentNo,
                DateTime varEffectiveTo,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varEmployeeID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                int varCustomerBranchID,
                 int varBillingAddressClassManagementID,
                int varDeliveryAddClassManagementID,
                bool varDeliveryAddSameAsBillAddress,
                string varContactPerson,
                int varPayTermID,
                int varGroupTCDID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                string varParticulars,
                string varSubject,
                string varDelivery,
                string varPayment,
                string varPrice,
                string varValidity,
                int varDirectOfSalesEmployeeID,
                int varSalesManagerEmployeeID,
                int varOfficeManagerEmployeeID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_ItemWiseTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                bool varAmend,
                bool varAuthorize,
                out string varTransactionCode,
                out int varSalesQuotationID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_TSaleQuotation();

            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleQuotation.Insert(Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactionDate,
                 varAmendmentNo, varEffectiveTo, varReferenceEntryNumber, varEntryDate, varSalesOrganizationID, varDistributionChannelID,
                 varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varEmployeeID, varOneTimeRegularID, varCustomerID, varCustomer, varCustomerBranchID, varBillingAddressClassManagementID, varDeliveryAddClassManagementID, varDeliveryAddSameAsBillAddress,
                 varContactPerson, varPayTermID, varGroupTCDID, varCurrencyID, varExchangeRate, varAmount, varTCDAmount, varItemTCDAmount, varTCDDiscountAmount, varItemTCDDiscountAmount, varAdjustmentAmount, varSuspenseAmount, varParticulars, varSubject,
                varDelivery, varPayment, varPrice, varValidity, varDirectOfSalesEmployeeID, varSalesManagerEmployeeID, varOfficeManagerEmployeeID,
                 varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_ItemWiseTCDDetail_Information,
                 SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, varAmend, varAuthorize, out varTransactionCode, out varSalesQuotationID);
        }

        [WebMethod]
        public int SD_TSaleQuotation_Update
            (
                int varSaleQuotationID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                byte varAmendmentNo,
                DateTime varEffectiveTo,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                 short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varEmployeeID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                int varCustomerBranchID,
                 int varBillingAddressClassManagementID,
                int varDeliveryAddClassManagementID,
                bool varDeliveryAddSameAsBillAddress,
                string varContactPerson,
                int varPayTermID,
                int varGroupTCDID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                string varParticulars,
                string varSubject,
                string varDelivery,
                string varPayment,
                string varPrice,
                string varValidity,
                int varDirectOfSalesEmployeeID,
                int varSalesManagerEmployeeID,
                int varOfficeManagerEmployeeID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_ItemWiseTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                bool varAuthorize,
                bool varUpdateReferenceData)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_TSaleQuotation();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleQuotation.Update(Session, varSaleQuotationID, varReferenceID, varTransactionNumber, varTransactionDate,
                varAmendmentNo, varEffectiveTo, varReferenceEntryNumber, varEntryDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varEmployeeID, varOneTimeRegularID, varCustomerID, varCustomer,
                varCustomerBranchID, varBillingAddressClassManagementID, varDeliveryAddClassManagementID, varDeliveryAddSameAsBillAddress, varContactPerson, varPayTermID, varGroupTCDID, varCurrencyID, varExchangeRate,
                varAmount, varTCDAmount, varItemTCDAmount, varTCDDiscountAmount, varItemTCDDiscountAmount, varAdjustmentAmount, varSuspenseAmount, varParticulars, varSubject,
                varDelivery, varPayment, varPrice, varValidity, varDirectOfSalesEmployeeID, varSalesManagerEmployeeID, varOfficeManagerEmployeeID,
                varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_ItemWiseTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, varAuthorize, varUpdateReferenceData);

        }

        [WebMethod]
        public int SD_TSaleQuotation_Delete
            (int varSaleQuotationID,
                int varReferenceID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_TSaleQuotation();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleQuotation.Delete(varSaleQuotationID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TSaleQuotation_Search
            (
                int varOrganizationUnitID,
                int varSaleQuotationID,
                byte varStatusid,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                byte varAmendmentNo,
                bool varAmendmentWise,
                DateTime varEffectiveTo,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varEmployeeID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                int varCustomerBranchID,
                string varContactPerson,
                int varPayTermID,
                int varGroupTCDID,
                byte varCurrencyID,
                int varShortCloseReasonUserDefineTypeID,
                string varParticulars,
                string varSubject,
                string varDelivery,
                string varPayment,
                string varPrice,
                string varValidity,
                int varDirectOfSalesEmployeeID,
                int varSalesManagerEmployeeID,
                int varOfficeManagerEmployeeID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_SD_TSaleQuotation();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleQuotation.Search(Session, varOrganizationUnitID,
                  varSaleQuotationID, varStatusid, varNumberingsystemID, varTransactionNumber, varTransactionDate,
                  varAmendmentNo, varAmendmentWise, varEffectiveTo, varReferenceEntryNumber, varEntryDate, varSalesOrganizationID, varDistributionChannelID,
                  varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varEmployeeID, varOneTimeRegularID, varCustomerID, varCustomer, varCustomerBranchID,
                  varContactPerson, varPayTermID, varGroupTCDID, varCurrencyID, varShortCloseReasonUserDefineTypeID, varParticulars, varSubject,
                  varDelivery, varPayment, varPrice, varValidity, varDirectOfSalesEmployeeID, varSalesManagerEmployeeID, varOfficeManagerEmployeeID, out returnDataSet, out returnDataAdapter);

        }


        [WebMethod]
        public DataSet SD_TSaleQuotation_Search_Detail_Information
            (
                int varReferenceID,
                int varSaleQuotationDetailID,
                int varSaleQuotationID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varSituationID)
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_SD_TSaleQuotation();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_TSaleQuotation.Search_Detail_Information(Session, varReferenceID, varSaleQuotationDetailID, varSaleQuotationID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TSaleQuotation_QuickSearch
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varSaleQuotationID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                short varRefDocsoftwaresubcomponentID,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_TSaleQuotation();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleQuotation.QuickSearch(Session,
                varCompanyID, varOrganizationUnitID, varSalesOrganizationID, varDistributionChannelID,
                varSaleQuotationID, varReferenceID, varStatusID, varTransactionnumber,
                varRefDocsoftwaresubcomponentID, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public byte SD_TSaleQuotation_SavingValidations
            (
               int varOrganizationUnitID,
               int varSalesOrganizationID,
               int varCustomerID,
               int varDelAddressClassManagementID,
               int varBelAddressClassManagementID,
               int varPaytermID,
               int varPriceListID,
               int varGroupTCDID,
               DateTime varTransactionDate,
               byte varCurrencyID,
               decimal varExchangeRate,
               int varRefDocID,
               int varRefDocReferenceID,
               DateTime varRefDocDate,
               byte varAmendmentNo
            )
        {
            //BL_Logistic.Logistic.Initialize_ClsLO_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_TSaleQuotation();
            //BL_Account.Account.Initialize_ClsACC_MPayTerm();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            //BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            //BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPayTerm();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MExchangeRate();

            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
            }

            if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
            {
                return 0;// (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization;
            }

            if (varRefDocID != 0 && varAmendmentNo == 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_TSaleQuotation.Check_SD_TSaleQuotation_Valid((short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, varRefDocID, varRefDocReferenceID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                }

                if (BL_SalesDistribution.SalesDistribution.ClsSD_TSaleQuotation.Check_SD_TSaleQuotation_Valid((short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, varRefDocID, varRefDocReferenceID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                }
            }
            if (varDelAddressClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                if (BL_Admin.Admin.ClsAdmin_MClassManagement.Check_For_Admin_MClassManagement_Deactivate(varDelAddressClassManagementID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
                }
            }
            if (varBelAddressClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                if (BL_Admin.Admin.ClsAdmin_MClassManagement.Check_For_Admin_MClassManagement_Deactivate(varBelAddressClassManagementID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
                }
            }


            if (varPaytermID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MPayTerm.Check_Acc_mpayterm_Deactivated(0, varPaytermID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_PayTerm;
                }
            }

            if (varGroupTCDID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD;
                }
            }
            if (varPriceListID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_mpricelist_parent_Deactivated(0, varPriceListID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List;
                }
            }
            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            varError_Number = BL_Finance.Finance.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varTransactionDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent;
                    }
                }
            }
            return 0;
        }



        [WebMethod]
        public byte SD_TSaleQuotation_SavingValidations_Grid
            (
               int varReferenceID,
               DateTime varTransactionDate,
               byte varItemNatureID,
               int varCompanyID,
               int varOrganizationUnitID,
               int varItemID,
               int varUOMID,
               int varPriceListID,
               int varParentPriceListID,
               DateTime varItemNeedDate,
               int varGroupTCD
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            //BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();

            if (varItemID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked;
                }
                if (varOrganizationUnitID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit;
                    }
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible;
                }
            }
            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure;
            }


            if (varPriceListID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_mpricelist_parent_Deactivated(0, varPriceListID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List;
                }
            }


            if (varItemNeedDate.ToString() != objLogin_Information.NullDate.ToString() && varItemNeedDate < objLogin_Information.ServerDate)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
            }
            if (varGroupTCD != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCD) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD;
                }
            }

            return 0;
        }

        #endregion

        #region SD_TSaleReturn

        [WebMethod]
        public int SD_TSaleReturn_Insert
            (
            int varOrganizationUnitID,
            int varStatusID,
            int varSalesOrganizationID,
            int varDistributionChannelID,
            int varNumberingsystemID,
            string varTransactionnumber,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            byte varOneTimeRegularID,
            int varCustomerID,
            string varCustomerName,
            int varCustomerBranchID,
            int varClassManagementID,
            string varContactPerson,
            byte varCurrencyID,
            decimal varExchangeRate,
            byte varRoundTypeID,
            int varGroupTCDID,
            int varOtherGroupTCDID,
            int varSalesTypeID,
            byte varReplacementModeID,
            int varSalesSalesPersonEmployeeID,
            int varSalesPersonEmployeeID,
            decimal varAmount,
            decimal varTCDAmount,
            decimal varItemTCDAmount,
            decimal varAdjustmentAmount,
            decimal varSuspenseAmount,
            decimal varTCDDiscountAmount,
            decimal varItemTCDDiscountAmount,
            decimal varOtherTCDAmount,
            byte varPenaltyTypeID,
            int varPenaltySalesPersonEmployeeID,
            decimal varPenaltyAmount,
            DateTime varCustomerDebitCreditNoteDate,
            decimal varCustomerDebitCreditNoteAmount,
            int varCustomerDebitCreditNoteNumberingsystemID,
            string varRemark,
            bool varAuthorize,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
            DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            DataSet SQL_MyDataSet_AddressDetail_Information,
          out string varSaleReturnTransactionNumber,
          out int varSaleReturnID
            )
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleReturn();

            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleReturn.Insert(Session, varOrganizationUnitID, varStatusID, varSalesOrganizationID, varDistributionChannelID,
                            varNumberingsystemID, varTransactionnumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varOneTimeRegularID, varCustomerID, varCustomerName,
                            varCustomerBranchID, varClassManagementID, varContactPerson, varCurrencyID, varExchangeRate, varRoundTypeID, varGroupTCDID, varOtherGroupTCDID, varSalesTypeID, varReplacementModeID, varSalesSalesPersonEmployeeID, varSalesPersonEmployeeID, varAmount, varTCDAmount,
                            varItemTCDAmount, varAdjustmentAmount, varSuspenseAmount, varTCDDiscountAmount, varItemTCDDiscountAmount, varOtherTCDAmount, varPenaltyTypeID, varPenaltySalesPersonEmployeeID, varPenaltyAmount, varCustomerDebitCreditNoteDate, varCustomerDebitCreditNoteAmount, varCustomerDebitCreditNoteNumberingsystemID,
                            varRemark, varAuthorize, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, out varSaleReturnTransactionNumber,
                             out varSaleReturnID);
        }

        [WebMethod]
        public int SD_TSaleReturn_Update
                (
                    int varOrganizationUnitID,
                    int varSaleReturnID,
                    int varReferenceID,
                    string varTransactionnumber,
                    DateTime varTransactionDate,
                    string varReferenceEntryNumber,
                    DateTime varEntryDate,
                    short varRefDocSoftwaresubcomponentID,
                    int varRefDocID,
                    int varRefDocReferenceID,
                    byte varOneTimeRegularID,
                    int varCustomerID,
                    string varCustomerName,
                    int varCustomerBranchID,
                    int varClassManagementID,
                    string varContactPerson,
                    byte varCurrencyID,
                    decimal varExchangeRate,
                    byte varRoundTypeID,
                    int varGroupTCDID,
                    int varOtherGroupTCDID,
                    int varSalesTypeID,
                    byte varReplacementModeID,
                    int varSalesSalesPersonEmployeeID,
                    int varSalesPersonEmployeeID,
                    decimal varAmount,
                    decimal varTCDAmount,
                    decimal varItemTCDAmount,
                    decimal varAdjustmentAmount,
                    decimal varSuspenseAmount,
                    decimal varTCDDiscountAmount,
                    decimal varItemTCDDiscountAmount,
                    decimal varOtherTCDAmount,
                    byte varPenaltyTypeID,
                    int varPenaltySalesPersonEmployeeID,
                    decimal varPenaltyAmount,
                    DateTime varCustomerDebitCreditNoteDate,
                    decimal varCustomerDebitCreditNoteAmount,
                    int varCustomerDebitCreditNoteNumberingsystemID,
                    string varRemark,
                    bool varAuthorize,
                    bool varAutomaticNumberingSystem,
                    bool varUpdateReferenceData,
                  DataSet SQL_MyDataSet_Detail_Information,
                  DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                  DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                  DataSet SQL_MyDataSet_LanguageSetting_Information,
                  DataSet SQL_MyDataSet_AddressDetail_Information
                )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleReturn();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleReturn.Update(Session, varOrganizationUnitID, varSaleReturnID, varReferenceID, varTransactionnumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varOneTimeRegularID, varCustomerID, varCustomerName, varCustomerBranchID, varClassManagementID, varContactPerson, varCurrencyID, varExchangeRate, varRoundTypeID, varGroupTCDID, varOtherGroupTCDID, varSalesTypeID, varReplacementModeID, varSalesSalesPersonEmployeeID, varSalesPersonEmployeeID, varAmount, varTCDAmount, varItemTCDAmount, varAdjustmentAmount, varSuspenseAmount, varTCDDiscountAmount, varItemTCDDiscountAmount, varOtherTCDAmount, varPenaltyTypeID, varPenaltySalesPersonEmployeeID, varPenaltyAmount, varCustomerDebitCreditNoteDate, varCustomerDebitCreditNoteAmount, varCustomerDebitCreditNoteNumberingsystemID, varRemark, varAuthorize, varAutomaticNumberingSystem, varUpdateReferenceData, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information);
        }

        [WebMethod]
        public int SD_TSaleReturn_Delete
            (int varSaleReturnID, int varReferenceID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleReturn();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleReturn.Delete(varSaleReturnID, varReferenceID);

        }
        [WebMethod]
        public bool fn_check_UnitExistForSalesReturn
            (int varBarcodeID,
                  int varBarcodeDetailID,
                  string varBarcodeNo,
                  int varReturnUnits
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleReturn();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleReturn.fn_check_UnitExistForSalesReturn(varBarcodeID, varBarcodeDetailID, varBarcodeNo, varReturnUnits);
        }


        
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TSaleReturn_Search
            (
                int varOrganizationUnitID,
                int varSaleReturnID,
                byte varStatusID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactionDate,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                int varCustomerBranchID,
                string varContactPerson,
                byte varCurrencyID,
                byte varRoundTypeID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                int varSalesTypeID,
                int varSalesSalesPersonEmployeeID,
                int varSalesPersonEmployeeID,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                DateTime varCustomerDebitCreditNoteDate,
                int varCustomerDebitCreditNoteNumberingsystemID,
                string varReversalRemark,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleReturn();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleReturn.Search(Session, varOrganizationUnitID, varSaleReturnID, varStatusID, varSalesOrganizationID, varDistributionChannelID, varNumberingsystemID, varTransactionnumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varReversalTransactionnumber, varReversalTransactionDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varOneTimeRegularID, varCustomerID, varCustomer, varCustomerBranchID, varContactPerson, varCurrencyID, varRoundTypeID, varGroupTCDID, varOtherGroupTCDID, varSalesTypeID, varSalesSalesPersonEmployeeID, varSalesPersonEmployeeID, varPenaltyTypeID, varPenaltySalesPersonEmployeeID, varCustomerDebitCreditNoteDate, varCustomerDebitCreditNoteNumberingsystemID, varReversalRemark, varRemark, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet SD_TSaleReturn_Search_Detail_Information
            (
            int varOrganizationUnitID,
            int varSaleReturnDetailID,
            int varSaleReturnID,
            int varReferenceID,
            short varRefDocSoftwareSubComponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            DataSet varDataSet,
            byte varSituationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleReturn();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_TSaleReturn.Search_Detail_Information(Session, varOrganizationUnitID, varSaleReturnDetailID, varSaleReturnID, varReferenceID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varDataSet, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TSalesReturn_QuickSearch
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varSalesOrganizationID,
                int varSaleReturnID,
                int varSaleReturnReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                int varCustomerID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleReturn();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleReturn.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, varSalesOrganizationID, varSaleReturnID, varSaleReturnReferenceID, varStatusID, varTransactionnumber, varSituationID, varCustomerID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public byte SD_TSaleReturn_SavingValidations
            (
               int varOrganizationUnitID,
               int varSalesOrganizationID,
               int varGroupTCDID,
               int varOtherGroupTCDID,
               int varCustomerID,
               byte varCustomerTypeID,
               int varReferenceID,
               DateTime varSalesReturnDate,
               byte varCurrencyID,
               decimal varExchangeRate,
               short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                DateTime varRefDocDate,
                int varSalesTypeID,
                int varPageOrganizationUnitID

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Logistic.Logistic.Initialize_ClsLO_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MExchangeRate();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleReturn();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSaleType();

            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
            }
            if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
            }
            if (BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Check_SD_MCustomer_Deactivate(varCustomerID, objLogin_Information.LoginCompanyID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty;
            }
            if (varGroupTCDID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
                }
            }
            if (varOtherGroupTCDID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varOtherGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne;
                }
            }
            if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination), varCustomerID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varCustomerTypeID, varSalesReturnDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Customer_Receivable_Account), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine;
            }

            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            varError_Number = BL_Finance.Finance.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varSalesReturnDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour;
                    }
                }
            }

            if (varRefDocID != 0)
            {
                byte varOutPutSituationID;
                bool varValid;

                BL_SalesDistribution.SalesDistribution.ClsSD_TSaleReturn.Check_SD_TSaleReturn(0, 0, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out varOutPutSituationID, out varValid);
                if (varValid == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven;
                }

                if (varRefDocDate != objLogin_Information.NullDate)
                {
                    if (varRefDocDate.Date > varSalesReturnDate.Date)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty;
                    }
                }

            }
            if (varRefDocSoftwaresubcomponentID != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice) && varRefDocSoftwaresubcomponentID != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice))
            {
                if (varSalesTypeID != 0)
                {
                    if (BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.check_SD_MSalesType(varSalesTypeID, objLogin_Information.LoginUserID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), objLogin_Information.LoginCompanyID, varOrganizationUnitID, 0, varSalesReturnDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFive;
                    }
                    if (BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.check_SD_MSalesType(varSalesTypeID, objLogin_Information.LoginUserID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), objLogin_Information.LoginCompanyID, varOrganizationUnitID, 0, varSalesReturnDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightyNine;
                    }
                }

            }


            return 0;
        }



        [WebMethod]
        public byte SD_TSaleReturn_SavingValidations_Grid
            (
              short varSoftwareSubComponentID,
               int varReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate,
               byte varItemNatureID,
               int varCompanyID,
               int varOUID,
               int varItemID,
               int varUOMID,
               int varReasonTypeID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varStorageLocationID,
               short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varRefDocDetailID,
                decimal varPenaltyAmount,
                decimal varSaleReturnUnits,
                byte varOneTimeRegularID,
                int varSalesOrganizationID,
               int varDistributionChannelID,
               int varSalesPersonID,
               byte varPenaltyType,
               int varPageOrganizationUnitID

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            //BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();

            byte varOutPutSituationID;
            bool varValid;

            if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOUID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredThirtySix;
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOUID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftySix;
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOUID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftyEight;
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOUID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftySeven;//for Item Locking
                }


                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredSixty;
                }
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredThirtySeven;
            }

            if (varReasonTypeID != 0 && varRefDocSoftwaresubcomponentID != 3046)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(varSoftwareSubComponentID, varReasonTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                }
            }

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
                }
            }
            //if (varWarehouseID != 0)
            //{
            //    if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
            //    }
            //}
            if (varStorageLocationID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varStorageLocationID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
                }
            }

            BL_SalesDistribution.SalesDistribution.ClsSD_TSaleReturn.Check_SD_TSaleReturn(0, 0, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varItemID, varUOMID, varSaleReturnUnits, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), out varOutPutSituationID, out varValid);

            if (varValid == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight;
            }
            //if (varRefDocSoftwaresubcomponentID != 3046)
            //{
            //    if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination), varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Return_Credit), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight;
            //    }
            //}

            //if (varOUID == varOrganizationUnitID && varRefDocSoftwaresubcomponentID != 3046)
            //{
            //    if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination), varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //    {

            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item;
            //    }
            //}
            //else
            //{
            //    if (varRefDocSoftwaresubcomponentID != 3046)
            //    {
            //        if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination), varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Pending_Stock_Receipt), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //        {
            //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyThree;
            //        }
            //    }
            //}

            //if (varRefDocSoftwaresubcomponentID != 3046)
            //{
            //    if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination), varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.COGS_Account_Credit), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //    {
            //        return 0;//(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item_COGSAccount;
            //    }
            //}

            if (varSalesOrganizationID != 0 && varDistributionChannelID != 0)
            {
                // check for system config parent commission group id..

                int varParentCommissionGroupID = 0, varCommissionGroupID = 0;
                byte varCommissionDependancyID = 0;
                bool varIsCommissionOnCollection, varIsCommissionOfCollectionDaysWithDueDate;

                if (BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Check_SD_Commission_Conditions_Valid(varItemID, varSalesOrganizationID, varDistributionChannelID, varSalesPersonID) == true)
                {
                    BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Get_CommissionGroupDetail(Session, varReferenceID, varCompanyID, varSalesOrganizationID, varDistributionChannelID, varTransactionDate, out varParentCommissionGroupID, out varCommissionGroupID, out varCommissionDependancyID, out varIsCommissionOnCollection, out varIsCommissionOfCollectionDaysWithDueDate);
                    if (varParentCommissionGroupID == 0)
                    {
                        return 0;// (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration;
                    }
                    //check for commission
                    if (varParentCommissionGroupID != 0)
                    {
                        if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM
                            (Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination), varParentCommissionGroupID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, (byte)objLogin_Information.LocalCurrencyID, varOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_salereturn, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                        {
                            return 0;// (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account;
                        }
                        if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination), varParentCommissionGroupID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, (byte)objLogin_Information.LocalCurrencyID, varOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_salereturn, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                        {
                            return 0;// (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account;
                        }
                    }
                }

                if (varPenaltyAmount != 0 && varPenaltyType == Convert.ToByte(BL_Common.Common.Enum_Auto_SD_Penaltytype.Sales_Person))
                {
                    if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MUsageAccountDefination), varParentCommissionGroupID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, (byte)objLogin_Information.LocalCurrencyID, varOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Person_Penalty, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return 0;// (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_Penalty_Account;
                    }
                    if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MUsageAccountDefination), varParentCommissionGroupID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, (byte)objLogin_Information.LocalCurrencyID, varOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Person_Penalty, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return 0;// (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_Penalty_Account;
                    }
                }
            }
            return 0;
        }

        public byte SD_TSaleReturn_SavingValidations_Reverse
            (
               int varSaleReturnID,
               int varReferenceID,
               byte varSituationID

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();

            bool varIsValid = false;
            byte varOutPutSituationID = 0;

            BL_SalesDistribution.SalesDistribution.ClsSD_TSaleReturn.Check_SD_TSaleReturn(varSaleReturnID, varReferenceID, 0, 0, 0, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), out varOutPutSituationID, out varIsValid);

            if (varIsValid == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyThree;
            }

            return 0;
        }

        [WebMethod]
        public byte SD_TSaleReturn_SavingValidations_Grid_Reverse
            (
            //int varSaleReturnID,
               int varReferenceID,
               DateTime varTransactionDate,
               int varCompanyID,
               int varItemID,
               int varUOMID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varStorageLocationID,
               byte varStockTypeID,
               byte varStockSubTypeID,
               byte varStockStatusID,
               decimal varReturnUnits,
               decimal varBaseUOMUnits

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            if (varItemID != 0)
            {

                //For Allow Negative Stock
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                decimal varTotalStock = 0;
                decimal varCostPerItem = 0;

                SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, varStorageLocationID, 0, 0, varItemID, varUOMID, varStockTypeID, varStockSubTypeID, varStockStatusID, out varTotalStock, out varCostPerItem);

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Convert.ToDecimal(varReturnUnits * varBaseUOMUnits) > varTotalStock)
                    {
                        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                        }
                    }
                }
            }
            return 0;
        }
        #endregion



        #region SD_TSaleOrder

        [WebMethod]
        public int SD_TSaleOrder_Insert
            (
                 int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                byte varSaleCategoryID,
                string varTransactionNumber,
                byte varAmendmentNo,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varEmployeeID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                int varCustomerBranchID,
                int varBillingAddressClassManagementID,
                int varDeliveryAddClassManagementID,
                bool varDeliveryAddSameAsBillAddress,
                string varContactPerson,
                byte varCustomerRefDocTypeID,
                string varCustomerRefDocNo,
                string varCustRefDocDetail,
                DateTime varCustomerRefDocDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varGroupTCDID,
                int varPayTermID,
                DateTime varPricingDate,
                int varOpportunityID,
                int varOpportunityReferenceID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                string varDelivery,
                string varPayment,
                string varPrice,
                string varValidity,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                bool varAmend,
                bool varAuthorize,
                out string varSaleOrderTransactionNumber,
                out int varSalesQuotationID,
                 int varSalesTypeID
                )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleOrder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleOrder.Insert(Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varSalesOrganizationID, varDistributionChannelID, varSaleCategoryID, varTransactionNumber, varAmendmentNo, varTransactionDate, varReferenceEntryNumber, varEntryDate, varEmployeeID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varOneTimeRegularID, varCustomerID, varCustomer, varCustomerBranchID, varBillingAddressClassManagementID, varDeliveryAddClassManagementID, varDeliveryAddSameAsBillAddress, varContactPerson,
                varCustomerRefDocTypeID, varCustomerRefDocNo, varCustRefDocDetail, varCustomerRefDocDate, varCurrencyID, varExchangeRate, varGroupTCDID, varPayTermID, varPricingDate, varOpportunityID, varOpportunityReferenceID, varAmount, varTCDAmount, varItemTCDAmount, varAdjustmentAmount, varSuspenseAmount,
                varTCDDiscountAmount, varItemTCDDiscountAmount, varShortCloseReasonUserDefineTypeID, varRemark, varDelivery, varPayment, varPrice, varValidity, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, varAmend, varAuthorize, out varSaleOrderTransactionNumber, out varSalesQuotationID, varSalesTypeID);
        }

        [WebMethod]
        public int SD_TSaleOrder_Update
                (int varSaleOrderID,
                int varReferenceID,
                byte varSaleCategoryID,
                string varTransactionNumber,
                byte varAmendmentNo,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varEmployeeID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                int varCustomerBranchID,
                int varBillingAddressClassManagementID,
                int varDeliveryAddClassManagementID,
                bool varDeliveryAddSameAsBillAddress,
                string varContactPerson,
                byte varCustomerRefDocTypeID,
                string varCustomerRefDocNo,
                string varCustRefDocDetail,
                DateTime varCustomerRefDocDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varGroupTCDID,
                int varPayTermID,
                DateTime varPricingDate,
                int varOpportunityID,
                int varOpportunityReferenceID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                string varRemark,
                string varDelivery,
                string varPayment,
                string varPrice,
                string varValidity,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                bool varAuthorize,
                int varSalesTypeID
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleOrder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleOrder.Update(Session, varSaleOrderID, varReferenceID, varSaleCategoryID, varTransactionNumber, varAmendmentNo, varTransactionDate, varReferenceEntryNumber, varEntryDate, varEmployeeID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varOneTimeRegularID, varCustomerID, varCustomer, varCustomerBranchID, varBillingAddressClassManagementID, varDeliveryAddClassManagementID, varDeliveryAddSameAsBillAddress, varContactPerson, varCustomerRefDocTypeID, varCustomerRefDocNo, varCustRefDocDetail, varCustomerRefDocDate, varCurrencyID, varExchangeRate, varGroupTCDID, varPayTermID, varPricingDate, varOpportunityID, varOpportunityReferenceID, varAmount, varTCDAmount, varItemTCDAmount, varAdjustmentAmount, varSuspenseAmount,
                varTCDDiscountAmount, varItemTCDDiscountAmount, varRemark, varDelivery, varPayment, varPrice, varValidity, varAutomaticNumberingSystem, varUpdateReferenceData, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, varAuthorize,varSalesTypeID);
        }

        [WebMethod]
        public int SD_TSaleOrder_Delete
            (int varSaleOrderID,
            int varReferenceID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleOrder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleOrder.Delete(varSaleOrderID, varReferenceID);

        }
        [WebMethod]
        public string Check(int varID, int varReferenceID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleOrder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleOrder.check(varID, varReferenceID);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TSaleOrder_Search
            (
                int varOrganizationUnitID,
                int varSaleOrderID,
                int varReferenceID,
                byte varStatusID,
                int varNumberingsystemID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                byte varSaleCategoryID,
                string varTransactionNumber,
                byte varAmendmentNo,
                bool varAmendmentWise,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesPersonEmployeeID,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                int varCustomerBranchID,
                string varContactPerson,
                byte varCustomerRefDocTypeID,
                string varCustomerRefDocNo,
                string varCustRefDocDetail,
                DateTime varCustomerRefDocDate,
                byte varCurrencyID,
                int varGroupTCDID,
                int varPayTermID,
                DateTime varPricingDate,
                int varOpportunityID,
                int varOpportunityReferenceID,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                string varDelivery,
                string varPayment,
                string varPrice,
                string varValidity,
                out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter,
                int varSalesTypeID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleOrder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleOrder.Search(Session, varOrganizationUnitID, varSaleOrderID, varReferenceID, varStatusID, varNumberingsystemID, varSalesOrganizationID, varDistributionChannelID, varSaleCategoryID, varTransactionNumber, varAmendmentNo, varAmendmentWise, varTransactionDate, varReferenceEntryNumber, varEntryDate, varSalesPersonEmployeeID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varOneTimeRegularID, varCustomerID, varCustomer, varCustomerBranchID, varContactPerson, varCustomerRefDocTypeID, varCustomerRefDocNo, varCustRefDocDetail, varCustomerRefDocDate, varCurrencyID, varGroupTCDID, varPayTermID, varPricingDate, varOpportunityID, varOpportunityReferenceID, varShortCloseReasonUserDefineTypeID, varRemark, varDelivery, varPayment, varPrice, varValidity, out returnDataSet, out returnDataAdapter, varSalesTypeID);
        }

        [WebMethod]
        public DataSet SD_TSaleOrder_Search_Detail_Information
            (
                int varReferenceID,
                int varSaleOrderDetailID,
                int varSaleOrderID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varSituationID)
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleOrder();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_TSaleOrder.Search_Detail_Information(Session, varReferenceID, varSaleOrderDetailID, varSaleOrderID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TSaleOrder_QuickSearch
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varSalesOrganizationID,
                int varSaleOrderID,
                byte varStatusID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleOrder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleOrder.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varSalesOrganizationID, varSaleOrderID, varStatusID, varTransactionnumber, varOneTimeRegularID, varCustomerID, varCustomer, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public byte SD_TSaleOrder_SavingValidations
            (
               short varSoftwareSubComponentID,
               int varOrganizationUnitID,
               int varSalesOrganizationID,
               int varCustomerID,
               int varClassManagementID,
               int varPaytermID,
               int varParentPriceList,
               int varPriceList,
               int varGroupTCDID,
               int varReasonTypeID,
               DateTime varSalesOrderDate,
               DateTime varRefDocDate,
               byte varAmendmentNo,
               int varSaleOrderID,
               int varSaleOrderReferenceID,
               string varTransactionNumber,
               short varRefDocSoftwaresubcomponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               string varRefDocNo,
               byte varCurrencyID,
               decimal varExchangeRate
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPayTerm();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MExchangeRate();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleOrder();

            byte varOutPutSituationID;
            bool varValid;


            if (varRefDocDate.Date != objLogin_Information.NullDate)
            {
                if (varRefDocDate.Date > varSalesOrderDate.Date)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight;
                }
            }


            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
            }
            if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine;
            }

            if (varPaytermID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MPayTerm.Check_Acc_mpayterm_Deactivated(0, varPaytermID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty;
                }
            }

            if (varReasonTypeID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(varSoftwareSubComponentID, varReasonTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
                }
            }


            if (varGroupTCDID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight;
                }
            }
            if (varPriceList != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_mpricelist_parent_Deactivated(varParentPriceList, varPriceList) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                }
            }
            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            varError_Number = BL_Finance.Finance.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varSalesOrderDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
                    }
                }
            }

            if (varAmendmentNo == 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_TSaleOrder.Check_SD_TSaleOrder(varSaleOrderID, varSaleOrderReferenceID, varTransactionNumber, varSalesOrderDate, 0, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocNo, 0, 0, 0,
                Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out varOutPutSituationID, out varValid) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (varValid == false)
                    {
                        if (varOutPutSituationID == 1)
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive; // FOR SALEORDER AUTHORIZE ( REFERENCE IS UNAuthorized INVALID )
                        }
                        else if (varOutPutSituationID == 4)
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix; // FOR SALE QUOTATION VALIDTILL
                        }
                    }
                }
            }


            return 0;
        }



        [WebMethod]
        public byte SD_TSaleOrder_SavingValidations_Grid
            (
               byte varItemNatureID,
               DateTime varTransactionDate,
               int varReferenceID,
               int varCompanyID,
               int varOrganizationUnitID,
               int varItemID,
               int varUOMID,
               decimal varSaleOrderUnits,
               int varPriceListID,
               int varParentPriceListID,
               double varRate,
               DateTime varItemNeedDate,
               int varGroupTCD,
               DateTime varOrderDate,
               byte varAmendmentNo,
               int varSaleOrderID,
               int varSaleOrderReferenceID,
               string varTransactionNumber,
               short varRefDocSoftwaresubcomponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               string varRefDocNo
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleOrder();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();

            byte varOutPutSituationID;
            bool varValid;

            if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftySeven;//for Item Locking
                }
            }
            if (varRate == Convert.ToDouble(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen;
            }
            if ((varItemNeedDate.Date.ToString() != objLogin_Information.NullDate.Date.ToString() && varItemNeedDate.Date.ToString() != null) && varItemNeedDate.Date < varOrderDate.Date)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
            }

            if (varRefDocID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_TSaleOrder.Check_SD_TSaleOrder(varSaleOrderID, varSaleOrderReferenceID, varTransactionNumber, varOrderDate, varAmendmentNo, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocNo, varItemID, varUOMID, varSaleOrderUnits,
                Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), out varOutPutSituationID, out varValid) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (varValid == false)
                    {
                        if (varOutPutSituationID == 2)
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour; // FOR SALEORDER UNITS CAN NOT BE LESS THAN REFERENCE UNITS WHEN AMENDMENT
                        }
                        else if (varOutPutSituationID == 3)
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree; // FOR SALEORDER UNITS CAN NOT BE MORE THAN REF DOC UNITS
                        }

                    }
                }
            }

            return 0;
        }


        [WebMethod]
        public byte SD_TSaleOrder_SavingValidations_Grid_ForDelete
            (
               int varItemID,
               int varUOMID,
               decimal varSaleOrderUnits,
               DateTime varOrderDate,
               byte varAmendmentNo,
               int varSaleOrderID,
               int varSaleOrderReferenceID,
               string varTransactionNumber,
               short varRefDocSoftwaresubcomponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               string varRefDocNo
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleOrder();

            byte varOutPutSituationID;
            bool varValid;

            if (BL_SalesDistribution.SalesDistribution.ClsSD_TSaleOrder.Check_SD_TSaleOrder(varSaleOrderID, varSaleOrderReferenceID, varTransactionNumber, varOrderDate, varAmendmentNo, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocNo, varItemID, varUOMID, varSaleOrderUnits,
            Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), out varOutPutSituationID, out varValid) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (varValid == false)
                {
                    if (varOutPutSituationID == 2)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven; // FOR DELETE
                    }
                }
            }


            return 0;
        }


        [WebMethod]
        public string Check_Packing_Size(int varPackingSize, int varUnits)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleOrder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleOrder.Check_Packing_Size(varPackingSize, varUnits);
        }


        #endregion

        #region SD_TSaleOrderDispatch
        [WebMethod]
        public int SalesOrderDispatch_Update
          (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
              int varInvoiceChargesID,
              int varReferenceID,
              string varTransactionnumber,
              DateTime varTransactiondate,
              DateTime varEntryDate,
              int varJobDeliveryModeID,
              int varCourierID,
              string varOutgoingCourierAWBNo,
              int varDeliveryPersonID,
              string varMobileNumber,
              int varModifyByID,
              bool varAutomaticNumberingSystem
              )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleOrder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleOrder.SalesOrderDispatch_Update( varSoftwareSubComponentID,
                varInvoiceChargesID, varReferenceID, varTransactionnumber,
                varTransactiondate, varEntryDate, varJobDeliveryModeID, varCourierID, varOutgoingCourierAWBNo,
                 varDeliveryPersonID, varMobileNumber, varModifyByID, varAutomaticNumberingSystem
                );
        }


        public int SalesOrderDispatch_Insert
                  (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                      byte varLoginRoleTypeID,
                      int varLoginOrganizationUnitID,
                      int varLoginReferenceID,
                      byte varLoginLanguageID,
                      int varNumberingsystemDetailID,
                      string varTransactionnumber,
                      DateTime varTransactiondate,
                      DateTime varEntryDate,
                     int varRefDocSSCID,
                    int varRefDocID,
                     int varRefDocReferenceID,
                     int varCustomerID,
                     int varSalePersonID,
                     string varSalesorderNo,
                     int varJobDeliveryModeID,
                     int varCourierID,
                     string varOutgoingCourierAWBNo,
                     int varDeliveryPersonID,
                     string varMobileNumber,
                     int varCreatedByID ,
                      int varModifyByID ,
                     bool varAutomaticNumberingSystem ,
                   out string varSaleOrderDispatchTransactionNumber,
                  out int varSaleOrderDispatchID,
                  out int varSaleOrderDispatchReferenceID
                 
                  )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleOrder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleOrder.SalesOrderDispatch_Insert(
                Session,
                     varSoftwareSubComponentID,
                  varLoginRoleTypeID,
                       varLoginOrganizationUnitID,
                       varLoginReferenceID,
                       varLoginLanguageID,
                       varNumberingsystemDetailID,
                       varTransactionnumber,
                       varTransactiondate,
                       varEntryDate,
                      varRefDocSSCID,
                     varRefDocID,
                      varRefDocReferenceID,
                      varCustomerID,
                      varSalePersonID,
                      varSalesorderNo,
                      varJobDeliveryModeID,
                      varCourierID,
                      varOutgoingCourierAWBNo,
                      varDeliveryPersonID,
                      varMobileNumber,
                      varCreatedByID,
                       varModifyByID,
                      varAutomaticNumberingSystem,
                   out varSaleOrderDispatchTransactionNumber,
                  out varSaleOrderDispatchID,
                  out varSaleOrderDispatchReferenceID) ;
        }

        [WebMethod]
        public int SalesOrderDispatch_Delete
                  (

                      int varInvoiceChargesID,
                      int varReferenceID
                  )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleOrder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleOrder.SalesOrderDispatch_Delete(varInvoiceChargesID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SalesOrderDispatchSearch
                (
                     BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                       byte varOrganizationLanguageID,
                       byte varLoginLanguageID,
                       byte varLoginRoleTypeID,
                       int varLoginOrganizationUnitID,
                       short varLoginUserid,
                       int varSalesPersonDispatchID,
                       int varReferenceID,
                       int varNumberingsystemDetailID,
                       string varTransactionnumber,
                       DateTime varTransactiondate,
                       DateTime varEntryDate,
                       int varRefDocID,
                       int  varRefDocReferenceID,
                       int varJobDeliveryModeID,
                       int  varCourierID,
                       string  varOutgoingCourierAWBNo,
                       int varDeliveryPersonID,
                       string varMobileNumber,
                       bool varConsiderFinancialYear,
                        DateTime varStartDate,
                       DateTime varEndDate,
                       int varStatusID,
                       DateTime vardtpRefDocDate,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter

                )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSaleOrder();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSaleOrder.SalesOrderDispatchSearch(
                varSoftwareSubcomponentID,
                varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid,
                varSalesPersonDispatchID, varReferenceID, varNumberingsystemDetailID, varTransactionnumber, varTransactiondate,
                varEntryDate, varRefDocID, varRefDocReferenceID, varJobDeliveryModeID, varCourierID, varOutgoingCourierAWBNo, varDeliveryPersonID,
                varMobileNumber, varConsiderFinancialYear, varStartDate, varEndDate, varStatusID, vardtpRefDocDate,
                out returnDataSet, out returnDataAdapter);
        }


        #endregion 

        #region SD_MDistributionChannel

        [WebMethod]
        public int SD_MDistributionchannel_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
            //DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varDistributionChannelCode)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_MDistributionChannel();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MDistributionChannel.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem,
                //SQL_MyDataSet_Detail_Information, 
                                                                                            SQL_MyDataSet_LanguageSetting_Information, out varDistributionChannelCode);
        }

        [WebMethod]
        public int SD_MDistributionchannel_Update
            (
                int varDistributionChannelID,
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
            //DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_MDistributionChannel();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MDistributionChannel.Update(Session, varDistributionChannelID, varCode, varDescription, varAutomaticNumberingSystem,
                //SQL_MyDataSet_Detail_Information, 
                                                                                            SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int SD_MDistributionchannel_Delete
            (int varDistributionChanneID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_MDistributionChannel();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MDistributionChannel.Delete(varDistributionChanneID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MDistributionchannel_Search
            (
                string varCode,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_MDistributionChannel();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MDistributionChannel.Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet SD_MDistributionchannel_Search_Detail_Information
            (int varDistributionChanneID
                )
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_MDistributionChannel();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_MDistributionChannel.Search_Detail_Information(Session, varDistributionChanneID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MDistributionchannel_QuickSearch
            (
                 string varCodeDescription,
                 int varDistributionChannelID,
                 int varSalesOrganizationID,
                 byte varSituationID,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_MDistributionChannel();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MDistributionChannel.QuickSearch(Session, varCodeDescription, varDistributionChannelID, varSalesOrganizationID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion



        #region SD_MAssignSOToDistributionChannel

        [WebMethod]
        public int SD_MAssignSOToDistributionChannel_SaveDetailInformation
            (
                int varSalesOrganizationID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MAssignSOToDistributionChannel();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MAssignSOToDistributionChannel.SaveDetailInformation(Session, varSalesOrganizationID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MAssignSOToDistributionChannel_Search
            (
                int varSalesOrganizationID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MAssignSOToDistributionChannel();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MAssignSOToDistributionChannel.Search(Session, varSalesOrganizationID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet SD_MAssignSOToDistributionChannel_Search_Detail_Information
            (
                int varSalesOrganizationID
                )
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MAssignSOToDistributionChannel();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_MAssignSOToDistributionChannel.Search_Detail_Information(Session, varSalesOrganizationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int SD_MAssignSOToDistributionChannel_Delete
            (
            int varSalesOrganizationID,
            int varDistributionChannelID
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MAssignSOToDistributionChannel();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MAssignSOToDistributionChannel.Delete(varSalesOrganizationID, varDistributionChannelID);
        }

        [WebMethod]
        public bool SD_MAssignSOToDistributionChannel_check_SD_msalesorganization_distributionchannel_IsMapped
            (
                int varSalesOrganizationID,
                int varDistributionChannelID
            )
        {
            bool retValue;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MAssignSOToDistributionChannel();
            retValue = BL_SalesDistribution.SalesDistribution.ClsSD_MAssignSOToDistributionChannel.SD_MAssignSOToDistributionChannel_check_SD_msalesorganization_distributionchannel_IsMapped(varSalesOrganizationID, varDistributionChannelID);
            return retValue;
        }

        #endregion


        #region SD_MCustomer_Branch_Info

        [WebMethod]
        public int SD_MCustomer_Branch_Info_Insert
            (
                int varCustomerID,
                string varCode,
                string varDescription,
                bool varHeadOffice,
                int varSalesTerritoryID,
                byte varCurrencyID,
                string varContactPerson,
                int varParentPayTermID,
                int varGroupTCDID,
                int varParentPriceListID,
                string varParticulars,
                out string varBranchCode,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Address_Information,
                DataSet SQL_MyDataSet_ClassManagementLanguage_Information
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_Branch_Info();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_Branch_Info.Insert(Session, varCustomerID, varCode, varDescription, varHeadOffice, varSalesTerritoryID,
            varCurrencyID, varContactPerson, varParentPayTermID, varGroupTCDID, varParentPriceListID, varParticulars, out varBranchCode, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Address_Information, SQL_MyDataSet_ClassManagementLanguage_Information);
        }

        [WebMethod]
        public int SD_MCustomer_Branch_Info_Update
            (
                int varCustomerID,
                int varCustomerBranchID,
                string varCode,
                string varDescription,
                bool varHeadOffice,
                int varSalesTerritoryID,
                byte varCurrencyID,
                string varContactPerson,
                int varParentPayTermID,
                int varGroupTCDID,
                int varParentPriceListID,
                string varParticulars,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Address_Information,
                DataSet SQL_MyDataSet_ClassManagementLanguage_Information
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_Branch_Info();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_Branch_Info.Update(Session, varCustomerID, varCustomerBranchID, varCode, varDescription, varHeadOffice, varSalesTerritoryID,
            varCurrencyID, varContactPerson, varParentPayTermID, varGroupTCDID, varParentPriceListID, varParticulars, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Address_Information, SQL_MyDataSet_ClassManagementLanguage_Information);
        }


        [WebMethod]
        public int SD_MCustomer_Branch_Info_Delete
            (int varCustomerID,
             int varBranchID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_Branch_Info();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_Branch_Info.Delete(varCustomerID, varBranchID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MCustomer_Branch_Info_Search
            (
                int varCustomerID,
                int varCustomerBranchID,
                string varCode,
                string varDescription,
                int varSalesTerritoryID,
                byte varCurrencyID,
                string varContactPerson,
                int varParentPayTermID,
                int varGroupTCDID,
                int varParentPriceListID,
                bool varHeadOffice,
                bool varShowAll,
                string varParticulars,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_Branch_Info();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_Branch_Info.Search(Session, varCustomerID, varCustomerBranchID, varCode, varDescription, varSalesTerritoryID,
            varCurrencyID, varContactPerson, varParentPayTermID, varGroupTCDID, varParentPriceListID, varHeadOffice, varShowAll, varParticulars, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MCustomer_Branch_Info_QuickSearch
        (
                int varCustomerID,
                int varCustomerBranchID,
                string varCodeDescription,
                DateTime varTransactionDate,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_Branch_Info();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_Branch_Info.QuickSearch(Session, varCustomerID,
                    varCustomerBranchID, varCodeDescription, varTransactionDate, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool SD_MCustomer_Branch_Info_Check_For_HeadOffice_Exists
            (int varCustomerID, int varBranchID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_Branch_Info();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_Branch_Info.Check_For_HeadOffice_Exists(varCustomerID, varBranchID);
        }


        #endregion



        #region SD_MCustomer_SalesOrganization_Mapping

        [WebMethod]
        public int SD_MCustomer_SalesOrganization_Mapping_Insert
            (int varCustomerID,
                int varSalesOrganizationID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_SalesOrganization_Mapping();

            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_SalesOrganization_Mapping.SaveDetailInformation(Session, varCustomerID, varSalesOrganizationID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet SD_MCustomer_SalesOrganization_Mapping_Search
        (short varSoftwareSubComponentID,
            int varCustomerID)
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_SalesOrganization_Mapping();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_SalesOrganization_Mapping.Search_Detail_Information(Session, varSoftwareSubComponentID, varCustomerID);
            return Sql_MyDataSet;
        }

        #endregion


        #region SD_MCustomer_SalesManMapping

        [WebMethod]
        public int SD_MCustomer_SalesManMapping_Save_Detail_Information
            (
            int varCustomerID,
            int varCompanyID,
            bool varStrictlyCustSalesManMappingRule,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_SalesManMapping();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_SalesManMapping.Save_Detail_Information(
                Session, varCustomerID, varCompanyID, varStrictlyCustSalesManMappingRule, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MCustomer_SalesManMapping_Search_Detail_Information
            (
            int varCustomerSalesManMappingID,
            int varCustomerID,
            int varCompanyID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_SalesManMapping();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_SalesManMapping.Search_Detail_Information(Session,
            varCustomerSalesManMappingID, varCustomerID, varCompanyID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public int SD_MCustomer_SalesManMapping_Delete
            (int varCustomerID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer_SalesManMapping();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer_SalesManMapping.Delete(varCustomerID);
        }

        #endregion

        #region SD_TSalesTarget

        [WebMethod]
        public int SD_TSalesTarget_Insert
            (
                int varSalesTargetID,
                int varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCalendarID,
                int varCalendarDetailID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAmend,
                bool varAuthorize,
                out string varSalesTargetTransactionNumber
            )
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSalesTarget();

            return BL_SalesDistribution.SalesDistribution.ClsSD_TSalesTarget.Insert(Session, varSalesTargetID, varStatusID, varNumberingsystemID,
                varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varCalendarID, varCalendarDetailID,
                varAutomaticNumberingSystem, varAmend, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information,
                out varSalesTargetTransactionNumber);
        }

        [WebMethod]
        public int SD_TSalesTarget_Update
                (
                    int varSalesTargetID,
                    int varReferenceID,
                    string varTransactionNumber,
                    DateTime varTransactionDate,
                    string varReferenceEntryNumber,
                    DateTime varEntryDate,
                    int varCalendarID,
                    int varCalendarDetailID,
                    bool varAutomaticNumberingSystem,
                    bool varAuthorize,
                    DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSalesTarget();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSalesTarget.Update(Session, varSalesTargetID,
            varReferenceID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varCalendarID, varCalendarDetailID, varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);

        }

        [WebMethod]
        public int SD_TSalesTarget_Delete
            (int varSalesTargetID, int varReferenceID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSalesTarget();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSalesTarget.Delete(varSalesTargetID, varReferenceID);

        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TSalesTarget_Search
            (int varSalesTargetID,
            byte varStatusID,
            int varNumberingsystemID,
            string varTransactionNumber,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            int varCalendarID,
            int varCalendarDetailID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSalesTarget();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSalesTarget.Search(Session, varSalesTargetID, varStatusID,
            varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varCalendarID, varCalendarDetailID,
            out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TSalesTarget_Search_Detail_Information
            (int varSalesTargetDetailID,
                int varReferenceID,
                int varSalesTargetID,
                bool varGetDetail,
                int varCustomerCategoryID,
                int varCustomerGroupID,
                string varCustomerCodeFrom,
                string varCustomerCodeTo,
                int varSalesOrganizationID,
                int varSalesPersonEmployeeCodeFrom,
                int varSalesPersonEmployeeCodeTo,
                int varItemCategoryID,
                int varItemGroupID,
                string varItemCodeFrom,
                string varItemCodeTo,
                bool varConsiderCustomer,
                bool varConsiderSalesOrganization,
                bool varConsiderItem,
                bool varConsiderSalesPersonEmployee,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSalesTarget();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSalesTarget.Search_Detail_Information(Session, varSalesTargetDetailID, varReferenceID,
            varSalesTargetID, varGetDetail, varCustomerCategoryID, varCustomerGroupID, varCustomerCodeFrom, varCustomerCodeTo, varSalesOrganizationID, varSalesPersonEmployeeCodeFrom,
            varSalesPersonEmployeeCodeTo, varItemCategoryID, varItemGroupID, varItemCodeFrom, varItemCodeTo, varConsiderCustomer, varConsiderSalesOrganization, varConsiderItem, varConsiderSalesPersonEmployee, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TSalesTarget_QuickSearch
        (
            int varSalesTargetID,
            int varReferenceID,
            byte varStatusID,
            string varTransactionnumber,
            byte varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSalesTarget();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TSalesTarget.QuickSearch(Session, varSalesTargetID, varReferenceID, varStatusID, varTransactionnumber,
            varSituationID, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public int Check_SD_TSalesTarget_SalesCalendar_Combination
            (
                int varReferenceID,
                int varCalendarID,
                int varCalendarDetailID,
                out bool varValid,
                out byte varSituationID
            )
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TSalesTarget();

            return BL_SalesDistribution.SalesDistribution.ClsSD_TSalesTarget.Check_SD_TSalesTarget_SalesCalendar_Combination(varReferenceID, varCalendarID, varCalendarDetailID,
            out varValid, out varSituationID);
        }

        [WebMethod]
        public byte SD_TSalesTargetDetail_SavingValidation
        (
            DataSet Sql_DataSet_SD_TSalesTarget_Datail
            // out int VarRowIndex
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();

            for (int i = 0; i < Sql_DataSet_SD_TSalesTarget_Datail.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean(Sql_DataSet_SD_TSalesTarget_Datail.Tables[0].Rows[i]["SalesOrganizationID"]) == false)
                {
                    int varSalesOrganizationID = Convert.ToInt32(Sql_DataSet_SD_TSalesTarget_Datail.Tables[0].Rows[i]["SalesOrganizationID"]);

                    //  VarRowIndex = i;

                    if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
                    {
                        return 0;// (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization;
                    }
                }
            }

            return 0;
        }

        #endregion

        #region SD_TPackSlip

        public byte SD_TPackSlip_SavingValidations
            (
               int varOrganizationUnitID,
               int varSalesOrganizationID,
               int varClassManagementBillingAddressID,
               int varClassManagementDeliveryAddressID
            )
        {

            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
                }
            }
            if (varSalesOrganizationID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
                }
            }
            if (varClassManagementBillingAddressID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                if (BL_Admin.Admin.ClsAdmin_MClassManagement.Check_For_Admin_MClassManagement_Deactivate(varClassManagementBillingAddressID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
                }
            }
            if (varClassManagementDeliveryAddressID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                if (BL_Admin.Admin.ClsAdmin_MClassManagement.Check_For_Admin_MClassManagement_Deactivate(varClassManagementDeliveryAddressID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight;
                }
            }



            return 0;
        }

        public byte SD_TPackSlip_SavingValidations_Reverse
            (
               int varPackSlipID,
               int varReferenceID
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TPackSlip();

            if (BL_SalesDistribution.SalesDistribution.ClsSD_TPackSlip.check_SD_tpackslip(varPackSlipID, varReferenceID, 0, 0, 0, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three)) == true)
            {
                return 0;// (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse;// FOR Reverse
            }
            return 0;
        }


        public byte SD_TPackSlip_SavingValidations_detail
            (
               int varIssueingOrganizationUnitID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varStorageLoactionID,
               int varItemID,
               int varReferenceID,
               byte varCurrencyID,
               byte varItemNatureID,
               DateTime varTransactionDate,
               int varPackSlipID,
               short varRefDocSoftwaresubcomponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               int varRefDocDetailID,
               int varUOMID,
               decimal varPackSlipUnits,
               byte varStatusID,
               byte varOneTimeRegularID,
               int varPageOrganizationUnitID
            )
        {
            //BL_Logistic.Logistic.Initialize_ClsLO_MOrganizationUnit();
            //BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();

            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TPackSlip();

            if (varOrganizationUnitID != 0)
            {
                //if (BL_Logistic.Logistic.ClsLO_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
                }
            }
            //if (varWarehouseID != 0)
            //{
            //    if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
            //    }
            //}
            if (varStorageLoactionID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varStorageLoactionID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
                }
            }
            //COGS CHECK
            if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.COGS_Account_Credit, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
            }

            if (varIssueingOrganizationUnitID == varOrganizationUnitID)
            {   //Stock Account Check
                //if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
                }
            }
            else
            {   // Pending Stock Issue
                //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Pending_Stock_Issue, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Pending_Stock_Issue, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                }
            }

            if (BL_SalesDistribution.SalesDistribution.ClsSD_TPackSlip.check_SD_tpackslip(varPackSlipID, varReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;// FOR Reference ( REFERENCE IS NOT VALID ) 
            }

            if (varStatusID == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_TPackSlip.check_SD_tpackslip(varPackSlipID, varReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine;// FOR Reverse
                }
            }
            if (BL_SalesDistribution.SalesDistribution.ClsSD_TPackSlip.check_SD_tpackslip(varPackSlipID, varReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varItemID, varUOMID, varPackSlipUnits, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;// FOR Reference Unis ( ITEM LEVEL (UNITS) )
            }

            return 0;
        }

        [WebMethod]
        public byte SD_TPackSlip_SavingValidations_Print
            (
                int varItemID,
                int varUOMID,
                int varCompanyID
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TPackSlip();
            if (BL_SalesDistribution.SalesDistribution.ClsSD_TPackSlip.check_BaseUOMWeight_Exist(varItemID, varUOMID, varCompanyID) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight;
            }
            return 0;
        }

        [WebMethod]
        public bool check_SD_tpackslip
            (int varPackSlipID,
             int varPackSlipReferenceID,
             short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varRefDocDetailID,
            int varItemID,
            int varUOMID,
            decimal varPackSlipUnits,
            int varSituationID
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TPackSlip();

            return BL_SalesDistribution.SalesDistribution.ClsSD_TPackSlip.check_SD_tpackslip(varPackSlipID, varPackSlipReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varItemID, varUOMID, varPackSlipUnits, varSituationID);
        }

        [WebMethod]
        public int SD_TPackSlip_Insert
            (
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                short varRefDocSoftwaresubcomponentID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                byte varCurrencyID,
                int varCustomerBranchID,
                int varBillingAddressClassManagementID,
                int varDeliveryAddClassManagementID,
                bool varDeliveryAddSameAsBillAddress,
                string varContactPerson,
                string varCarrierDetail,
                string varPackingDetail,
                string varRemark,
                string varReversalRemark,
                string varVesselNo,
                string varPlaceOrPortOfLoading,
                string varPortOfDestination,
                string varFinalDestination,
                string varTypesOfGoods,
                int varBankDetailID,
                int varManufacturerSupplierID,
                bool varShipperAsManufacturer,
                bool varAutomaticNumberingSystem,
                out string varPackSlipTransactionNumber,
                out int varPackSlipID,
                out int varPackSlipReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                bool varAuthorize
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TPackSlip();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TPackSlip.Insert(Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varSalesOrganizationID, varDistributionChannelID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varRefDocSoftwaresubcomponentID, varOneTimeRegularID, varCustomerID, varCustomer, varCurrencyID, varCustomerBranchID, varBillingAddressClassManagementID, varDeliveryAddClassManagementID, varDeliveryAddSameAsBillAddress, varContactPerson, varCarrierDetail, varPackingDetail, varRemark, varReversalRemark, varVesselNo, varPlaceOrPortOfLoading, varPortOfDestination, varFinalDestination, varTypesOfGoods, varBankDetailID, varManufacturerSupplierID, varShipperAsManufacturer, varAutomaticNumberingSystem, out varPackSlipTransactionNumber, out varPackSlipID, out varPackSlipReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, varAuthorize);
        }


        [WebMethod]
        public int SD_TPackSlip_Update
            (
                int varOrganizationUnitID,
                int varPackSlipID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varOneTimeRegularID,
                short varRefDocSoftwaresubcomponentID,
                int varCustomerID,
                string varCustomer,
                byte varCurrencyID,
                int varCustomerBranchID,
                int varBillingAddressClassManagementID,
                int varDeliveryAddClassManagementID,
                bool varDeliveryAddSameAsBillAddress,
                string varContactPerson,
                string varCarrierDetail,
                string varPackingDetail,
                string varRemark,
                string varVesselNo,
                string varPlaceOrPortOfLoading,
                string varPortOfDestination,
                string varFinalDestination,
                string varTypesOfGoods,
                int varBankDetailID,
                int varManufacturerSupplierID,
                bool varShipperAsManufacturer,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                bool varAuthorize
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TPackSlip();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TPackSlip.Update(Session, varOrganizationUnitID, varPackSlipID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRefDocSoftwaresubcomponentID, varOneTimeRegularID, varCustomerID, varCustomer, varCurrencyID, varCustomerBranchID, varBillingAddressClassManagementID, varDeliveryAddClassManagementID, varDeliveryAddSameAsBillAddress, varContactPerson, varCarrierDetail, varPackingDetail, varRemark, varVesselNo, varPlaceOrPortOfLoading, varPortOfDestination, varFinalDestination, varTypesOfGoods, varBankDetailID, varManufacturerSupplierID, varShipperAsManufacturer, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, varAuthorize);
        }

        [WebMethod]
        public int SD_TPackSlip_Delete
            (int varPackSlipID,
                int varReferenceID
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TPackSlip();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TPackSlip.Delete(varPackSlipID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TPackSlip_Search
            (
                int varOrganizationUnitID,
                int varPackSlipID,
                byte varStatusID,
                int varNumberingsystemID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                short varRefDocSoftwaresubcomponentID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                byte varCurrencyID,
                int varCustomerBranchID,
                string varContactPerson,
                string varCarrierDetail,
                string varPackingDetail,
                string varRemark,
                string varReversalRemark,
                string varVesselNo,
                string varPlaceOrPortOfLoading,
               string varPortOfDestination,
                string varFinalDestination,
                string varTypesOfGoods,
               int varBankDetailID,
                int varManufacturerSupplierID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TPackSlip();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TPackSlip.Search(Session, varOrganizationUnitID, varPackSlipID, varStatusID, varNumberingsystemID, varSalesOrganizationID, varDistributionChannelID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varRefDocSoftwaresubcomponentID, varOneTimeRegularID, varCustomerID, varCustomer, varCurrencyID, varCustomerBranchID, varContactPerson, varCarrierDetail, varPackingDetail, varRemark, varReversalRemark, varVesselNo, varPlaceOrPortOfLoading, varPortOfDestination, varFinalDestination, varTypesOfGoods, varBankDetailID, varManufacturerSupplierID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TPackSlip_Search_Detail_Information
            (
                int varOrganizationUnitID,
                int varPackSlipDetailID,
                int varPackSlipID,
                int varReferenceID,
                short varRefDocSoftwaresubcomponentID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                byte varCurrencyID,
                string varFromRefDocNo,
                string varToRefDocNo,
                DateTime varFromRefDocDate,
                DateTime varToRefDocDate,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
             )
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TPackSlip();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TPackSlip.Search_Detail_Information(Session, varOrganizationUnitID, varPackSlipDetailID, varPackSlipID, varReferenceID, varRefDocSoftwaresubcomponentID, varOneTimeRegularID, varCustomerID, varCustomer, varCurrencyID, varFromRefDocNo, varToRefDocNo, varFromRefDocDate, varToRefDocDate, varSituationID, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TPackSlip_QuickSearch
        (short varSoftwaresubcomponentID,
                int varCompanyID,
                int varBusinessUnitID,
                int varSalesOrganizationID,
                int varPackSlipID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
            byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
         )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TPackSlip();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TPackSlip.QuickSearch(Session, varSoftwaresubcomponentID, varCompanyID, varBusinessUnitID, varSalesOrganizationID, varPackSlipID, varReferenceID, varStatusID, varTransactionnumber, varOneTimeRegularID, varCustomerID, varCustomer, varSituationID, out returnDataAdapter, out returnDataSet);
        }


        #endregion

        //#region SD_TBlanceBillTransfer

        //public byte SD_TBlanceBillTransfer_SavingValidations
        //    (
        //       int varOrganizationUnitID,
        //       int varFromSlesmanID,
        //       int varToSlesmanID
        //    //int varCustomerBranchID
        //    )
        //{

        //    BL_Logistic.Logistic.Initialize_ClsLO_MOrganizationUnit();
        //    BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
        //    if (varOrganizationUnitID != 0)
        //    {
        //        if (BL_Logistic.Logistic.ClsLO_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
        //        }
        //    }


        //    return 0;
        //}

        ////public byte SD_tpackslipdetail_COGS_check
        ////    (
        ////        int varItemID,
        ////        byte varOneTimeRegularID,
        ////        int varReferenceID,
        ////        byte varCurrencyID,
        ////        DateTime varTransactionDate,
        ////        short varRefDocSoftwareSubComponentID,
        ////        byte varAccountDefinationUsageTypeID


        ////    )
        ////{
        ////    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        ////    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        ////    BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();

        ////    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)varRefDocSoftwareSubComponentID, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varOneTimeRegularID, varTransactionDate, (byte)varAccountDefinationUsageTypeID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
        ////    {
        ////        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
        ////    }


        ////    return 0;

        ////}

        ////public byte SD_tpackslipdetail_COGSSuspence_check
        ////   (
        ////       int varReferenceID,
        ////       byte varCurrencyID,
        ////       DateTime varTransactionDate,
        ////       short varRefDocSoftwareSubComponentID,
        ////       byte varAccountDefinationUsageTypeID


        ////   )
        ////{
        ////    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        ////    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        ////    BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();

        ////    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)varRefDocSoftwareSubComponentID, varAccountDefinationUsageTypeID, varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
        ////    {
        ////        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
        ////    }

        ////    return 0;

        ////}

        ////[WebMethod]
        ////public bool check_SD_tpackslip
        ////    (int varPackSlipID,
        ////     int varPackSlipReferenceID,
        ////     short varRefDocSoftwaresubcomponentID,
        ////    int varRefDocID,
        ////    int varRefDocReferenceID,
        ////    int varRefDocDetailID,
        ////    int varItemID,
        ////    int varUOMID,
        ////    decimal varPackSlipUnits,
        ////    int varSituationID
        ////    )
        ////{
        ////    BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TPackSlip();

        ////    return BL_SalesDistribution.SalesDistribution.ClsSD_TPackSlip.check_SD_tpackslip(varPackSlipID, varPackSlipReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varItemID, varUOMID, varPackSlipUnits, varSituationID);
        ////}

        ////public byte SD_TPackSlip_SavingValidations_detail
        ////    (
        ////       int varOrganizationUnitID,
        ////       int varWarehouseID,
        ////       int varStorageLoactionID,
        ////       int varItemID,
        ////       int varReferenceID,
        ////       byte varCurrencyID,
        ////       byte varItemNatureID,
        ////       DateTime varTransactionDate,
        ////       byte varCreditDebitID
        ////    )
        ////{
        ////    BL_Logistic.Logistic.Initialize_ClsLO_MOrganizationUnit();
        ////    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
        ////    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();

        ////    if (varOrganizationUnitID != 0)
        ////    {
        ////        if (BL_Logistic.Logistic.ClsLO_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
        ////        {
        ////            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
        ////        }
        ////    }
        ////    if (varWarehouseID != 0)
        ////    {
        ////        if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
        ////        {
        ////            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
        ////        }
        ////    }
        ////    if (varStorageLoactionID != 0)
        ////    {
        ////        if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varStorageLoactionID) == true)
        ////        {
        ////            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
        ////        }
        ////    }

        ////    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account, varCreditDebitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
        ////    {
        ////        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
        ////    }


        ////    //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL((short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, varCurrencyID, varItemNatureID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.COGS_Account), varCreditDebitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == false)
        ////    //{
        ////    ////    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
        ////    //}

        ////    return 0;
        ////}


        //[WebMethod]
        //public int SD_TBalanceBillTransfer_Insert
        //    (
        //        int varOrganizationUnitID,
        //        byte varStatusID,
        //        int varNumberingsystemID,
        //        string varTransactionNumber,
        //        DateTime varTransactiondate,
        //        string varReferenceEntryNumber,
        //        DateTime varEntryDate,
        //        int varFromSalesPersonEmployeeID,
        //        int varToSalesPersonEmployeeID,
        //        string varRemark,
        //        bool varAutomaticNumberingSystem,
        //        out string varBalanceBillTransferTransactionNumber,
        //        out int varBalanceBillTransferID,
        //        out int varBalanceBillTransferReferenceID,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information,
        //        bool varAuthorize
        //    )
        //{
        //    BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TBalanceBillTransfer();
        //    return BL_SalesDistribution.SalesDistribution.ClsSD_TBalanceBillTransfer.Insert(Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varFromSalesPersonEmployeeID, varToSalesPersonEmployeeID, varRemark, varAutomaticNumberingSystem, out varBalanceBillTransferTransactionNumber, out varBalanceBillTransferID, out varBalanceBillTransferReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        //}


        //[WebMethod]
        //public int SD_TBalanceBillTransfer_Update
        //    (
        //       int varBalanceBillTransferID,
        //        int varReferenceID,
        //        string varTransactionNumber,
        //        DateTime varTransactiondate,
        //        string varReferenceEntryNumber,
        //        DateTime varEntryDate,
        //        int varFromSalesPersonEmployeeID,
        //        int varToSalesPersonEmployeeID,
        //        string varRemark,
        //        bool varAutomaticNumberingSystem,
        //        bool varUpdateReferenceData,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information,
        //         bool varAuthorize
        //    )
        //{
        //    BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TBalanceBillTransfer();
        //    return BL_SalesDistribution.SalesDistribution.ClsSD_TBalanceBillTransfer.Update(Session, varBalanceBillTransferID, varReferenceID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varFromSalesPersonEmployeeID, varToSalesPersonEmployeeID, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        //}

        //[WebMethod]
        //public int SD_TBalanceBillTransfer_Delete
        //    (int varBalanceBillTransferID,
        //     int varReferenceID
        //    )
        //{
        //    BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TBalanceBillTransfer();
        //    return BL_SalesDistribution.SalesDistribution.ClsSD_TBalanceBillTransfer.Delete(varBalanceBillTransferID, varReferenceID);
        //}

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TBalanceBillTransfer_Search
        //    (int varOrganizationLanguageID,
        //        int varBalanceBillTransferID,
        //        int varReferenceID,
        //        byte varStatusID,
        //        int varNumberingsystemID,
        //        string varTransactionNumber,
        //        DateTime varTransactionDate,
        //        string varReferenceEntryNumber,
        //        DateTime varEntryDate,
        //        int varFromSalesPersonEmployeeID,
        //        int varToSalesPersonEmployeeID,
        //        string varRemark,
        //        out DataSet returnDataSet,
        //        out SqlDataAdapter returnDataAdapter
        //    )
        //{

        //    BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TBalanceBillTransfer();
        //    return BL_SalesDistribution.SalesDistribution.ClsSD_TBalanceBillTransfer.Search(Session, varOrganizationLanguageID, varBalanceBillTransferID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varFromSalesPersonEmployeeID, varToSalesPersonEmployeeID, varRemark, out returnDataSet, out returnDataAdapter);
        //}


        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TBalanceBillTransfer_Search_Detail_Information
        //    (
        //       int varBalanceBillTransferDetailID,
        //        int varReferenceID,
        //        int varBalanceBillTransferID,
        //        int varFromSalesPersonEmployeeID,
        //        int varOrganizationUnitID,
        //        int varSalesTerritoryID,
        //        byte varOneTimeRegularID,
        //        int varCustomerID,
        //        string varCustomer,
        //        short varRefDocSoftwareSubComponentID,
        //        string varFromRefDocNo,
        //        string varToRefDocNo,
        //        DateTime varFromRefDocDate,
        //        DateTime varToRefDocDate,
        //        byte varSituationID,
        //        out DataSet returnDataSet

        //     )
        //{
        //    BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TBalanceBillTransfer();
        //    return BL_SalesDistribution.SalesDistribution.ClsSD_TBalanceBillTransfer.Search_Detail_Information(Session, varBalanceBillTransferDetailID, varReferenceID, varBalanceBillTransferID, varFromSalesPersonEmployeeID, varOrganizationUnitID, varSalesTerritoryID, varOneTimeRegularID, varCustomerID, varCustomer, varRefDocSoftwareSubComponentID, varFromRefDocNo, varToRefDocNo, varFromRefDocDate, varToRefDocDate, varSituationID, out returnDataSet);

        //}

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TBalanceBillTransfer_QuickSearch
        //(int varCompanyID,
        //int varOrganizationUnitID,
        //int varBalanceBillTransferID,
        //int varReferenceID,
        //byte varStatusID,
        //string varTransactionnumber,
        //short varRefDocSoftwaresubcomponentID,
        //int varEmployeeID,
        //byte varSituationID,
        //out SqlDataAdapter returnDataAdapter,
        //out DataSet returnDataSet
        // )
        //{
        //    BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TBalanceBillTransfer();
        //    return BL_SalesDistribution.SalesDistribution.ClsSD_TBalanceBillTransfer.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varBalanceBillTransferID, varReferenceID, varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID, varEmployeeID, varSituationID, out returnDataAdapter, out returnDataSet);
        //}

        //[WebMethod]
        //public byte check_SD_tblancebilltransfer
        //    (int varFromSalesPersonEmployeeID,
        //    DateTime varTransactionDate,
        //    short varRefDocSoftwaresubcomponentID,
        //    int varRefDocID,
        //    int varRefDocReferenceID,
        //    int varSituationID
        //    )
        //{
        //    BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TBalanceBillTransfer();
        //    byte return_val = BL_SalesDistribution.SalesDistribution.ClsSD_TBalanceBillTransfer.check_SD_tBalanceBillTransfer(varFromSalesPersonEmployeeID, varTransactionDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varSituationID);

        //    switch (return_val)
        //    {
        //        case (byte)BL_Common.Common.Enum_SituationID.One:
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten;
        //            }
        //        case (byte)BL_Common.Common.Enum_SituationID.Two:
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven;
        //            }
        //        case (byte)BL_Common.Common.Enum_SituationID.Three:
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen;
        //            }
        //        case (byte)BL_Common.Common.Enum_SituationID.Four:
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen;
        //            }


        //    }

        //    return 0;
        //}


        ////public byte SD_tpackslipdetail_COGSSuspence_check
        ////   (
        ////       int varReferenceID,
        ////       byte varCurrencyID,
        ////       DateTime varTransactionDate,
        ////       short varRefDocSoftwareSubComponentID,
        ////       byte varAccountDefinationUsageTypeID


        ////   )
        ////{
        ////    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        ////    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        ////    BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();

        ////    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)varRefDocSoftwareSubComponentID, varAccountDefinationUsageTypeID, varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
        ////    {
        ////        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
        ////    }

        ////    return 0;

        ////}


        //#endregion

        #region SD_MAssignCommissionGroupToSalesOrg

        //Grid New Code
        [WebMethod]
        public DataSet SD_MAssignCommissionGroupToSalesOrg_Search_Detail_Information
        (int varAssignCommissionGroupToSOID, int varCompanyID)
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MAssignCommissionGroupToSalesOrg();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_MAssignCommissionGroupToSalesOrg.Search_Detail_Information(Session, varAssignCommissionGroupToSOID, varCompanyID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int Save_Detail_Information
        (int varCompanyID,
        DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MAssignCommissionGroupToSalesOrg();
            returnVal = BL_SalesDistribution.SalesDistribution.ClsSD_MAssignCommissionGroupToSalesOrg.Save_Detail_Information(Session, varCompanyID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        [WebMethod]
        public byte SD_MAssignCommissionGroupToSalesOrg_SavingValidations_Detail
         (
               int varCompanyID,
               int varSalesOrgID,
               int varDistributionChannelID,
               int varCommissionGroupID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MAssignCommissionGroupToSalesOrg();

            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }
            if (varSalesOrgID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrgID) == true)
                {
                    return 0;// (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization;
                }
            }
            if (varCommissionGroupID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Check_SD_MCommissionGroup_parent_Deactivated(varCommissionGroupID, 0) == true)
                {
                    return 0;// (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Commission_Group;
                }
            }
            //if (BL_SalesDistribution.SalesDistribution.ClsSD_MAssignCommissionGroupToSalesOrg.Check_SD_AssignCommissionGroupToSalesOrg(varAssignCommissionGroupToSalesOrg, varEffectiveToDate, varSituationID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven;//Used for both delete and update
            //}
            return 0;
        }

        [WebMethod]
        public byte Check_SD_MAssignCommissionGroupToSalesOrg
         (
               int varAssignCommissionGroupToSalesOrg,
               DateTime varEffectiveToDate,
               byte varSituationID //1 for Delete and 2 for update
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MAssignCommissionGroupToSalesOrg();

            if (BL_SalesDistribution.SalesDistribution.ClsSD_MAssignCommissionGroupToSalesOrg.Check_SD_AssignCommissionGroupToSalesOrg(varAssignCommissionGroupToSalesOrg, varEffectiveToDate, varSituationID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven;//Used for both delete and update
            }
            return 0;
        }
        #endregion

        #region SD_MSaleType

        [WebMethod]
        public int SD_MSaleType_Insert
            (
                string varCode,
                string varDescription,
                int varParentPriceListID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_detail,
                out string varSalesTypeCode
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSaleType();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.Insert(Session, varCode, varDescription, varParentPriceListID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_detail, out varSalesTypeCode);
        }


        [WebMethod]
        public int SD_MSaleType_Update
            (
                int varSalesTypeID,
                string varCode,
                string varDescription,
                int varParentPriceListID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_detail
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSaleType();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.Update(Session, varSalesTypeID, varCode, varDescription, varParentPriceListID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_detail);
        }

        [WebMethod]
        public int SD_MSaleType_Delete
            (
            int varEmployeeLoanAdvanceDefinitionCodeID
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSaleType();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.Delete(varEmployeeLoanAdvanceDefinitionCodeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MSaleType_Search
            (
                string varCode,
                string varDescription,
                int varParentPriceListID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSaleType();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.Search(Session, varCode, varDescription, varParentPriceListID, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MSaleType_QuickSearch
            (int varSalesTypeID,
            string varCodeDescription,
            short varSalesCategorySoftwareSubComponentID,
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            DateTime varTransactionDate,
            byte varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
            )
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSaleType();
            return BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.QuickSearch(Session, varSalesTypeID, varCodeDescription, varSalesCategorySoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, varSituationID, out returnDataSet, out returnDataAdapter);

        }


        [WebMethod]
        public DataSet SD_MSaleType_Search_Detail_Information
            (
                int varSalesTypeDetailID,
                int varSalesTypeID
             )
        {
            DataSet Sql_MyDataSet;
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSaleType();
            Sql_MyDataSet = BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.Search_Detail_Information(Session, varSalesTypeDetailID, varSalesTypeID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public bool SD_MSaleType_SavingValidations
            (
            int varParentPriceListID,
             int varPriceListID
            )
        {

            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();

            if (varParentPriceListID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_mpricelist_parent_Deactivated(varParentPriceListID, varPriceListID) == true)
                {
                    return true;
                }

            }
            return false;
        }

        [WebMethod]
        public bool Check_Sd_MSalestype_Exists
         (
               int varSalesTypeID

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSaleType();

            return BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.check_SD_MSalesType_Exists(varSalesTypeID);

        }

        #endregion


        #region SD_TItemLossInTransit

        [WebMethod]
        public int SD_TItemLossInTransit_Insert
            (
                byte varStatusID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                short varItemLossInTransitSSCID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varAdjustmentTypeID,
                DateTime varCustomerDebitCreditNoteDate,
                decimal varCustomerDebitCreditNoteAmount,
                int varCustomerDebitCreditNoteNumberingsystemID,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varitemLossInTransitTransactionNumber)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TItemLossInTransit();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TItemLossInTransit.Insert(Session, varStatusID, varCompanyID, varOrganizationUnitID, varWarehouseID, varItemLossInTransitSSCID, varNumberingsystemID, varTransactionnumber,
                varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varAdjustmentTypeID, varCustomerDebitCreditNoteDate,
                varCustomerDebitCreditNoteAmount, varCustomerDebitCreditNoteNumberingsystemID, varRemark, varReversalRemark, varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varitemLossInTransitTransactionNumber);
        }

        [WebMethod]
        public int SD_TItemLossInTransit_Update
            (
                int varItemLossInTransitID,
                int varReferenceID,
                short varItemLossInTransitSSCID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varAdjustmentTypeID,
                DateTime varCustomerDebitCreditNoteDate,
                decimal varCustomerDebitCreditNoteAmount,
                int varCustomerDebitCreditNoteNumberingsystemID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
               )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TItemLossInTransit();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TItemLossInTransit.Update(Session, varItemLossInTransitID, varReferenceID, varItemLossInTransitSSCID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber,
                varEntryDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varAdjustmentTypeID, varCustomerDebitCreditNoteDate, varCustomerDebitCreditNoteAmount, varCustomerDebitCreditNoteNumberingsystemID, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int SD_TItemLossInTransit_Delete
            (int varMaterialLossInTransitID,
             int varReferenceID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TItemLossInTransit();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TItemLossInTransit.Delete(varMaterialLossInTransitID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TItemLossInTransit_Search
            (
                short varItemLossInTransitSSCID,
                int varItemLossInTransitID,
                byte varStatusID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varAdjustmentTypeID,
                DateTime varCustomerDebitCreditNoteDate,
                int varCustomerDebitCreditNoteNumberingsystemID,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TItemLossInTransit();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TItemLossInTransit.Search(Session, varItemLossInTransitSSCID, varItemLossInTransitID,
                  varStatusID, varCompanyID, varOrganizationUnitID, varWarehouseID, varNumberingsystemID, varTransactionnumber, varTransactiondate,
                  varReferenceEntryNumber, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varAdjustmentTypeID, varCustomerDebitCreditNoteDate, varCustomerDebitCreditNoteNumberingsystemID,
                  varRemark, varReversalRemark, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet SD_TItemLossInTransit_Search_Detail_Information
            (
                int varitemLossInTransitDetailID,
                int varitemLossInTransitID,
                int varReferenceID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varSituationID)
        {
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TItemLossInTransit();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TItemLossInTransit.Search_Detail_Information(Session, varitemLossInTransitDetailID, varitemLossInTransitID, varReferenceID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varSituationID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_TItemLossInTransit_QuickSearch
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                short varItemLossInTransitSSCID,
                int varItemLossInTransitID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter)
        {

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_TItemLossInTransit();
            return BL_SalesDistribution.SalesDistribution.ClsSD_TItemLossInTransit.QuickSearch(Session, varCompanyID, varOrganizationUnitID,
                 varWarehouseID, varItemLossInTransitSSCID, varItemLossInTransitID, varStatusID, varTransactionnumber, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public byte SD_TItemLossInTransit_SavingValidations
            (
               int varOrganizationUnitID,
               int varWarehouseID,
               int varCompanyID
            )
        {
            //BL_Logistic.Logistic.Initialize_ClsLO_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            //BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            //BL_Finance.Finance.Initialize_ClsFI_MCompany();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();

            if (varOrganizationUnitID != 0)
            {
                //if (BL_Logistic.Logistic.ClsLO_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            //if (varWarehouseID != 0)
            //{
            //    if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse;
            //    }
            //}
            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }
            return 0;
        }

        [WebMethod]
        public byte SD_TItemLossInTransit_SavingValidations_Grid
            (
               int varCompanyID,
               int varItemID,
               int varUOMID,
               short varRefDocSoftwaresubcomponentID,
               byte varItemNatureID,
               int varReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate,
               byte varAccountDefinationUsageTypeID,
               byte varCreditDebitID,
               int varPageOrganizationUnitID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            //BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();

            if (varItemID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible;
                }

            }
            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure;
            }

            //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, varRefDocSoftwaresubcomponentID, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, varAccountDefinationUsageTypeID, varCreditDebitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, varRefDocSoftwaresubcomponentID, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, varAccountDefinationUsageTypeID, varCreditDebitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
            }
            if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.COGS_Account_Credit), varCreditDebitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
            }

            return 0;
        }

        #endregion


    }
}
