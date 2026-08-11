using BL_Common;
using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using System.Web.UI;

namespace WS_DentaSoft
{
    /// <summary>
    /// Summary description for WS_ProductionPlanning
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class WS_ProductionPlanning : System.Web.Services.WebService
    {

        #region PP_Common_Check_Referenceexist

        [WebMethod]
        public bool PP_Common_Check_Referenceexist
            (short varSoftwaresubcomponentID,
                   int varModuleID,
                   int varModuleReferenceID,
                   byte varSituationID)
        {
            BL_Common.Common clsCommon = new BL_Common.Common();
            return clsCommon.Common_Check_Referenceexist(varSoftwaresubcomponentID, varModuleID, varModuleReferenceID, varSituationID);

        }

        [WebMethod]
        public string PP_Common_Check_Referenceexist_Delete
            (short varSoftwaresubcomponentID,
                   int varModuleID,
                   int varModuleReferenceID,
                   byte varSituationID)
        {
            BL_Common.Common clsCommon = new BL_Common.Common();
            return clsCommon.Common_Check_Referenceexist_Delete(varSoftwaresubcomponentID, varModuleID, varModuleReferenceID, varSituationID);

        }

        [WebMethod]
        public string PP_Thirdpartylab_Check_Referenceexist_Delete
                  (
                         int varThirdPartyID
                         )
        {
            BL_Common.Common clsCommon = new BL_Common.Common();
            return clsCommon.Common_Check_Referenceexist_Delete_ThirdPartyLab(varThirdPartyID);

        }

        #endregion

        #region PP_Common_Check_coupon_exist
        [WebMethod]
        public bool PP_Common_Check_coupon_exist
            (
            int varJobEntryID,
            int vaJobEntryReferenceID,
            int vaProductID,
            int varSituationID
            )
        {
            BL_Common.Common clsCommon = new BL_Common.Common();
            return clsCommon.Common_Check_coupon_exist(varJobEntryID, vaJobEntryReferenceID, vaProductID, varSituationID);

        }

        #endregion
        #region Get_Screen_Initial_Information

        [WebMethod]
        public DataSet Get_Screen_Initial_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varLoginUserID,
                byte varRoleTypeID)
        {
            DataSet Sql_MyDataSet;
            BL_Common.Common clsCommon = new BL_Common.Common();

            Sql_MyDataSet = clsCommon.Get_Screen_Initial_Information(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varLoginUserID, varRoleTypeID);

            return Sql_MyDataSet;
        }

        #endregion

        #region PP_MAlloy

        [WebMethod]
        public int PP_MAlloy_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varAlloyCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MAlloy();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MAlloy.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varAlloyCode);
        }

        [WebMethod]
        public int PP_MAlloy_Update
            (int varAlloyID,
                string varCode,
                string varDescription,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MAlloy();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MAlloy.Update(varAlloyID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int PP_MAlloy_Delete
            (int varAlloyID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MAlloy();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MAlloy.Delete(varAlloyID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MAlloy_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                int varOuID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MAlloy();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MAlloy.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter, varOuID);
        }
        [WebMethod]
        public int Save_CustomerDiscount_BillWiseDetail_Information
          (
              DataSet SQL_MyDataSet_Detail_Information, int CustomerID, int DiscounttypeID
          )
        {
            int returnVal;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Save_CustomerDiscount_BillWiseDetail_Information(Session, SQL_MyDataSet_Detail_Information, CustomerID, DiscounttypeID);
            return returnVal;
        }

        [WebMethod]
        public int Save_CustomerDiscount_Type_Information
     (
         DataSet SQL_MyDataSet_Detail_Information, int CustomerID, int DiscounttypeID
     )
        {
            int returnVal;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Save_CustomerDiscount_Type_Information(Session, SQL_MyDataSet_Detail_Information, CustomerID, DiscounttypeID);
            return returnVal;
        }




        [WebMethod]
        public int Save_CustomerDiscount_Detail_Information
 (
     DataSet SQL_MyDataSet_Detail_Information, int CustomerID, int DiscountTypeMappingID, int DiscounttypeID
 )
        {
            int returnVal;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Save_CustomerDiscount_Detail_Information(Session, SQL_MyDataSet_Detail_Information, CustomerID, DiscountTypeMappingID, DiscounttypeID);
            return returnVal;
        }

        [WebMethod]
        public int Save_PP_MCustomer_WiseProductName
            (
            DataSet SQL_MyDataSet_Detail_Information, int CustomerID
            )
        {
            int returnVal;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Save_PP_MCustomer_WiseProductName(Session, SQL_MyDataSet_Detail_Information, CustomerID);
            return returnVal;
        }

        [WebMethod]
        public int Save_PP_MCustomer_DefaultProductMapping
          (
          DataSet SQL_MyDataSet_Detail_Information, int CustomerID
          )
        {
            int returnVal;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Save_PP_MCustomer_DefaultProductMapping(Session, SQL_MyDataSet_Detail_Information, CustomerID);
            return returnVal;
        }


        [WebMethod]
        public DataSet Customer_Search_Discount_Information
     (
        int varCustomerID, int varDiscountTypeMappingID, int ProductID, DateTime varFromDate, DateTime varToDate, bool showcurrent
     )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Customer_Search_Discount_Information(Session, varCustomerID, varDiscountTypeMappingID, ProductID, varFromDate, varToDate, showcurrent);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public DataSet PP_MCustomer_WiseProductName_Information
         (
           int varCustomerID, int ProductID
         )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.PP_MCustomer_WiseProductName_Information(Session, varCustomerID, ProductID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_MCustomer_DefaultProductMapping
         (
           int varCustomerID
         )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.PP_MCustomer_DefaultProductMapping(Session, varCustomerID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public DataSet PP_TAlloy_Search_Detail_Information
            (
                int varAlloyIOID,
                int varReferenceID,
                int varOUID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MAlloy();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MAlloy.Search_Detail_Information(Session, varAlloyIOID, varReferenceID, varOUID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public int Alloy_Insert
    (
         int varOrganizationUnitID,
        int varNumberingsystemID,
        string varTransactionnumber,
        DateTime varTransactiondate,
        string varRemark,
        bool varAutomaticNumberingSystem,
        out string varItemRequestTransactionNumber,
        out int varItemconsumptionID,
        out int varItemConsumptionReferenceID,
        DataSet SQL_MyDataSet_Detail_Information
    )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MAlloy();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MAlloy.Insert_Alloy(
                    Session, varOrganizationUnitID, varNumberingsystemID, varTransactionnumber,
                    varTransactiondate, varRemark, varAutomaticNumberingSystem,
                    out varItemRequestTransactionNumber, out varItemconsumptionID, out varItemConsumptionReferenceID,
                    SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public int Alloy_Update
    (
     int varItemconsumptionID,
    int varReferenceID,
    string varTransactionnumber,
    DateTime varTransactiondate,
    string varRemark,
    bool varAutomaticNumberingSystem,
    DataSet SQL_MyDataSet_Detail_Information
    )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MAlloy();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MAlloy.Update_Alloy(Session, varItemconsumptionID, varReferenceID, varTransactionnumber,
            varTransactiondate, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Alloy_Search
            (
                int varOrganizationUnitID,
                int varItemconsumptionID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MAlloy();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MAlloy.Alloy_Search(Session, varOrganizationUnitID, varItemconsumptionID, varNumberingsystemID,
                varTransactionnumber, varTransactiondate, varRemark, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public decimal PP_TAlloy_SavingValidations_Detail
    (
     int varAlloyID, DateTime varFromDate, int varOUID
    )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MAlloy();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MAlloy.Check_For_PP_TAlloy(varAlloyID, varFromDate, varOUID);
        }


        [WebMethod]
        public int PP_TAlloy_Delete
       (
            int varAlloyIOID,
            int varAlloyRefernceID
        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MAlloy();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MAlloy.PP_TAlloy_Delete(varAlloyIOID, varAlloyRefernceID);
        }

        #endregion

        #region PP_MCustomerStatementNote

        [WebMethod]
        public int PP_MCustomerStatementNote_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varCustomerStatementNoteCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerStatementNote();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerStatementNote.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varCustomerStatementNoteCode);
        }

        [WebMethod]
        public int PP_MCustomerStatementNote_Update
            (int varCustomerStatementNoteID,
                string varCode,
                string varDescription,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerStatementNote();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerStatementNote.Update(varCustomerStatementNoteID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int PP_MCustomerStatementNote_Delete
            (int varCustomerStatementNoteID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerStatementNote();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerStatementNote.Delete(varCustomerStatementNoteID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomerStatementNote_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerStatementNote();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerStatementNote.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PP_MCustomer

        [WebMethod]
        public int PP_MCustomer_Insert
            (short varSoftwareSubComponentID,
            byte varLoginLanguageID,
            int varCustomerAccountDefinationID,
            int varCustomerGroupID,
            int varProspectID,
            string varCode,
            string varDescription,
            byte varCustomerLanguageID,
            bool varIsPrimary,
            int varParentCustomerID,
            bool varIsGroupCustomer,
            int varCompanyID,
            int varDownloadInformationID,
            int varCustomerCreditID,
            int varCustomerAreaID,
            bool varOverruleCreditCheck,
            string varOverruleReason,
            DateTime varCustomerWinDate,
            int varTeethNumberingSystemID,
            bool varQualityWise,
            int varQualityFeedBackID,
            int varPreferenceFeedBackID,
            int varPayTermID,
            int varCustomerStatementNoteID,
            byte varCurrencyID,
            int varGroupTCDID,
            byte varUploadScanDocBasedOnID,
            int varEmergencyGroupTCDID,
            int varProductID,
            int varPriceListID,
            bool varPrintDeliveryChallan,
            string varShippingDetails,
            string varRemark,
            string varCompanyName,
            string varEmailID,
            int varCreatedbyID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
             decimal varNoOfShipments,
            decimal varRatePerShipment,
            int varCustomerContactProfileID,
            bool varRateFix,
            int varShipmentRateSheetID,
            bool varShippingChargeApply,
            bool varConvenienceFeeApply,
            decimal varConvenienceFee,
            byte varConvenienceFeeCriteria,
            byte varNatureOfBusinessID,
            int varShipmentTypeID,
            bool varBlockDelivery,
            int varBDID,
            int varSourceID,
            int varEventID,
            string varReference,
            decimal varRating,
            int varDeliveryZone,
            DateTime varPreferCallingTime,
            bool varBlockCSI,
            int varReferencePriceListID,
            int varCategoryID,
            int varPaymentCategoryID,
            out string varCustomerCode,
            out int varCustomerID,
            CUSTOMEROTHERINFO customerotherinfo,
            bool varPOD,
            out string varerrMsg,
            int GroupCustomerID
            , int varDefaultOUId
            , bool IsTransferFlag,
            string DatabaseName
            , int CompanyOU
            , int varSalesParentPriceListID
            , int varSalesZoneID,
            bool varIsBilling_Shiiping_address,
            int varGSTStateID,
            string varCustType
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Insert(
            varSoftwareSubComponentID,
            varLoginLanguageID,
            varCustomerAccountDefinationID,
            varProspectID,
            varCustomerGroupID,
            varCode,
            varDescription,
            varCustomerLanguageID,
            varIsPrimary,
            varParentCustomerID,
            varIsGroupCustomer,
            varCompanyID,
            varDownloadInformationID,
            varCustomerCreditID,
            varCustomerAreaID,
            varOverruleCreditCheck,
            varOverruleReason,
            varCustomerWinDate,
            varTeethNumberingSystemID,
            varQualityWise,
            varQualityFeedBackID,
            varPreferenceFeedBackID,
            varPayTermID,
            varCustomerStatementNoteID,
            varCurrencyID,
            varGroupTCDID,
            varUploadScanDocBasedOnID,
            varEmergencyGroupTCDID,
            varProductID,
            varPriceListID,
            varPrintDeliveryChallan,
            varShippingDetails,
            varRemark,
            varCompanyName,
            varEmailID,
            varCreatedbyID,
            varModifyByID,
            varAutomaticNumberingSystem,
            varNoOfShipments,
            varRatePerShipment,
            varCustomerContactProfileID,
            varRateFix,
            varShipmentRateSheetID,
            varShippingChargeApply,
            varConvenienceFeeApply,
            varConvenienceFee,
            varConvenienceFeeCriteria,
            varNatureOfBusinessID,
            varShipmentTypeID,
            varBlockDelivery,
            varBDID,
            varSourceID,
            varEventID,
            varReference,
            varRating,
            varDeliveryZone,
            varPreferCallingTime,
            varBlockCSI,
            varReferencePriceListID,
            varCategoryID,
            varPaymentCategoryID,
            out varCustomerCode,
            out varCustomerID,
            customerotherinfo, varPOD,
            out varerrMsg,
            GroupCustomerID
            , varDefaultOUId
            , IsTransferFlag
            , DatabaseName
            , CompanyOU
            , varSalesParentPriceListID
            , varSalesZoneID
            , varIsBilling_Shiiping_address
            , varGSTStateID
            , varCustType
           );
        }

        [WebMethod]
        public int PP_MCustomer_Update
            (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginLanguageID,
            int varCustomerID,
            int varCustomerAccountDefinationID,
            int varCustomerGroupID,
            string varCode,
            string varDescription,
            byte varCustomerLanguageID,
            bool varIsPrimary,
            int varParentCustomerID,
            bool varIsGroupCustomer,
            int varCompanyID,
            int varDownloadInformationID,
            int varCustomerCreditID,
            int varCustomerAreaID,
            bool varOverruleCreditCheck,
            string varOverruleReason,
            DateTime varCustomerWinDate,
            int varTeethNumberingSystemID,
            bool varQualityWise,
            int varQualityFeedBackID,
            int varPreferenceFeedBackID,
            int varPayTermID,
            int varCustomerStatementNoteID,
            byte varCurrencyID,
            int varGroupTCDID,
            byte varUploadScanDocBasedOnID,
            int varEmergencyGroupTCDID,
            int varProductID,
            int varPriceListID,
            bool varPrintDeliveryChallan,
            string varShippingDetails,
            string varRemark,
            string varCompanyName,
            string varEmailID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            decimal varNoOfShipments,
            decimal varRatePerShipment,
            int varCustomerContactProfileID,
            bool varRateFix,
            int varShipmentRateSheetID,
            bool varShippingChargeApply,
            bool varConvenienceFeeApply,
            decimal varConvenienceFee,
            byte varConvenienceFeeCriteria,
            byte varNatureOfBusinessID,
            int varShipmentTypeID,
            bool varBlockDelivery,
            int varBDID,
            int varSourceID,
            int varEventID,
            string varReference,
            decimal varRating,
            int varDeliveryZone,
            DateTime varPreferCallingTime,
            bool varBlockCSI,
            int varReferencePriceListID,
            int varCategoryID,
            int varPaymentCategoryID, bool varPOD, bool varchkcustomizedPricelist,
            int GroupCustomerID,
            string varCustomerEmailID,
            string varCustomerMobileNo,
            int CompanyOUID,
            string varCustType
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Update(
                (short)varSoftwareSubComponentID, varLoginLanguageID,
                varCustomerID,
                varCustomerAccountDefinationID,
                varCustomerGroupID,
                varCode,
                varDescription,
                varCustomerLanguageID,
                varIsPrimary,
                varParentCustomerID,
                varIsGroupCustomer,
                varCompanyID,
                varDownloadInformationID,
                varCustomerCreditID,
                varCustomerAreaID,
                varOverruleCreditCheck,
                varOverruleReason,
                varCustomerWinDate,
                varTeethNumberingSystemID,
                varQualityWise,
                varQualityFeedBackID,
                varPreferenceFeedBackID,
                varPayTermID,
                varCustomerStatementNoteID,
                varCurrencyID,
                varGroupTCDID,
                varUploadScanDocBasedOnID,
                varEmergencyGroupTCDID,
                varProductID,
                varPriceListID,
                varPrintDeliveryChallan,
                varShippingDetails,
                varRemark,
                varCompanyName,
                varEmailID,
                varModifyByID,
                varAutomaticNumberingSystem,
                varNoOfShipments,
                varRatePerShipment,
                varCustomerContactProfileID,
                varRateFix,
                varShipmentRateSheetID,
                varShippingChargeApply,
                varConvenienceFeeApply,
                varConvenienceFee,
                varConvenienceFeeCriteria,
                varNatureOfBusinessID,
                varShipmentTypeID,
                varBlockDelivery,
                varBDID,
                varSourceID,
                varEventID,
                varReference, varRating, varDeliveryZone
                , varPreferCallingTime,
                varBlockCSI,
                varReferencePriceListID,
                 varCategoryID,
                 varPaymentCategoryID, varPOD, varchkcustomizedPricelist, GroupCustomerID,
                   varCustomerEmailID,
             varCustomerMobileNo,
             CompanyOUID, varCustType);
        }


        [WebMethod]
        public int PP_MCustomer_DeactiveCustomerFromExcelFile
          (string varFileType, string varFilePath)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.PP_MCustomer_DeactiveCustomerFromExcelFile(varFileType, varFilePath);
        }

        [WebMethod]
        public bool Check_Customer_Exists
        (
            string CustomerCode,
            string Customer,
            int OrganizationUnitId,
            int CompanyId
        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Check_Customer_Exists(CustomerCode, Customer, OrganizationUnitId, CompanyId);
        }
        [WebMethod]
        public int PP_MCustomer_Delete
            (int varCustomerID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Delete(varCustomerID);
        }

        [WebMethod]
        public DataSet Get_UserPassword(string CustomerCode)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Get_UserPassword(Session, CustomerCode);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomer_Search
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varCustomerID,
                int varCustomerAccountDefinationID,
                //int varCustomerGroupID,
                string varCode,
                string varDescription,
                byte varCustomerLanguageID,
                int varParentCustomerID,
                int varCompanyID,
                int varDownloadInformationID,
                int varCustomerCreditID,
                int varCustomerAreaID,
                DateTime varCustomerWinDate,
                int varTeethNumberingSystemID,
                int varQualityFeedBackID,
                int varPreferenceFeedBackID,
                int varPayTermID,
                byte varCurrencyID,
                int varGroupTCDID,
                byte varUploadScanDocBasedOnID,
                int varEmergencyGroupTCDID,
                int varProductID,
                int varPriceListID,
                string varShippingDetails,
                string varRemark,
                string varCompanyName,
                int varCustomerStatementNoteID,
                bool varForQuickSearch,
                byte varNatureOfBusinessID,
                decimal varRating,
                int varDeliveryZone,
                int varReferencePriceListID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
                )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Search(
                varSoftwareSubComponentID, varOrganizationLanguageID,
                 varLoginLanguageid,
                 varCustomerID,
                 varCustomerAccountDefinationID,
                 //varCustomerGroupID,
                 varCode,
                 varDescription,
                 varCustomerLanguageID,
                 varParentCustomerID,
                 varCompanyID,
                 varDownloadInformationID,
                 varCustomerCreditID,
                 varCustomerAreaID,
                 varCustomerWinDate,
                 varTeethNumberingSystemID,
                 varQualityFeedBackID,
                 varPreferenceFeedBackID,
                 varPayTermID,
                 varCurrencyID,
                 varGroupTCDID,
                 varUploadScanDocBasedOnID,
                 varEmergencyGroupTCDID,
                 varProductID,
                 varPriceListID,
                 varShippingDetails,
                 varRemark,
                 varCompanyName,
                 varCustomerStatementNoteID,
                 varForQuickSearch,
                 varNatureOfBusinessID,
                 varRating,
                 varDeliveryZone,
                 varReferencePriceListID,
                 out returnDataSet,
                 out returnDataAdapter
                 );
        }

        [WebMethod]
        public int Customer_Save_Detail_Information
       (
           DataSet SQL_MyDataSet_Detail_Information, int CustomerID
       )
        {
            int returnVal;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information, CustomerID);
            return returnVal;
        }

        public DataSet Customer_Search_Detail_Information
        (
           int varCustomerID, int ProductID, DateTime varFromDate, DateTime varToDate, bool showcurrent
        )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Customer_Search_Detail_Information(Session, varCustomerID, ProductID, varFromDate, varToDate, showcurrent);
            return Sql_MyDataSet;
        }
        public DataSet DatabaseApiUrl(int DatabaseId)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.DatabaseApiUrl(DatabaseId);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public bool Check_GroupCustomer_Exists_ForCompany(int varCompanyID,
                                                          int varExcludeModuleID
                                                          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Check_GroupCustomer_Exists_ForCompany(varCompanyID, varExcludeModuleID);
        }

        [WebMethod]
        public bool Check_SD_MCustomer_Credit_Block(int varCustomerID,
                                                          int varCompanyID
                                                          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Check_SD_MCustomer_Credit_Block(varCustomerID, varCompanyID);
        }


        [WebMethod]
        public string Check_SD_MCustomer_Credit_Block_New(int varCustomerID, int varCompanyID, int varSituationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Check_SD_MCustomer_Credit_Block_New(varCustomerID, varCompanyID, varSituationID);
        }

        public DataSet Customer_QuickSearch
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginCompanyID,
                int varLoginOrganizationUnitID,
                int varLoginUserID,
                //int varLoginReferenceID,
                string varCodeDescription,
                bool varShowParentCustomer,
                bool varIsGroupCustomer,
                bool varShowAll,
                int varParentCustomerID,
                int varExcludeCustomerID,
                byte varNatureOfBusinessID,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Customer_QuickSearch(
                 varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid,
                 varLoginCompanyID, varLoginOrganizationUnitID, varLoginUserID, varCodeDescription, varShowParentCustomer,
                 varIsGroupCustomer, varShowAll, varParentCustomerID, varExcludeCustomerID, varNatureOfBusinessID, out returnDataAdapter);
            return Sql_MyDataSet;
        }


        public DataSet Customer_QuickSearch_ForJobEntry
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginCompanyID,
                int varLoginOrganizationUnitID,
                int varLoginUserID,
                //int varLoginReferenceID,
                string varCodeDescription,
                bool varShowParentCustomer,
                bool varIsGroupCustomer,
                bool varShowAll,
                int varParentCustomerID,
                int varExcludeCustomerID,
                byte varNatureOfBusinessID,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Customer_QuickSearch_ForJobentry(
                 varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid,
                 varLoginCompanyID, varLoginOrganizationUnitID, varLoginUserID, varCodeDescription, varShowParentCustomer,
                 varIsGroupCustomer, varShowAll, varParentCustomerID, varExcludeCustomerID, varNatureOfBusinessID, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        public DataSet Customer_StateWise
            (
                short varSoftwareSubComponentID,
                int varLoginOrganizationUnitID,
                string varCustomer,
                int varStateID,
                int varCityID,
                int varAreaID,
                int varSitutionID,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Customer_StateWise(
                 varSoftwareSubComponentID, varLoginOrganizationUnitID, varCustomer, varStateID, varCityID, varAreaID, varSitutionID, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_MCustomer_Search_Detail_Information
            (
                     int varLoginUserID,
                     byte varOrganizationLanguageID,
                     byte varLoginLanguageid,
                     int varCustomerAreaID,
                     int varCustomerGroupID,
                     int varOrganizationUnitID,
                    out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Search_Detail_Information_ForReport(varLoginUserID, varOrganizationLanguageID, varLoginLanguageid, varCustomerAreaID, varCustomerGroupID, varOrganizationUnitID, out returnDataAdapter);

            return Sql_MyDataSet;
        }

        #endregion

        #region PP_MSendMessage

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MSendMessage_Search_Customer
            (
                int varCustomerAreaID,
                int varCustomerID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSendMessage();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSendMessage.Search_Customer(
                 varCustomerAreaID,
                 varCustomerID,
                 out returnDataSet,
                 out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MSendMessage_Search_Customer_Attribute_Email
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                DataSet SQL_MyDataSet,
                string varSubject,
                string varBody
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSendMessage();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSendMessage.Search_Customer_Attribute_Email(Session,
                 (short)varSoftwareSubComponentID, SQL_MyDataSet, varSubject, varBody);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MSendMessage_Search_Customer_Attribute_SMS
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                DataSet SQL_MyDataSet,
                string varSMS
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSendMessage();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSendMessage.Search_Customer_Attribute_SMS(
                 (short)varSoftwareSubComponentID, SQL_MyDataSet, varSMS);
        }

        #endregion

        #region PP_MProspect

        [WebMethod]
        public DataSet PP_MProspect_SearchInformation
            (
                int varStatusID,
                string varSource,
                 string varCustomerCode,
                 string varCityDescription
                )
        {
            DataSet SQL_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProspect();
            SQL_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MProspect.SearchProspectInformation(
                 varStatusID,
                 varSource,
                 varCustomerCode,
                 varCityDescription
                 );
            return SQL_MyDataSet;
        }

        [WebMethod]
        public DataSet GetPriceList(bool DisplayBlank)
        {
            DataSet SQL_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProspect();
            SQL_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MProspect.GetPriceList(DisplayBlank);
            return SQL_MyDataSet;
        }


        [WebMethod]
        public int PP_MProspect_UpdateInformation
            (
                short varOrganisationUnitID,
                short varCreatedbyID,
                string varSource,
                DataTable SQL_MyDataSet_Detail_Information
                )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProspect();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProspect.PP_MProspect_UpdateInformation(
                 varOrganisationUnitID,
                 varCreatedbyID,
                 varSource,
                 SQL_MyDataSet_Detail_Information
                 );
        }

        [WebMethod]
        public int PP_MProspect_InsertInformation
            (
                short varOrganisationUnitID,
                short varCreatedbyID,
                DataTable SQL_MyDataSet_Detail_Information
                )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProspect();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProspect.PP_MProspect_InsertInformation(
                 varOrganisationUnitID,
                 varCreatedbyID,
                 SQL_MyDataSet_Detail_Information
                 );
        }

        [WebMethod]
        public int PP_MProspect_Insert
            (
            short varSoftwareSubComponentID,
            byte varLoginLanguageID,
            string varCode,
            string varDescription,
            string varRemark,
            int varCreatedbyID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            out string varProspectCode,
            out int varProspectID

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProspect();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProspect.Insert(
                 varSoftwareSubComponentID,
                 varLoginLanguageID,
                 varCode,
                 varDescription,
                 varRemark,
                 varCreatedbyID,
                 varModifyByID,
                 varAutomaticNumberingSystem,
                 out varProspectCode,
                 out varProspectID);
        }

        [WebMethod]
        public int PP_MProspect_Update
            (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginLanguageID,
            int varProspectID,
            string varCode,
            string varDescription,
            string varRemark,
            int varModifyByID,
            bool varAutomaticNumberingSystem
         )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProspect();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProspect.Update(
                (short)varSoftwareSubComponentID, varLoginLanguageID,
                varProspectID,
                 varCode,
                 varDescription,
                 varRemark,
                 varModifyByID,
                 varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int PP_MProspect_Delete
            (int varProspectID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProspect();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProspect.Delete(varProspectID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MProspect_Search
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varProspectID,
                string varCode,
                string varDescription,
                string varRemark,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProspect();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProspect.Search(
                varSoftwareSubComponentID, varOrganizationLanguageID,
                 varLoginLanguageid,
                 varProspectID,
                 varCode,
                 varDescription,
                 varRemark,
                 varForQuickSearch,
                 out returnDataSet,
                 out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MProspect_QuickSearch
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                string varCodeDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProspect();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProspect.QuickSearch(
                varSoftwareSubComponentID, varOrganizationLanguageID,
                 varLoginLanguageid,
                 varCodeDescription,
                 out returnDataSet,
                 out returnDataAdapter);
        }

        #endregion

        #region PP_ProspectAttempts
        [WebMethod]
        public DataSet PP_MProspect_Search_Attempt_Information
            (
                int varProspectID,
                int varAttemptID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProspect();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MProspect.Search_Attempt_Detail_Information(varProspectID, varAttemptID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int Save_Prospect_Attempt_Information
            (short varSoftwareSubComponentID,
              int varProspectID,
              int varCreatedByID,
              DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProspect();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProspect.Save_Prospect_Attempt_Information(varSoftwareSubComponentID, varProspectID, varCreatedByID, SQL_MyDataSet_Detail_Information);
        }
        #endregion

        #region PP_MCustomerContactProfile

        [WebMethod]
        public int PP_MCustomerContactProfile_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varUseOnlyHeadOffice,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varCustomerContactProfileCode,
                out int varCustomerContactProfileID,
                DataSet SQL_MyDataSet_DetailInformation_Event,
                DataSet SQL_MyDataSet_DetailInformation_Attribute)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerContactProfile();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerContactProfile.Insert((short)varSoftwareSubComponentID,
            varLoginRoleTypeID, varLoginLanguageID, varCode, varDescription, varUseOnlyHeadOffice, varCreatedByID,
            varModifyByID, varAutomaticNumberingSystem, out varCustomerContactProfileCode,
            out varCustomerContactProfileID, SQL_MyDataSet_DetailInformation_Event, SQL_MyDataSet_DetailInformation_Attribute);
        }

        [WebMethod]
        public int PP_MCustomerContactProfile_Update
            (
                int varCustomerContactProfileID,
                string varCode,
                string varDescription,
                bool varUseOnlyHeadOffice,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_DetailInformation_Event,
                DataSet SQL_MyDataSet_DetailInformation_Attribute)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerContactProfile();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerContactProfile.Update(varCustomerContactProfileID,
            varCode, varDescription, varUseOnlyHeadOffice, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_DetailInformation_Event,
            SQL_MyDataSet_DetailInformation_Attribute);
        }

        [WebMethod]
        public int PP_MCustomerContactProfile_Delete
            (
                int varCustomerContactProfileID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerContactProfile();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerContactProfile.Delete(varCustomerContactProfileID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomerContactProfile_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varCustomerContactProfileID,
                string varCode,
                string varDescription,
                bool varUseOnlyHeadOffice,
                bool varForQuickSearch,
                out DataSet Sql_MyDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerContactProfile();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerContactProfile.Search((short)varSoftwareSubComponentID,
            varOrganizationLanguageID, varLoginLanguageid, varCustomerContactProfileID, varCode, varDescription, varUseOnlyHeadOffice,
            varForQuickSearch, out Sql_MyDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet PP_MCustomerContactProfile_Search_Detail_Information_Event
            (
                int varProfileEventID,
                int varCustomerContactProfileID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerContactProfile();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerContactProfile.Search_Detail_Information_Event(varProfileEventID,
            varCustomerContactProfileID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_MCustomerContactProfile_Search_Detail_Information_Attribute
            (
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varCustomerContactProfileID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerContactProfile();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerContactProfile.Search_Detail_Information_Attribute(varOrganizationLanguageID, varLoginLanguageID, varCustomerContactProfileID);
            return Sql_MyDataSet;
        }

        #endregion

        #region PP_MShade

        [WebMethod]
        public int PP_MShade_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,

            string varDescription,
                int varShadeGuideID,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varShadeCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MShade();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MShade.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varShadeGuideID, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varShadeCode);
        }

        [WebMethod]
        public int PP_MShade_Update
            (
                int varShadeID,
                string varCode,
                string varDescription,
                int varShadeGuideID,
                int varModifyByID,
                bool varAutomaticNumberingSystem
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MShade();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MShade.Update(varShadeID, varCode, varDescription, varShadeGuideID, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int PP_MShade_Delete
            (int varShadeID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MShade();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MShade.Delete(varShadeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MShade_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varShadeGuideID,
            bool varForQuickSearch,
                out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MShade();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MShade.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varShadeGuideID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PP_MProductCategory

        [WebMethod]
        public int PP_MProductCategory_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out int varProductCategoryID,
                out string varProductCategoryCode
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductCategory();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductCategory.Insert(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varProductCategoryID, out varProductCategoryCode);
        }

        [WebMethod]
        public int PP_MProductCategory_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varProductCategoryID,
                string varCode,
                string varDescription,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductCategory();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductCategory.Update(Session, (short)varSoftwareSubComponentID, varProductCategoryID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int PP_MProductCategory_Delete
            (int varProductCategoryID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductCategory();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductCategory.Delete(varProductCategoryID);
        }

        public bool fn_check_IsPriceListExist
          (
            int varProductCategoryID
          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductCategory();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductCategory.fn_check_IsPriceListExist(varProductCategoryID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MProductCategory_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
            string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductCategory();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductCategory.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PP_MDepartment

        [WebMethod]
        public int PP_MDepartment_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                string varRemark,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varDepartmentCode,
                bool varIsParent,
                int varParentDepartmentID, int varDepartmentType, bool varIsMandatory,
            int varSequenceNumber)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDepartment();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDepartment.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varRemark, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varDepartmentCode, varIsParent, varParentDepartmentID, varDepartmentType, varIsMandatory, varSequenceNumber);
        }

        [WebMethod]
        public int PP_MDepartment_Update
            (int varDepartmentID,
                string varCode,
                string varDescription,
                string varRemark,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                bool varIsParent,
                int varParentDepartmentID, int varDepartmentType, bool varIsMandatory, int varSequenceNumber, bool varIsDeactivate)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDepartment();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDepartment.Update(varDepartmentID, varCode, varDescription, varRemark, varModifyByID, varAutomaticNumberingSystem, varIsParent, varParentDepartmentID, varDepartmentType, varIsMandatory, varSequenceNumber, varIsDeactivate);
        }


        [WebMethod]
        public string Check_PP_MDepartment_IsMandatory(int varDepartmnetID, int OUID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDepartment();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDepartment.Check_PP_MDepartment_IsMandatory(varDepartmnetID, OUID);
        }
        [WebMethod]
        public int PP_MDepartment_Delete
            (int varDepartmentID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDepartment();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDepartment.Delete(varDepartmentID);
        }

        [WebMethod]
        public int PP_MTax_Delete
            (int varDepartmentID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MTax();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MTax.Delete(varDepartmentID);
        }

        [WebMethod]
        public int PP_MTax_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                decimal varPercentage,
                string varRemark,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varDepartmentCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MTax();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MTax.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varPercentage, varRemark, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varDepartmentCode);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MTax_Search
         (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
             byte varOrganizationLanguageID,
             byte varLoginLanguageID,
             string varCode,
             string varDescription,
             string varRemark,
             bool varForQuickSearch,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MTax();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MTax.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varRemark, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public int PP_MTax_Update
        (int varDepartmentID,
            string varCode,
            string varDescription,
            decimal varPercentage,
            string varRemark,
        int varModifyByID,
            bool varAutomaticNumberingSystem)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MTax();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MTax.Update(varDepartmentID, varCode, varDescription, varPercentage, varRemark, varModifyByID, varAutomaticNumberingSystem);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MDepartment_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                string varRemark,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                int varScapeDepartmentID,
                int varSituationID, int varDepartmentTypeID
                )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDepartment();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDepartment.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varRemark, varForQuickSearch, out returnDataSet, out returnDataAdapter, varScapeDepartmentID, varSituationID, varDepartmentTypeID);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MDepartment_Search_Departmentype
           (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
               byte varOrganizationLanguageID,
               byte varLoginLanguageID,
               string varCode,
               string varDescription,
               string varRemark,
               bool varForQuickSearch,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter,
               int varScapeDepartmentID,
               int varSituationID,
               int varDepartmentTypeID
               )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDepartment();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDepartment.Search_DepartmentType((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varRemark, varForQuickSearch, out returnDataSet, out returnDataAdapter, varScapeDepartmentID, varSituationID, varDepartmentTypeID);
        }


        #endregion

        #region ThirdPartyLab

        [WebMethod]
        public int PP_MThirdPartyLab_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varThirdPartyLabCode,
                bool varDeactivate)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MThirdPartyLab();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MThirdPartyLab.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varOrganizationUnitID, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varThirdPartyLabCode,varDeactivate);
        }

        [WebMethod]
        public int PP_MThirdPartyLab_Update
            (int varDepartmentID,
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                bool varDeactivate)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MThirdPartyLab();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MThirdPartyLab.Update(varDepartmentID, varCode, varDescription, varOrganizationUnitID, varModifyByID, varAutomaticNumberingSystem,varDeactivate);
        }

        [WebMethod]
        public int PP_MThirdPartyLab_Delete
            (int varDepartmentID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MThirdPartyLab();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MThirdPartyLab.Delete(varDepartmentID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MThirdPartyLab_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                int varOrgnizationUnitID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MThirdPartyLab();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MThirdPartyLab.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter, varOrgnizationUnitID);
        }

        #endregion

        #region DeliveryZone vIvEk

        [WebMethod]
        public int PP_MDeliveryZone_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,

                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varDeliveryZoneCode, int cmbEntryOU, int cmbInvoiceOU)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDeliveryZone();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDeliveryZone.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varDeliveryZoneCode, cmbEntryOU, cmbInvoiceOU);
        }

        [WebMethod]
        public int PP_MDeliveryZone_Update
            (int varDepartmentID,
                string varCode,
                string varDescription,

                int varModifyByID,
                bool varAutomaticNumberingSystem, int cmbEntryOU, int cmbInvoiceOU)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDeliveryZone();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDeliveryZone.Update(varDepartmentID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem, cmbEntryOU, cmbInvoiceOU);
        }

        [WebMethod]
        public int PP_MDeliveryZone_Delete
            (int varDepartmentID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDeliveryZone();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDeliveryZone.Delete(varDepartmentID);
        }
        [WebMethod]
        public bool fn_check_ZoneExist
            (int varDepartmentID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDeliveryZone();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDeliveryZone.fn_check_ZoneExist(varDepartmentID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MDeliveryZone_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDeliveryZone();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDeliveryZone.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion




        [WebMethod]
        public int Common_AvailiblityRule_Insert
            (
                int varCustomerID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_Tax();

            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_Tax.SaveDetailInformation(varCustomerID, varCreatedByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int Common_EntryPref_Insert
            (
                int varCustomerID,
                int varBarnchCustomerID,
                int varDoctorID,
                int varCreatedBy,
                //List<> SQL_MyDataSet_Detail_Information
                List<BL_Common.PP_TJobEntry_Preference1> Pref_List
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry_Preference();

            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry_Preference.SaveDetailInformation(varCustomerID, varBarnchCustomerID, varDoctorID, varCreatedBy, Pref_List);
        }

        [WebMethod]
        public List<PP_TJobEntry_Preference1> Common_EntryPref_Search
            (
            int varCustomerID,
            int varBarchCustomerID,
            int varDoctorID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry_Preference();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry_Preference.Search_Detail_Information(varCustomerID, varBarchCustomerID, varDoctorID);
        }

        //Vishal
        [WebMethod]
        public int PP_MCustomer_AllowWeight_AWMapping_Insert
            (
                int varCustomerID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AllowWeight_AWMapping();

            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AllowWeight_AWMapping.SaveDetailInformation(varCustomerID, varCreatedByID, SQL_MyDataSet_Detail_Information);
        }
        //Vishal

        [WebMethod]
        public DataSet pg_pp_MCustomer_Tax_Search
            (int varCustomerID,
            int varSituationID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_Tax();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_Tax.Search_Detail_Information(varCustomerID, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_MCustomer_AllowWeight_AWMapping_Search
            (int varCustomerID,
            int varSituationID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AllowWeight_AWMapping();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AllowWeight_AWMapping.Search_Detail_Information(varCustomerID, varSituationID);
            return Sql_MyDataSet;
        }

        #region PP_MCustomerGroup

        [WebMethod]
        public int PP_MCustomerGroup_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varNumberingSystemDetailID,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varCustomerGroupCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerGroup();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerGroup.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varNumberingSystemDetailID, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varCustomerGroupCode);
        }

        [WebMethod]
        public int PP_MCustomerGroup_Update
            (int varCustomerGroupID,
                string varCode,
                string varDescription,
                int varNumberingSystemDetailID,
                int varModifyByID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerGroup();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerGroup.Update(varCustomerGroupID, varCode, varDescription, varNumberingSystemDetailID, varModifyByID);
        }

        [WebMethod]
        public int PP_MCustomerGroup_Delete
            (int varCustomerGroupID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerGroup();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerGroup.Delete(varCustomerGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomerGroup_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varNumberingSystemDetailID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerGroup();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerGroup.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varNumberingSystemDetailID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PP_MMaterial

        [WebMethod]
        public int PP_MMaterial_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varLabMaterial,
                bool varCustomerMaterial,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varMaterialCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MMaterial();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MMaterial.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varLabMaterial, varCustomerMaterial, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varMaterialCode);
        }

        [WebMethod]
        public int PP_MMaterial_Update
            (int varMaterialID,
                string varCode,
                string varDescription,
                bool varLabMaterial,
                bool varCustomerMaterial,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MMaterial();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MMaterial.Update(varMaterialID, varCode, varDescription, varLabMaterial, varCustomerMaterial, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int PP_MMaterial_Delete
            (int varMaterialID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MMaterial();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MMaterial.Delete(varMaterialID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MMaterial_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                byte varMaterialTypeID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MMaterial();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MMaterial.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varMaterialTypeID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public void Check_Material_Exists_TypeWise
            (int varMaterialID,
                out bool varCustomerMaterialIsExist,
                out bool varLabMaterialIsExist)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MMaterial();
            BL_ProductionPlanning.ProductionPlanning.ClsPP_MMaterial.Check_Material_Exists_TypeWise(varMaterialID, out varCustomerMaterialIsExist, out varLabMaterialIsExist);
        }

        #endregion

        #region PP_MProcess

        [WebMethod]
        public int PP_MProcess_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varDepartmentID,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                int varSequence, bool varIsMandatory,
                out string varProcessCode, DataSet Mydatasat,string LegacyCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcess();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcess.Insert(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varDepartmentID, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, varSequence, 
                varIsMandatory, out varProcessCode, Mydatasat,LegacyCode);
        }

        [WebMethod]
        public int PP_MProcess_Update
            (int varProcessID,
                string varCode,
                string varDescription,
                int varDepartmentID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                int varSequence, bool varIsMandatory, DataSet Mydatasat,string LegacyCode,
                bool varIsDeactivate)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcess();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcess.Update(Session, varProcessID, varCode, varDescription, varDepartmentID, varModifyByID, varAutomaticNumberingSystem, varSequence, varIsMandatory, Mydatasat, LegacyCode, varIsDeactivate);
        }

        [WebMethod]
        public int PP_MProcess_Delete
            (int varProcessID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcess();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcess.Delete(varProcessID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MProcess_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varDepartmentID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
                )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcess();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcess.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varDepartmentID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MProcess_Search_Quicksearch
           (string varDescription,
            int varDepartmentID,
            int varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcess();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcess.Quicksearch(varDescription, varDepartmentID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        public DataSet Process_Search_Detail_Information
           (
              int varGroupDetailID,
               int varGroupID
           )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcess();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcess.Process_Search_Detail_Information(varGroupDetailID, varGroupID);
            return Sql_MyDataSet;
        }


        public DataSet PP_MProcess_Search_Detail_Information
           (
               int varProcessDetailID,
              int varProcessID
           )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcess();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcess.Process_Search_Detail_Information(varProcessDetailID, varProcessID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public bool Check_Process_Used_In_JobEntry_JobProcess(int varProcessID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcess();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcess.Check_Process_Used_In_JobEntry_JobProcess(varProcessID);
        }

        [WebMethod]
        public bool Check_Process_repeat_In_JobEntry_JobProcess
            (
                   int varDepartmentID,
                   int varSequence
                   )
        {
            BL_Common.Common clsCommon = new BL_Common.Common();
            return clsCommon.Common_Check_Process_repeat(varDepartmentID, varSequence);

        }

        [WebMethod]
        public bool Check_SequenceNumber_repeat_In_Depatrment
            (
             int varSequenceNumber
             )
        {
            BL_Common.Common clsCommon = new BL_Common.Common();
            return clsCommon.Check_repeat_Depatrment_SequenceNumber(varSequenceNumber);

        }


        #endregion

        #region RPT_PP_JobDeliveryRegister_laxmidental

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_JobDeliveryRegister__laxmidental(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
              short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            byte varJobDeliveryTypeID,
            int varCustomerID,
            int varReferenceCustomerID,
            int varDoctorID,
            int varBranchID,
            int varCourierID,
            string varOutgoingCourierAWBNo,
            int varDeliveryBoyEmployeeID,
            string varFromTransactionNumber,
            string varToTransactionNumber,
            DateTime varStartDate,
            DateTime varEndDate,
            string varDataSetName,
            string varTableName,
            DataSet varxmltext,
            byte varSituationID,
            string varCustomer,
            string varOrganizationUnit,
            string varDeliveryType,
            string varDeliveryBoy,
            string varCourier,
            string varTrackingNo,
            string varFromJobDeliveryNo,
            string varToJobDeliveryNo,
            string varCustomerCode,
            string varReferenceCustomer,
            string varDoctor,
            string varBranch
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_JobDeliveryRegister_laxmidental(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varJobDeliveryTypeID,
                varCustomerID, varReferenceCustomerID, varDoctorID, varBranchID,
                varCourierID, varOutgoingCourierAWBNo, varDeliveryBoyEmployeeID, varFromTransactionNumber, varToTransactionNumber, varStartDate, varEndDate, varDataSetName, varTableName, varxmltext, varSituationID, varCustomer, varOrganizationUnit, varDeliveryType, varDeliveryBoy, varCourier, varTrackingNo, varFromJobDeliveryNo, varToJobDeliveryNo,
                varCustomerCode, varReferenceCustomer, varDoctor, varBranch);
        }
        #endregion

        #region PP_MJobStage

        [WebMethod]
        public int PP_MJobStage_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varJobStageCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MJobStage();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MJobStage.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varJobStageCode);
        }

        [WebMethod]
        public int PP_MJobStage_Update
            (int varJobStageID,
                string varCode,
                string varDescription,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MJobStage();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MJobStage.Update(varJobStageID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int PP_MJobStage_Delete
            (int varJobStageID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MJobStage();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MJobStage.Delete(varJobStageID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MJobStage_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MJobStage();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MJobStage.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PP_MShadeGuide

        [WebMethod]
        public int PP_MShadeGuide_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginLanguageID,
            string varCode,
            string varDescription,
            bool varIsDefault,
            int varCreatedByID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            out string varShadeGuideCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MShadeGuide();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MShadeGuide.Insert((short)varSoftwareSubComponentID,
             varLoginLanguageID,
             varCode,
             varDescription,
             varIsDefault,
             varCreatedByID,
             varModifyByID,
             varAutomaticNumberingSystem, out varShadeGuideCode);
        }

        [WebMethod]
        public int PP_MShadeGuide_Update
            (
                int varShadeGuideID,
                string varCode,
                string varDescription,
                bool varIsDefault,
                int varModifyByID,
                bool varAutomaticNumberingSystem
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MShadeGuide();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MShadeGuide.Update(varShadeGuideID, varCode, varDescription, varIsDefault, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int PP_MShadeGuide_Delete
            (int varShadeGuideID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MShadeGuide();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MShadeGuide.Delete(varShadeGuideID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MShadeGuide_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varIsDefault,
                bool varShowAll,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MShadeGuide();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MShadeGuide.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varIsDefault, varShowAll, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool PP_MShadeGuide_Check_For_Default_Exists
            (int varShadeGuideID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MShadeGuide();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MShadeGuide.Check_For_Default_Exists(varShadeGuideID);
        }

        #endregion

        #region PP_MDayWiseColorCoding

        [WebMethod]
        public int PP_MDayWiseColorCoding_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varEmergency,
                string varSunday,
                string varMonday,
                string varTuesday,
                string varWednesday,
                string varThursday,
                string varFriday,
                string varSaturday,
                string varOneDayRush,
                string varTwoDayRush,
                string varMoreThanSevenDay,
                int varCreatedByID,
                int varModifyByID,
                DataSet varPP_MDayWiseColorCoding_Detail)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDayWiseColorCoding();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDayWiseColorCoding.Insert(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varEmergency, varSunday, varMonday, varTuesday, varWednesday, varThursday, varFriday, varSaturday, varOneDayRush, varTwoDayRush, varMoreThanSevenDay, varCreatedByID, varModifyByID, varPP_MDayWiseColorCoding_Detail);
        }

        [WebMethod]
        public int PP_MDayWiseColorCoding_Update
            (int varDayWiseColorCodingID,
                string varEmergency,
                string varSunday,
                string varMonday,
                string varTuesday,
                string varWednesday,
                string varThursday,
                string varFriday,
                string varSaturday,
                string varOneDayRush,
                string varTwoDayRush,
                string varMoreThanSevenDay,
                int varModifyByID,
                DataSet varPP_MDayWiseColorCoding_Detail)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDayWiseColorCoding();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDayWiseColorCoding.Update(Session, varDayWiseColorCodingID, varEmergency, varSunday, varMonday, varTuesday, varWednesday, varThursday, varFriday, varSaturday, varOneDayRush, varTwoDayRush, varMoreThanSevenDay, varModifyByID, varPP_MDayWiseColorCoding_Detail);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MDayWiseColorCoding_Search
            (out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDayWiseColorCoding();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDayWiseColorCoding.Search(out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MDayWiseColorCoding_Search_Detail
           (
            int varDayWiseColorCodingID,
            out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDayWiseColorCoding();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDayWiseColorCoding.Search_Detail_Information(Session, varDayWiseColorCodingID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PP_MProduct
        [WebMethod]
        public int PP_MProduct_Insert
           (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               byte varLoginLanguageID,
               string varCode,
               string varDescription,
               int varProductCategoryID,
               int varProductGroupID,
               int varProductBrandID,
               bool varRequiredAlloy,
               bool varUserCanChangeAlloy,
               int varAlloyID,
               bool varTeethNumber1,
               bool varTeethNumber2,
               bool varTeethNumber3,
               bool varTeethNumber4,
               bool varTeethNumber5,
               bool varTeethNumber6,
               bool varTeethNumber7,
               bool varTeethNumber8,
               bool varTeethNumber9,
               bool varTeethNumber10,
               bool varTeethNumber11,
               bool varTeethNumber12,
               bool varTeethNumber13,
               bool varTeethNumber14,
               bool varTeethNumber15,
               bool varTeethNumber16,
               bool varTeethNumber17,
               bool varTeethNumber18,
               bool varTeethNumber19,
               bool varTeethNumber20,
               bool varTeethNumber21,
               bool varTeethNumber22,
               bool varTeethNumber23,
               bool varTeethNumber24,
               bool varTeethNumber25,
               bool varTeethNumber26,
               bool varTeethNumber27,
               bool varTeethNumber28,
               bool varTeethNumber29,
               bool varTeethNumber30,
               bool varTeethNumber31,
               bool varTeethNumber32,
               int varCreatedbyID,
               int varModifyByID,
               bool varAutomaticNumberingSystem,
               string varLegacyCode,
               bool varIsPremium,
               bool varIsDesigningProduct,
               bool varSkipProcess,
               double varMaxPoint,
               int varProduteDesign,
               int varHours,
               bool varPrintWarrantyCard,
               int varWarrantyCardTemplate,
               bool varSMS_Download,
               int varSMS_Download_Min,
               bool varSMS_Upload,
               int varSMS_Upload_Min,
               bool varDeactivate,
               bool varRequiredShared,
               bool varSupplierWarrantyCard, int varProductTypeID,
               string varDescriptionOtherLang,
               int varSalesCategoryID,
               int varDentalTypeID,
              bool varDoNotPrintonJobCart,
           int varRestorationTypeID, bool varDoNotcount,
               DataSet SQL_MyDataSet_Detail_Information,
               out string varProductCode,
               bool skipSMS,
               bool skipEmail,
               string varSelectedJobDesign,
                int varAlignerStageID,
               string JobStage, double varMaxDiscountPercentage,
               string varHSN, bool varUnlimitedUnits, string WarrantyText,
               bool varIsCheckQualityMeasuring,
                int varQualityMeasuringID,
                bool varExcludeInInvoice,
                int TreatmentDuration
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProduct();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProduct.Insert((short)varSoftwareSubComponentID, varLoginLanguageID,
            varCode, varDescription, varProductCategoryID, varProductGroupID, varProductBrandID, varRequiredAlloy, varAlloyID, varUserCanChangeAlloy, varTeethNumber1,
            varTeethNumber2, varTeethNumber3, varTeethNumber4, varTeethNumber5, varTeethNumber6, varTeethNumber7, varTeethNumber8,
            varTeethNumber9, varTeethNumber10, varTeethNumber11, varTeethNumber12, varTeethNumber13, varTeethNumber14, varTeethNumber15,
            varTeethNumber16, varTeethNumber17, varTeethNumber18, varTeethNumber19, varTeethNumber20, varTeethNumber21, varTeethNumber22,
            varTeethNumber23, varTeethNumber24, varTeethNumber25, varTeethNumber26, varTeethNumber27, varTeethNumber28,
            varTeethNumber29, varTeethNumber30, varTeethNumber31, varTeethNumber32, varCreatedbyID, varModifyByID,
            varAutomaticNumberingSystem, varLegacyCode, varIsPremium, varIsDesigningProduct, varSkipProcess, varMaxPoint, varProduteDesign, varHours, varPrintWarrantyCard, varWarrantyCardTemplate, varSMS_Download,
            varSMS_Download_Min,
            varSMS_Upload,
            varSMS_Upload_Min, varDeactivate, varRequiredShared, varSupplierWarrantyCard, varProductTypeID, varDescriptionOtherLang, varSalesCategoryID, varDentalTypeID,
            varDoNotPrintonJobCart, varRestorationTypeID, varDoNotcount, SQL_MyDataSet_Detail_Information, out varProductCode, skipSMS, skipEmail, varSelectedJobDesign,
            varAlignerStageID, JobStage, varMaxDiscountPercentage, varHSN, varUnlimitedUnits, WarrantyText,
             varIsCheckQualityMeasuring,
                 varQualityMeasuringID, varExcludeInInvoice, TreatmentDuration);
        }
        [WebMethod]
        public int PP_MProduct_Update
                (int varProductID,
                    string varCode,
                    string varDescription,
                    int varProductGroupID,
                    int varProductCategoryID,
                int varProductBrandID,
                int varLanguageID,
                bool varRequiredAlloy,
                int varAlloyID,
                bool varUserCanChangeAlloy,
                bool varTeethNumber1,
                bool varTeethNumber2,
                bool varTeethNumber3,
                bool varTeethNumber4,
                bool varTeethNumber5,
                bool varTeethNumber6,
                bool varTeethNumber7,
                bool varTeethNumber8,
                bool varTeethNumber9,
                bool varTeethNumber10,
                bool varTeethNumber11,
                bool varTeethNumber12,
                bool varTeethNumber13,
                bool varTeethNumber14,
                bool varTeethNumber15,
                bool varTeethNumber16,
                bool varTeethNumber17,
                bool varTeethNumber18,
                bool varTeethNumber19,
                bool varTeethNumber20,
                bool varTeethNumber21,
                bool varTeethNumber22,
                bool varTeethNumber23,
                bool varTeethNumber24,
                bool varTeethNumber25,
                bool varTeethNumber26,
                bool varTeethNumber27,
                bool varTeethNumber28,
                bool varTeethNumber29,
                bool varTeethNumber30,
                bool varTeethNumber31,
                bool varTeethNumber32,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                string varLegacyCode,
                bool varIsPremium,
                bool varIsDesigningProduct,
                bool varSkipProcess,
                double varMaxPoint,
                int varProduteDesign,
                int varHours,
                bool varPrintWarrantyCard,
                int varWarrantyCardTemplate,
                bool varSMS_Download,
                int varSMS_Download_Min,
                bool varSMS_Upload,
                int varSMS_Upload_Min,
                bool varDeactivate,
                bool varRequiredShared,
                bool varSupplierWarrantyCard, int varProductType,
                string varDescriptionOtherLang,
                int varSalesCategory,
                int varDentalTypeID, bool varDoNotPrintonJobCart,

                DataSet SQL_MyDataSet_Detail_Information,
                int varRestorationTypeID, bool varDoNotcount,
                bool skipSMS,
                    bool skipEmail,
                    string JobDesign,
                    int varAlignerStageID,
                    string JobStage,
                    double varMaxDiscountPercentage
            , string varHSN, bool varUnlimitedUnits, string WarrantyText,
                    bool varIsCheckQualityMeasuring,
                int varQualityMeasuringID,
            bool varExcludeInInvoice,
             int TreatmentDuration
                )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProduct();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProduct.Update(varProductID, varCode, varDescription, varProductGroupID,
                 varProductCategoryID, varProductBrandID, varLanguageID, varRequiredAlloy, varAlloyID, varUserCanChangeAlloy, varTeethNumber1, varTeethNumber2,
                 varTeethNumber3, varTeethNumber4, varTeethNumber5, varTeethNumber6, varTeethNumber7, varTeethNumber8, varTeethNumber9,
                 varTeethNumber10, varTeethNumber11, varTeethNumber12, varTeethNumber13, varTeethNumber14, varTeethNumber15, varTeethNumber16,
                 varTeethNumber17, varTeethNumber18, varTeethNumber19, varTeethNumber20, varTeethNumber21, varTeethNumber22, varTeethNumber23,
                 varTeethNumber24, varTeethNumber25, varTeethNumber26, varTeethNumber27, varTeethNumber28, varTeethNumber29, varTeethNumber30,
                 varTeethNumber31, varTeethNumber32, varModifyByID, varAutomaticNumberingSystem, varLegacyCode, varIsPremium, varIsDesigningProduct, varSkipProcess, varMaxPoint,
                 varProduteDesign, varHours, varPrintWarrantyCard, varWarrantyCardTemplate, varSMS_Download, varSMS_Download_Min, varSMS_Upload, varSMS_Upload_Min,
                 varDeactivate, varRequiredShared, varSupplierWarrantyCard, varProductType, varDescriptionOtherLang, varSalesCategory, varDentalTypeID, varDoNotPrintonJobCart,
                  SQL_MyDataSet_Detail_Information, varRestorationTypeID, varDoNotcount, skipSMS, skipEmail, JobDesign,
                  varAlignerStageID, JobStage, varMaxDiscountPercentage, varHSN, varUnlimitedUnits, WarrantyText,
                   varIsCheckQualityMeasuring,
                 varQualityMeasuringID, varExcludeInInvoice, TreatmentDuration);
        }
        [WebMethod]
        public DataSet Customer_Search_BillDiscount_Information
   (
      int varCustomerID, DateTime varFromDate, DateTime varToDate, bool showcurrent
   )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Customer_Search_BillDiscount_Information(Session, varCustomerID, varFromDate, varToDate, showcurrent);
            return Sql_MyDataSet;
        }

        public DataSet Customer_Search_DiscountType_Information
        (
         int varCustomerID,
         int varProductID, DateTime varFromDate, DateTime varToDate, bool showcurrent
        )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.Customer_Search_DiscountType_Information(Session, varCustomerID, varProductID, varFromDate, varToDate, showcurrent);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public int PP_MProduct_Delete
            (int varProductID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProduct();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProduct.Delete(varProductID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MProduct_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varProductID,
                string varCode,
                string varDescription,
                int varProductGroupID,
                int varProductCategoryID,
                bool varRequiredAlloy,
                int varAlloyID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProduct();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProduct.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID,
            varLoginLanguageid, varProductID, varCode, varDescription, varProductGroupID, varProductCategoryID, varRequiredAlloy,
            varAlloyID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MProduct_Search_Customerwise
            (string varDescription,
                 int varCustomerID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProduct();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProduct.PP_MProduct_Search_Customerwise(varDescription, varCustomerID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet PP_MProduct_Search_Detail_Information
            (byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varProductID,
                int varProcessPlanID,
                int varOrganizationUnitID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProduct();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MProduct.Search_Detail_Information(varOrganizationLanguageID,
            varLoginLanguageid, varProductID, varProcessPlanID, varOrganizationUnitID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MProduct_Search_Product_FeedBack
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                    byte varOrganizationLanguageID,
                    byte varLoginLanguageid,
                    int varFeedBackID,
                    string varCodeDescription,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProduct();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProduct.Search_Product_FeedBack((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varFeedBackID, varCodeDescription, out returnDataSet, out returnDataAdapter);
        }




        #endregion

        #region PP_MTeethNumberingSystem

        [WebMethod]
        public int PP_MTeethNumberingSystem_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                byte varTeeth1,
                byte varTeeth2,
                byte varTeeth3,
                byte varTeeth4,
                byte varTeeth5,
                byte varTeeth6,
                byte varTeeth7,
                byte varTeeth8,
                byte varTeeth9,
                byte varTeeth10,
                byte varTeeth11,
                byte varTeeth12,
                byte varTeeth13,
                byte varTeeth14,
                byte varTeeth15,
                byte varTeeth16,
                byte varTeeth17,
                byte varTeeth18,
                byte varTeeth19,
                byte varTeeth20,
                byte varTeeth21,
                byte varTeeth22,
                byte varTeeth23,
                byte varTeeth24,
                byte varTeeth25,
                byte varTeeth26,
                byte varTeeth27,
                byte varTeeth28,
                byte varTeeth29,
                byte varTeeth30,
                byte varTeeth31,
                byte varTeeth32,
                string varUL,
                string varUR,
                string varLL,
                string varLR,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varTeethNumberingSystemCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MTeethNumberingSystem();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MTeethNumberingSystem.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varTeeth1, varTeeth2, varTeeth3, varTeeth4,
                varTeeth5, varTeeth6, varTeeth7, varTeeth8, varTeeth9, varTeeth10, varTeeth11, varTeeth12, varTeeth13, varTeeth14, varTeeth15, varTeeth16, varTeeth17, varTeeth18, varTeeth19, varTeeth20,
                varTeeth21, varTeeth22, varTeeth23, varTeeth24, varTeeth25, varTeeth26, varTeeth27, varTeeth28, varTeeth29, varTeeth30, varTeeth31, varTeeth32,
                varUL, varUR, varLL, varLR, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varTeethNumberingSystemCode);
        }

        [WebMethod]
        public int PP_MTeethNumberingSystem_Update
            (int varTeethNumberingSystemID,
                string varCode,
                string varDescription,
                byte varTeeth1,
                byte varTeeth2,
                byte varTeeth3,
                byte varTeeth4,
                byte varTeeth5,
                byte varTeeth6,
                byte varTeeth7,
                byte varTeeth8,
                byte varTeeth9,
                byte varTeeth10,
                byte varTeeth11,
                byte varTeeth12,
                byte varTeeth13,
                byte varTeeth14,
                byte varTeeth15,
                byte varTeeth16,
                byte varTeeth17,
                byte varTeeth18,
                byte varTeeth19,
                byte varTeeth20,
                byte varTeeth21,
                byte varTeeth22,
                byte varTeeth23,
                byte varTeeth24,
                byte varTeeth25,
                byte varTeeth26,
                byte varTeeth27,
                byte varTeeth28,
                byte varTeeth29,
                byte varTeeth30,
                byte varTeeth31,
                byte varTeeth32,
                string varUL,
                string varUR,
                string varLL,
                string varLR,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MTeethNumberingSystem();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MTeethNumberingSystem.Update(varTeethNumberingSystemID, varCode, varDescription, varTeeth1, varTeeth2, varTeeth3, varTeeth4,
                varTeeth5, varTeeth6, varTeeth7, varTeeth8, varTeeth9, varTeeth10, varTeeth11, varTeeth12, varTeeth13, varTeeth14, varTeeth15, varTeeth16, varTeeth17, varTeeth18, varTeeth19, varTeeth20,
                varTeeth21, varTeeth22, varTeeth23, varTeeth24, varTeeth25, varTeeth26, varTeeth27, varTeeth28, varTeeth29, varTeeth30, varTeeth31, varTeeth32, varUL, varUR, varLL, varLR, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int PP_MTeethNumberingSystem_Delete
            (int varTeethNumberingSystemID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MTeethNumberingSystem();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MTeethNumberingSystem.Delete(varTeethNumberingSystemID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MTeethNumberingSystem_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MTeethNumberingSystem();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MTeethNumberingSystem.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PP_MGroupTCD

        [WebMethod]
        public DataSet PP_MGroupTCD_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            string varCode,
            string varDescription,
            bool varDeactivate,
            bool varShowall,
            bool varForQuickSearch
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MGroupTCD();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MGroupTCD.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varDeactivate, varShowall, varForQuickSearch);
            return Sql_MyDataSet;
        }

        #endregion

        #region PP_MPriceList

        [WebMethod]
        public int PP_MPriceList_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varParentPriceList,
                byte varStatusID,
                byte varPriceListTypeID,
                string varCode,
                string varDescription,
                byte varVersionno,
                byte varCurrencyID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                int varCreatedbyID,
                int varModifyByID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varPriceListCode,
                out int varPriceListID,
                bool varAmend,
                bool varAuthorize,
                bool IsSaleOrder, bool varstandardprice, bool chkIsFixed
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Insert(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varParentPriceList, varStatusID,
                varPriceListTypeID, varCode, varDescription, varVersionno, varCurrencyID, varEffectiveFrom, varEffectiveTo,
                varCreatedbyID, varModifyByID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varPriceListCode, out varPriceListID, varAmend, varAuthorize, IsSaleOrder,
                varstandardprice, chkIsFixed);
        }

        [WebMethod]
        public int PP_MPriceList_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varParentPriceList,
                int varPriceListID,
                byte varPriceListTypeID,
                string varCode,
                string varDescription,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                int varModifyByID,
             string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varAuthorize,
                bool IsSaleOrder, bool varstandardprice, bool chkIsFixed
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Update(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varParentPriceList,
               varPriceListID, varPriceListTypeID, varCode, varDescription, varEffectiveFrom, varEffectiveTo,
               varModifyByID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information, varAuthorize, IsSaleOrder
               , varstandardprice, chkIsFixed);
        }

        [WebMethod]
        public int PP_MPriceList_Delete
            (int varPriceListID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Delete(varPriceListID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MPriceList_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varStatusID,
                byte varPriceListTypeID,
                string varCode,
                string varDescription,
                byte varVersionNo,
                byte varCurrencyID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varVersionWise,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Search((short)varSoftwareSubcomponentID,
            varOrganizationLanguageID, varLoginLanguageID, varStatusID, varPriceListTypeID, varCode, varDescription,
            varVersionNo, varCurrencyID, varEffectiveFrom, varEffectiveTo, varVersionWise, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        public DataSet Import_PriceList
            (
              string varFileType,
              string varFilePath
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Import_PriceList(varFileType, varFilePath, Session);
        }




        [WebMethod]
        public DataSet PP_MPriceList_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varPriceListID,
                bool varReferenceWise,
                bool varProductWise,
                int varProductCategoryID,
                int varProductGroupID,
                decimal varPricingFactor,
                byte varRoundTypeID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Search_Detail_Information((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varPriceListID, varReferenceWise, varProductWise, varProductCategoryID, varProductGroupID, varPricingFactor, varRoundTypeID);
            return Sql_MyDataSet;
        }

        public DataSet Search_PriceListDetail_DateWise
        (
            DateTime varFromDate,
            DateTime varToDate,
            int varSituationID
        )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Search_PriceListDetail_DateWise(varFromDate, varToDate, varSituationID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public DataSet UpdatePriceListFromExcelFile
         (string varFileType,
               string varFilePath,
                int SituationID,
                out string varMessage)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.UpdatePriceListFromExcelFile(varFileType, varFilePath,
                 SituationID, Session, out varMessage);
        }

        [WebMethod]
        public DataSet PP_MPriceList_QuickSearch
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varParentPriceListID,
                string varCodeDescription,
                byte varCurrencyID,
                DateTime varTransactionDate,
                int varProductID,
                decimal varQuantity,
                byte varPriceListTypeID,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.QuickSearch(
                 (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varParentPriceListID, varCodeDescription, varCurrencyID,
                 varTransactionDate, varProductID, varQuantity, varPriceListTypeID, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_PP_MPricelist_Valid
            (
               int varCustomerID,
                DateTime varTransactionDate,
                byte varCurrencyID,
                int varProductID,
                decimal varQuantity,
                decimal varRate,
                out bool varIsValid,
                out decimal varMaximumRate,
                out decimal varMinimumRate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Check_PP_MPricelist_Valid(varCustomerID, varTransactionDate, varCurrencyID, varProductID, varQuantity, varRate, out varIsValid, out varMaximumRate, out varMinimumRate);
        }
        [WebMethod]
        public decimal Get_PP_MPricelist_Rate
            (
                int varJobEntryID,
              int varJobEntryReferenceID,
              int varProductID,
              int varCustomerID,
              int varParentPriceListID,
              int varPriceListID,
              int varQuantity,
              DateTime varTransactionDate,
              bool varIsReferenceCustomer
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Get_PP_MPricelist_Rate(varJobEntryID, varJobEntryReferenceID, varProductID, varCustomerID, varParentPriceListID, varPriceListID, varQuantity, varTransactionDate, varIsReferenceCustomer);
        }

        //AdDed bY vIvEk
        [WebMethod]
        public DataSet PriceList_View_AdditionalInformation(
            int varPriceListID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_PriceList_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_PriceList_AddAdditionalInformation.PriceList_AddAdditionalInformation_Search_Detail_Information(varPriceListID);
        }

        [WebMethod]
        public int Save_Additional_Information_Detail_Information(
            int varPriceListID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_PriceList_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_PriceList_AddAdditionalInformation.PriceList_AddAdditionalInformation_Save_Detail_Information(varPriceListID, varCreatedByID, SQL_MyDataSet_Detail_Information);
        }
        //Start...Srinivas
        public int BulkInsert_PP_MPriceList
           (

               string varPriceListCode,
               string varProductCode,
               int varCreatedByID,
               out int varBulkID,
               int varPriceListTypeID

           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.BulkInsert_PP_MPriceList(varPriceListCode, varProductCode, varCreatedByID, out varBulkID, varPriceListTypeID);
        }
        public int BulkDelete_PP_MPriceList
          (

              string varPriceListCode,
              string varProductCode,
              int varCreatedByID,
               out int varBulkID,
               int varPriceListTypeID
          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.BulkDelete_PP_MPriceList(varPriceListCode, varProductCode, varCreatedByID, out varBulkID, varPriceListTypeID);
        }

        public int BulkUpdate_PP_MPriceList
         (

             string varPriceListCode,
             string varProductCode,
             int varCreatedByID,
              out int varBulkID,
               int varPriceListTypeID
         )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.BulkUpdate_PP_MPriceList(varPriceListCode, varProductCode, varCreatedByID, out varBulkID, varPriceListTypeID);
        }
        public DataSet BulkErrorData_PP_MPriceList(
          int varBulkID
          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.BulkErrorData_PP_MPriceList(varBulkID);
        }
        //End...Srinivas
        #endregion

        #region PP_MProductGroup

        [WebMethod]
        public int PP_MProductGroup_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varParentProductGroupID,
                bool varIsPrimary,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out int varProductGroupID,
                out string varProductGroupCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductGroup();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductGroup.Insert(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varParentProductGroupID, varIsPrimary, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varProductGroupID, out varProductGroupCode);
        }


        [WebMethod]
        public int PP_MProductGroup_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varProductGroupID,
                string varCode,
                string varDescription,
                int varParentProductGroupID,
                bool varIsPrimary,
               int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductGroup();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductGroup.Update(Session, (short)varSoftwareSubComponentID, varProductGroupID, varCode, varDescription, varParentProductGroupID, varIsPrimary, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }








        [WebMethod]
        public int PP_MProductGroup_Delete
            (int varProductGroupID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductGroup();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductGroup.Delete(varProductGroupID);
        }





        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MProductGroup_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varParentProductGroupID,
                bool varIsPrimary,
                bool varIsLastNode,
                bool varShowAll,
                bool varForQuickSearch,
                int varExcludeProductGroupID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductGroup();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductGroup.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varParentProductGroupID, varIsPrimary, varIsLastNode, varShowAll, varForQuickSearch, varExcludeProductGroupID, out returnDataSet, out returnDataAdapter);
        }



        [WebMethod]
        public bool PP_MProductGroup_Check_Product_Group_IsMapped
            (
               int varProductGroupID
            )
        {
            bool retValue;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductGroup();
            retValue = BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductGroup.Check_Product_Group_IsMapped(varProductGroupID);
            return retValue;
        }

        #endregion
        #region PP_MProductBrand

        [WebMethod]
        public int PP_MProductBrand_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varParentProductBrandID,
                bool varIsPrimary,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out int varProductBrandID,
                out string varProductBrandCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductBrand();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductBrand.Insert(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varParentProductBrandID, varIsPrimary, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varProductBrandID, out varProductBrandCode);
        }

        [WebMethod]
        public int PP_MProductBrand_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varProductBrandID,
                string varCode,
                string varDescription,
                int varParentProductBrandID,
                bool varIsPrimary,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductBrand();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductBrand.Update(Session, (short)varSoftwareSubComponentID, varProductBrandID, varCode, varDescription, varParentProductBrandID, varIsPrimary, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int PP_MProductBrand_Delete
            (int varProductBrandID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductBrand();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductBrand.Delete(varProductBrandID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MProductBrand_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varParentProductBrandID,
                bool varIsPrimary,
                bool varIsLastNode,
                bool varShowAll,
                bool varForQuickSearch,
                int varExcludeProductBrandID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductBrand();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductBrand.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varParentProductBrandID, varIsPrimary, varIsLastNode, varShowAll, varForQuickSearch, varExcludeProductBrandID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool PP_MProductBrand_Check_Product_Brand_IsMapped
            (
               int varProductBrandID
            )
        {
            bool retValue;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductBrand();
            retValue = BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductBrand.Check_Product_Brand_IsMapped(varProductBrandID);
            return retValue;
        }


        #endregion

        #region PP_MEvents

        [WebMethod]
        public int PP_MEvents_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                string varCode,
                string varDescription,
                int EventType,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out int varEventsID,
                out string varEventsCode,
                string varFileName)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEvents();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEvents.Insert(Session, (short)varSoftwareSubComponentID, varCode, varDescription, EventType, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varEventsID, out varEventsCode, varFileName);
        }

        [WebMethod]
        public int PP_MEvents_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varProductGroupID,
                string varCode,
                string varDescription,
                int EventType,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                string varFileName
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEvents();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEvents.Update(Session, (short)varSoftwareSubComponentID, varProductGroupID, varCode, varDescription, EventType, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, varFileName);
        }

        [WebMethod]
        public int PP_MEvents_Delete
            (int varEventsID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEvents();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEvents.Delete(varEventsID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MEvents_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                string varCode,
                string varDescription,
                int varEventType,
                bool varShowAll,
                bool varForQuickSearch,
                int varExcludeEventID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEvents();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEvents.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varCode, varDescription, varEventType, varShowAll, varForQuickSearch, varExcludeEventID, out returnDataSet, out returnDataAdapter);
        }

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MEvents_Search
        //    (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
        //        byte varOrganizationLanguageID,
        //        byte varLoginLanguageID,
        //        string varCode,
        //        string varDescription,
        //        int varParentProductGroupID,
        //        bool varIsPrimary,
        //        bool varIsLastNode,
        //        bool varShowAll,
        //        bool varForQuickSearch,
        //        int varExcludeProductGroupID,
        //        out DataSet returnDataSet,
        //        out SqlDataAdapter returnDataAdapter)
        //{
        //    BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEvents();
        //    return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEvents.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varParentProductGroupID, varIsPrimary, varIsLastNode, varShowAll, varForQuickSearch, varExcludeProductGroupID, out returnDataSet, out returnDataAdapter);
        //}
        #endregion
        #region PP_MReason

        [WebMethod]
        public int PP_MReason_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information, //Grid New Code
                out string varReasonCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MReason();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MReason.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varReasonCode);
        }

        [WebMethod]
        public int PP_MReason_Update
            (int varReasonID,
                string varCode,
                string varDescription,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information) //Grid New Code))
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MReason();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MReason.Update(varReasonID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_MReason_Delete
            (int varReasonID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MReason();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MReason.Delete(varReasonID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MReason_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MReason();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MReason.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet PP_MReason_Type_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCodeDescription,
                byte varReasonTypeID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MReason();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MReason.Search_ReasonType((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCodeDescription, varReasonTypeID);
            return Sql_MyDataSet;
        }

        //Grid New Code
        [WebMethod]
        public DataSet PP_MReason_Search_Detail_Information
            (int varReasonID,
                byte varLoginLanguageID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MReason();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MReason.Search_Detail_Information(varReasonID, varLoginLanguageID);
            return Sql_MyDataSet;
        }
        //Grid New Code

        [WebMethod]
        public bool PP_MReason_Check_Reason_Exists
            (
               int varReasonID,
               byte varReasonTypeID
            )
        {
            bool retValue;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MReason();
            retValue = BL_ProductionPlanning.ProductionPlanning.ClsPP_MReason.Check_Reason_Exists(varReasonID, varReasonTypeID);
            return retValue;
        }

        #endregion

        #region PP_MJobDesign

        [WebMethod]
        public int PP_MJobDesign_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varJobDesignCode,
                int varDentalTypeID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MJobDesign();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MJobDesign.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varJobDesignCode, varDentalTypeID);
        }

        [WebMethod]
        public int PP_MJobDesign_Update
            (int varJobDesignID,
                string varCode,
                string varDescription,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                int varDentalTypeID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MJobDesign();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MJobDesign.Update(varJobDesignID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem, varDentalTypeID);
        }

        [WebMethod]
        public int PP_MJobDesign_Delete
            (int varJobDesignID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MJobDesign();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MJobDesign.Delete(varJobDesignID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MJobDesign_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MJobDesign();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MJobDesign.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PP_MEmployee

        [WebMethod]
        public int PP_MEmployee_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                    byte varLoginLanguageID,
                    int varModuleReferenceID,
                    string varCode,
                    string varDescription,
                    bool varHandlesDelResponsibility,
                    byte varGenderID,
                    DateTime varDateOfBirth,
                    byte varMaritalStatusID,
                    byte varNationalityCountryID,
                    byte varReligionID,
                    DateTime varDateOfJoining,
                    string varReferenceEntryNumber,
                    short varProbationPeriodUnit,
                    byte varProbationPeriodDurationID,
                    int varEmployeeTypeUserdefineTypeID1,
                    DateTime varConfirmationDate,
                    int varDesignationUserdefineTypeID,
                    DateTime varActualConfirmationDate,
                    string varOfficialEmailID,
                    string varPersonalEmailID,
                    bool varPurchasingGroupMember,
                    bool varAllowSystemLogin,
                    int varUserID,
                    DateTime varDateOfSeparation,
                    int varReasonOfSeparationUserdefineTypeID,
                    int varCreatedbyID,
                    int varModifyByID,
                    byte[] varEmployeePhoto,
                    bool varAutomaticNumberingSystem,
                    int varShiftID,
                    int varLocaionID,
                    int AirTicketID,
                    int BonusTypeID,
                    int Bonus,
                    int assetlocationid,
                    DateTime vacationstartdate,
                    DateTime vacationreentrydate,
                    bool employeeismanager,
                    bool employeeispartner,
                    int CostCenterID,
                    Byte Agreementfor,
                    int EOSCalculationTemplateID,
                    int BloodGroupID,
                    bool TicketMoneyApplicable,
                    bool SalaryDoesNotDependOnAttendance,
                    bool RaiseEmployeeDocumentExpiryAlert,
                    string ContactPerson,
                    string ContactNumber,
                    int RelationUserdefineTypeID,
                   int VacationAllowForDays1,
                   int VacationAllowForDays2,
                   int VacationAllowForDays3,
                  int VacationAllowForDays4,
                  int totalservicedays1,
                  int totalservicedays2,
                  int totalservicedays3,
                   int totalservicedays4,
                   int TotalLeaves,
                   byte EmployeeTypeID,
                    bool varAuthorizeRedoProcess,
                    bool varAuthorizeRequery,
                    string varPFno,
                    string varUANno,
                    byte varWorkLocationID,
                    decimal varGrossSalary,
                    byte varSalaryTypeID,
                    DateTime varEmployeeWorking,
                    string varBankName,
                    string varAccountNo,
                    byte varSalaryBaseOnID,
                    string varPANNo,
                    string varESICNo,
                    DateTime varBankAccActDate,
                    byte varHolidayMaster,
                    bool IsRepotingMang,
                    int varMangerRepotingEmpID,
                    bool ISPhysicallydisable,
                    int vardepartment,
                    DataSet SQL_MyDataSet_Detail_Information,
                    DataSet SQL_MyDataSet_Address_Information,
                    DataSet SQL_MyDataSet_ClassManagementLanguage_Information,
                    DataSet SQL_MyDataSet_LanguageSetting_Information,
                    DataSet SQL_MyDataSet_Detail_Information_EmployeeGroup,
                    out string varEmployeeCode,
                    out int varEmployeeID,
                    bool varIsLeft,
                    int varState,
                    string varAadharcardNo,
                    string varIFSCcode,
                    int varGeneralLedgerAccountID,
                    bool varOptForPF,
                    bool varOptforESIC,
                    bool varSmeAsCurrAdd,
                    int varOrganizationUnitID,
                    bool varAttendanceBasedonShift,
                    bool varTDSApplicable,
                    byte varAadharcarInfo,
                    int varAdvanceACGroup,
                    int varLoanAdvanceGroup,
                    int LoginChartOfAccountID,
                    int varLoginCompanyID,
                    int varLocalCurrencyID,
                    EmployeeOtherInfo EmployeeOtherInfo,
                    bool TranseferFalg,
                    string varMiddleName,
                    string varLastName,
                    string LocationCode,
                    string StateCode
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varModuleReferenceID, varCode,
            varDescription, varHandlesDelResponsibility, varGenderID, varDateOfBirth, varMaritalStatusID, varNationalityCountryID,
            varReligionID, varDateOfJoining, varReferenceEntryNumber, varProbationPeriodUnit, varProbationPeriodDurationID, varEmployeeTypeUserdefineTypeID1, varConfirmationDate,
            varDesignationUserdefineTypeID, varActualConfirmationDate, varOfficialEmailID, varPersonalEmailID, varPurchasingGroupMember,
            varAllowSystemLogin, varUserID, varDateOfSeparation, varReasonOfSeparationUserdefineTypeID, varCreatedbyID, varModifyByID, varEmployeePhoto,
            varAutomaticNumberingSystem, varShiftID, varLocaionID,
            AirTicketID, BonusTypeID, Bonus, assetlocationid, vacationstartdate, vacationreentrydate, employeeismanager, employeeispartner, CostCenterID,
            Agreementfor, EOSCalculationTemplateID, BloodGroupID, TicketMoneyApplicable, SalaryDoesNotDependOnAttendance, RaiseEmployeeDocumentExpiryAlert, ContactPerson,
            ContactNumber, RelationUserdefineTypeID, VacationAllowForDays1, VacationAllowForDays2, VacationAllowForDays3, VacationAllowForDays4,
             totalservicedays1, totalservicedays2, totalservicedays3, totalservicedays4, TotalLeaves, EmployeeTypeID, varAuthorizeRedoProcess, varAuthorizeRequery, varPFno, varUANno, varWorkLocationID, varGrossSalary, varSalaryTypeID, varEmployeeWorking,
            varBankName, varAccountNo, varSalaryBaseOnID, varPANNo, varESICNo, varBankAccActDate, varHolidayMaster, IsRepotingMang, varMangerRepotingEmpID, ISPhysicallydisable, vardepartment, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Address_Information, SQL_MyDataSet_ClassManagementLanguage_Information,
            SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information_EmployeeGroup, out varEmployeeCode, out varEmployeeID, varIsLeft, varState, varAadharcardNo, varIFSCcode, varGeneralLedgerAccountID,
             varOptForPF,
             varOptforESIC, varSmeAsCurrAdd, varOrganizationUnitID, varAttendanceBasedonShift, varTDSApplicable,
             varAadharcarInfo, varAdvanceACGroup, varLoanAdvanceGroup, LoginChartOfAccountID, varLoginCompanyID, varLocalCurrencyID, EmployeeOtherInfo, TranseferFalg, varMiddleName, varLastName, LocationCode, StateCode);
        }

        [WebMethod]
        public int PP_MEmployee_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginLanguageID,
             int varModuleReferenceID,
            int varEmployeeID,
            string varCode,
            string varDescription,
            bool varHandlesDelResponsibility,
            byte varGenderID,
            DateTime varDateOfBirth,
            byte varMaritalStatusID,
            byte varNationalityCountryID,
            byte varReligionID,
            DateTime varDateOfJoining,
            string varReferenceEntryNumber,
            short varProbationPeriodUnit,
            byte varProbationPeriodDurationID,
            int varEmployeeTypeUserdefineTypeID1,
            DateTime varConfirmationDate,
            int varDesignationUserdefineTypeID,
            DateTime varActualConfirmationDate,
            string varOfficialEmailID,
            string varPersonalEmailID,
            bool varAllowSystemLogin,
            bool varPurchasingGroupMember,
            int varUserID,
            DateTime varDateOfSeparation,
            int varReasonOfSeparationUserdefineTypeID,
            int varModifyByID,
            byte[] varEmployeePhoto,
            bool varAutomaticNumberingSystem,
            int varShiftID,
            int varLocaionID,
            int AirTicketID,
            int BonusTypeID,
            Decimal Bonus,
            int assetlocationid,
            DateTime vacationstartdate,
            DateTime vacationreentrydate,
            bool employeeismanager,
            bool employeeispartner,
            int CostCenterID,
            Byte Agreementfor,
            int EOSCalculationTemplateID,
            int BloodGroupID,
            bool TicketMoneyApplicable,
            bool SalaryDoesNotDependOnAttendance,
            bool RaiseEmployeeDocumentExpiryAlert,
            string ContactPerson,
            string ContactNumber,
            int RelationUserdefineTypeID,
            int VacationAllowForDays1,
            int VacationAllowForDays2,
            int VacationAllowForDays3,
             int VacationAllowForDays4,
            int totalservicedays1,
            int totalservicedays2,
            int totalservicedays3,
            int totalservicedays4,
            int TotalLeaves,
            byte EmployeeTypeID,
            bool varAuthorizeRedoProcess,
            bool varAuthorizeRequery,
            string varPFno,
            string varUANno,
            int varWorkLocationID,
            decimal varGrossSalary,
            byte varSalaryType,
            DateTime varEmployeeWorking,
            string varBankName,
            string varAccountNo,
            byte varSalaryBaseOn,
            string varPANNo,
            string varESICNo,
            DateTime varBankAccActDate,
            byte varHolidayMaster,
            bool IsRepotingMang,
            int varMangerRepotingEmpID,
            bool ISPhysicallydisable,
            int vardepartment,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_Address_Information,
            DataSet SQL_MyDataSet_ClassManagementLanguage_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            DataSet SQL_MyDataSet_Detail_Information_EmployeeGroup,
            bool varIsLeft,
            int varState,
            string varAadharcardNo,
            string varIFSCcode,
            int varGeneralLedgerAccountID,
            bool varOptForPF,
            bool varOptforESIC,
            bool varSmeAsCurrAdd, int varOrganizationUnitID,
            bool varIsDeactivate,
            bool varAttendanceBasedonShift,
            string varFolderPath,
            string varVirtualPath,
            string varFolderPath_Other,
            string varVirtualPath_Other, bool varTDSApplicable, byte varAadharcarInfo, EmployeeOtherInfo EmployeeOtherInfo,
                    string varMiddleName,
                    string varLastName, string LocationCode, string StateCode
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Update(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varModuleReferenceID, varEmployeeID, varCode, varDescription, varHandlesDelResponsibility,
            varGenderID, varDateOfBirth, varMaritalStatusID, varNationalityCountryID, varReligionID,
            varDateOfJoining, varReferenceEntryNumber, varProbationPeriodUnit, varProbationPeriodDurationID, varEmployeeTypeUserdefineTypeID1, varConfirmationDate, varDesignationUserdefineTypeID,
            varActualConfirmationDate, varOfficialEmailID, varPersonalEmailID, varAllowSystemLogin, varPurchasingGroupMember, varUserID,
            varDateOfSeparation, varReasonOfSeparationUserdefineTypeID, varModifyByID, varEmployeePhoto, varAutomaticNumberingSystem, varShiftID, varLocaionID,
             AirTicketID, BonusTypeID, Bonus, assetlocationid, vacationstartdate, vacationreentrydate, employeeismanager, employeeispartner, CostCenterID,
            Agreementfor, EOSCalculationTemplateID, BloodGroupID, TicketMoneyApplicable, SalaryDoesNotDependOnAttendance, RaiseEmployeeDocumentExpiryAlert, ContactPerson,
            ContactNumber, RelationUserdefineTypeID, VacationAllowForDays1, VacationAllowForDays2, VacationAllowForDays3, VacationAllowForDays4,
             totalservicedays1, totalservicedays2, totalservicedays3, totalservicedays4, TotalLeaves, EmployeeTypeID, varAuthorizeRedoProcess, varAuthorizeRequery, varPFno, varUANno, varWorkLocationID,
             varGrossSalary,
             varSalaryType, varEmployeeWorking,
            varBankName, varAccountNo, varSalaryBaseOn, varPANNo, varESICNo, varBankAccActDate, varHolidayMaster, IsRepotingMang, varMangerRepotingEmpID, ISPhysicallydisable, vardepartment, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Address_Information,
            SQL_MyDataSet_ClassManagementLanguage_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information_EmployeeGroup, varIsLeft, varState, varAadharcardNo, varIFSCcode, varGeneralLedgerAccountID, varOptForPF, varOptforESIC, varSmeAsCurrAdd, varOrganizationUnitID, varIsDeactivate, varAttendanceBasedonShift,
            varFolderPath, varVirtualPath, varFolderPath_Other, varVirtualPath_Other, varTDSApplicable, varAadharcarInfo, EmployeeOtherInfo, varMiddleName, varLastName, LocationCode, StateCode);
        }

        [WebMethod]
        public int PP_MEmployee_Validate(string varUseCode, int varUserID, out string varMessage)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Validate(varUseCode, varUserID, out varMessage);
        }


        [WebMethod]
        public int PP_MEmployee_Delete
            (int varEmployeeID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Delete(varEmployeeID);
        }
        [WebMethod]
        public int PP_MEmployee_SendMail
            (int varEmployeeID, int varOu, int varLoginLanguageID, string varUserDescription, int varSituationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Employee_New_Joinee(varEmployeeID, varOu, varLoginLanguageID, varUserDescription, varSituationID);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MEmployee_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varEmployeeID,
                string varCode,
                string varDescription,
                byte varGenderID,
                DateTime varDateOfBirth,
                byte varMaritalStatusID,
                byte varNationalityCountryID,
                byte varReligionID,
                DateTime varDateOfJoining,
                string varReferenceEntryNumber,
                int varEmployeeTypeUserdefineTypeID,
                DateTime varConfirmationDate,
                int varDesignationUserdefineTypeID,
                DateTime varActualConfirmationDate,
                string varOfficialEmailID,
                string varPersonalEmailID,
                short varUserID,
                DateTime varDateOfSeparation,
                int varReasonOfSeparationUserdefineTypeID,
                int varExcludeEmployeeID,
                bool varForQuickSearch, int varNumberingsystemID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                int varEmployeeTypeID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID,
            varLoginLanguageid, varEmployeeID, varCode, varDescription, varGenderID,
            varDateOfBirth, varMaritalStatusID, varNationalityCountryID, varReligionID, varDateOfJoining, varReferenceEntryNumber,
            varEmployeeTypeUserdefineTypeID, varConfirmationDate, varDesignationUserdefineTypeID, varActualConfirmationDate,
            varOfficialEmailID, varPersonalEmailID, varUserID, varDateOfSeparation, varReasonOfSeparationUserdefineTypeID,
            varExcludeEmployeeID, varForQuickSearch, varNumberingsystemID, out returnDataSet, out returnDataAdapter, varEmployeeTypeID);
        }

        //Added by sudhir
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MEmployee_QuickSearch
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varEmployeeID,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                int varEmployeeTypeID,
                int varExcludeEmployeeID,
                int varDepartmentID,
                int varOrganizationUnitID,
                int varLoginUserId,
                int varLoginCompanyId
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.PP_MEmployee_QuickSearch((short)varSoftwareSubcomponentID, varOrganizationLanguageID,
            varLoginLanguageid, varEmployeeID, varDescription, out returnDataSet, out returnDataAdapter, varEmployeeTypeID, varExcludeEmployeeID, varDepartmentID, varOrganizationUnitID, varLoginUserId, varLoginCompanyId);
        }
        //End Sudhir
        //rupesh



        //rupesh
        [WebMethod]
        public DataSet PP_MEmployee_Search_Detail_Information
            (
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varEmployeeID,
                int varDepartmentID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageID, varEmployeeID, varDepartmentID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public DataSet PP_MEmployee_Search_Detail_Information_EmployeeGroup
            (
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varEmployeeID,
                int varGroupID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Search_Detail_Information_EmployeeGroup(varOrganizationLanguageID, varLoginLanguageID, varEmployeeID, varGroupID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_MEmployee_Quick_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
               byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varLoginUserID,
                int varReferenceID,
                int varEmployeeID,
                string varCode,
                string varDescription,
                int varExcludeEmployeeID,
                DateTime varTransactionDate,
                bool varForQuickSearch)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Quick_Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserID,
                varReferenceID, varEmployeeID, varCode, varDescription, varExcludeEmployeeID, varTransactionDate, varForQuickSearch);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_MEmployee_Department_Quick_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
               byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                string varCode,
                string varDescription,
                int varDepartmentID,
                bool varForQuickSearch)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Employee_Department_QuickSearch((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid,
                varCode, varDescription, varDepartmentID, varForQuickSearch);
            return Sql_MyDataSet;
        }

        #endregion

        #region PP_MEmployee_Attendance

        [WebMethod]
        public DataSet PP_MEmployee_Attendance_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                DateTime varFromDate,
                DateTime varToDate,
                int varDepartment,
                int varEmployee,
                int varOUId, int varlocation,
                string varSelectedEmployees, int varType, int varProcessID,
                bool varTimeInTimeOut, bool varMorethanDutyHr,
                int varLoginCompanyID, int varLoginUserID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_Attendance();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_Attendance.Search_Detail_Information((short)varSoftwareSubComponentID,
                varFromDate, varToDate, varDepartment, varEmployee, varOUId, varlocation, varSelectedEmployees,
                 varType, varProcessID, varTimeInTimeOut, varMorethanDutyHr, varLoginCompanyID, varLoginUserID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_MEmployee_Verify_Attendance_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                DateTime varFromDate,
                DateTime varToDate,
                int varDepartment,
                int varEmployee,
                int varOUId,
                int varVerifyStatus,
                int varLoaction,
                bool varShowInProperInOut
                , int varLoginUserID,
                int varLoginCompanyID

            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_Attendance();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_Attendance.Verify_Attendance_Search_Detail_Information((short)varSoftwareSubComponentID,
                varFromDate, varToDate, varDepartment, varEmployee, varOUId, varVerifyStatus, varLoaction, varShowInProperInOut, varLoginUserID, varLoginCompanyID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_MEmployee_Verify_Attendance
           (
         string varDataSetName,
         string varTableName,
         int varLoginUserID,
         DataSet Ds
           )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_Attendance();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_Attendance.Verify_Attendance(varDataSetName, varTableName, varLoginUserID, Ds);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_MEmployee_Rectify_Attendance
          (
        string varDataSetName,
        string varTableName,
        int varLoginUserID,
        DataSet Ds
          )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_Attendance();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_Attendance.Rectify_Attendance(varDataSetName, varTableName, varLoginUserID, Ds);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public int PP_MEmployee_Attendance_Save_Detail_Information
            (
               BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               int varCreatedByID,
               DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_Attendance();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_Attendance.Save_Detail_Information(Session, (short)varSoftwareSubComponentID,
                varCreatedByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Print_EmployeeAttendance
            (Page page,
                ReportDocument myReportDocument,
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                DataSet SQL_ReportDataSet,
                DateTime varFromDate, DateTime varToDate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Print_EmployeeAttendance(Session, page,
                myReportDocument, (short)varSoftwareSubComponentID, SQL_ReportDataSet, varFromDate, varToDate);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Print_EmployeeAttendance_NEw
            (Page page,
                ReportDocument myReportDocument,
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                DateTime varFromDate,
                DateTime varToDate,
                int varDepartmentID,
                int varEmployeeID,
                int varOrganizationUnitID,
                int varlocation,
                string SelectedEmployees, int varType, int varProcessID,
                 int varLoginCompanyID, int varLoginUserID

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_MEmployee_Attendance(Session, page,
                myReportDocument, (short)varSoftwareSubComponentID, varFromDate, varToDate, varDepartmentID, varEmployeeID, varOrganizationUnitID, varlocation, SelectedEmployees,
                varType, varProcessID, varLoginCompanyID, varLoginUserID);
        }

        #endregion

        #region PP_MProcessPlan

        [WebMethod]
        public int PP_MProcessPlan_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varReferenceID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varProcessPlanCode
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcessPlan();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcessPlan.Insert(Session, (short)varSoftwareSubComponentID, varReferenceID, varLoginLanguageID, varCode, varDescription, varOrganizationUnitID, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varProcessPlanCode);
        }

        [WebMethod]
        public int PP_MProcessPlan_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varProcessPlanID,
                int varReferenceID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcessPlan();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcessPlan.Update(Session, (short)varSoftwareSubComponentID, varProcessPlanID, varReferenceID, varLoginLanguageID, varCode, varDescription, varOrganizationUnitID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_MProcessPlan_Delete
            (
                int varProcessPlanID,
                int varReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcessPlan();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcessPlan.Delete(varProcessPlanID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MProcessPlan_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varReferenceID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcessPlan();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcessPlan.Search((short)varSoftwareSubcomponentID, varReferenceID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varOrganizationUnitID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }




        [WebMethod]
        public DataSet PP_MProcessPlan_Search_Detail_Information
            (byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varProcessPlanDetailID,
                int varProcessPlanID,
            bool varReferenceWise)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcessPlan();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcessPlan.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageID, varProcessPlanDetailID, varProcessPlanID, varReferenceWise);
            return Sql_MyDataSet;
        }



        [WebMethod]
        public bool PP_MProcessPlan_Check_Process_Plan
            (
               int varProcessPlanID
            )
        {
            bool retValue;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcessPlan();
            retValue = BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcessPlan.Check_Process_Plan(varProcessPlanID);
            return retValue;
        }

        #endregion

        #region PP_MSystemConfiguration_OU

        [WebMethod]
        public int PP_MSystemConfiguration_OU_Insert
            (int varOrganizationUnitID,
                byte varLoginLanguageID,
                int varTeethNumberSystem,
                string varBillingDetail,
                string varCustomerMessage,
                int varClassManagementID,
                int varClassAttributeID,
                 string varOUReportTextInvoiceMessage,
                string varOUReportTextChallanMessage,
                bool varAllDeptsCompulsoryCheck,
            bool varChargeMTBTCases,
            bool varIsEnableVirtualAccount,
             string varBankAccountNumber
                )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSystemConfiguration_OU();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSystemConfiguration_OU.Insert(varOrganizationUnitID, varLoginLanguageID, varTeethNumberSystem, varBillingDetail, varCustomerMessage, varClassManagementID,
                varClassAttributeID, varOUReportTextInvoiceMessage,
                varOUReportTextChallanMessage, varAllDeptsCompulsoryCheck, varChargeMTBTCases, varIsEnableVirtualAccount, varBankAccountNumber);
        }

        [WebMethod]
        public int PP_MSystemConfiguration_OU_Update
            (int varSystemConfiguration_OUID,
                byte varLanguageID,
                int vatTeethNumberSystem,
                string varBillingDetail,
                string varCustomerMessage,
                int varClassManagementID,
                int varClassAttributeID,
                 string varEmailID,
                 string varPassword,
                 string varSenderName,
                string varHost,
                string varPortNo,
               bool varDeptINapp,
               bool varSkipProcess,
               bool varIssueReceiveAtOnce,
                string varOUReportTextInvoiceMessage,
                string varOUReportTextChallanMessage,
                bool varAllDeptsCompulsoryCheck,
                string varCC_EmailID,
                string varCC_PhoneNo,
            bool varQRCodeAVailable,
            bool varGeneratedCSIindividually, bool varCheckMTBTRedo,
            bool varCheckFOBRate,
             bool varAllowPastDateEntry,
              bool varAllowFutureDateEntry,
              int varDesignCategoryID,
              bool varGlaze,
             bool varRush,
              bool varAmount,
              bool varAllowCustomerChange,
              bool varAutoProcessOut, bool varUnknownReason, bool varCommunicationInvolved,
              string varEmailIDAligners,
              string varPasswordAligners,
              string varSenderNameAligners,
              string varHostAligners,
              string varPortAligners,
              bool varChargeMTBT,
              bool varIsEnableVirtualAccount,
               string varBankAccountNumber
                )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSystemConfiguration_OU();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSystemConfiguration_OU.Update(varSystemConfiguration_OUID, varLanguageID, vatTeethNumberSystem, varBillingDetail, varCustomerMessage, varClassManagementID, varClassAttributeID,
                varEmailID, varPassword, varSenderName, varHost, varPortNo, varDeptINapp, varSkipProcess, varIssueReceiveAtOnce, varOUReportTextInvoiceMessage, varOUReportTextChallanMessage, varAllDeptsCompulsoryCheck, varCC_EmailID, varCC_PhoneNo, varQRCodeAVailable, varGeneratedCSIindividually, varCheckMTBTRedo, varCheckFOBRate,
                  varAllowPastDateEntry,
               varAllowFutureDateEntry, varDesignCategoryID, varGlaze, varRush, varAmount, varAllowCustomerChange, varAutoProcessOut, varUnknownReason, varCommunicationInvolved,
               varEmailIDAligners,
               varPasswordAligners,
               varSenderNameAligners,
               varHostAligners,
               varPortAligners,
               varChargeMTBT,
               varIsEnableVirtualAccount, varBankAccountNumber);
        }



        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MSystemConfiguration_OU_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varLoginLanguageID,
                int varLoginOrganizationUnitID,
                int varTeethNumberSystem,
                string varBillingDetail,
                string varCustomerMessage,
                int varClassManagementID,
                int varClassAttributeID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
             string varOUReportTextInvoiceMessage,
                string varOUReportTextChallanMessage
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSystemConfiguration_OU();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSystemConfiguration_OU.Search((short)varSoftwareSubcomponentID, varLoginLanguageID, varLoginOrganizationUnitID, varTeethNumberSystem, varBillingDetail, varCustomerMessage, varClassManagementID, varClassAttributeID, varForQuickSearch, out returnDataSet, out returnDataAdapter, varOUReportTextInvoiceMessage, varOUReportTextChallanMessage);
        }

        [WebMethod]
        public int PP_SystemConfiguration_Company_Update
            (string varReportTextInvoiceMessage,
            string varReportTextChallanMessage,
            int varTransactionNumberPhaseID,
            int varCustomerStatementPhaseID,
            string varCompanyEmailAddress,
            string varCompanyEmailPassword,
            bool varStopSMS

                )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSystemConfiguration_OU();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSystemConfiguration_OU.SystemConfigurationCompany_Update(Session, varReportTextInvoiceMessage,
                varReportTextChallanMessage, varTransactionNumberPhaseID, varCustomerStatementPhaseID, varCompanyEmailAddress,
                 varCompanyEmailPassword,
                 varStopSMS);
        }

        [WebMethod]
        public int PP_SystemConfiguration_Organization_Update
            (int varSessionTimeout,
            string varFeedbackContent,
             string varEmailAddress,
            string varPassword
                )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSystemConfiguration_OU();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSystemConfiguration_OU.SystemConfiguration_Organization_Update(Session, varSessionTimeout, varFeedbackContent, varEmailAddress, varPassword);
        }

        [WebMethod]
        public DataSet PP_SystemConfiguration_Company_Search
            (
               )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSystemConfiguration_OU();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSystemConfiguration_OU.SystemConfigurationCompany_Search_Detail_Information(Session);
        }

        [WebMethod]
        public DataSet PP_SystemConfiguration_Organization_Search
            (
               )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSystemConfiguration_OU();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSystemConfiguration_OU.SystemConfiguration_Organization_Search_Detail_Information(Session);
        }
        #endregion

        #region PP_MPurchaseType

        [WebMethod]
        public int PP_MPurchaseType_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varPurchaseTypeCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPurchaseType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPurchaseType.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varPurchaseTypeCode);
        }

        [WebMethod]
        public int PP_MPurchaseType_Update
            (int varPurchaseTypeID,
                string varCode,
                string varDescription,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPurchaseType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPurchaseType.Update(varPurchaseTypeID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int PP_MPurchaseType_Delete
            (int varPurchaseTypeID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPurchaseType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPurchaseType.Delete(varPurchaseTypeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MPurchaseType_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varPurchaseTypeID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPurchaseType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPurchaseType.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varPurchaseTypeID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PP_TMiscellaneousPurchase

        [WebMethod]
        public int PP_TMiscellaneousPurchase_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingSystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varPurchaseTypeID,
                byte varOneTimeRegularID,
                int varSupplierID,
                string varSupplierName,
                DateTime varDueDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varPayTermID,
                int varGroupTCDID,
                decimal varBaseAmount,
                decimal varTCDAmount,
                decimal varNetAmount,
                string varRemark,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet Common_TCD_Detail_DataSet,
                out string varMiscellaneousPurchaseTransactionNumber,
                out int varMiscellaneousPurchaseID,
                out int varMiscellaneousPurchaseReferenceID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TMiscellaneousPurchase();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TMiscellaneousPurchase.Insert((short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginReferenceID, varLoginLanguageID, varNumberingSystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varPurchaseTypeID, varOneTimeRegularID, varSupplierID, varSupplierName, varDueDate, varCurrencyID, varExchangeRate, varPayTermID, varGroupTCDID, varBaseAmount, varTCDAmount, varNetAmount, varRemark, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, Common_TCD_Detail_DataSet, out varMiscellaneousPurchaseTransactionNumber, out varMiscellaneousPurchaseID,
                out varMiscellaneousPurchaseReferenceID);
        }

        [WebMethod]
        public int PP_TMiscellaneousPurchase_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varMiscellaneousPurchaseID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varPurchaseTypeID,
                byte varOneTimeRegularID,
                int varSupplierID,
                string varSupplierName,
                DateTime varDueDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varPayTermID,
                int varOldGroupTCDID,
                int varGroupTCDID,
                decimal varBaseAmount,
                decimal varTCDAmount,
                decimal varNetAmount,
                string varRemark,
                int varModifyByID,
                DataSet Common_TCD_Detail_DataSet,
                bool varAutomaticNumberingSystem
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TMiscellaneousPurchase();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TMiscellaneousPurchase.Update((short)varSoftwareSubComponentID, varMiscellaneousPurchaseID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varPurchaseTypeID, varOneTimeRegularID, varSupplierID, varSupplierName, varDueDate, varCurrencyID, varExchangeRate, varPayTermID, varOldGroupTCDID, varGroupTCDID, varBaseAmount, varTCDAmount, varNetAmount, varRemark, varModifyByID, Common_TCD_Detail_DataSet, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int PP_TMiscellaneousPurchase_Delete
            (
                int varMiscellaneousPurchaseID,
                int varReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TMiscellaneousPurchase();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TMiscellaneousPurchase.Delete(varMiscellaneousPurchaseID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TMiscellaneousPurchase_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varMiscellaneousPurchaseID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varPurchaseTypeID,
                byte varOneTimeRegularID,
                int varSupplierID,
                string varSupplierName,
                DateTime varDueDate,
                byte varCurrencyID,
                int varPayTermID,
                int varGroupTCDID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TMiscellaneousPurchase();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TMiscellaneousPurchase.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varMiscellaneousPurchaseID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varPurchaseTypeID, varOneTimeRegularID, varSupplierID, varSupplierName, varDueDate, varCurrencyID, varPayTermID, varGroupTCDID, varRemark, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PP_TSetNumberingSystem
        [WebMethod]
        public int PP_TSetNumberingSystem_Save_Detail_Information
           (
               short varSoftwareSubComponentID,
               int varModuleID,
               short varModuleSoftwareSubComponentID,
               int varCreatedByID,
               DataSet SQL_MyDataSet_Detail_Information
              )
        {
            int returnVal; ;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TSetNumberingSystem();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_TSetNumberingSystem.Save_Detail_Information((short)varSoftwareSubComponentID, varModuleID, varModuleSoftwareSubComponentID, varCreatedByID, SQL_MyDataSet_Detail_Information);
            return returnVal;

        }

        [WebMethod]
        public DataSet PP_TSetNumberingSystem_Search_Detail_Information
                (
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varModuleSoftwareSubComponentID,
                int varModuleID
                )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TSetNumberingSystem();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TSetNumberingSystem.Search_Detail_Information(varOrganizationLanguageID,
            varLoginLanguageid, varModuleSoftwareSubComponentID, varModuleID);
            return Sql_MyDataSet;
        }


        #endregion

        #region PP_TJobIn

        [WebMethod]
        public int PP_TJobIn_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varJobStageID,
                int varCourierID,
                string varIncomingCourierAWBNo,
                string varRemark,
                short varCreatedByID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varJobInTransactionNumber,
                out int varJobInID,
                out int varJobInReferenceID,
                string PreRxNo
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobIn();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobIn.Insert((short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginReferenceID, varLoginLanguageID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varJobStageID, varCourierID, varIncomingCourierAWBNo, varRemark, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varJobInTransactionNumber, out varJobInID, out varJobInReferenceID, PreRxNo);
        }

        [WebMethod]
        public int PP_TJobIn_Update
            (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varJobInID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varJobStageID,
                int varCourierID,
                string varIncomingCourierAWBNo,
                string varRemark,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobIn();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobIn.Update((short)varSoftwareSubComponentID, varJobInID, varReferenceID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varJobStageID, varCourierID, varIncomingCourierAWBNo, varRemark, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_TJobIn_Delete
            (
                 int varJobInID,
                int varReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobIn();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobIn.Delete(varJobInID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TJobIn_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
              byte varOrganizationLanguageID,
              byte varLoginLanguageID,
              int varLoginOrganizationUnitID,
              int LoginUserid,
              int varJobInID,
              int varReferenceID,
              int varNumberingsystemDetailID,
              string varTransactionNumber,
              DateTime varTransactionDate,
              string varReferenceEntryNumber,
              DateTime varEntryDate,
              int varJobStageID,
              int varCourierID,
              string varIncomingCourierAWBNo,
              string varRemark,
              out DataSet returnDataSet,
              out SqlDataAdapter returnDataAdapter,
              DateTime varStartDate,
              DateTime varEndDate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobIn();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobIn.Search((short)varSoftwareSubcomponentID,
                varOrganizationLanguageID, varLoginLanguageID, varLoginOrganizationUnitID, LoginUserid, varJobInID, varReferenceID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varJobStageID, varCourierID, varIncomingCourierAWBNo, varRemark,
                out returnDataSet, out returnDataAdapter, varStartDate, varEndDate);
        }

        [WebMethod]
        public DataSet PP_TJobIn_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
          byte varLoginLanguageID,
          int varLoginUserID,
          int varJobInDetailID,
          int varReferenceID,
          int varJobInID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobIn();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobIn.Search_Detail_Information((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varLoginUserID, varJobInDetailID, varReferenceID, varJobInID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_Search_Detail_JobEntryProcess
           (short varSoftwareSubComponentID,
          int varJobEntryID,
          int varJobEntryReferenceID,
          int varProductID,
            string varCode,
              out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobIn();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobIn.Search_Detail_JobEntryProcess((short)varSoftwareSubComponentID,
                varJobEntryID, varJobEntryReferenceID, varProductID, varCode, out returnDataSet, out returnDataAdapter);
        }

        //Start...Srinivas
        [WebMethod]
        public void Check_JobIn_ProductCount
       (
             DataTable dt_JobInProductData,
              out string varMsg
        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobIn();
            BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobIn.Check_JobIn_ProductCount(dt_JobInProductData, out varMsg);
        }
        //End...Srinivas

        #endregion

        #region PP_TJobOut

        [WebMethod]
        public int PP_TJobOut_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varIssuingReceivingModeID,
                int varCourierID,
                string varOutgoingTrackingNo,
                string varCourier,
                string varRemark,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varJobOutTransactionNumber,
                out int varJobOutID,
                out int varJobOutReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobOut();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobOut.Insert((short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginReferenceID, varLoginLanguageID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varIssuingReceivingModeID, varCourierID, varCourier, varOutgoingTrackingNo, varRemark, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varJobOutTransactionNumber, out varJobOutID, out varJobOutReferenceID, Session);
        }

        [WebMethod]
        public int PP_TJobOut_Insert_Bulk
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varIssuingReceivingModeID,
                int varCourierID,
                string varOutgoingTrackingNo,
                string varCourier,
                string varRemark,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varJobOutTransactionNumber,
                out int varJobOutID,
                out int varJobOutReferenceID,
                out DataSet dtOut
            )
        {

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobOut();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobOut.Insert_Bulk((short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginReferenceID, varLoginLanguageID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varIssuingReceivingModeID, varCourierID, varCourier, varOutgoingTrackingNo, varRemark, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varJobOutTransactionNumber, out varJobOutID, out varJobOutReferenceID, Session, out dtOut);//Session Parameter added by Vikash
        }

        [WebMethod]
        public int PP_TJobOut_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varJobOutID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varIssuingReceivingModeID,
                int varCourierID,
                string varOutgoingTrackingNo,
                string varRemark,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobOut();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobOut.Update((short)varSoftwareSubcomponentID, varJobOutID, varReferenceID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varIssuingReceivingModeID, varCourierID, varOutgoingTrackingNo, varRemark, varModifyByID, SQL_MyDataSet_Detail_Information, Session);

        }

        [WebMethod]
        public int PP_TJobOut_Delete
            (
                 int varJobOutID,
                int varReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobOut();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobOut.Delete(varJobOutID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TJobOut_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                 byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varJobOutID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varIssuingReceivingModeID,
                int varCourierID,
                string varOutgoingTrackingNo,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate,
                int varcustomer
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobOut();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobOut.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobOutID, varReferenceID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varIssuingReceivingModeID, varCourierID, varOutgoingTrackingNo, varRemark, out returnDataSet, out returnDataAdapter, varStartDate, varEndDate, varcustomer);
        }

        [WebMethod]
        public bool PP_TJobOut_Check_Job_In
            (int varJobOutID,
                int varJobOutDetailID,
                int varJobOutReferenceID)
        {
            bool varReturnValue;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobOut();
            varReturnValue = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobOut.Check_Job_In(varJobOutID, varJobOutDetailID, varJobOutReferenceID);
            return varReturnValue;
        }

        #region MM_Reference_QuickSearch

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_Reference_QuickSearch
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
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
            return BL_ProductionPlanning.ProductionPlanning.PP_Reference_QuickSearch(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageId, varLoginRoleTypeId, varLoginOrganizationUnitID, varLoginUserid, varLoginReferenceID, varTransactionNumber, varTrackingNo, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varGetInformationForID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        [WebMethod]
        public DataSet PP_TJobOut_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varJobOutDetailID,
                int varReferenceID,
                int varJobOutID,
                bool varGetDetail,
                int varJobEntryID,
                int varJobEntryReferenceID,
                int varCustomerID,
                int varCustomerAreaID,
                DateTime varFromDueDate,
                DateTime varToDueDate)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobOut();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobOut.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobOutDetailID, varReferenceID, varJobOutID, varGetDetail, varJobEntryID, varJobEntryReferenceID, varCustomerID, varCustomerAreaID, varFromDueDate, varToDueDate);

            return Sql_MyDataSet;
        }

        #endregion

        #region PP_TJobProcess
        [WebMethod]
        public int PP_TJobProcess_Insert
        (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginReferenceID,
            byte varLoginLanguageID,
            int varNumberingsystemDetailID,
            string varTransactionnumber,
            DateTime varTransactionDate,
            string varReferenceEntryNo,
            DateTime varEntryDate,
            int varDepartmentID,
            int varProcessID,
            string varRemark,
            int varCreatedbyID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            int varLocationID,
            DataSet SQL_MyDataSet_Detail_Information,
            out string varJobProcessTransactionNumber,
            out int varJobProcessID,
            out int varJobProcessReferenceID
        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobProcess();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobProcess.Insert(Session, (short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginReferenceID, varLoginLanguageID, varNumberingsystemDetailID, varTransactionnumber, varTransactionDate, varReferenceEntryNo, varEntryDate, varDepartmentID, varProcessID, varRemark, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, varLocationID, SQL_MyDataSet_Detail_Information, out varJobProcessTransactionNumber, out varJobProcessID, out varJobProcessReferenceID);
        }

        [WebMethod]
        public int PP_TJobProcess_Insert_BarCode
        (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginReferenceID,
            byte varLoginLanguageID,
            int varNumberingsystemDetailID,
            string varTransactionnumber,
            DateTime varTransactionDate,
            string varReferenceEntryNo,
            DateTime varEntryDate,
            int varDepartmentID,
            int varProcessID,
            string varRemark,
            int varCreatedbyID,
            int varModifyByID,
            string varJobProcessOldTransactionNumber,
            int varOldJobProcessID,
            int varOldJobProcessReferenceID,
            bool varAutomaticNumberingSystem,
            int varLocationID,
            DataSet SQL_MyDataSet_Detail_Information,
            out string varJobProcessTransactionNumber,
            out int varJobProcessID,
            out int varJobProcessReferenceID
        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobProcess();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobProcess.Insert_BarCode(Session, (short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginReferenceID, varLoginLanguageID, varNumberingsystemDetailID, varTransactionnumber, varTransactionDate, varReferenceEntryNo, varEntryDate, varDepartmentID, varProcessID, varRemark, varCreatedbyID, varModifyByID,
                varJobProcessOldTransactionNumber,
                varOldJobProcessID,
                varOldJobProcessReferenceID,
                varAutomaticNumberingSystem, varLocationID, SQL_MyDataSet_Detail_Information, out varJobProcessTransactionNumber, out varJobProcessID, out varJobProcessReferenceID);
        }

        [WebMethod]
        public int PP_TJobProcess_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varJobProcessID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varDepartmentID,
                int varProcessID,
                string varRemark,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobProcess();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobProcess.Update(Session, (short)varSoftwareSubComponentID, varJobProcessID, varReferenceID, varTransactionnumber, varTransactionDate, varReferenceEntryNo, varEntryDate, varDepartmentID, varProcessID, varRemark, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TJobProcess_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varJobProcessID,
            int varReferenceID,
            int varNumberingsystemDetailID,
            string varTransactionnumber,
            DateTime varTransactionDate,
            string varReferenceEntryNo,
            DateTime varEntryDate,
            int varDepartmentID,
            int varProcessID,
            string varRemark,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter,
            DateTime varStartDate,
            DateTime varEndDate
          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobProcess();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobProcess.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobProcessID, varReferenceID, varNumberingsystemDetailID, varTransactionnumber, varTransactionDate, varReferenceEntryNo, varEntryDate, varDepartmentID, varProcessID, varRemark, out returnDataSet, out returnDataAdapter, varStartDate, varEndDate);
        }

        [WebMethod]
        public int PP_TJobProcess_Delete
        (int varJobProcessID,
            int varReferenceID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobProcess();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobProcess.Delete(varJobProcessID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TJobProcess_Search_Detail_Information_For_Product
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            int varDepartmentID,
            int varProcessID,
            int varJobEntryID,
            int varJobEntryReferenceID,
            int varProductID,
            int varJobDesignID,
            short varRequiredForSSCID,
            string varJobEntryNo,
            string varCodeDescription,
            int varIssuedReceivedTypeID,
            bool varGetDetail,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobProcess();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobProcess.Search_Detail_Information_For_Product(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varDepartmentID, varProcessID, varJobEntryID, varJobEntryReferenceID, varProductID, varJobDesignID, varRequiredForSSCID, varJobEntryNo, varCodeDescription, varIssuedReceivedTypeID, varGetDetail, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet PP_TJobProcess_Search_Detail_Information
        (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varLoginUserid,
            int varJobProcessDetailID,
            int varReferenceID,
            int varJobProcessID
        )
        {
            DataSet SQL_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobProcess();
            SQL_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobProcess.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserid, varJobProcessDetailID, varReferenceID, varJobProcessID);
            return SQL_MyDataSet;
        }

        [WebMethod]
        public DataSet Search_Skipped_ProcessDetail
            (
                short varSoftwareSubComponentID,
                string varJobEntryNo,
                int varJobEntryID,
                int varReferenceID,
                int varDepartmentID,
                int varProcessID,
                int varProductID,
                string varExtra1,
                int varExtra2,
                byte varSituationID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserID
            )
        {
            DataSet SQL_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobProcess();
            SQL_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobProcess.Search_Skipped_ProcessDetail((short)varSoftwareSubComponentID,
               varJobEntryNo, varJobEntryID, varReferenceID, varDepartmentID, varProcessID, varProductID, varExtra1, varExtra2, varSituationID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID);
            return SQL_MyDataSet;
        }


        [WebMethod]
        public DateTime PP_TJobProcess_GetJobProcess_ServerDate
            (

            )
        {
            DateTime retValue;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobProcess();
            retValue = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobProcess.Get_JobProcess_ServerDateTime();
            return retValue;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TJobProcess_NextProcessForImpression_Search1
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
             byte varOrganizationLanguageID,
           byte varLoginLanguageid,
           byte varLoginRoleTypeID,
           int varLoginOrganizationUnitID,
           short varLoginUserid,
           int varReferenceID,
           int varJobEntryID,
            int varJobEntryReferenceID,
            int varProductID,
            string varJobEntryNo,
            byte varIssuedReceivedTypeID,
             int varDepartmentID,
            int varProcessID,
            int varEmployeeID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobProcess();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobProcess.NextProcessForImpression_Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid,
            varReferenceID, varJobEntryID, varJobEntryReferenceID, varProductID, varJobEntryNo, varIssuedReceivedTypeID,
            varDepartmentID,
            varProcessID,
            varEmployeeID,
            out returnDataSet, out returnDataAdapter);
        }


        #endregion

        #region PP_TJobInquiry

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful View_JobDispatchDetails_Report
         (
                int varLoginOrganizationUnitID,
                int varLoginCompanyID,
                int varJobEntryID,
                int varReferenceID,
                out DataSet returnDataSet
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobInquiry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobInquiry.View_JobDispatchDetails_Report(varLoginOrganizationUnitID,
                varLoginCompanyID, varJobEntryID, varReferenceID, out returnDataSet);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TJobInquiry_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserID,
            int varJobEntryID,
            int varReferenceID,
            string varReferenceEntryNo,
            string varPatient,
            int varCustomerID,
            int varReferenceCustomerID,
            int varCustomerOfficeID,
            int varDoctorID,
            string varTransactionnumber,
            byte varNatureOfBusinessID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter,
            int varSituationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobInquiry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobInquiry.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID,
                varLoginLanguageID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, varJobEntryID, varReferenceID,
                varReferenceEntryNo, varPatient, varCustomerID, varReferenceCustomerID, varCustomerOfficeID, varDoctorID, varTransactionnumber, varNatureOfBusinessID, out returnDataSet, out returnDataAdapter, varSituationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TJobInquiry_Search_XML
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserID,
            int varJobEntryID,
            int varReferenceID,
            string varReferenceEntryNo,
            string varPatient,
            int varCustomerID,
            int varReferenceCustomerID,
            int varCustomerOfficeID,
            int varDoctorID,
            string varInputData,
            string varSeparator,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobInquiry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobInquiry.Search_XML((short)varSoftwareSubComponentID, varOrganizationLanguageID,
                varLoginLanguageID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, varJobEntryID, varReferenceID, varReferenceEntryNo,
                varPatient, varCustomerID, varReferenceCustomerID, varCustomerOfficeID, varDoctorID, varInputData, varSeparator, out returnDataSet, out returnDataAdapter);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TJobInquiry_CustomerPortal_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varLoginRoleTypeID,
            int varLoginUserID,
            int varJobEntryID,
            int varReferenceID,
            string varReferenceEntryNo,
            string varPatient,
            int varCustomerID,
            int varCustomerOfficeID,
            int varDoctorID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobInquiry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobInquiry.PP_TJobInquiry_CustomerPortal_Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginUserID, varJobEntryID, varReferenceID, varReferenceEntryNo, varPatient, varCustomerID, varCustomerOfficeID, varDoctorID, out returnDataSet, out returnDataAdapter);
        }
        #endregion

        #region PP_TJobEntry
        [WebMethod]
        public int PP_TJobEntry_Insert
        (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varReferenceID,
                byte varLanguageID,
                short varJobTypeSoftwareSubComponentID,
                int varNumberingsystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varReferenceJobEntryID,
                int varReferenceJobEntryReferenceID,
                string varPatient,
                DateTime varExpectedDeliveryDate,
                int varCustomerID,
                int varReferenceCustomerID,
                string varCustomerOffice,
                int varCustomerOfficeID,
                int varDoctorID,
                int varShadeGuideID,
                string varIncomingAWBNo,
                string varCourier,
                int varCourierID,
                string varRemark,
                bool varInvoiceGenerated,
                bool varRepeatJob,
                bool varOneDyRus,
                bool varTwoDyRus,
                bool varBadJobEntry,
                bool varFullAndFinal,
                int varBadReasionID,
                int varRedoReasionID,
                int varCorrectionReasionID,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                string varGender,
                int varThirdPartylab,
                int varApprovedBy,
                bool varIsDigitalCase, int varJobEntryLocationID,
                int varAttentionID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_ToothDetail_Information,
                DataSet SQL_MyDataSet_StageDetail_Information,
                DataSet SQL_MyDataSet_Tooth_MultipleShade_Detail_Information,
                DataSet SQL_MyDataSet_ToothPreferenceDetail_Information,
                List<PP_TJobEntry_OtherInfoDTO> obj,
                DataSet DS_ProcessDetail,
                string varOUName,
                bool varLabRedo,
                int varLabRedoReasonID,
                bool varDoctorRedo,
                int varDoctorRedoReasonID,
                byte varRedoAttempID,
                bool varOneDayExtra,
                int varCaseType,
                out string varJobEntryTransactionNumber,
                out int varJobEntryID,
                out int varJobEntryReferenceID,
                int PatientEntryID,
                int PatientReferenceID,
                int StepID,
                int FabricationModeID,
                string Source,
                int VirtualStepID,
                string txtVirtualStep, int varDigitalDentistID,
                byte CorrectionAttempt, int varCaseActionID, JobEntry_RelatedInfo JobEntry_RelatedInfo, DataSet ImplantCaseDetails,
                string OrganizationUnit
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Insert(Session, (short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID,
                varReferenceID, varLanguageID, varJobTypeSoftwareSubComponentID, varNumberingsystemDetailID, varTransactionnumber, varTransactiondate, varReferenceEntryNo,
                varEntryDate, varReferenceJobEntryID, varReferenceJobEntryReferenceID, varPatient, varExpectedDeliveryDate, varCustomerID, varReferenceCustomerID,
                varCustomerOffice, varCustomerOfficeID, varDoctorID, varShadeGuideID, varIncomingAWBNo, varCourier, varCourierID, varRemark, varInvoiceGenerated,
                varRepeatJob, varOneDyRus, varTwoDyRus, varBadJobEntry, varFullAndFinal, varBadReasionID, varRedoReasionID, varCorrectionReasionID, varCreatedbyID, varModifyByID,
                varAutomaticNumberingSystem, varGender, varThirdPartylab, varApprovedBy, varIsDigitalCase, varJobEntryLocationID, varAttentionID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ToothDetail_Information,
                SQL_MyDataSet_StageDetail_Information, SQL_MyDataSet_Tooth_MultipleShade_Detail_Information, SQL_MyDataSet_ToothPreferenceDetail_Information,
                obj, DS_ProcessDetail, varOUName, varLabRedo, varLabRedoReasonID, varDoctorRedo,
                varDoctorRedoReasonID, varRedoAttempID, varOneDayExtra, varCaseType, out varJobEntryTransactionNumber, out varJobEntryID, out varJobEntryReferenceID,
                 PatientEntryID, PatientReferenceID, StepID, FabricationModeID, Source,
                 VirtualStepID,
                txtVirtualStep, varDigitalDentistID, CorrectionAttempt, varCaseActionID, JobEntry_RelatedInfo, ImplantCaseDetails, OrganizationUnit);
        }

        [WebMethod]
        public int PP_TJobEntry_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varJobEntryID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varReferenceJobEntryID,
                int varReferenceJobEntryReferenceID,
                string varPatient,
                DateTime varExpectedDeliveryDate,
                int varCustomerID,
                int varReferenceCustomerID,
                int varCustomerOfficeID,
                int varDoctorID,
                int varShadeGuideID,
                string varIncomingAWBNo,
                int varCourierID,
                string varRemark,
                bool varInvoiceGenerated,
                bool varRepeatJob,
                bool varOneDyRus,
                bool varTwoDyRus,
                bool varBadJobEntry,
                 bool varFullAndFinal,
                int varBadReasionID,
                int varRedoReasionID,
                int varCorrectionReasionID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                string varGender,
                int varThirdPartylab,
                bool varLabRedo,
                int varLabRedoReasonID,
                bool varDoctorRedo,
                int varDoctorRedoReasonID,
                byte varRedoAttempID,
                bool varOneDayExtra,
                bool varIsDigitalCase,
                int varApprovedByID, int varJobEntryLocationID,
                int varAttentionID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_ToothDetail_Information,
                DataSet SQL_MyDataSet_StageDetail_Information,
                DataSet SQL_MyDataSet_Tooth_MultipleShade_Detail_Information,
                DataSet SQL_MyDataSet_ToothPreferenceDetail_Information,
                List<PP_TJobEntry_OtherInfoDTO> obj,
                DataSet DS_ProcessDetail, short varJobTypeSoftwareSubComponentID,
                int PatientEntryID,
                int PatientReferenceID,
                int StepID,
                int FabricationModeID,
                string Source,
                int VirtualStepID,
                string txtVirtualStep, int varDigitalDentistID,
                byte CorrectionAttempt, int varCaseActionID, JobEntry_RelatedInfo JobEntry_RelatedInfo,
                DataSet ImplantCaseDetails)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Update((short)varSoftwareSubComponentID, varJobEntryID, varReferenceID, varTransactionnumber,
                varTransactiondate, varReferenceEntryNo, varEntryDate, varReferenceJobEntryID, varReferenceJobEntryReferenceID, varPatient, varExpectedDeliveryDate,
                varCustomerID, varReferenceCustomerID, varCustomerOfficeID, varDoctorID, varShadeGuideID, varIncomingAWBNo, varCourierID, varRemark, varInvoiceGenerated,
                varRepeatJob, varOneDyRus, varTwoDyRus, varBadJobEntry, varFullAndFinal, varBadReasionID, varRedoReasionID, varCorrectionReasionID, varModifyByID, varAutomaticNumberingSystem,
                varGender, varThirdPartylab, varLabRedo, varLabRedoReasonID, varDoctorRedo, varDoctorRedoReasonID, varRedoAttempID, varOneDayExtra, varIsDigitalCase, varApprovedByID, varJobEntryLocationID, varAttentionID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ToothDetail_Information, SQL_MyDataSet_StageDetail_Information,
                SQL_MyDataSet_Tooth_MultipleShade_Detail_Information, SQL_MyDataSet_ToothPreferenceDetail_Information, obj, DS_ProcessDetail, varJobTypeSoftwareSubComponentID,
                PatientEntryID, PatientReferenceID, StepID, FabricationModeID, Source,
                 VirtualStepID,
                 txtVirtualStep, varDigitalDentistID, CorrectionAttempt, varCaseActionID, JobEntry_RelatedInfo, ImplantCaseDetails);
        }

        [WebMethod]
        public int PP_TJobInquiry_CustomerPortal_Update
        (
            DataSet PP_TJobInquiry_CustomerPortalDataset
        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobInquiry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobInquiry.PP_TJobInquiry_CustomerPortal_Update(PP_TJobInquiry_CustomerPortalDataset);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Print_Other_Information
           (Page page,
            ReportDocument myReportDocument,
            string varJobEntryNo//, string varSource,int varStageID

           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Print_Other_Information(Session, page, myReportDocument, varJobEntryNo);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Print_ThirdPartyLab_Information
           (Page page,
            ReportDocument myReportDocument,
            string varJobEntryNo,
            int LoginUserID,
            int OrganizationUnitID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Print_ThirdPartyLab_Information(Session, page, myReportDocument, varJobEntryNo, LoginUserID, OrganizationUnitID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Print_Other_Information_RPT
           (Page page,
            ReportDocument myReportDocument,
            string varJobEntryNo

           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Print_Other_Information_RPT(Session, page, myReportDocument, varJobEntryNo);
        }
        [WebMethod]
        public DataSet Get_Other_Information
           (
            int varJobEntryID,
            int varReferenceID,
            string varJobEntryNo,
            string varSource, int varStageID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Get_Other_Information(varJobEntryID, varReferenceID, varJobEntryNo, varSource, varStageID);
        }

        [WebMethod]
        public List<PP_TJobEntry_OtherInfoDTO> Search_Other_Information
           (int varJobEntryID,
            int varReferenceID,
            string varJobEntryNo

           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Search_Other_Information(varJobEntryID,
             varReferenceID, varJobEntryNo);
        }


        [WebMethod]
        public string Send_SMS_For_PreRX
           (
            int varCustomerID, int varBranchID, int varDoctorID, string PreRxNo, string Source,
            short varSoftwareSubComponentID, DateTime varExpectedDeliveryDate, string JobEntryNo, string varPatient,
            string OrganizationUnit, DateTime varTransactiondate, string LoginUser,
            int JobEntryID, int ReferenceID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Send_SMS_For_PreRX(varCustomerID, varBranchID, varDoctorID, PreRxNo, Source,
                             varSoftwareSubComponentID, varExpectedDeliveryDate, JobEntryNo, varPatient,
                             OrganizationUnit, varTransactiondate, LoginUser, JobEntryID, ReferenceID);
        }

        [WebMethod]
        public List<PP_TJobEntry_OtherInfoDTO> Search_Other_Information_Aligners
   (
           int varPatientEntryID,
           int varPatientEntryReferenceID,
           int varProductID,
           int JobDesignID, int varStepID

   )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Search_Other_Information_Aligners(varPatientEntryID,
             varPatientEntryReferenceID, varProductID, JobDesignID, varStepID);
        }


        //hey
        [WebMethod]
        public DataSet Search_Other_Information_VirtualSetup
(
  int varJobEntryID,
   string ImpressionNo,
   int PatientEntryID,
   int PatientReferenceID

)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Search_Other_Information_VirtualSetup(
                 varJobEntryID, ImpressionNo,
                  PatientEntryID,
    PatientReferenceID
                );
        }


        [WebMethod]
        public DataSet PP_TJobEntry_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginUserid,
                 byte varLoginRoleTypeID,
                int varJobEntryID,
                int varReferenceID,
                int varOrganizationUnitID,
                short varJobTypeSoftwareSubComponentID,
                int varNumberingSystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                string varPatient,
                DateTime varExpectedDeliveryDate,
                int varCustomerID,
                int varReferenceCustomerID,
                int varCustomerOfficeID,
                int varDoctorID,
                int varShadeGuideID,
                string varIncomingAWBNo,
                int varCourierID,
                string varRemark,
                int varBadReasionID,
                int varRedoReasionID,
                int varCorrectionReasionID,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate,
                string JobEntry_Source, DateTime varExpectedDeliveryDate_New
            )
        {
            DataSet SQL_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            //SQL_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserid, varLoginRoleTypeID, varJobEntryID, varReferenceID, varOrganizationUnitID, varJobTypeSoftwareSubComponentID, varNumberingSystemDetailID, varTransactionnumber, varTransactiondate, varReferenceEntryNo, varEntryDate, varPatient, varExpectedDeliveryDate, varCustomerID, varReferenceCustomerID, varCustomerOfficeID, varDoctorID, varShadeGuideID, varIncomingAWBNo, varCourierID, varRemark, varBadReasionID, varRedoReasionID, varCorrectionReasionID, out returnDataAdapter);
            SQL_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserid, varLoginRoleTypeID, varJobEntryID, varReferenceID, varOrganizationUnitID, varJobTypeSoftwareSubComponentID, varNumberingSystemDetailID, varTransactionnumber, varTransactiondate, varReferenceEntryNo, varEntryDate, varPatient, varExpectedDeliveryDate, varCustomerID, varReferenceCustomerID, varCustomerOfficeID, varDoctorID, varShadeGuideID, varIncomingAWBNo, varCourierID, varRemark, varBadReasionID, varRedoReasionID, varCorrectionReasionID, out returnDataAdapter, varStartDate, varEndDate, JobEntry_Source, varExpectedDeliveryDate_New);
            return SQL_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_TJobEntry_Coupon_Search(int varJobEntryID, int varJobEntryReferenceID, int varCustomerID, int varProductID, string varCouponCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.PP_TJobEntry_Coupon_Search(varJobEntryID, varJobEntryReferenceID, varCustomerID, varProductID, varCouponCode);
        }

        [WebMethod]
        public int PP_TJobEntry_Delete
        (int varJobEntryID,
            int varReferenceID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Delete(varJobEntryID, varReferenceID);
        }

        [WebMethod]
        public DataSet PP_TJobEntry_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                 byte varOrganizationLanguageID,
                   byte varLanguageID,
                   int varLoginUserID,
                   int varJobEntryDetailID,
                   int varReferenceID,
                   int varJobEntryID,
                     bool varOldJobEntry

            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLanguageID, varLoginUserID, varJobEntryDetailID, varReferenceID, varJobEntryID, varOldJobEntry);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_TJobEntry_Search_ToothDetail
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            int varLoginUserID,
            int varToothDetailID,
            int varModuleReferenceID,
            int varJobEntryID,
            short varModuleSSCID,
            int varModuleID,
            bool varShowLatest,
            bool varOldJobEntry
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Search_ToothDetail((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varLoginUserID, varToothDetailID, varModuleReferenceID, varJobEntryID, varModuleSSCID, varModuleID, varShowLatest, varOldJobEntry);

            return Sql_MyDataSet;
        }


        [WebMethod]
        public DataSet PP_TJobEntry_Search_StageDetail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                short varModuleSSCID,
               byte varOrganizationLanguageID,
           byte varLoginLanguageID,
           int varModuleReferenceID,
           int varJobEntryID,
           int varProductID,
           int varProcessPlanID,
           int varJobInID,
           int varJobInReferenceID,
           bool varShowOriginal,
            bool varOldJobEntry
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Search_StageDetail_Information((short)varSoftwareSubComponentID, varModuleSSCID, varOrganizationLanguageID, varLoginLanguageID, varModuleReferenceID, varJobEntryID, varProductID, varProcessPlanID, varJobInID, varJobInReferenceID, varShowOriginal, varOldJobEntry);

            return Sql_MyDataSet;
        }


        [WebMethod]
        public DataSet PP_TJobEntry_Module_TeethNumberingSystem
        (short varSoftwareSubComponentID,
            int varModuleID)
        {
            DataSet SQL_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            SQL_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.PP_TJobEntry_CustomerProduct_TeethNumberingSystem(varSoftwareSubComponentID, varModuleID);
            return SQL_MyDataSet;
        }


        [WebMethod]
        public DataSet PP_TJobEntry_Search_ShadeDetail
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
             byte varOrganizationLanguageID,
             byte varLoginLanguageID,
             int varModuleReferenceID,
             int varModuleID,
             int varShadeGuideID,
             bool varOldJobEntry
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Search_ShadeDetail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varModuleReferenceID, varModuleID, varShadeGuideID, varOldJobEntry);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_TJobEntry_Search_ToothPreferenceDetail
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
             byte varOrganizationLanguageID,
             byte varLoginLanguageID,
             int varModuleReferenceID,
             int varModuleID,
             int varProductID,
            int varJobDesignID,
            int varCustomerID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Search_ToothPreferenceDetail((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varModuleReferenceID, varModuleID, varProductID, varJobDesignID, varCustomerID);

            return Sql_MyDataSet;
        }


        [WebMethod]
        public DataSet Search_ImplantCaseDetail
    (
     int varImplantCaseID,
     int varSituationID,
     int varJobEntryID,
     int varReferenceID
    )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Search_ImplantCaseDetail(varImplantCaseID, varSituationID, varJobEntryID,
      varReferenceID);

            return Sql_MyDataSet;
        }


        [WebMethod]
        public DataSet Search_CaseEntry_Details
        (
            string TransactionNumber,
            int varSituationID
        )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Search_CaseEntry_Details(TransactionNumber, varSituationID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public int Insert_PP_TJobEntry_RejectAndQuery
       (
           string varImpression,
            string CheckListRemark,
            string CaseEntryNo,
            int SituationID,
            int LoginUserID,
            out string varQueryNo,
            string Path
       )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Insert_PP_TJobEntry_RejectAndQuery(varImpression, CheckListRemark, CaseEntryNo, SituationID, LoginUserID, out varQueryNo, Path);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TJobEntry_Quicksearch_Patient
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                short varLoginUserid,
                int varReferenceID,
                short varJobTypeSoftwareSubComponentID,
                string varTransactionnumber,
                string varPatient,
                int varCustomerID,
                int varReferenceCustomerID,
                int varBranchID,
                int varDoctorID,
                bool varIncludeSisterConcern,
                bool varDelivered,
                bool varShowGroupCustomerImpression,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.JobEntry_Quicksearch_Patient(Session,
            (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid,
            varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID,
            varJobTypeSoftwareSubComponentID, varTransactionnumber, varPatient, varCustomerID, varReferenceCustomerID, varBranchID, varDoctorID, varIncludeSisterConcern, varDelivered, varShowGroupCustomerImpression, out returnDataSet,
            out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TJobEntry_Quicksearch_TM
            (
                string varTransactionnumber,
                byte varSituationID,
                int varOrganizationUnitID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.PP_TJobEntry_Quicksearch_TM(Session,
                varTransactionnumber, varSituationID, varOrganizationUnitID, out returnDataSet,
            out returnDataAdapter);
        }





        [WebMethod]
        public int PP_TJobEntry_Default_Process_Plan_OU
            (
                int varProductID,
                int varOrganizationUnitID, int varCaseTypeID

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Get_Default_Process_Plan_OrganizationUnit(varProductID, varOrganizationUnitID, varCaseTypeID);
        }

        [WebMethod]
        public int Delete_JobEntry_Detail_Information_OnDigitalChange
          (short varSoftwareSubComponentID,
              int varJobEntryID,
              int varReferenceID,
              DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Delete_JobEntry_Detail_Information_OnDigitalChange(varSoftwareSubComponentID,
               varJobEntryID, varReferenceID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet PP_TJobEntry_Search_Process
            (
           int varJobEntryID,
           int varModuleReferenceID,
           int varProductID,
           int varProcessPlanID,
           int varDesignID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.PP_TJobEntry_Search_Process(varJobEntryID, varModuleReferenceID, varProductID, varProcessPlanID, varDesignID);

            return Sql_MyDataSet;
        }



        [WebMethod]
        public DataSet get_CustomerDetail
    (
            int PatientID,
                int ReferenceID
    )
        {
            DataSet SQL_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            SQL_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.get_CustomerDetail(PatientID, ReferenceID);
            return SQL_MyDataSet;
        }

        #endregion

        #region PP_MCustomerTerritory

        [WebMethod]
        public int PP_MCustomerTerritory_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varParentCustomerTerritoryID,
                bool varIsPrimary,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                int varCustomerDateFormatID,
                out string varCustomerTerritoryCode,
                int varCountryID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerTerritory();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerTerritory.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varParentCustomerTerritoryID, varIsPrimary, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, varCustomerDateFormatID, out varCustomerTerritoryCode,
                varCountryID);
        }

        [WebMethod]
        public int PP_MCustomerTerritory_Update
            (int varCustomerTerritoryID,
                string varCode,
                string varDescription,
                int varParentCustomerTerritoryID,
                bool varIsPrimary,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                int varCustomerDateFormatID,
                int varCountryID,
                bool varIsDeactivate)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerTerritory();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerTerritory.Update(varCustomerTerritoryID, varCode, varDescription, varParentCustomerTerritoryID, varIsPrimary, varModifyByID, varAutomaticNumberingSystem,
                varCustomerDateFormatID, varCountryID, varIsDeactivate);
        }

        [WebMethod]
        public int PP_MCustomerTerritory_Delete
            (int varCustomerTerritoryID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerTerritory();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerTerritory.Delete(varCustomerTerritoryID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomerTerritory_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varParentCustomerTerritoryID,
                bool varIsPrimary,
                bool varIsLastNode,
                bool varShowAll,
                bool varForQuickSearch,
                int varExcludeItemGroupID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerTerritory();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerTerritory.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varParentCustomerTerritoryID, varIsPrimary, varIsLastNode, varShowAll, varForQuickSearch, varExcludeItemGroupID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PP_MCustomerArea

        [WebMethod]
        public int PP_MCustomerArea_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCustomerTerritoryID,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varCustomerAreaCode,
                int varCityID,
                int varStationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerArea();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerArea.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCustomerTerritoryID, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varCustomerAreaCode, varCityID, varStationID);
        }

        [WebMethod]
        public int PP_MCustomerArea_Update
            (int varCustomerAreaID,
                string varCode,
                string varDescription,
                int varCustomerTerritoryID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                int varCityID,
                int varStationID,
                bool varIsDeactivate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerArea();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerArea.Update(varCustomerAreaID, varCode, varDescription, varCustomerTerritoryID, varModifyByID, varAutomaticNumberingSystem, varCityID, varStationID, varIsDeactivate);
        }

        [WebMethod]
        public int PP_MCustomerArea_Delete
            (int varCustomerAreaID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerArea();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerArea.Delete(varCustomerAreaID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomerArea_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCustomerTerritoryID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerArea();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerArea.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varCustomerTerritoryID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PP_MQualityCode

        [WebMethod]
        public int PP_MQualityCode_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varQCCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MQualityCode();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MQualityCode.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varQCCode);
        }

        [WebMethod]
        public int PP_MQualityCode_Update
            (int varQualityCodeID,
                string varCode,
                string varDescription,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MQualityCode();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MQualityCode.Update(varQualityCodeID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int PP_MQualityCode_Delete
            (int varQualityCodeID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MQualityCode();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MQualityCode.Delete(varQualityCodeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MQualityCode_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MQualityCode();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MQualityCode.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PP_TAlloyRate_Detail
        [WebMethod]
        public int PP_TAlloyRate_Save_Detail_Information
           (short varSoftwareSubComponentID,
              int varLoginReferenceID,
              byte varLoginLanguageID,
              int varCreatedByID,
               DataSet SQL_MyDataSet_Detail_Information
              )
        {
            int returnVal; ;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TAlloyRate();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_TAlloyRate.Save_Detail_Information((short)varSoftwareSubComponentID, varLoginReferenceID, varLoginLanguageID, varCreatedByID, SQL_MyDataSet_Detail_Information);
            return returnVal;

        }

        [WebMethod]
        public DataSet PP_TAlloyRate_Search_Detail_Information
                (short varSoftwareSubComponentID,
                  byte varOrganizationLanguageID,
                  byte varLoginLanguageID,
                  int varLoginUserid,
                  int varAlloyRateID,
                  int varReferenceID,
                  int varAlloyID,
                  byte varCurrencyID,
                  DateTime varEffectiveFrom,
                  DateTime varEffectiveTo,
                  bool varShowPresentPriceWithHistory
                )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TAlloyRate();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TAlloyRate.Search_Detail_Information((short)varSoftwareSubComponentID,
                  varOrganizationLanguageID, varLoginLanguageID, varLoginUserid, varAlloyRateID, varReferenceID, varAlloyID,
                  varCurrencyID, varEffectiveFrom, varEffectiveTo, varShowPresentPriceWithHistory);
            return Sql_MyDataSet;
        }


        #endregion

        //#region ProductionPlanning_Reports

        //public DataTable ProductionPlanning_Get_Report_DataTable(BL_Common.Common.Enum_Auto_Report_Account enumAuto_Report_Account, int varHirarchyLevel, params object[] arrArgument)
        //{
        //    DataTable Sql_MyDataTable = new DataTable();
        //    BL_ProductionPlanning.ProductionPlanning.Initialize_ClsProductionPlanning_Reports();
        //    Sql_MyDataTable = BL_ProductionPlanning.ProductionPlanning.ClsProductionPlanning_Reports.ProductionPlanning_Get_Report_DataTable(enumAuto_Report_Account, varHirarchyLevel, arrArgument);
        //    return Sql_MyDataTable;
        //}

        //#endregion       

        #region PP_MCustomerCredit

        [WebMethod]
        public int PP_MCustomerCredit_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                decimal varCreditLimit,
                decimal varSingleInvoiceLimit,
                byte varCurrencyID,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varCustomerCreditCode,
                out int varCustomerCreditID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerCredit();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerCredit.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreditLimit, varSingleInvoiceLimit, varCurrencyID, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varCustomerCreditCode, out varCustomerCreditID);
        }

        [WebMethod]
        public int PP_MCustomerCredit_Update
            (int varCustomerCreditID,
                string varCode,
                string varDescription,
                decimal varCreditLimit,
                decimal varSingleInvoiceLimit,
                byte varCurrencyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerCredit();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerCredit.Update(varCustomerCreditID, varCode, varDescription, varCreditLimit, varSingleInvoiceLimit, varCurrencyID, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int PP_MCustomerCredit_Delete
            (int varCustomerCreditID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerCredit();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerCredit.Delete(varCustomerCreditID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomerCredit_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varCustomerCreditID,
                string varCode,
                string varDescription,
                byte varCurrencyID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerCredit();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerCredit.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID,
            varLoginLanguageid, varCustomerCreditID, varCode, varDescription, varCurrencyID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PP_MFeedback

        [WebMethod]
        public int PP_MFeedback_Insert
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginLanguageID,
                byte varFeedbackTypeID,
                string varCode,
                string varDescription,
                short varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_QuestionChoices,
                DataSet SQL_MyDataSet_Detail_Information_ApplicableProduct,
                out string varFeedBackCode,
                out int varFeedBackID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MFeedback();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MFeedback.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varFeedbackTypeID, varCode, varDescription, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_QuestionChoices, SQL_MyDataSet_Detail_Information_ApplicableProduct, out varFeedBackCode, out varFeedBackID);
        }

        [WebMethod]
        public int PP_MFeedback_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varFeedBackID,
                byte varFeedbackTypeID,
                string varCode,
                string varDescription,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_QuestionChoices,
                DataSet SQL_MyDataSet_Detail_Information_ApplicableProduct)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MFeedback();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MFeedback.Update((short)varSoftwareSubcomponentID, varFeedBackID, varFeedbackTypeID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_QuestionChoices, SQL_MyDataSet_Detail_Information_ApplicableProduct);
        }

        [WebMethod]
        public int PP_MFeedback_Delete
            (int varFeedBackID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MFeedback();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MFeedback.Delete(varFeedBackID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MFeedback_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varFeedBackID,
                byte varFeedbackTypeID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MFeedback();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MFeedback.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varFeedBackID, varFeedbackTypeID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public DataSet PP_MFeedback_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varFeedBackDetailID,
                int varFeedBackID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MFeedback();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MFeedback.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varFeedBackDetailID, varFeedBackID);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_MFeedback_Search_Question_Choices
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varQuestionChoicesID,
                int varFeedBackID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MFeedback();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MFeedback.Search_Question_Choices((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varQuestionChoicesID, varFeedBackID);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_MFeedback_Search_Applicable_Product
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            int varFeedbackDetailID,
            int varFeedbackID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MFeedback();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MFeedback.Search_Applicable_Product((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varFeedbackDetailID, varFeedbackID);

            return Sql_MyDataSet;
        }
        #endregion

        #region PP_TCustomerInvoice
        [WebMethod]
        public int PP_TCustomerInvoice_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingsystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varCustomerID,
                int varReferenceCustomerID,
                int varCustomerBranchID,
                int varPayTermID,
                int varGroupTCDID,
                int varEmergencyGroupTCDID,
                int varCourierID,
                string varAirwayBillNumber,
                byte varCurrencyID,
                decimal varExchangeRate,
                DateTime varDueDate,
                decimal varBaseAmount,
                decimal varTCDAmount,
                decimal varNetAmount,
             decimal varShippingCharges,
                string varRemark,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                byte varCompanyNatureID,
                decimal varCreditCasesAmount,
                decimal varLateFeeAmount,
                decimal varConvenienceFeeAmount,
                decimal varInboundShippingAmount,
                decimal varOutboundShippingAmount,
                decimal varDiscountAmount,
                decimal varPreviousBalance,
                decimal varArticulator,
                decimal varMillingCaseAmt,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet Common_TCD_Detail_DataSet,
                string varOUName,
                byte varFormID, decimal varAdjustmentAmount,
                out string varCustomerInvoiceTransactionNumber,
                out int varCustomerInvoiceID,
                out int varCustomerInvoiceReferenceID,
                string varEmailIDPhoneNumber,
                bool Is3Shape
            , decimal varGSTAmount,
                string varShippingBillNo,
               DateTime varShippingBillDate,
               decimal varGSTAmount_SC_IGST,
                decimal varGSTAmount_SC_CGST,
                decimal varGSTAmount_SC_SGST
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.Insert(Session, (short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginReferenceID, varLoginLanguageID, varNumberingsystemDetailID, varTransactionnumber, varTransactiondate, varReferenceEntryNo, varEntryDate, varCustomerID, varReferenceCustomerID, varCustomerBranchID, varPayTermID, varGroupTCDID, varEmergencyGroupTCDID, varCourierID, varAirwayBillNumber, varCurrencyID, varExchangeRate, varDueDate, varBaseAmount, varTCDAmount, varNetAmount, varShippingCharges, varRemark, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, varCompanyNatureID,
                 varCreditCasesAmount, varLateFeeAmount, varConvenienceFeeAmount,
                 varInboundShippingAmount, varOutboundShippingAmount, varDiscountAmount, varPreviousBalance, varArticulator, varMillingCaseAmt,
                 SQL_MyDataSet_Detail_Information, Common_TCD_Detail_DataSet, varOUName, varFormID, varAdjustmentAmount,
                 out varCustomerInvoiceTransactionNumber, out varCustomerInvoiceID, out varCustomerInvoiceReferenceID, varEmailIDPhoneNumber, Is3Shape, varGSTAmount,
                  varShippingBillNo,
                varShippingBillDate, varGSTAmount_SC_IGST, varGSTAmount_SC_CGST, varGSTAmount_SC_SGST);
        }

        public int PP_TCustomercreditNote_InvoiceCharges_Insert
           (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               byte varLoginRoleTypeID,
               int varLoginOrganizationUnitID,
               int varLoginReferenceID,
               byte varLoginLanguageID,
               int varNumberingsystemDetailID,
               string varTransactionnumber,
               DateTime varTransactiondate,
               string varReferenceEntryNo,
               DateTime varEntryDate,
               int varAccountDefinationUsageTypeID,
               int varCustomerInvoiceID,
               int varCustomerInvoiceReferenceID,
               decimal varCreditAmount,
                int varCustomerID,
               int varCurrencyID,
               decimal varExchangeRate,
               string varRemark,
               int varCreatedbyID,
               int varModifyByID,
               bool varAutomaticNumberingSystem,
               out string varInvoiceChargesTransactionNumber,
               out int varInvoiceChargesID,
               out int varInvoiceChargesReferenceID

           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.InvoiceCharges_Insert(Session,
                varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID,
                varLoginReferenceID, varLoginLanguageID, varNumberingsystemDetailID,
                varTransactionnumber, varTransactiondate, varReferenceEntryNo, varEntryDate,
                varAccountDefinationUsageTypeID, varCustomerInvoiceID, varCustomerInvoiceReferenceID, varCreditAmount,
                varCustomerID, varCurrencyID, varExchangeRate, varRemark, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem,
                 out varInvoiceChargesTransactionNumber, out varInvoiceChargesID, out varInvoiceChargesReferenceID);
        }

        [WebMethod]
        public int PP_TCustomerInvoice_Bill_Insert
            (
            string varInvoiceNo,
            string serverPhysicalFilePath,
            string varPassword,
            short varSSCID,
            int FolderID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.Insert_bill(varInvoiceNo, serverPhysicalFilePath, varPassword, varSSCID, FolderID);
        }

        [WebMethod]
        public int PP_TCustomerInvoice_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCustomerInvoiceID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varCustomerBranchID,
                int varPayTermID,
                int varOldGroupTCDID,
                int varGroupTCDID,
                int varEmergencyGroupTCDID,
                int varCourierID,
                string varAirwayBillNumber,
                byte varCurrencyID,
                decimal varExchangeRate,
                DateTime varDueDate,
                decimal varBaseAmount,
                decimal varTCDAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
                decimal varArticulator,
                decimal varMillingCaseAmt,
                decimal varShippingCharges,
                string varRemark,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                byte varCompanyNatureID,
                byte varFormID, decimal varAdjustmentAmount,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet Common_TCD_Detail_DataSet,
                bool Is3Shape
            , decimal varGSTAmount,
               string varShippingBillNo,
               DateTime varShippingBillDate,
               decimal varGSTAmount_SC_IGST,
                decimal varGSTAmount_SC_CGST,
                decimal varGSTAmount_SC_SGST
                )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.Update(Session, (short)varSoftwareSubComponentID, varCustomerInvoiceID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNo, varEntryDate, varCustomerBranchID, varPayTermID, varOldGroupTCDID, varGroupTCDID, varEmergencyGroupTCDID, varCourierID, varAirwayBillNumber, varCurrencyID, varExchangeRate, varDueDate, varBaseAmount, varTCDAmount, varDiscountAmount, varNetAmount, varArticulator, varMillingCaseAmt, varShippingCharges, varRemark, varModifyByID, varAutomaticNumberingSystem, varCompanyNatureID, varFormID, varAdjustmentAmount, SQL_MyDataSet_Detail_Information, Common_TCD_Detail_DataSet, Is3Shape, varGSTAmount,
                  varShippingBillNo,
                varShippingBillDate, varGSTAmount_SC_IGST, varGSTAmount_SC_CGST, varGSTAmount_SC_SGST);
        }
        [WebMethod]
        public int PP_TCustomer_CridetNote_InvoiceCharges_Update
           (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               int varInvoiceChargesID,
               int varReferenceID,
               string varTransactionnumber,
               DateTime varTransactiondate,
               string varReferenceEntryNo,
               DateTime varEntryDate,
               string varCreditAmount,
               string varRemark,
               int varModifyByID,
               bool varAutomaticNumberingSystem
               )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.CridetNote_InvoiceCharges_Update(Session, varSoftwareSubComponentID,
                varInvoiceChargesID, varReferenceID, varTransactionnumber,
                varTransactiondate, varReferenceEntryNo, varEntryDate, varCreditAmount,
                 varRemark, varModifyByID, varAutomaticNumberingSystem
                );
        }

        [WebMethod]
        public int PP_TCustomerInvoice_Delete
            (

                int varCustomerInvoiceID,
                int varReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.Delete(varCustomerInvoiceID, varReferenceID);
        }
        [WebMethod]
        public int PP_TCustomerInvoice_CreditNotCharges_Delete
          (

              int varInvoiceChargesID,
              int varReferenceID
          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.Invoice_CreditNotCharges_Delete(varInvoiceChargesID, varReferenceID);
        }
        public string fn_check_exist
            (
            short varSoftwaresubcomponentID,
            int varCustomerInvoiceID,
            int varReferenceID,
            byte varSituationID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.fn_check_exist(varSoftwaresubcomponentID, varCustomerInvoiceID, varReferenceID, varSituationID);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TCustomerInvoice_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varCustomerInvoiceID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varCustomerID,
                 int varReferenceCustomerID,
                int varPayTermID,
                int varGroupTCDID,
                int varEmergencyGroupTCDID,
                byte varCurrencyID,
                DateTime varDueDate,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate,
                byte varFormID,
                bool varExcludeInvoice
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varCustomerInvoiceID, varReferenceID, varNumberingsystemDetailID, varTransactionnumber, varTransactiondate, varReferenceEntryNo, varEntryDate, varCustomerID, varReferenceCustomerID, varPayTermID, varGroupTCDID, varEmergencyGroupTCDID, varCurrencyID, varDueDate, varRemark, out returnDataSet, out returnDataAdapter, varStartDate, varEndDate, varFormID, varExcludeInvoice);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TCustomer_CreditNote_Invoice_Search
         (
              BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                short varLoginUserid,
                int varInvoiceChargesID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varCustomerInvoiceID,
                int varCustomerInvoiceReferenceID,
                int varUsageTypeID,
                string varRemark,
                bool varConsiderFinancialYear,
                 DateTime varStartDate,
                DateTime varEndDate,
             // bool varIsGetCustomerInvoiceDetail,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter

         )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.InvoiceSearch(
                varSoftwareSubcomponentID,
                varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid,
                varInvoiceChargesID, varReferenceID, varNumberingsystemDetailID, varTransactionnumber, varTransactiondate,
                varReferenceEntryNo, varEntryDate, varCustomerInvoiceID, varCustomerInvoiceReferenceID, varUsageTypeID,
                varRemark, varConsiderFinancialYear, varStartDate, varEndDate,
                out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TCustomer_CreditNote_GetInvoiceData
        (
             int varCustomerInvoiceID,
             int varReferenceID,
             int varUsageTypeID,
             int varLoginOrganizationUnitID,
             string varTransactionnumber,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter

        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.GetInvoiceData(
                varCustomerInvoiceID, varReferenceID, varUsageTypeID,
                 varLoginOrganizationUnitID,
                varTransactionnumber,
                out returnDataSet, out returnDataAdapter);
        }


        //--
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TCustomerInvoice_Archive_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varCustomerInvoiceID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varCustomerID,
                 int varReferenceCustomerID,
                int varPayTermID,
                int varGroupTCDID,
                int varEmergencyGroupTCDID,
                byte varCurrencyID,
                DateTime varDueDate,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate,
                byte varFormID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.Invoice_Archive_Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varCustomerInvoiceID, varReferenceID, varNumberingsystemDetailID, varTransactionnumber, varTransactiondate, varReferenceEntryNo, varEntryDate, varCustomerID, varReferenceCustomerID, varPayTermID, varGroupTCDID, varEmergencyGroupTCDID, varCurrencyID, varDueDate, varRemark, out returnDataSet, out returnDataAdapter, varStartDate, varEndDate, varFormID);
        }
        //--

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TCustomerInvoice_QuickSearch
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varReferenceID,
                string varTransactionnumber,
                int varPartyID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate,
                int varLoginReferenceID,
                int varSituationID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.Quick_Search(varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varTransactionnumber, varPartyID, out returnDataSet, out returnDataAdapter, varStartDate, varEndDate, varLoginReferenceID, varSituationID);
        }

        [WebMethod]
        public DataSet PP_TCustomerInvoice_OtherInfo_Search
            (
                int varCustomerInvoiceID,
                int varReferenceID,
                int varCustomerBranchID,
                int varSSCID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.PP_TCustomerInvoice_OtherInfo_Search(varCustomerInvoiceID, varReferenceID, varCustomerBranchID, varSSCID);

        }

        [WebMethod]
        public string PP_TCustomerInvoice_OtherInfo_Insert
            (
                int varInfoID,
                int varSSCID,
                int varCustomerInvoiceID,
                int varReferenceID,
                int varOriginCountryID,
                int varDestinationCountryID,
                string varDeliveryTerms,
                string varPaymentTerms,
                string varPortOfLoading,
                string varPortOfDischarge,
                string varMarksAndNos,
                string varLotNo,
                string varNetWeight,
                string varGrossWeight,
                string varExpiryDate,
                string varFinalDestination,
                string varTotalPkgs,
                string varIntWaybillNo,
                string varUOM,
                string varConsigneeName,
                string varConsigneeAddress,
                string varConsigneeContactNo,
                string varNotifyPartyName,
                string varNotifyPartyAddress,
                string varNotifyPartyContactNo,
                string varBeneficiaryBankName,
                string varBeneficiaryName,
                string varBeneficiaryAccountNo,
                string varBeneficiarySwiftCode,
                string varBankAddress,
                string varIntermediaryBankName,
                string varSwiftCode,
                int varCreatedbyID,
                int varModifyByID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.PP_TCustomerInvoice_OtherInfo_Insert(varInfoID, varSSCID, varCustomerInvoiceID,
                 varReferenceID, varOriginCountryID, varDestinationCountryID, varDeliveryTerms, varPaymentTerms,varPortOfLoading, varPortOfDischarge, varMarksAndNos,
                 varLotNo, varNetWeight, varGrossWeight, varExpiryDate, varFinalDestination, varTotalPkgs, varIntWaybillNo, varUOM, varConsigneeName, varConsigneeAddress,
                 varConsigneeContactNo, varNotifyPartyName, varNotifyPartyAddress, varNotifyPartyContactNo, varBeneficiaryBankName,varBeneficiaryName,
                 varBeneficiaryAccountNo, varBeneficiarySwiftCode, varBankAddress, varIntermediaryBankName, varSwiftCode, varCreatedbyID, varModifyByID);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MCustomer_OpeningBalanceDocument
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                short varLoginUserid,
                int varReferenceID,
                string varTransactionnumber,
                int varPartyID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate,
                int varLoginReferenceID,
                int varSituationID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.OpeningBalanceDocument_Quick_Search(varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varTransactionnumber, varPartyID, out returnDataSet, out returnDataAdapter, varStartDate, varEndDate, varLoginReferenceID, varSituationID);
        }

        [WebMethod]
        public DataSet PP_TCustomerInvoice_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varCustomerInvoiceDetailID,
                int varReferenceID,
                int varCustomerInvoiceID,
                bool varGetDetail,
                DateTime varJobEntryUpToDate,
                int varCustomerID,
                int varReferenceCustomerID,
                int varCustomerOfficeID,
                int varJobEntryID,
                int varJobEntryReferenceID,
                string varTracking,
                byte varCurrencyID,
                bool varIncludeJobOfSisterConcern,
                DateTime varTransactionDate,
                int varLoginCompanyID,
                bool var3ShapeID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.Search_Detail_Information((short)varSoftwareSubcomponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varCustomerInvoiceDetailID,
            varReferenceID, varCustomerInvoiceID, varGetDetail, varJobEntryUpToDate, varCustomerID, varReferenceCustomerID, varCustomerOfficeID,
            varJobEntryID, varJobEntryReferenceID, varTracking, varCurrencyID, varIncludeJobOfSisterConcern, varTransactionDate, varLoginCompanyID,
            var3ShapeID);
            return Sql_MyDataSet;
        }
        //-----
        [WebMethod]
        public DataSet PP_TCustomerInvoice_Search_Detail_Archive_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varCustomerInvoiceDetailID,
                int varReferenceID,
                int varCustomerInvoiceID,
                bool varGetDetail,
                DateTime varJobEntryUpToDate,
                int varCustomerID,
                int varReferenceCustomerID,
                int varCustomerOfficeID,
                int varJobEntryID,
                int varJobEntryReferenceID,
                string varTracking,
                byte varCurrencyID,
                bool varIncludeJobOfSisterConcern,
                DateTime varTransactionDate,
                int varLoginCompanyID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.Search_Detail_Archive_Information((short)varSoftwareSubcomponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varCustomerInvoiceDetailID,
            varReferenceID, varCustomerInvoiceID, varGetDetail, varJobEntryUpToDate, varCustomerID, varReferenceCustomerID, varCustomerOfficeID,
            varJobEntryID, varJobEntryReferenceID, varTracking, varCurrencyID, varIncludeJobOfSisterConcern, varTransactionDate, varLoginCompanyID);
            return Sql_MyDataSet;
        }
        //-----

        [WebMethod]
        public int Save_CallHistoryForPayment
(
        int varCustomerID,
        string varTransactionNo,
        int varCreatedByID,
        DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.Save_CallHistoryForPayment
                (varCustomerID, varTransactionNo, varCreatedByID, SQL_MyDataSet_Detail_Information);
        }
        [WebMethod]
        public DataSet Search_CallHistoryForPayment
(
        int varCallID,
        int varCustomerID,
        string varTransactionNo
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.Search_CallHistoryForPayment
                (varCallID, varCustomerID, varTransactionNo);
        }

        #endregion

        #region PP_TCustomerInvoice_ClientService
        [WebMethod]
        public int PP_TCustomerInvoice_ClientService_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingsystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varCustomerID,
                int varCustomerBranchID,
                byte varDeliveryModeID,
                int varCourierID,
                string varTrackingNo,
                int varDeliveryBoyEmployeeID,
                int varPayTermID,
                int varGroupTCDID,
                int varEmergencyGroupTCDID,
                byte varCurrencyID,
                decimal varExchangeRate,
                DateTime varDueDate,
             decimal varBaseAmount,
                decimal varTCDAmount,
                decimal varNetAmount,
                string varRemark,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet Common_TCD_Detail_DataSet,
                out string varCustomerInvoiceTransactionNumber,
                out int varCustomerInvoiceID,
                out int varCustomerInvoiceReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice_ClientService();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice_ClientService.Insert((short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginReferenceID, varLoginLanguageID, varNumberingsystemDetailID, varTransactionnumber, varTransactiondate, varReferenceEntryNo, varEntryDate, varCustomerID, varCustomerBranchID, varDeliveryModeID, varCourierID, varTrackingNo, varDeliveryBoyEmployeeID, varPayTermID, varGroupTCDID, varEmergencyGroupTCDID, varCurrencyID, varExchangeRate, varDueDate, varBaseAmount, varTCDAmount, varNetAmount, varRemark, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, Common_TCD_Detail_DataSet, out varCustomerInvoiceTransactionNumber, out varCustomerInvoiceID, out varCustomerInvoiceReferenceID);
        }

        [WebMethod]
        public int PP_TCustomerInvoice_ClientService_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCustomerServiceInvoiceID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varCustomerBranchID,
                byte varDeliveryModeID,
                int varCourierID,
                string varTrackingNo,
                int varDeliveryBoyEmployeeID,
                int varPayTermID,
                int varOldGroupTCDID,
                int varGroupTCDID,
                int varEmergencyGroupTCDID,
                byte varCurrencyID,
                decimal varExchangeRate,
                DateTime varDueDate,
             decimal varBaseAmount,
                decimal varTCDAmount,

                decimal varNetAmount,
                string varRemark,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet Common_TCD_Detail_DataSet)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice_ClientService();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice_ClientService.Update((short)varSoftwareSubComponentID, varCustomerServiceInvoiceID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNo, varEntryDate, varCustomerBranchID, varDeliveryModeID, varCourierID, varTrackingNo, varDeliveryBoyEmployeeID, varPayTermID, varOldGroupTCDID, varGroupTCDID, varEmergencyGroupTCDID, varCurrencyID, varExchangeRate, varDueDate, varBaseAmount, varTCDAmount, varNetAmount, varRemark, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, Common_TCD_Detail_DataSet);
        }

        [WebMethod]
        public int PP_TCustomerInvoice_ClientService_Delete
            (
                int varCustomerServiceInvoiceID,
                int varReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice_ClientService();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice_ClientService.Delete(varCustomerServiceInvoiceID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TCustomerInvoice_ClientService_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varCustomerServiceInvoiceID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varCustomerID,
                int varPayTermID,
                int varGroupTCDID,
                byte varCurrencyID,
                DateTime varDueDate,
                byte varDeliveryModeID,
                int varCourierID,
                string varTrackingNo,
                int varDeliveryBoyEmployeeID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice_ClientService();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice_ClientService.Search((short)varSoftwareSubcomponentID,
                varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varCustomerServiceInvoiceID, varReferenceID, varNumberingsystemDetailID, varTransactionnumber, varTransactiondate, varReferenceEntryNo, varEntryDate, varCustomerID, varPayTermID, varGroupTCDID, varCurrencyID, varDueDate, varDeliveryModeID, varCourierID, varTrackingNo, varDeliveryBoyEmployeeID, varRemark, out returnDataSet, out returnDataAdapter, varStartDate, varEndDate);
        }

        [WebMethod]
        public DataSet PP_TCustomerInvoice_ClientService_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
             byte varOrganizationLanguageID,
             byte varLoginLanguageid,
             byte varLoginRoleTypeID,
             int varLoginOrganizationUnitID,
             int varLoginUserid,
             int varCustomerServiceInvoiceDetailID,
             int varReferenceID,
             int varCustomerServiceInvoiceID,
             byte varCurrencyID,
             bool varGetDetail,
             DateTime varJobEntryUpToDate,
             int varJobEntryID,
             int varJobEntryReferenceID,
             int varCustomerID,
             int varBranchID,
             string varTrackingNo,
             bool varIncludeJobOfSisterConcern)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice_ClientService();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice_ClientService.Search_Detail_Information((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varCustomerServiceInvoiceDetailID, varReferenceID, varCustomerServiceInvoiceID, varCurrencyID, varGetDetail, varJobEntryUpToDate, varJobEntryID, varJobEntryReferenceID, varCustomerID, varBranchID, varTrackingNo, varIncludeJobOfSisterConcern);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_TCustomerInvoice_ClientService_Search_Tracking_Information
            (
            DateTime varTransactionDate,
             int varCustomerID,
             int varBranchID,
             string varTrackingNo,
             DateTime varStartDate,
             DateTime varEndDate
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice_ClientService();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice_ClientService.Search_Tracking_Information(varTransactionDate, varCustomerID, varBranchID, varTrackingNo, varStartDate, varEndDate);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int PP_TCustomerInvoice_ClientService_Insert_TrackingInfo
            (
           DateTime varTransactionDate,
             int varCustomerID,
             int varBranchID,
             string varTrackingNo,
            int varCreatedbyID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice_ClientService();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice_ClientService.Insert_TrackingInfo(varTransactionDate, varCustomerID, varBranchID, varTrackingNo, varCreatedbyID);

        }

        #endregion

        #region PP_TMaterial_OpeningInformation
        [WebMethod]
        public int PP_TMaterial_OpeningInformation_Save
           (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginRoleTypeID,
            int varLoginReferenceID,
            byte varLoginLanguageID,
            int varCreatedByID,
            int varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information

              )
        {
            int returnVal;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TMaterial_OpeningInformation();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_TMaterial_OpeningInformation.Save_Detail_Information((short)varSoftwareSubComponentID, varLoginRoleTypeID,
             varLoginReferenceID, varLoginLanguageID, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
            return returnVal;

        }

        [WebMethod]
        public DataSet PP_TMaterial_OpeningInformation_Search_Detail_Information
                (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                  byte varOrganizationLanguageID,
                  byte varLoginLanguageId,
                  int varLoginOrganizationUnitID,
                  int varLoginUserid,
                  int varReferenceID,
                  byte varMaterialTypeID,
                  int varMaterialID,
                  int varCustomerID,
                  bool varOnlyNonZeroQuantity
                )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TMaterial_OpeningInformation();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TMaterial_OpeningInformation.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID,
           varLoginLanguageId, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varMaterialTypeID, varMaterialID, varCustomerID, varOnlyNonZeroQuantity);
            return Sql_MyDataSet;
        }
        #endregion

        #region PP_MSupplier

        [WebMethod]
        public int PP_MSupplier_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varSupplierAccountGroupID,
                string varLegacyCode,
                string varCode,
                string varDescription,
                byte varNatureofBusinessID,
                int varParentSupplierID,
                bool varIsGroupSupplier,
                int varCompanyID,
                byte varCurrencyID,
                byte varSupplierLanguageID,
                string varParticulars,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                //DataSet SQL_MyDataSet_Address_Information,
                out string varSupplierCode,
                out int varSupplierID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varSupplierAccountGroupID, varLegacyCode,
                    varCode, varDescription, varNatureofBusinessID, varParentSupplierID, varIsGroupSupplier, varCompanyID, varCurrencyID, varSupplierLanguageID, varParticulars, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, out varSupplierCode, out varSupplierID);

        }

        [WebMethod]
        public int PP_MSupplier_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varSupplierID,
                int varSupplierAccountGroupID,
                string varLegacyCode,
                string varCode,
                string varDescription,
                byte varNatureofBusinessID,
                int varParentSupplierID,
                bool varIsGroupSupplier,
                int varCompanyID,
                byte varCurrencyID,
                byte varSupplierLanguageID,
                string varParticulars,
                int varModifyByID,
                bool varAutomaticNumberingSystem
            //DataSet SQL_MyDataSet_Address_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier.Update((short)varSoftwareSubComponentID, varLoginLanguageID, varSupplierID, varSupplierAccountGroupID, varLegacyCode, varCode, varDescription, varNatureofBusinessID, varParentSupplierID, varIsGroupSupplier, varCompanyID, varCurrencyID, varSupplierLanguageID, varParticulars, varModifyByID, varAutomaticNumberingSystem);

        }

        [WebMethod]
        public int PP_MSupplier_Delete
            (int varSupplierID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier.Delete(varSupplierID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MSupplier_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            int varSupplierID,
            int varSupplierAccountGroupID,
            string varLegacyCode,
            string varCode,
            string varDescription,
            byte varNatureofBusinessID,
            int varParentSupplierID,
            int varCompanyID,
            byte varCurrencyID,
            byte varSupplierLanguageID,
            string varParticulars,
            bool varForQuickSearch,
            int varExcludeSupplierID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varSupplierID, varSupplierAccountGroupID, varLegacyCode, varCode, varDescription, varNatureofBusinessID, varParentSupplierID, varCompanyID, varCurrencyID, varSupplierLanguageID, varParticulars, varForQuickSearch, varExcludeSupplierID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_GroupSupplier_Exists_ForCompany(int varCompanyID,
                                                          int varExcludeModuleID
                                                          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier.Check_GroupSupplier_Exists_ForCompany(varCompanyID, varExcludeModuleID);
        }


        [WebMethod]
        public DataSet PP_MSupplier_QuickSearch
        (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginCompanyID,
                int varLoginOrganizationUnitID,
                int varLoginUserID,
                string varCodeDescription,
                bool varIsGroupSupplier,
                bool varShowAll,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier.QuickSearch(
                 (short)varSoftwareSubComponentID,
                 varOrganizationLanguageID,
                 varLoginLanguageid,
                 varLoginCompanyID,
                 varLoginOrganizationUnitID,
                 varLoginUserID,
                 varCodeDescription,
                 varIsGroupSupplier,
                 varShowAll,
                 out returnDataAdapter);
            return Sql_MyDataSet;
        }




        #endregion

        #region PP_MEmployee_FAMI_SPDate

        [WebMethod]
        public int PP_MEmployee_FAMI_SPDate_save
         (
            short varSoftwareSubComponentID,
            int varEmployeeID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information

         )
        {
            int returnVal; ;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_FAMI_SPDate();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_FAMI_SPDate.Insert(Session, varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_Detail_Information);
            return returnVal;

        }

        [WebMethod]
        public DataSet PP_MEmployee_FAMI_SPDate_search
         (
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varFamilyDetailID,
            int varSpecialDateID,
            int varEmployeeID
         )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_FAMI_SPDate();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_FAMI_SPDate.Search(varOrganizationLanguageID, varLoginLanguageid, varFamilyDetailID, varSpecialDateID, varEmployeeID);
            return Sql_MyDataSet;

        }

        [WebMethod]
        public int PP_MEmployee_FAMI_SPDate_Delete
        (int varEmployeeID
        )
        {
            int returnVal;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_FAMI_SPDate();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_FAMI_SPDate.Delete(varEmployeeID);
            return returnVal;
        }

        #endregion

        #region PP_MEmployee_ID_Lang

        [WebMethod]
        public int PP_MEmployee_ID_Lang_Save
         (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varEmployeeID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information
         )
        {
            int returnVal; ;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_ID_Lang();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_ID_Lang.Save((short)varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        [WebMethod]
        public int PP_MEmployee_ID_Lang_Delete
            (
                int varEmployeeID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_ID_Lang();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_ID_Lang.Delete(varEmployeeID);
        }

        [WebMethod]
        public DataSet PP_MEmployee_ID_Lang_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varEmployeeID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_ID_Lang();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_ID_Lang.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varEmployeeID);

            return Sql_MyDataSet;
        }


        #endregion

        #region PP_MEmployee_Qual_Exp_Training

        [WebMethod]
        public int PP_MEmployee_Qual_Exp_Training_save
         (
            short varSoftwareSubComponentID,
            int varEmployeeID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_DetailInformation
         )
        {
            int returnVal; ;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_Qual_Exp_Training();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_Qual_Exp_Training.Save(varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_DetailInformation);
            return returnVal;

        }

        [WebMethod]
        public DataSet PP_MEmployee_Qual_Exp_Training_search
         (
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varQualificationID,
            int varWorkExperienceID,
            int varTrainingDetailID,
            int varEmployeeID
         )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_Qual_Exp_Training();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_Qual_Exp_Training.Search(varOrganizationLanguageID, varLoginLanguageid, varQualificationID, varWorkExperienceID, varTrainingDetailID, varEmployeeID);
            return Sql_MyDataSet;

        }

        [WebMethod]
        public int PP_MEmployee_Qual_Exp_Training_Delete
            (
                int varEmployeeID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_Qual_Exp_Training();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_Qual_Exp_Training.Delete(varEmployeeID);
        }
        #endregion

        #region PP_MCustomer_PortalInformation

        [WebMethod]
        public int PP_MCustomer_PortalInformation_Insert
            (
                short varSoftwareSubComponentID,
                int varCustomerID,
                int varCreatedbyID,
                DataSet SQL_MyDataSet_DetailInformation,
                DataSet SQL_MyDataSet_CustomerBranch_Detail_Information,
                DataSet SQL_MyDataSet_CustomerBranchDoctor_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_PortalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_PortalInformation.Save(Session, (short)varSoftwareSubComponentID, varCustomerID, varCreatedbyID, SQL_MyDataSet_DetailInformation, SQL_MyDataSet_CustomerBranch_Detail_Information, SQL_MyDataSet_CustomerBranchDoctor_Detail_Information);
        }

        [WebMethod]
        public DataSet PP_MCustomer_PortalInformation_Search
            (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varCustomerPortalID,
                int varCustomerID
                )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_PortalInformation();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_PortalInformation.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varCustomerPortalID, varCustomerID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int PP_MCustomer_PortalInformation_Delete
            (int varCustomerID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_PortalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_PortalInformation.Delete(varCustomerID);
        }

        //Neha
        [WebMethod]
        public bool PP_MCustomer_PortalInformation_Check_UserNameExist
            (string varUserName,
            int CustomerPortalID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_PortalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_PortalInformation.Check_UserNameExist(varUserName, CustomerPortalID);

        }

        #endregion

        #region PP_MSupplier_PortalInformation

        [WebMethod]
        public int PP_MSupplier_PortalInformation_Insert
            (
                short varSoftwareSubComponentID,
                int varSupplierID,
                int varCreatedbyID,
                DataSet SQL_MyDataSet_DetailInformation
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier_PortalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier_PortalInformation.Save((short)varSoftwareSubComponentID, varSupplierID, varCreatedbyID, SQL_MyDataSet_DetailInformation);
        }

        [WebMethod]
        public DataSet PP_MSupplier_PortalInformation_Search
            (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varSupplierPortalID,
                int varSupplierID
                )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier_PortalInformation();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier_PortalInformation.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varSupplierPortalID, varSupplierID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int PP_MSupplier_PortalInformation_Delete
            (int varSupplierID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier_PortalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier_PortalInformation.Delete(varSupplierID);
        }

        #endregion

        #region PP_MScanDocumentSetting

        [WebMethod]
        public int PP_MScanDocumentSetting_Insert
            (
                short varSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varClassManagementID,
                short varApplicableToSoftwareSubComponentID,
                string varPath,
                int varCreatedbyID,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MScanDocumentSetting();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MScanDocumentSetting.Insert((short)varSoftwareSubComponentID, varOrganizationUnitID,
                varClassManagementID, varApplicableToSoftwareSubComponentID, varPath, varCreatedbyID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_MScanDocumentSetting_Update
            (short varSoftwareSubComponentID,
                int varScanDocumentSettingID,
                string varPath,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MScanDocumentSetting();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MScanDocumentSetting.Update((short)varSoftwareSubComponentID, varScanDocumentSettingID, varPath, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_MScanDocumentSetting_Delete
            (int varScanDocumentSettingID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MScanDocumentSetting();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MScanDocumentSetting.Delete(varScanDocumentSettingID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MScanDocumentSetting_Search
            (
                short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varScanDocumentSettingID,
                int varOrganizationUnitID,
                int varClassManagementID,
                short varApplicableToSoftwareSubComponentID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MScanDocumentSetting();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MScanDocumentSetting.Search((short)varSoftwareSubcomponentID,
            varOrganizationLanguageID, varLoginLanguageid, varScanDocumentSettingID, varOrganizationUnitID, varClassManagementID, varApplicableToSoftwareSubComponentID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet PP_MScanDocumentSetting_Search_Detail_Information
            (
              short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varScanDocumentSettingDetailID,
                int varScanDocumentSettingID,
                byte varInfoTypeID,
                int varClassManagementID,
                int varApplicableToSoftwareSubComponentID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MScanDocumentSetting();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MScanDocumentSetting.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varScanDocumentSettingDetailID, varScanDocumentSettingID, varInfoTypeID, varClassManagementID, varApplicableToSoftwareSubComponentID);
            return Sql_MyDataSet;
        }

        #endregion

        #region PP_MSearchScanDocumentDetail

        [WebMethod]
        public DataSet PP_MSearchScanDocumentDetail_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varDocumentTemplateID,
                DateTime varFromDate,
                DateTime varToDate,
                bool varGetDetail,
                DataSet XML_PP_MSearchScanDocumentDetail
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSearchScanDocumentDetail();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MSearchScanDocumentDetail.Search_Detail_Information(varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varDocumentTemplateID, varFromDate, varToDate, varGetDetail, XML_PP_MSearchScanDocumentDetail);
            return Sql_MyDataSet;
        }



        [WebMethod]
        public byte[] PP_MSearchScanDocumentDetail_Get_Image
            (
                int varScanClassDetailInformationID,
                    short varSoftwaresubcomponentID,
                    string varDBCode
            )
        {
            byte[] retImage;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSearchScanDocumentDetail();
            retImage = BL_ProductionPlanning.ProductionPlanning.ClsPP_MSearchScanDocumentDetail.Get_Image(varScanClassDetailInformationID, varSoftwaresubcomponentID, varDBCode);
            return retImage;
        }

        [WebMethod]
        public byte[] PP_TexploreJobs_Get_RX_Image
            (
                int varModuleID,
                int varModuleReferenceID,
                short varSoftwaresubcomponentID,
                string varDBCode
            )
        {
            byte[] retImage;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSearchScanDocumentDetail();
            retImage = BL_ProductionPlanning.ProductionPlanning.ClsPP_MSearchScanDocumentDetail.Get_RX_Image(varModuleID, varModuleReferenceID, varSoftwaresubcomponentID, varDBCode);
            return retImage;
        }





        #endregion

        #region PP_TCustomerReferenceMapping

        [WebMethod]
        public int PP_TCustomerReferenceMapping_Insert
            (
                short varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                DateTime varEntryDate,
                string varIncomingAWBNo,
                int varCourierID,
                short varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                out int varCustomerReferenceMappingID,
                out int varCustomerReferenceMappingReferenceID

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerReferenceMapping();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerReferenceMapping.Insert((short)varSoftwareSubComponentID,
                varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginReferenceID, varEntryDate, varIncomingAWBNo, varCourierID, varCreatedByID, SQL_MyDataSet_Detail_Information, out varCustomerReferenceMappingID, out varCustomerReferenceMappingReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TCustomerReferenceMapping_Search
            (short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLanguageID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserID,
                int varCustomerReferenceMappingID,
                byte varReferenceID,
                DateTime varEntryDate,
                string varIncomingAWBNo,
                int varCourierID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerReferenceMapping();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerReferenceMapping.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLanguageID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, varCustomerReferenceMappingID, varReferenceID, varEntryDate, varIncomingAWBNo, varCourierID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public DataSet PP_TCustomerReferenceMapping_Search_Detail_Information
            (
                     short varSoftwareSubComponentID,
                     byte varOrganizationLanguageID,
                     byte varLoginLanguageid,
                     int varLoginUserid,
                     int varCustomerReferenceMappingID,
                     int varLoginReferenceID,
                     int varCustomerID,
                     DateTime varFromInvoiceDate,
                     DateTime varToInvoiceDate,
                     bool varGetDetail

            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerReferenceMapping();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerReferenceMapping.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserid, varCustomerReferenceMappingID, varLoginReferenceID, varCustomerID, varFromInvoiceDate, varToInvoiceDate, varGetDetail);

            return Sql_MyDataSet;
        }
        #endregion

        #region PP_MCourier

        [WebMethod]
        public int PP_MCourier_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                string varTrackingURLPrefix,
                string varTrackingURLSuFix,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                 bool varIsDefault,
                out string varCourierCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCourier();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCourier.Insert((short)varSoftwareSubComponentID, varLoginLanguageID,
            varCode, varDescription, varTrackingURLPrefix, varTrackingURLSuFix, varCreatedbyID, varModifyByID,
            varAutomaticNumberingSystem, varIsDefault, out varCourierCode);
        }

        [WebMethod]
        public int PP_MCourier_Update
            (int varCourierID,
                string varCode,
                string varDescription,
                string varTrackingURLPrefix,
                string varTrackingURLSuFix,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                 bool varIsDefault)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCourier();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCourier.Update(varCourierID, varCode, varDescription,
            varTrackingURLPrefix, varTrackingURLSuFix, varModifyByID, varAutomaticNumberingSystem, varIsDefault);
        }

        [WebMethod]
        public int PP_MCourier_Delete
            (int varCourierID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCourier();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCourier.Delete(varCourierID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCourier_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varCourierID,
                string varCode,
                string varDescription,
                string varTrackingURLPrefix,
                string varTrackingURLSuFix,
                bool varIsDefault,
                bool varShowAll,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCourier();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCourier.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID,
            varLoginLanguageid, varCourierID, varCode, varDescription, varTrackingURLPrefix, varTrackingURLSuFix, varIsDefault, varShowAll, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool PP_MCourier_Check_For_Default_Exists
            (int varCourierID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCourier();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCourier.Check_For_Default_Exists(varCourierID);
        }


        #endregion

        #region PP_TJobDelivery

        [WebMethod]
        public int PP_TJobDelivery_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varJobDeliveryTypeID,
                //byte varJobDeliveryModeID,
                int varGroupCustomerID,
                //decimal varTotalWeight,
                //int varCourierID,
                //string varOutgoingCourierAWBNo,
                string varRemark,
                short varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                BL_Common.Common.Enum_SoftwareSubComponent varModuleSSCID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Impression_Information,
                out string varJobDeliveryTransactionNumber,
                out int varJobDeliveryID,
                out int varJobDeliveryReferenceID,
                int varThirdPartyCustomerID,
                int varGroupTCDID,
                decimal varBaseAmount,
                decimal varTCDAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
                int varCurrency,
                decimal varExchangeRate,
                int varEmployeeID
            )
        {

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.Insert((short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginReferenceID, varLoginLanguageID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varJobDeliveryTypeID, varGroupCustomerID, varRemark, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, Convert.ToInt16(varModuleSSCID), SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Impression_Information, out varJobDeliveryTransactionNumber, out varJobDeliveryID, out varJobDeliveryReferenceID, Session, varThirdPartyCustomerID,
            varGroupTCDID, varBaseAmount, varTCDAmount, varDiscountAmount, varNetAmount, varCurrency, varExchangeRate, varEmployeeID);//Session Parameter added by Vikash
        }

        [WebMethod]
        public int PP_TJobDispatch_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varJobDeliveryTypeID,
                int varGroupCustomerID,
                string varRemark,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                BL_Common.Common.Enum_SoftwareSubComponent varModuleSSCID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Impression_Information,
                out string varJobDeliveryTransactionNumber,
                out int varJobDeliveryID,
                out int varJobDeliveryReferenceID,
                int varThirdPartyCustomerID
            )
        {

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDispatch();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDispatch.Insert((short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginReferenceID, varLoginLanguageID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varJobDeliveryTypeID, varGroupCustomerID, varRemark, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, Convert.ToInt16(varModuleSSCID), SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Impression_Information, out varJobDeliveryTransactionNumber, out varJobDeliveryID, out varJobDeliveryReferenceID, Session, varThirdPartyCustomerID);//Session Parameter added by Vikash
        }

        [WebMethod]
        public int PP_TJobDelivery_Bulk_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
             int varLoginOrganizationUnitID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCreatedbyID,
                int varModifyByID,

                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varJobDeliveryTransactionNumber,
                out int varJobDeliveryID,
                out int varJobDeliveryReferenceID,
                out DataSet dtOut
            )
        {

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.Insert_Bulk((short)varSoftwareSubComponentID, varLoginOrganizationUnitID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varJobDeliveryTransactionNumber, out varJobDeliveryID, out varJobDeliveryReferenceID, Session, out dtOut);//Session Parameter added by Vikash
        }
        [WebMethod]
        public int PP_TJobDelivery_ClientService_Insert_Bulk
           (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varLoginOrganizationUnitID,
               int varNumberingsystemDetailID,
               string varTransactionNumber,
               DateTime varTransactionDate,
               string varReferenceEntryNumber,
               DateTime varEntryDate,
               int varCreatedbyID,
               int varModifyByID,
               bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information,
               out string varJobDeliveryTransactionNumber,
               out int varJobDeliveryID,
               out int varJobDeliveryReferenceID,
               out DataSet dtOut
           )
        {

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.ClientService_Insert_Bulk((short)varSoftwareSubComponentID, varLoginOrganizationUnitID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varJobDeliveryTransactionNumber, out varJobDeliveryID, out varJobDeliveryReferenceID, Session, out dtOut);//Session Parameter added by Vikash
        }

        [WebMethod]
        public int PP_TCaseEntry_Com_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
             int varLoginOrganizationUnitID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varJobDeliveryTransactionNumber,
                out int varJobDeliveryID,
                out int varJobDeliveryReferenceID,
                out DataSet dtOut
            )
        {

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCaseEntry_Com();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCaseEntry_Com.Insert_Bulk((short)varSoftwareSubComponentID, varLoginOrganizationUnitID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varJobDeliveryTransactionNumber, out varJobDeliveryID, out varJobDeliveryReferenceID, Session, out dtOut);//Session Parameter added by Vikash
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TCaseEntry_Com_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varJobDeliveryID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varJobDeliveryTypeID,
                int varCustomerID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCaseEntry_Com();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCaseEntry_Com.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDeliveryID, varReferenceID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varJobDeliveryTypeID, varCustomerID, varRemark, out returnDataSet, out returnDataAdapter, varStartDate, varEndDate);
        }

        [WebMethod]
        public int PP_TJobDispatch_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
             int varLoginOrganizationUnitID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varJobDeliveryTransactionNumber,
                out int varJobDeliveryID,
                out int varJobDeliveryReferenceID,
                out DataSet dtOut
            )
        {

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDispatch();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDispatch.Insert_Bulk((short)varSoftwareSubComponentID, varLoginOrganizationUnitID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varJobDeliveryTransactionNumber, out varJobDeliveryID, out varJobDeliveryReferenceID, Session, out dtOut);//Session Parameter added by Vikash
        }


        [WebMethod]
        public int PP_TJobDelivery_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                byte varLoginLanguageID,

                int varJobDeliveryID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varJobDeliveryTypeID,
                //byte varJobDeliveryModeID,
                int varGroupCustomerID,
                //decimal varTotalWeight,
                //int varCourierID,
                //string varOutgoingCourierAWBNo,
                string varRemark,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                BL_Common.Common.Enum_SoftwareSubComponent varModuleSSCID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Impression_Information,
                int varThirdPartyCustomerID,
                int varGroupTCDID,
                decimal varBaseAmount,
                decimal varTCDAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
                int varCurrency,
                decimal varExchangeRate,
                int varEmployeeID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.Update((short)varSoftwareSubcomponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginLanguageID, varJobDeliveryID, varReferenceID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varJobDeliveryTypeID, varGroupCustomerID, varRemark, varModifyByID, varAutomaticNumberingSystem, (short)varModuleSSCID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Impression_Information, Session, varThirdPartyCustomerID, varGroupTCDID, varBaseAmount, varTCDAmount, varDiscountAmount, varNetAmount, varCurrency, varExchangeRate, varEmployeeID);//Session Parameter added by Vikash

        }

        [WebMethod]
        public int PP_TJobDispatch_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                byte varLoginLanguageID,

                int varJobDeliveryID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varJobDeliveryTypeID,
                int varGroupCustomerID,
                string varRemark,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                BL_Common.Common.Enum_SoftwareSubComponent varModuleSSCID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Impression_Information,
                int varThirdPartyCustomerID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDispatch();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDispatch.Update((short)varSoftwareSubcomponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginLanguageID, varJobDeliveryID, varReferenceID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varJobDeliveryTypeID, varGroupCustomerID, varRemark, varModifyByID, varAutomaticNumberingSystem, (short)varModuleSSCID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Impression_Information, Session, varThirdPartyCustomerID);//Session Parameter added by Vikash

        }

        [WebMethod]
        public int pp_ArticulatorIR_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varCreateBy,
                int varModify,
                byte varLoginLanguageID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Impression_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Articulator();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Articulator.Save_Detail_Information((short)varSoftwareSubcomponentID, varCreateBy, varModify, varLoginLanguageID, SQL_MyDataSet_Detail_Information, Session);

        }

        [WebMethod]
        public int pp_ArticulatorIR_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varCreatedByID,
                int varModifyByID,
                byte varLoginLanguageID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Impression_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Articulator();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Articulator.Save_Detail_Information((short)varSoftwareSubcomponentID, varCreatedByID, varModifyByID, varLoginLanguageID, SQL_MyDataSet_Detail_Information, Session);

        }

        [WebMethod]
        public int PP_TJobDelivery_Delete
            (
                 int varJobDeliveryID,
                int varReferenceID,
                string varTranactionNumber,
                 int varLoginUserID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.Delete(varJobDeliveryID, varReferenceID, varTranactionNumber, varLoginUserID);
        }

        [WebMethod]
        public int PP_TJobDispatch_Delete
            (
                 int varJobDeliveryID,
                int varReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDispatch();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDispatch.Delete(varJobDeliveryID, varReferenceID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TJobDelivery_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varJobDeliveryID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varJobDeliveryTypeID,
                int varCustomerID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate,
                int varEmployeeID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDeliveryID, varReferenceID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varJobDeliveryTypeID, varCustomerID, varRemark, out returnDataSet, out returnDataAdapter, varStartDate, varEndDate, varEmployeeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TJobDispatch_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varJobDeliveryID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varJobDeliveryTypeID,
                int varCustomerID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDispatch();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDispatch.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDeliveryID, varReferenceID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varJobDeliveryTypeID, varCustomerID, varRemark, out returnDataSet, out returnDataAdapter, varStartDate, varEndDate);
        }


        [WebMethod]
        public int PP_MImplantCase_Insert
        (
        string varCode,
        string varDescription,
        DataSet SQL_MyDataSet_LanguageSetting_Information,
        out string varItemGroupCode,
        out int varItemGroupID,
        DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.InsertImplantCase(Session, varCode, varDescription, SQL_MyDataSet_LanguageSetting_Information, out varItemGroupCode, out varItemGroupID, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public int PP_MImplantCase_Update
            (
               int varCostCenterID,
                string varCode,
                string varDescription,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                 DataSet SQL_MyDataSet_Detail_Information,
                 bool varIsDeactivate)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.UpdateImplantCase(Session, varCostCenterID, varCode, varDescription, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information, varIsDeactivate);
        }


        [WebMethod]
        public int PP_MImplantCase_Delete
    (
       int varCostCenterID
        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.DeleteImplantCase(varCostCenterID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MImplantCase_Search
            (
                string varCode,
                string varDescription,
                bool varShowAll,
                 bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.SearchImplantCase(Session, varCode, varDescription, varShowAll, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public DataSet Search_Detail_InformationImplant(
             int varhdfImplantCaseID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.Search_Detail_InformationImplant(varhdfImplantCaseID);
        }

        [WebMethod]
        public bool Check_PP_TJobEntry_ImplantEntry
            (int varImplantCompanyID,
             int varImplantCompanyDetailID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.Check_PP_TJobEntry_ImplantEntry(varImplantCompanyID, varImplantCompanyDetailID);
        }

        [WebMethod]
        public DataSet PP_TJobDelivery_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varJobDeliveryDetailID,
                int varReferenceID,
                int varJobDeliveryID,
                int varCustomerID,
                bool varIsGroupCustomer,
                bool varShowAll,
                DateTime varFromDate,
                DateTime varTodate,
                byte varJobDeliveryModeID,
                int varCourierID,
                int varDeliveryBoyEmployeeID,
                string varOutgoingCourierAWBNo,
                bool varGetDetail
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDeliveryDetailID, varReferenceID, varJobDeliveryID, varCustomerID, varIsGroupCustomer, varShowAll, varFromDate, varTodate, varJobDeliveryModeID, varCourierID, varDeliveryBoyEmployeeID, varOutgoingCourierAWBNo, varGetDetail);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_TJobDispatch_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varJobDeliveryDetailID,
                int varReferenceID,
                int varJobDeliveryID,
                int varCustomerID,
                bool varIsGroupCustomer,
                bool varShowAll,
                DateTime varFromDate,
                DateTime varTodate,
                byte varJobDeliveryModeID,
                int varCourierID,
                int varDeliveryBoyEmployeeID,
                string varOutgoingCourierAWBNo,
                bool varGetDetail
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDispatch();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDispatch.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDeliveryDetailID, varReferenceID, varJobDeliveryID, varCustomerID, varIsGroupCustomer, varShowAll, varFromDate, varTodate, varJobDeliveryModeID, varCourierID, varDeliveryBoyEmployeeID, varOutgoingCourierAWBNo, varGetDetail);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_Articulator_Search_Detail_Information
            (
                string varBarCode,
                int varEmployeeID,
                int varTypeId,
                DateTime Date
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Articulator();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_Articulator.Search_Detail_Information(varBarCode, varEmployeeID, varTypeId, Date);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public DataSet PP_TJobDeliveryCustomer_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varCustomerJobDeliveryID,
                int varReferenceID,
                int varJobDeliveryID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.PP_TJobDeliveryCustomer_Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varCustomerJobDeliveryID, varReferenceID, varJobDeliveryID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_TJobDelivery_Search_Impressions
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varJobDeliveryDetailID,
                int varReferenceID,
                int varJobDeliveryID,
                int varCustomerJobDeliveryID,
                int varCustomerJobDeliveryReferenceID,
                int varCustomerID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.Search_Impressions((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDeliveryDetailID, varReferenceID, varJobDeliveryID, varCustomerJobDeliveryID, varCustomerJobDeliveryReferenceID, varCustomerID);
        }



        [WebMethod]
        public int PP_TJobOut_Insert
    (
        int varCreatedbyID,
        int varSoftwareSubComponentID,
        DataSet SQL_MyDataSet_Detail_Information
    )
        {

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.SA_Insert_Bulk(varCreatedbyID, (short)varSoftwareSubComponentID, SQL_MyDataSet_Detail_Information);//Session Parameter added by Vikash
        }

        #endregion

        #region PP_TCaseEntry_Completed_New

        [WebMethod]
        public DataSet PP_TCaseEntry_Completed_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varJobDeliveryDetailID,
                int varReferenceID,
                int varJobDeliveryID,
                int varCustomerID,
                bool varIsGroupCustomer,
                bool varShowAll,
                DateTime varFromDate,
                DateTime varTodate,
                byte varJobDeliveryModeID,
                int varCourierID,
                int varDeliveryBoyEmployeeID,
                string varOutgoingCourierAWBNo,
                bool varGetDetail
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCaseEntry_Com();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TCaseEntry_Com.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDeliveryDetailID, varReferenceID, varJobDeliveryID, varCustomerID, varIsGroupCustomer, varShowAll, varFromDate, varTodate, varJobDeliveryModeID, varCourierID, varDeliveryBoyEmployeeID, varOutgoingCourierAWBNo, varGetDetail);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public int PP_TCaseEntry_Completed_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                byte varLoginLanguageID,

                int varJobDeliveryID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varJobDeliveryTypeID,
                //byte varJobDeliveryModeID,
                int varGroupCustomerID,
                //decimal varTotalWeight,
                //int varCourierID,
                //string varOutgoingCourierAWBNo,
                string varRemark,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                BL_Common.Common.Enum_SoftwareSubComponent varModuleSSCID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Impression_Information,
                int varThirdPartyCustomerID,
                int varGroupTCDID,
                decimal varBaseAmount,
                decimal varTCDAmount,
                decimal varDiscountAmount,
                decimal varNetAmount
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCaseEntry_Com();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCaseEntry_Com.Update((short)varSoftwareSubcomponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginLanguageID, varJobDeliveryID, varReferenceID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varJobDeliveryTypeID, varGroupCustomerID, varRemark, varModifyByID, varAutomaticNumberingSystem, (short)varModuleSSCID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Impression_Information, Session, varThirdPartyCustomerID, varGroupTCDID, varBaseAmount, varTCDAmount, varDiscountAmount, varNetAmount);//Session Parameter added by Vikash

        }



        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TCaseEntry_Completed_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                short varLoginUserid,
                int varJobDeliveryID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varJobDeliveryTypeID,
                int varCustomerID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCaseEntry_Com();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCaseEntry_Com.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDeliveryID, varReferenceID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varJobDeliveryTypeID, varCustomerID, varRemark, out returnDataSet, out returnDataAdapter, varStartDate, varEndDate);
        }

        [WebMethod]
        public int PP_TCaseEntry_Completed_Delete
            (
                 int varJobDeliveryID,
                int varReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCaseEntry_Com();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCaseEntry_Com.Delete(varJobDeliveryID, varReferenceID);
        }


        [WebMethod]
        public int PP_TCaseEntry_Completed_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varJobDeliveryTypeID,
                //byte varJobDeliveryModeID,
                int varGroupCustomerID,
                //decimal varTotalWeight,
                //int varCourierID,
                //string varOutgoingCourierAWBNo,
                string varRemark,
                short varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                BL_Common.Common.Enum_SoftwareSubComponent varModuleSSCID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Impression_Information,
                out string varJobDeliveryTransactionNumber,
                out int varJobDeliveryID,
                out int varJobDeliveryReferenceID,
                int varThirdPartyCustomerID,
                int varGroupTCDID,
                decimal varBaseAmount,
                decimal varTCDAmount,
                decimal varDiscountAmount,
                decimal varNetAmount
            )
        {

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCaseEntry_Com();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCaseEntry_Com.Insert((short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginReferenceID, varLoginLanguageID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varJobDeliveryTypeID, varGroupCustomerID, varRemark, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, Convert.ToInt16(varModuleSSCID), SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Impression_Information, out varJobDeliveryTransactionNumber, out varJobDeliveryID, out varJobDeliveryReferenceID, Session, varThirdPartyCustomerID,
            varGroupTCDID, varBaseAmount, varTCDAmount, varDiscountAmount, varNetAmount);//Session Parameter added by Vikash
        }

        #endregion

        #region PP_TProduct_Design

        [WebMethod]
        public DataSet PP_MProduct_Design
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
              byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varJobEntryID,
                int varJobEntryReferenceID,
                int varProductID,
                string varCodeDescription)
        {
            DataSet Sql_MyDataSet;
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.PP_MProduct_Design((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varJobEntryID, varJobEntryReferenceID, varProductID, varCodeDescription);
            return Sql_MyDataSet;
        }

        #endregion

        #region PP_TComments

        //[WebMethod]
        //public int PP_TComments_Save
        //    (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
        //        int varModuleReferenceID,
        //        int varModuleID,
        //        short varModuleSoftwareSubComponentID,
        //        DateTime varCommentDate,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        short varCreatedbyID,
        //        short varModifyByID)
        //{

        //    BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TComments();
        //    return BL_ProductionPlanning.ProductionPlanning.ClsPP_TComments.Save((short)varSoftwareSubComponentID, varModuleReferenceID, varModuleID, varModuleSoftwareSubComponentID, varCommentDate,SQL_MyDataSet_Detail_Information, varCreatedbyID, varModifyByID);
        //}

        //[WebMethod]
        //public int PP_TComments_Delete
        //    (int varCommentID,
        //        int varModuleReferenceID)
        //{
        //    BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TComments();
        //    return BL_ProductionPlanning.ProductionPlanning.ClsPP_TComments.Delete(varCommentID, varModuleReferenceID);
        //}

        [WebMethod]
        public DataSet PP_TComments_Search_Detail_Information
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            int varCommentID,
            int varModuleReferenceID,
            int varModuleID,
            short varModuleSoftwareSubComponentID,
            int varJobEntryID,
            int varJobEntryReferenceID,
            int varProductID,
            int varJobDesignID,
            string varJobEntryNo,
            out SqlDataAdapter returnDataAdapter
        )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TComments();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TComments.Search_Detail_Information(
                (short)varSoftwareSubComponentID,
                varOrganizationLanguageID,
                varLoginLanguageID,
                varCommentID,
                varModuleReferenceID,
                varModuleID,
                varModuleSoftwareSubComponentID,
            varJobEntryID,
            varJobEntryReferenceID,
            varProductID,
            varJobDesignID,
            varJobEntryNo,
            out returnDataAdapter);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public void PP_TComments_Search_Detail_Information_Print
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            int varCommentID,
            int varModuleReferenceID,
            int varModuleID,
            short varModuleSoftwareSubComponentID,
            int varJobEntryID,
            int varJobEntryReferenceID,
            int varProductID,
            int varJobDesignID,
            string varJobEntryNo
        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Search_Detail_Information_Print(Session, page, myReportDocument,
            (short)varSoftwareSubComponentID,
            varOrganizationLanguageID,
            varLoginLanguageID,
            varCommentID,
            varModuleReferenceID,
            varModuleID,
            varModuleSoftwareSubComponentID,
            varJobEntryID,
            varJobEntryReferenceID,
            varProductID,
            varJobDesignID,
            varJobEntryNo);


        }

        [WebMethod]
        public int PP_TComments_Save_Detail_Information
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varModuleReferenceID,
            int varModuleID,
            short varModuleSoftwareSubComponentID,
            int varJobEntryID,
            int varJobEntryReferenceID,
            int varCreatedbyID,
            int varModifyByID,
            int varLoginRoleTypeID,
            out int varCommentID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail

        )
        {
            int returnVal; ;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TComments();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_TComments.Save_Detail_Information((short)varSoftwareSubComponentID, varModuleReferenceID,
            varModuleID, varModuleSoftwareSubComponentID, varJobEntryID, varJobEntryReferenceID, varCreatedbyID, varLoginRoleTypeID, out varCommentID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }


        [WebMethod]
        public int DiscardCase
           (
            int varSoftwaresubcomponentID,
            int varJobentryID,
            int varReferenceID,
            int varLoginUserID,
            byte varLoginRoleTypeID,
            bool varIsDiscard)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TComments();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TComments.DiscardCase(
                varSoftwaresubcomponentID, varJobentryID,
                varReferenceID, varLoginUserID, varLoginRoleTypeID, varIsDiscard);
        }
        //[WebMethod]
        //public DataSet PP_TComments_Search
        //    (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
        //        byte varOrganizationLanguageID,
        //        byte varLoginLanguageid,
        //        int varCommentID,
        //        int varModuleReferenceID,
        //        int varModuleID,
        //        short varModuleSoftwareSubComponentID,
        //        int varJobEntryID,
        //        int varJobEntryReferenceID,
        //        int varProductID,
        //        int varJobDesignID,
        //        out SqlDataAdapter returnDataAdapter)
        //{
        //    DataSet Sql_MyDataSet;
        //    BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TComments();
        //    Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TComments.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varCommentID, varModuleReferenceID, varModuleID, varModuleSoftwareSubComponentID, varJobEntryID, varJobEntryReferenceID, varProductID, varJobDesignID, out returnDataAdapter);
        //    return Sql_MyDataSet;
        //}

        #endregion

        #region PP_TJobEntry_AppliedCoupons

        /*[WebMethod]
        public void Validate_PP_TJobEntry_AppliedCoupons
        (
            int varLoginUserID,
            int varLoginOrganizationUnitID,
            DataSet SQL_MyDataSet_Detail_Information,
            string varMessage out
        )
        {
            int returnVal; ;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TApplyCoupons();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_TApplyCoupons.Validate_PP_TJobEntry_AppliedCoupons(varLoginUserID,
            varLoginOrganizationUnitID, SQL_MyDataSet_Detail_Information, out varMessage);
        }*/

        [WebMethod]
        public DataSet PP_TJobEntry_AppliedCoupons_Search_Detail_Information
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            int varCustomerID,
            int varJobEntryID,
            int varJobEntryReferenceID,
            int varProductID,
            int varJobDesignID,
            string varJobEntryNo,
            out SqlDataAdapter returnDataAdapter
        )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TApplyCoupons();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TApplyCoupons.Search_Detail_Information(
                (short)varSoftwareSubComponentID,
                varOrganizationLanguageID,
                varLoginLanguageID,
                varCustomerID,
                varJobEntryID,
                varJobEntryReferenceID,
                varProductID,
                varJobDesignID,
                varJobEntryNo,
                out returnDataAdapter);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public int PP_TJobEntry_AppliedCoupons_Save_Detail_Information
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varJobEntryID,
            int varJobEntryReferenceID,
            int varCreatedbyID,
            int varLoginRoleTypeID,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal; ;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TApplyCoupons();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_TApplyCoupons.Save_Detail_Information((short)varSoftwareSubComponentID,
            varJobEntryID, varJobEntryReferenceID, varCreatedbyID, varLoginRoleTypeID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        [WebMethod]
        public int JobEntry_ApplyCoupon
        (
            string varTransactionnumber
        )
        {
            int returnVal; ;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TApplyCoupons();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_TApplyCoupons.JobEntry_ApplyCoupon(varTransactionnumber);
            return returnVal;
        }
        #endregion
        //Start...Srinivas
        #region PP_TJobEntry_SupplierWarrantyInformation

        [WebMethod]
        public int PP_TJobEntry_SupplierWarranty_Save_Detail_Information
        (
            int varJobEntryID,
            int varJobEntryReferenceID,
            int varCreatedbyID,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal;

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TSupplierWarrantyInformation();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_TSupplierWarrantyInformation.Save_Detail_Information(
            varJobEntryID, varJobEntryReferenceID, varCreatedbyID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        [WebMethod]
        public DataSet PP_TJobEntry_SupplierWarranty_Detail_Information
        (
            int varJobEntryID,
            int varJobEntryReferenceID,
            out SqlDataAdapter returnDataAdapter
        )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TSupplierWarrantyInformation();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TSupplierWarrantyInformation.Search_Detail_Information(
                varJobEntryID,
                varJobEntryReferenceID,
               out returnDataAdapter);

            return Sql_MyDataSet;
        }
        //End...Srinivas
        #endregion
        #region PP_TJobInquiry
        #endregion

        #region PP_MUploadScanDocument


        [WebMethod]
        public int PP_MUploadScanDocument_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varLoginLanguageID,
                int varClassManagementID,
                int varCreatedByID,
                string varDBCode,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varError,
                int varFolderId
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MUploadScanDocument();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MUploadScanDocument.Save_Detail_Information_New((short)varSoftwareSubcomponentID, varLoginLanguageID, varClassManagementID, varCreatedByID, varDBCode, SQL_MyDataSet_Detail_Information, out varError, varFolderId);

        }

        [WebMethod]
        public DataSet PP_MUploadScanDocument_Search_Detail_Information
                (

                    int varOrganizationUnitID,
                    int varCustomerID,
                    DateTime varFromDate,
                    DateTime varToDate,
                    string varImpressionNo,
                    string varAttribute
                )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MUploadScanDocument();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MUploadScanDocument.Search_Detail_Information(varOrganizationUnitID, varCustomerID, varFromDate, varToDate, varImpressionNo, varAttribute);
            return Sql_MyDataSet;
        }


        #endregion

        #region SD_MCustomer_Branch_Info

        [WebMethod]
        public int PP_MCustomer_Branch_Info_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                    int varCustomerID,
                    string varCode,
                    string varDescription,
                    bool varHeadOffice,
                    string varlegacy,
                    int varCustomerAreaID,
                    string varContactPerson,
                    string varParticulars,
                    int varCreatedbyID,
                    int varModifyByID,
                    int varPayTermID,
                    int varGroupTCDID,
                    byte varOfficeCurrencyID,
                    int varParentPricelistID,
                    string varTechnicalSupportNo,
                    bool varIsUserMapping,
                    out string varBranchCode,
                DataSet SQL_MyDataSet_Address_Information,
                DataSet SQL_MyDataSet_Doctor_Information,
                DataSet SQL_MyDataSet_User_Information,
                string varCustomer,
            int varWarrantyCardTypeID,
                bool varIsBilling_Shiiping_address,
                    int varGSTStateID,
                    string varCustomerSupportNo,
                     string varCostCenter,
                    string varBusinessUnit,
                    string varHeartlandOfficeID,
                    string varHeartlandEmailID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_Branch_Info.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCustomerID, varCode, varDescription, varHeadOffice, varlegacy, varCustomerAreaID, varContactPerson, varParticulars, varCreatedbyID, varModifyByID, varPayTermID, varGroupTCDID, varOfficeCurrencyID, varParentPricelistID, varTechnicalSupportNo, varIsUserMapping, out varBranchCode, SQL_MyDataSet_Address_Information, SQL_MyDataSet_Doctor_Information, SQL_MyDataSet_User_Information, varCustomer, varWarrantyCardTypeID,
                varIsBilling_Shiiping_address, varGSTStateID, varCustomerSupportNo, varCostCenter, varBusinessUnit, varHeartlandOfficeID, varHeartlandEmailID); //
        }

        [WebMethod]
        public int PP_MCustomer_Branch_Info_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varCustomerID,
                int varCustomerBranchID,
                string varCode,
                string varDescription,
                bool varHeadOffice,
                string varlegacy,
                int varCustomerAreaID,
                string varContactPerson,
                string varParticulars,
                int varModifyByID,
                int varPayTermID,
                int varGroupTCDID,
                byte varOfficeCurrencyID,
                int varParentPricelistID,
                string varTechnicalSupportNo,
                bool varIsUserMapping, bool varIsDeactivate,
                DataSet SQL_MyDataSet_Address_Information,
                DataSet SQL_MyDataSet_Doctor_Information,
                DataSet SQL_MyDataSet_User_Information,
                string varCustomer,
                int varWarrantyCardTypeID,
                bool varIsBilling_Shiiping_address,
                    int varGSTStateID, string varCustomerSupportNo,
                    string varCostCenter,
                    string varBusinessUnit,
                    string varHeartlandOfficeID,
                    string varHeartlandEmailID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_Branch_Info.Update((short)varSoftwareSubComponentID, varLoginLanguageID, varCustomerID, varCustomerBranchID, varCode, varDescription, varHeadOffice, varlegacy, varCustomerAreaID, varContactPerson, varParticulars, varModifyByID, varPayTermID, varGroupTCDID, varOfficeCurrencyID, varParentPricelistID, varTechnicalSupportNo, varIsUserMapping, varIsDeactivate, SQL_MyDataSet_Address_Information, SQL_MyDataSet_Doctor_Information, SQL_MyDataSet_User_Information, varCustomer, varWarrantyCardTypeID
                , varIsBilling_Shiiping_address, varGSTStateID, varCustomerSupportNo, varCostCenter, varBusinessUnit, varHeartlandOfficeID, varHeartlandEmailID);
        }

        [WebMethod]
        public int PP_MCustomer_Branch_Info_Delete
            (int varCustomerID,
                int varCustomerBranchID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_Branch_Info.Delete(varCustomerID, varCustomerBranchID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomer_Branch_Info_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varCustomerID,
                int varCustomerBranchID,
                string varCode,
                string varDescription,

                int varCustomerAreaID,
                bool varShowParentCustomerBranchOnly,
                int varParentCustomerID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_Branch_Info.Search((short)varSoftwareSubComponentID,
           varOrganizationLanguageID, varLoginLanguageid, varCustomerID, varCustomerBranchID, varCode, varDescription, varCustomerAreaID, varShowParentCustomerBranchOnly, varParentCustomerID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool PP_MCustomer_Branch_Info_Check_For_HeadOffice_Exists
            (int varCustomerID, int varBranchID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_Branch_Info.Check_For_HeadOffice_Exists(varCustomerID, varBranchID);
        }

        [WebMethod]
        public bool PP_MCustomer_Branch_Info_Check_For_Pricelist_Exists
            (int varCustomerID, int varPricelistID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_Branch_Info.Check_For_Pricelist_Exists(varCustomerID, varPricelistID);
        }
        //Neha
        [WebMethod]
        public bool PP_MCustomer_PortalInformation_Check_JobEntryExist
            (
                int varBranchID,
                //string varDoctorName,
                int DoctorID,
                int varSituationID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_PortalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_Branch_Info.Check_JobEntryExist(varBranchID, DoctorID, varSituationID);
        }

        #endregion

        #region PP_MProspect_Branch_Info

        [WebMethod]
        public int PP_MProspect_Branch_Info_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                    int varProspectID,
                    string varCode,
                    string varDescription,
                    bool varHeadOffice,
                    int varProspectAreaID,
                    string varContactPerson,
                    string varParticulars,
                    int varCreatedbyID,
                    int varModifyByID,
                    out string varBranchCode,
                DataSet SQL_MyDataSet_Address_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProspect_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProspect_Branch_Info.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varProspectID, varCode, varDescription, varHeadOffice, varProspectAreaID, varContactPerson, varParticulars, varCreatedbyID, varModifyByID, out varBranchCode, SQL_MyDataSet_Address_Information);
        }

        [WebMethod]
        public int PP_MProspect_Branch_Info_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varProspectID,
                int varProspectBranchID,
                string varCode,
                string varDescription,
                 bool varHeadOffice,
                int varProspectAreaID,
                string varContactPerson,
                string varParticulars,
                int varModifyByID,
                DataSet SQL_MyDataSet_Address_Information)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProspect_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProspect_Branch_Info.Update((short)varSoftwareSubComponentID, varLoginLanguageID, varProspectID, varProspectBranchID, varCode, varDescription, varHeadOffice, varProspectAreaID, varContactPerson, varParticulars, varModifyByID, SQL_MyDataSet_Address_Information);
        }

        [WebMethod]
        public int PP_MProspect_Branch_Info_Delete
            (int varProspectID,
                int varProspectBranchID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProspect_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProspect_Branch_Info.Delete(varProspectID, varProspectBranchID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MProspect_Branch_Info_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varProspectID,
                int varProspectBranchID,
                string varCode,
                string varDescription,
                int varProspectAreaID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProspect_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProspect_Branch_Info.Search((short)varSoftwareSubComponentID,
           varOrganizationLanguageID, varLoginLanguageid, varProspectID, varProspectBranchID, varCode, varDescription, varProspectAreaID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool PP_MProspect_Branch_Info_Check_For_HeadOffice_Exists
            (int varProspectID, int varBranchID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProspect_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProspect_Branch_Info.Check_For_HeadOffice_Exists(varProspectID, varBranchID);
        }


        #endregion

        #region SD_Msupplier_Branch_Info

        [WebMethod]
        public int PP_Msupplier_Branch_Info_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                    int varsupplierID,
                    string varCode,
                    string varDescription,
                    string varContactPerson,
                    string varParticulars,
                    int varCreatedbyID,
                    int varModifyByID,
                    out string varBranchCode,
                DataSet SQL_MyDataSet_Address_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier_Branch_Info.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varsupplierID, varCode, varDescription, varContactPerson, varParticulars, varCreatedbyID, varModifyByID, out varBranchCode, SQL_MyDataSet_Address_Information);
        }

        [WebMethod]
        public int PP_Msupplier_Branch_Info_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varsupplierID,
                int varsupplierBranchID,
                string varCode,
                string varDescription,
                string varContactPerson,
                string varParticulars,
                int varModifyByID,
                DataSet SQL_MyDataSet_Address_Information)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier_Branch_Info.Update((short)varSoftwareSubComponentID, varLoginLanguageID, varsupplierID, varsupplierBranchID, varCode, varDescription, varContactPerson, varParticulars, varModifyByID, SQL_MyDataSet_Address_Information);
        }

        [WebMethod]
        public int PP_Msupplier_Branch_Info_Delete
            (int varsupplierID,
                int varsupplierBranchID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier_Branch_Info.Delete(varsupplierID, varsupplierBranchID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_Msupplier_Branch_Info_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varsupplierID,
                int varsupplierBranchID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier_Branch_Info.Search((short)varSoftwareSubComponentID,
           varOrganizationLanguageID, varLoginLanguageid, varsupplierID, varsupplierBranchID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomer_Branch_Doctor_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varDoctorID,
                int varCustomerID,
                int varCustomerBranchID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_Branch_Info.Search_Customer_Branch_Doctor_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varDoctorID, varCustomerID, varCustomerBranchID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomer_Branch_User_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varUserID,
                int varCustomerID,
                int varCustomerBranchID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_Branch_Info.Search_Customer_Branch_User_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varUserID, varCustomerID, varCustomerBranchID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);

        }
        #endregion

        [WebMethod]
        public DataSet PP_Mcustomer_Branch_Info_AI(int CustomerBranchId, int CustomerId)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_Branch_Info.PP_Mcustomer_Branch_Info_AI(CustomerBranchId, CustomerId);
        }
        [WebMethod]
        public DataSet PP_Mcustomer_Doctor_Info_AI(int CustomerBranchId, int CustomerId, int DoctorId)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_Branch_Info.PP_Mcustomer_Doctor_Info_AI(CustomerBranchId, CustomerId, DoctorId);
        }



        [WebMethod]
        public int Update_PP_Mcustomer_Doctor_Info_AI
            (string varQualification,
            string varYearOfExperience,
            string varSpeciality,
            string varOtherTreatmentArea,
            string varEducation,
            string varPastExperience,
            string varLanguageSpoken,
            string varProfessionalMembership,
            string varRegistratorNo,
            int varLoginuserID,
            int varCustomerBranchId,
            int varCustomerId,
            int varDoctorID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_Branch_Info();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_Branch_Info.Update_PP_Mcustomer_Doctor_Info_AI(
                 varQualification,
             varYearOfExperience,
             varSpeciality,
             varOtherTreatmentArea,
             varEducation,
             varPastExperience,
             varLanguageSpoken,
             varProfessionalMembership,
             varRegistratorNo,
             varLoginuserID,
             varCustomerBranchId,
             varCustomerId,
             varDoctorID);
        }


        #region PP_TReceivingRowJob

        [WebMethod]
        public int PP_TReceivingRowJob_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varReceivingModeID,
                string varRemark,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet ScanRxDataSet,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varReceivingRowJobTransactionNumber
            )
        {

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TReceivingRowJob();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TReceivingRowJob.Insert(Session, (short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginReferenceID, varLoginLanguageID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varReceivingModeID, varRemark, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, ScanRxDataSet, SQL_MyDataSet_Detail_Information, out varReceivingRowJobTransactionNumber);
        }

        [WebMethod]
        public int PP_TReceivingRowJob_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varReceivingRowJobID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varReceivingModeID,
                string varRemark,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet ScanRxDataSet,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TReceivingRowJob();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TReceivingRowJob.Update(Session, (short)varSoftwareSubcomponentID, varReceivingRowJobID, varReferenceID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varReceivingModeID, varRemark, varModifyByID, varAutomaticNumberingSystem, ScanRxDataSet, SQL_MyDataSet_Detail_Information);

        }

        [WebMethod]
        public int PP_TReceivingRowJob_Delete
            (
                 int varReceivingRowJobID,
                int varReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TReceivingRowJob();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TReceivingRowJob.Delete(varReceivingRowJobID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TReceivingRowJob_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varReceivingRowJobID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varReceivingModeID,
                string varRemark,
                int varCustomerID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TReceivingRowJob();
            //return BL_ProductionPlanning.ProductionPlanning.ClsPP_TReceivingRowJob.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReceivingRowJobID, varReferenceID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varReceivingModeID, varRemark, out returnDataSet, out returnDataAdapter);
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TReceivingRowJob.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReceivingRowJobID, varReferenceID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varReceivingModeID, varRemark, varCustomerID, out returnDataSet, out returnDataAdapter, varStartDate, varEndDate);
        }

        [WebMethod]
        public DataSet PP_TReceivingRowJob_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginUserid,
                int varReceivingRowJobDetailID,
                int varReferenceID,
                int varReceivingRowJobID,
                int varCustomerID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TReceivingRowJob();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TReceivingRowJob.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserid, varReceivingRowJobDetailID, varReferenceID, varReceivingRowJobID, varCustomerID);
            return Sql_MyDataSet;
        }


        #endregion

        [WebMethod]
        public DataSet PP_TJobEntry_Progressdetail_Search
            (short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varLoginUserid,
            int varLoginReferenceID,
            int varJobEntryID,
            int varJobEntryReferenceID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntryProgressdetail();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntryProgressdetail.Search_Detail_Information(varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserid, varLoginReferenceID, varJobEntryID, varJobEntryReferenceID);
            return Sql_MyDataSet;
            // return null;
        }

        [WebMethod]
        public DataSet PP_TJobEntry_JobInOutMovement_Search
            (byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varJobEntryID,
            int varJobEntryReferenceID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntryJobInOutMovement();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntryJobInOutMovement.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageid, varJobEntryID, varJobEntryReferenceID);
            return Sql_MyDataSet;
            // return null;
        }


        //Vishal

        [WebMethod]
        public int PP_LabguruRequirements_Save_Information(System.Web.SessionState.HttpSessionState Session, int varCreatedByID, int varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_LabguruRequirements();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_LabguruRequirements.Save_LabguruRequirements_Information(Session, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_TPickUp_Save_Information(System.Web.SessionState.HttpSessionState Session, int varCreatedByID, int varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TPickUp();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TPickUp.Save_PickUp_Information(Session, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_TPickUp_Delete(int varPickupID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TPickUp();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TPickUp.PickUp_Delete(varPickupID);
        }

        [WebMethod]
        public int PP_TPickUp_Update(int varCustomerID, int varOfficeID, DateTime varPickupDate, int varCreateById)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TPickUp();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TPickUp.PickUp_Update(varCustomerID, varOfficeID, varPickupDate, varCreateById);
        }
        [WebMethod]
        public int PP_TPickUp_Insert(int varCustomerID, int varOfficeID, DateTime varPickupDate, int varCreateById, int varOUID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TPickUp();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TPickUp.PickUp_Insert(varCustomerID, varOfficeID, varPickupDate, varCreateById, varOUID);
        }


        [WebMethod]
        public int Role_Mapping_Update(
            int varSourceRoleID,
            int varTargetRoleID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TPickUp();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TPickUp.Role_Mapping_Update(varSourceRoleID, varTargetRoleID);
        }

        [WebMethod]
        public DataSet Search_Detail_Information_LabguruDetail
            (
                int varLoginUserID,
                DateTime varFromDate,
                DateTime varToDate,
                int varStatus,
                decimal varDeveloper,
                string varReleaseNo,
                int varRequirement,
                int varModule,
                int varAssignedBy,
                int varTestingStatus,
                       string varRemark

            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_LabguruRequirements();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_LabguruRequirements.Search_Detail_Information_LabguruDetail(varLoginUserID, varFromDate, varToDate, varStatus, varDeveloper, varReleaseNo, varRequirement, varModule, varAssignedBy, varTestingStatus, varRemark);
            return Sql_MyDataSet;
        }

        //Vishal

        [WebMethod]
        public DataSet Search_Detail_Information_PickUp
            (
                int varLoginUserID,
                DateTime varFromdate,
                int varCustomer,
                int varoffice,
                int varArea,
                int varState,
                int varCity,
                int varStation,
                int varEmployeeID,
                int varAgeingID,
                int varStatusID,
                int varPickUpAssign,
                string varSelectedOU,
                bool varAllOUs,
                int vardays
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TPickUp();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TPickUp.Search_Detail_Information_LabguruDetail(varLoginUserID, varFromdate, varCustomer, varoffice, varArea, varState, varCity, varStation, varEmployeeID, varAgeingID, varStatusID, varPickUpAssign, varSelectedOU, varAllOUs, vardays);
            return Sql_MyDataSet;
        }

        #region PP_MCustomer_JobPreference

        [WebMethod]
        public int PP_MCustomer_JobPreference_Insert
            (short varSoftwareSubComponentID,
                int varLoginFinancialYearID,
                int varLoginReferenceID,
                int varCustomerID,
                int varProductID,
                int varJobDesignID,
                int varCreatedbyID,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information,
                byte[] ArrayTeethID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_JobPreference();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_JobPreference.Insert(varSoftwareSubComponentID,
                varLoginFinancialYearID, varLoginReferenceID, varCustomerID, varProductID, varJobDesignID, varCreatedbyID, varModifyByID, SQL_MyDataSet_Detail_Information, ArrayTeethID);
        }

        [WebMethod]
        public int PP_MCustomer_JobPreference_Update
            (
                int varJobPreferenceID,
            int varReferenceID,
            int varCustomerID,
            int varProductID,
            int varJobDesignID,
            short varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_JobPreference();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_JobPreference.Update(varJobPreferenceID, varReferenceID, varCustomerID, varProductID, varJobDesignID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_MCustomer_JobPreference_Delete
            (
                int varJobPreferenceID,
                int varReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_JobPreference();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_JobPreference.Delete(varJobPreferenceID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomer_JobPreference_Search
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginFinancialYearID,
                int varJobPreferenceID,
                int varReferenceID,
                int varCustomerID,
                int varProductID,
                int varJobDesignID,
                byte varTeethID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_JobPreference();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_JobPreference.Search(varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginFinancialYearID, varJobPreferenceID, varReferenceID, varCustomerID, varProductID, varJobDesignID, varTeethID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet PP_MCustomer_JobPreference_Search_Detail_Information
                (
                   short varSoftwareSubComponentID,
                    byte varOrganizationLanguageID,
                    byte varLoginLanguageid,
                     int varLoginFinancialYearID,
                    int varLoginUserid,
                    int varReferenceID,
                    int varJobPreferenceID,
                    int varProductID,
                    int varJobDesignID
                )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_JobPreference();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_JobPreference.Search_Detail_Information(varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginFinancialYearID, varLoginUserid, varReferenceID, varJobPreferenceID, varProductID, varJobDesignID);
            return Sql_MyDataSet;
        }

        #endregion

        #region PP_Common_ImageDetail

        //[WebMethod]
        //public int PP_Common_ImageDetail_Insert
        //    (BL_Common.Common.Enum_SoftwareSubComponent varModuleSoftwareSubComponentID,
        //        int varModuleID,
        //        int varModuleReferenceID,
        //        byte[] varImage)
        //{
        //    BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_ImageDetail();
        //    return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_ImageDetail.Insert((short)varModuleSoftwareSubComponentID, varModuleID, varModuleReferenceID, varImage);
        //}

        //[WebMethod]
        //public int PP_Common_ImageDetail_Update
        //    (BL_Common.Common.Enum_SoftwareSubComponent varModuleSoftwareSubComponentID,
        //        int varModuleID,
        //        int varModuleReferenceID,
        //        int varImage)
        //{
        //    BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_ImageDetail();
        //    return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_ImageDetail.Update((short)varModuleSoftwareSubComponentID, varModuleID, varModuleReferenceID, varImage);
        //}

        //[WebMethod]
        //public int PP_Common_ImageDetail_Delete
        //    (BL_Common.Common.Enum_SoftwareSubComponent varModuleSoftwareSubComponentID,
        //        int varModuleID,
        //        int varModuleReferenceID
        //       )
        //{
        //    BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_ImageDetail();
        //    return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_ImageDetail.Delete((short)varModuleSoftwareSubComponentID, varModuleID, varModuleReferenceID);
        //}

        [WebMethod]
        public byte[] PP_Common_ImageDetail_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varModuleSoftwareSubComponentID,
                int varModuleID,
                int varModuleReferenceID,
                out byte[] varRetImage)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_ImageDetail();
            varRetImage = BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_ImageDetail.Get_Image((short)varModuleSoftwareSubComponentID, varModuleID, varModuleReferenceID, out varRetImage);
            return varRetImage;
        }

        #endregion

        #region PP_MCustomer_ParentBranchMapping

        [WebMethod]
        public int PP_MCustomer_ParentBranchMapping_SaveDetailInformation
            (

                int varCustomerID,
                int varCreatedbyID,
                DataSet SQL_MyDataSet_Detail_Information //Grid New Code
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_ParentBranchMapping();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_ParentBranchMapping.SaveDetailInformation(varCustomerID, varCreatedbyID, SQL_MyDataSet_Detail_Information);
        }
        [WebMethod]
        public DataSet PP_MCustomer_ParentBranchMapping_Search
                (
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varParentCustomerID,
                int varCustomerID
                )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_ParentBranchMapping();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_ParentBranchMapping.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageID, varParentCustomerID, varCustomerID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int PP_MCustomer_ParentBranchMapping_Delete
            (int varReasonID, int varCustomerBranchID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_ParentBranchMapping();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_ParentBranchMapping.Delete(varReasonID, varCustomerBranchID);
        }
        #endregion

        #region PP_MDownloadInformation

        [WebMethod]
        public int PP_MDownloadInformation_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varReferenceID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varDownloadInformationCode
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDownloadInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDownloadInformation.Insert((short)varSoftwareSubComponentID, varReferenceID, varLoginLanguageID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varDownloadInformationCode);
        }

        [WebMethod]
        public int PP_MDownloadInformation_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varDownloadInformationID,
                int varReferenceID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDownloadInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDownloadInformation.Update((short)varSoftwareSubComponentID, varDownloadInformationID, varReferenceID, varLoginLanguageID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_MDownloadInformation_Delete
            (
                int varDownloadInformationID,
                int varReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDownloadInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDownloadInformation.Delete(varDownloadInformationID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MDownloadInformation_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varReferenceID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDownloadInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MDownloadInformation.Search((short)varSoftwareSubcomponentID, varReferenceID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet PP_MDownloadInformation_Search_Detail_Information
            (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varDownloadInformationDetailID,
                int varDownloadInformationID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDownloadInformation();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MDownloadInformation.Search_Detail_Information(varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varDownloadInformationDetailID, varDownloadInformationID);
            return Sql_MyDataSet;
        }
        #endregion


        #region Bulk_Delivery

        [WebMethod]
        public DataSet Bulk_Delivery_Search
            (
                short varSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varLoginReferenceID,
                bool varIsGroupCustomer,
                bool varShowAll,
                DateTime varAsOnDate
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TBulkDelivery();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TBulkDelivery.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varOrganizationUnitID, varLoginReferenceID, varIsGroupCustomer, varShowAll, varAsOnDate);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Bulk_Delivery_Insert
        (
           int varOrganizationUnitID,
           string varPreFix,
           string varSufFix,
           int varStartingFrom,
           DateTime varTransactionDate,
           byte varJobDeliveryTypeID,
           string varDataBaseName,
           string varTableName,
           DataSet XML_PP_MSearchScanDocumentDetail,
            out int returnval
            )
        {
            DataSet Sql_MyDataSet;

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TBulkDelivery();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TBulkDelivery.Insert(Session, varOrganizationUnitID, varPreFix, varSufFix, varStartingFrom, varTransactionDate, varJobDeliveryTypeID, varDataBaseName, varTableName, XML_PP_MSearchScanDocumentDetail, out returnval);
            return Sql_MyDataSet;
        }




        #endregion

        #region Bulk_Invoice

        [WebMethod]
        public DataSet Bulk_Invoice_Search
            (
                short varSoftwareSubComponentID,
                int varLoginWarehouseID,
                int varLoginReferenceID,
                DateTime varTransactionDate,
                int varCustomerAreaID,
                int varCustomerID,
                DateTime varFromDate,
                DateTime varToDate,
                DataSet varxmltext, string varMultiCity, bool varIs3Shape, int varParentCust,bool chkExludePendingCase
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TBulkInvoice();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TBulkInvoice.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varLoginWarehouseID, varLoginReferenceID, varTransactionDate, varCustomerAreaID, varCustomerID, varFromDate, varToDate, varxmltext, varMultiCity, varIs3Shape, varParentCust, chkExludePendingCase);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Bulk_Invoice_Search_FC
            (
                DateTime varTransactionDate,
                int varLoginOrganizationUnitID,
                int varLoginCompanyID,
                int varLoginReferenceID,        
                int varSituationID,
                DataSet varxmltext

            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TBulkInvoice();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TBulkInvoice.Search_Detail_Information_FC(varTransactionDate,varLoginOrganizationUnitID,
                varLoginCompanyID,varLoginReferenceID,varSituationID,varxmltext);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Bulk_Invoice_Insert
        (
           int varOrganizationUnitID,
           string varPreFix,
           string varSufFix,
           int varStartingFrom,
           DateTime varTransactionDate,
           int varNumberingSystemID,
           string varDataBaseName,
           string varTableName,
           DataSet XML_PP_MSearchScanDocumentDetail,
             byte varCompanyNatureID,
            out int returnval,
            bool Is3Shape,
            DateTime varEntryDate,
            bool IsPatientwise
         )
        {
            DataSet Sql_MyDataSet;

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TBulkInvoice();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TBulkInvoice.Insert(Session, varOrganizationUnitID, varPreFix, varSufFix, varStartingFrom, varTransactionDate, varNumberingSystemID, varDataBaseName, varTableName, XML_PP_MSearchScanDocumentDetail, varCompanyNatureID, out returnval, Is3Shape,
                varEntryDate, IsPatientwise);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public int Bulk_CDI_Insert
        (
           System.Web.SessionState.HttpSessionState Session,
           int varOrganizationUnitID,
           DateTime varTransactionDate,
           int varLoginReferenceID,
           int varLoginCompanyID,
           DataSet datasetFCDetails,
           out int returnval
         )
        {
            int Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TBulkInvoice();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TBulkInvoice.InsertCDI(Session, varOrganizationUnitID, varTransactionDate,
                varLoginReferenceID,varLoginCompanyID, datasetFCDetails,out returnval);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Bulk_Invoice_Insert_New
       (
           int varOrganizationUnitID,
                DateTime varTransactionDate,
                int varCustomerAreaID,
                DateTime varFromDate,
                DateTime varToDate,
                int varCustomerID,
                bool varIs3Shape,
                int varParentCustomerID,
                int varNumberingsystemDetailID
        )
        {
            DataSet Sql_MyDataSet;

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TBulkInvoice();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TBulkInvoice.Insert_New(Session, varOrganizationUnitID,
                 varTransactionDate,
                 varCustomerAreaID,
                 varFromDate,
                 varToDate,
                 varCustomerID,
                 varIs3Shape,
                 varParentCustomerID,
                 varNumberingsystemDetailID
                 );
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Bulk_Invoice_Get_InvalidJobEntry//////VivEk
            (
                int varOUID,
                DateTime varFromDate,
                DateTime varToDate, int varParentCustomer
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TBulkInvoice();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TBulkInvoice.Get_InvalidJobEntry_Detail_Information(varOUID, varFromDate, varToDate, varParentCustomer);
            return Sql_MyDataSet;
        }

        #endregion




        #region PP_MChangePassword

        [WebMethod]
        public int PP_MChangePassword_Update_Password
            (
                int varCustomerPortalID,
                int varCustomerID,
                string varOldPassword,
                string varNewPassword,
                out bool varUpdateSuccessFul
            )
        {
            int retValue = 0;

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MChangePassword();
            retValue = BL_ProductionPlanning.ProductionPlanning.ClsPP_MChangePassword.Update_Password(varCustomerPortalID, varCustomerID, varOldPassword, varNewPassword, out varUpdateSuccessFul);
            return retValue;
        }

        #endregion

        #region SD_MCustomer_Branch_Info

        [WebMethod]
        public int PP_TStageConfiguration_DesignDetail_Information_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varjobentrySoftwareSubComponentID,
                short varModuleSoftwareSubComponentID,
                int varModuleID,
                int varModuleReferenceID,
                int varJobInDetailID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_ProductDetail_Information,
                DataSet SQL_MyDataSet_ToothDetail_Information,
                DataSet SQL_MyDataSet_Tooth_MultipleShade_Detail_Information,
                DataSet SQL_MyDataSet_StageDetail_Information,
                DataSet SQL_MyDataSet_ToothPreferenceDetail_Information

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TStageConfiguration();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TStageConfiguration.Save_StageConfiguration_DesignDetail_Information((short)varjobentrySoftwareSubComponentID, varModuleSoftwareSubComponentID, varModuleID, varModuleReferenceID, varJobInDetailID, varCreatedByID, SQL_MyDataSet_ProductDetail_Information, SQL_MyDataSet_ToothDetail_Information, SQL_MyDataSet_Tooth_MultipleShade_Detail_Information, SQL_MyDataSet_StageDetail_Information, SQL_MyDataSet_ToothPreferenceDetail_Information);
        }



        #endregion

        #region PP_TJobReceivedForProcessing

        [WebMethod]
        public int PP_TJobReceivedForProcessing_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varIncomingCourierID,
                string varIncomingTrackingNo,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varJobReceivedForProcessingTransactionNumber,
                out int varJobReceivedForProcessingID,
                out int varJobReceivedForProcessingReferenceID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobReceivedForProcessing();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobReceivedForProcessing.Insert(Session, (short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginReferenceID, varLoginLanguageID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varIncomingCourierID, varIncomingTrackingNo, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRemark, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varJobReceivedForProcessingTransactionNumber, out varJobReceivedForProcessingID, out varJobReceivedForProcessingReferenceID);
        }

        [WebMethod]
        public int PP_TJobReceivedForProcessing_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varJobReceivedForProcessingID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varIncomingCourierID,
                string varIncomingTrackingNo,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobReceivedForProcessing();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobReceivedForProcessing.Update(Session, (short)varSoftwareSubcomponentID, varJobReceivedForProcessingID, varReferenceID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varIncomingCourierID, varIncomingTrackingNo, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRemark, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_TJobReceivedForProcessing_Delete
            (int varJobReceivedForProcessingID,
                int varReferenceID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobReceivedForProcessing();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobReceivedForProcessing.Delete(varJobReceivedForProcessingID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TJobReceivedForProcessing_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varJobReceivedForProcessingID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varIncomingCourierID,
                string varIncomingTrackingNo,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobReceivedForProcessing();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobReceivedForProcessing.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobReceivedForProcessingID, varReferenceID, varNumberingsystemDetailID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varIncomingCourierID, varIncomingTrackingNo, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRemark, out returnDataSet, out returnDataAdapter, varStartDate, varEndDate);
        }

        [WebMethod]
        public DataSet PP_TJobReceivedForProcessing_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varJobReceivedForProcessingDetailID,
                int varReferenceID,
                int varJobReceivedForProcessingID,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                bool varForQuickSearch,
                string varFileName)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobReceivedForProcessing();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobReceivedForProcessing.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginOrganizationUnitID, varLoginUserid, varJobReceivedForProcessingDetailID, varReferenceID, varJobReceivedForProcessingID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varForQuickSearch, varFileName);
            return Sql_MyDataSet;
        }


        #endregion

        #region PP_MCutomerRequestType

        [WebMethod]
        public int PP_MCustomerRequestType_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLanguageID,
                string varCode,
                string varDescription,
                string varMailTo,
                string varCCTo,
                string varBCCTo,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varCustomerRequestTypeCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerRequestType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerRequestType.Insert((short)varSoftwareSubComponentID, varLanguageID, varCode, varDescription, varMailTo, varCCTo, varBCCTo, varCreatedByID,
                                                                                                varModifyByID, varAutomaticNumberingSystem, out varCustomerRequestTypeCode);
        }

        [WebMethod]
        public int PP_MCustomerRequestType_Update
            (int varCustomerRequestTypeID,
                string varCode,
                string varDescription,
                string varMailTo,
                string varCCTo,
                string varBCCTo,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerRequestType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerRequestType.Update(varCustomerRequestTypeID, varCode, varDescription, varMailTo, varCCTo, varBCCTo, varModifyByID, varAutomaticNumberingSystem);
        }


        [WebMethod]
        public int PP_MCustomerRequestType_Delete
            (int varCustomerConfirmationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerRequestType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerRequestType.Delete(varCustomerConfirmationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomerRequestType_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varCustomerRequestTypeID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerRequestType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerRequestType.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCustomerRequestTypeID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PP_TReceiveFinishedJob

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TReceiveFinishedJob_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                short varLoginUserid,
                int varReceivedFinishJobID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TReceiveFinishedJob();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TReceiveFinishedJob.Search(
                (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID,
                 varLoginOrganizationUnitID, varLoginUserid, varReceivedFinishJobID, varReferenceID, varNumberingsystemDetailID,
                 varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varRefDocSoftwareSubComponentID,
                 varRefDocID, varRefDocReferenceID, varRemark, out returnDataSet, out returnDataAdapter, varStartDate, varEndDate);
        }

        [WebMethod]
        public int PP_TReceiveFinishedJob_Save_Detail_Information
            (
                short varSoftwareSubComponentID,
                short varRefDocSoftwareSubComponentID,
                int varReferenceID,
                int varRefDocReferenceID,
                int varReceiveFinishedJobID,
                int varReceiveFinishedJobDetailID,
                short varCreatedbyID,
                short varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TReceiveFinishedJob();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TReceiveFinishedJob.Save_Detail_Information
                (varSoftwareSubComponentID, varRefDocSoftwareSubComponentID, varReferenceID, varRefDocReferenceID,
                 varReceiveFinishedJobID, varReceiveFinishedJobDetailID, varCreatedbyID, varModifyByID, SQL_MyDataSet_Detail_Information,
                 SQL_MyTran
                 );
        }

        [WebMethod]
        public int PP_TReceiveFinishedJob_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                short varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varReceivedFinishJobTransactionNumber,
                out int varReceivedFinishJobID,
                out int varReceivedFinishJobReferenceID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TReceiveFinishedJob();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TReceiveFinishedJob.Insert(
                 (short)varSoftwareSubComponentID,
                     varLoginRoleTypeID,
                     varLoginOrganizationUnitID,
                     varLoginReferenceID,
                     varLoginLanguageID,
                     varNumberingsystemDetailID,
                     varTransactionNumber,
                     varTransactionDate,
                     varReferenceEntryNumber,
                     varEntryDate,
                     varRefDocSoftwareSubComponentID,
                     varRefDocID,
                     varRefDocReferenceID,
                     varRemark,
                     varCreatedbyID,
                     varModifyByID,
                     varAutomaticNumberingSystem,
                     out varReceivedFinishJobTransactionNumber,
                     out varReceivedFinishJobID,
                     out varReceivedFinishJobReferenceID,
                     SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_TReceiveFinishedJob_Delete
            (
                int varReceivedFinishJobID,
                int varReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TReceiveFinishedJob();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TReceiveFinishedJob.Delete
                (
                 varReceivedFinishJobID,
                 varReferenceID);
        }

        [WebMethod]
        public int PP_TReceiveFinishedJob_Update
            (
                int varReceivedFinishJobID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TReceiveFinishedJob();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TReceiveFinishedJob.Update(
                varReceivedFinishJobID,
                 varReferenceID,
                 varTransactionNumber,
                 varTransactionDate,
                 varReferenceEntryNumber,
                 varEntryDate,
                 varRefDocSoftwareSubComponentID,
                 varRefDocID,
                 varRefDocReferenceID,
                 varRemark,
                 varModifyByID,
                 varAutomaticNumberingSystem,
                 SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet PP_TReceiveFinishedJob_Search_Detail_Information
        (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varLoginUserid,
            int varReceivedFinishJobDetailID,
            int varReferenceID,
            int varReceivedFinishJobID,
            int varOrganizationUnitID,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varCustomerID,
            int varCustomerBranchID,
            string varJobEntryNo
        )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TReceiveFinishedJob();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TReceiveFinishedJob.Search_Detail_Information
                (
                (short)varSoftwareSubComponentID,
                 varOrganizationLanguageID,
                 varLoginLanguageid,
                 varLoginUserid,
                 varReceivedFinishJobDetailID,
                 varReferenceID,
                 varReceivedFinishJobID,
                 varOrganizationUnitID,
                 varRefDocSoftwaresubcomponentID,
                 varRefDocID,
                 varRefDocReferenceID,
                 varCustomerID,
                 varCustomerBranchID,
                 varJobEntryNo
                );

            return Sql_MyDataSet;
        }
        #endregion

        #region PP_TOpeningBalanceDocument

        [WebMethod]
        public int PP_TOpeningBalanceDocument_Save_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varReferenceID,
                short varModuleSoftwareSubcomponentID,
                int varModuleID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TOpeningBalanceDocument();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_TOpeningBalanceDocument.Save_Detail_Information(Session, (short)(varSoftwareSubcomponentID), varReferenceID, varModuleSoftwareSubcomponentID, varModuleID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        [WebMethod]
        public DataSet PP_TOpeningBalanceDocument_Search_Detail_Information
        (
            byte varLoginLanguageID,
            int varLoginUserID,
            int varReferenceID,
            short varModuleSoftwareSubcomponentID,
            int varModuleID
        )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TOpeningBalanceDocument();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TOpeningBalanceDocument.Search_Detail_Information(varLoginLanguageID, varLoginUserID, varReferenceID, varModuleSoftwareSubcomponentID, varModuleID);
            return Sql_MyDataSet;
        }

        #endregion

        #region PP_TJobIssueForProcessing


        [WebMethod]
        public int PP_TJobIssueForProcessing_Insert
            (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginReferenceID,
            byte varLoginLanguageID,
            int varNumberingsystemDetailID,
            string varTransactionNumber,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            int varSupplierID,
            byte varIssuingReceivingModeID,
            int varDeliveryBoyEmployeeID,
            int varCourierID,
            string varOutGogingTrackingNo,
            int varCreatedbyID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            out string varJobIssueForProcessingTransactionNumber,
            out int varJobIssueForProcessingID,
            out int varJobIssueForProcessingReferenceID,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobIssueForProcessing();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobIssueForProcessing.Insert(
                 (short)varSoftwareSubComponentID,
                 varLoginRoleTypeID,
                 varLoginOrganizationUnitID,
                 varLoginReferenceID,
                 varLoginLanguageID,
                 varNumberingsystemDetailID,
                 varTransactionNumber,
                 varTransactionDate,
                 varReferenceEntryNumber,
                 varEntryDate,
                 varSupplierID,
                 varIssuingReceivingModeID,
                 varDeliveryBoyEmployeeID,
                 varCourierID,
                 varOutGogingTrackingNo,
                 varCreatedbyID,
                 varModifyByID,
                 varAutomaticNumberingSystem,
                 out varJobIssueForProcessingTransactionNumber,
                 out varJobIssueForProcessingID,
                 out varJobIssueForProcessingReferenceID,
                 SQL_MyDataSet_Detail_Information);

        }

        [WebMethod]
        public int PP_TJobIssueForProcessing_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varJobIssueForProcessingID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSupplierID,
                byte varIssuingReceivingModeID,
                int varDeliveryBoyEmployeeID,
                int varCourierID,
                string varOutGogingTrackingNo,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobIssueForProcessing();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobIssueForProcessing.Update(
                 (short)varSoftwareSubComponentID,
                 varJobIssueForProcessingID,
                 varReferenceID,
                 varTransactionNumber,
                 varTransactionDate,
                 varReferenceEntryNumber,
                 varEntryDate,
                 varSupplierID,
                 varIssuingReceivingModeID,
                 varDeliveryBoyEmployeeID,
                 varCourierID,
                 varOutGogingTrackingNo,
                 varModifyByID,
                 varAutomaticNumberingSystem,
                 SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_TJobIssueForProcessing_Delete
            (
                int varJobIssueForProcessingID,
                int varReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobIssueForProcessing();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobIssueForProcessing.Delete(varJobIssueForProcessingID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TJobIssueForProcessing_Search
            (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            short varLoginUserid,
            int varJobIssueForProcessingID,
            int varReferenceID,
            int varNumberingsystemDetailID,
            string varTransactionNumber,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            int varSupplierID,
            byte varIssuingReceivingModeID,
            int varDeliveryBoyEmployeeID,
            int varCourierID,
            string varOutGogingTrackingNo,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter,
            DateTime varStartDate,
            DateTime varEndDate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobIssueForProcessing();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobIssueForProcessing.Search(
                (short)varSoftwareSubComponentID,
                 varOrganizationLanguageID,
                 varLoginLanguageid,
                 varLoginRoleTypeID,
                 varLoginOrganizationUnitID,
                 varLoginUserid,
                 varJobIssueForProcessingID,
                 varReferenceID,
                 varNumberingsystemDetailID,
                 varTransactionNumber,
                 varTransactionDate,
                 varReferenceEntryNumber,
                 varEntryDate,
                 varSupplierID,
                 varIssuingReceivingModeID,
                 varDeliveryBoyEmployeeID,
                 varCourierID,
                 varOutGogingTrackingNo,
                 out returnDataSet,
                 out returnDataAdapter,
                 varStartDate,
                 varEndDate
                 );
        }


        [WebMethod]
        public DataSet PP_TJobIssueForProcessing_Search_Detail_Information
        (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varLoginUserid,
            int varJobIssueForProcessingDetailID,
            int varReferenceID,
            int varJobIssueForProcessingID
        )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobIssueForProcessing();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobIssueForProcessing.Search_Detail_Information(
            (short)varSoftwareSubComponentID,
             varOrganizationLanguageID,
             varLoginLanguageid,
             varLoginUserid,
             varJobIssueForProcessingDetailID,
             varReferenceID,
             varJobIssueForProcessingID);

            return Sql_MyDataSet;
        }

        #endregion

        #region RPT_PP_JobProcessRegister

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_JobProcessRegister(System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, short varSoftwareSubComponentID, byte varOrganizationLanguageID, byte varLoginLanguageID, byte varRoleTypeID, int varOrganizationUnitID, int varLoginUserID, int varLoginReferenceID,
                    int varDepartmentID, int varEmployeeID, int varProcessID, string varFromProcessNo, string varToProcessNo, DateTime varStartDate, DateTime varEndDate, string varOrganizationUnit, string varDepartment, string varProcess, string varEmployee, byte varGroupByID, byte varOrderByID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_JobProcessRegister(Session, page, myReportDocument, varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varOrganizationUnitID, varLoginUserID, varLoginReferenceID, varDepartmentID, varEmployeeID, varProcessID, varFromProcessNo, varToProcessNo, varStartDate, varEndDate, varOrganizationUnit, varDepartment, varProcess, varEmployee, varGroupByID, varOrderByID);
        }

        #endregion

        #region Common GetImage

        [WebMethod]
        public byte[] GetImage
            (short varSoftwaresubcomponentID,
              int varModuleID,
              int varModuleReferenceID)
        {
            byte[] Image;
            Image = BL_ProductionPlanning.ProductionPlanning.Get_Image(varSoftwaresubcomponentID, varModuleID, varModuleReferenceID);
            return Image;
        }

        #endregion

        #region JobEntry_ModuleWise

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful JobEntry_ModuleWise

            (BL_Common.Common.Enum_SoftwareSubComponent varModuleSoftwaresubComponentID,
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

            return BL_ProductionPlanning.ProductionPlanning.JobEntry_ModuleWise(Session, (short)varModuleSoftwaresubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varProcessID, varJobEntryID, varJobEntryReferenceID, varProductID, varJobDesignID, varRequiredForSSCID, varJobEntryNo, varCodeDescription, varCustomerID, varIsGroupCustomer, varShowAll, out returnDataSet, out returnDataAdapter);


        }
        //Start...Srinivas
        public DataSet JobEntry_ModuleWise_New
           (BL_Common.Common.Enum_SoftwareSubComponent varModuleSoftwaresubComponentID,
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
            DataSet Sql_MyDataSet;
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.JobEntry_ModuleWise_New(Session, (short)varModuleSoftwaresubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varProcessID, varJobEntryID, varJobEntryReferenceID, varProductID, varJobDesignID, varRequiredForSSCID, varJobEntryNo, varCodeDescription, varCustomerID, varIsGroupCustomer, varShowAll);
            return Sql_MyDataSet;
        }
        //End...Srinivas

        #endregion

        #region PP_MCustomer_AccountInformation


        [WebMethod]
        public int PP_MCustomer_AccountInformation_Insert
            (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varCustomerID,
            int varCompanyID,
            int varGeneralLedgerAccountID,
            string varReferenceCode,
            int varCreditProfileID,
            bool varExternalBlock,
            bool varOrderBlock,
            bool varDeliveryBlock,
            bool varBillingBlock,
            bool varBlockSalesSupport,
            short varCreatedbyID,
            short varModifyByID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AccountInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AccountInformation.Insert(
                 (short)varSoftwareSubComponentID,
                 varCustomerID,
                 varCompanyID,
                 varGeneralLedgerAccountID,
                 varReferenceCode,
                 varCreditProfileID,
                 varExternalBlock,
                 varOrderBlock,
                 varDeliveryBlock,
                 varBillingBlock,
                 varBlockSalesSupport,
                 varCreatedbyID,
                 varModifyByID);

        }

        [WebMethod]
        public int PP_MCustomer_AccountInformation_Update
            (
            int varCustomerID,
            int varCompanyID,
            int varGeneralLedgerAccountID,
            string varReferenceCode,
            int varCreditProfileID,
            bool varExternalBlock,
            bool varOrderBlock,
            bool varDeliveryBlock,
            bool varBillingBlock,
            bool varBlockSalesSupport,
            short varModifyByID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AccountInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AccountInformation.Update(
                 varCustomerID,
                 varCompanyID,
                 varGeneralLedgerAccountID,
                 varReferenceCode,
                 varCreditProfileID,
                 varExternalBlock,
                 varOrderBlock,
                 varDeliveryBlock,
                 varBillingBlock,
                 varBlockSalesSupport,
                 varModifyByID);
        }

        [WebMethod]
        public int PP_MCustomer_AccountInformation_Delete
            (
                int varCustomerID,
                int varCompanyID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AccountInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AccountInformation.Delete(varCustomerID, varCompanyID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomer_AccountInformation_Search
            (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varCustomerID,
            int varCompanyID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AccountInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AccountInformation.Search(
                (short)varSoftwareSubComponentID,
                varOrganizationLanguageID,
                varLoginLanguageid,
                varCustomerID,
                varCompanyID, out returnDataSet,
                 out returnDataAdapter);
        }
        #endregion


        #region PP_MSupplier_AccountInformation


        [WebMethod]
        public int PP_MSupplier_AccountInformation_Insert
            (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varSupplierID,
            int varCompanyID,
            int varGeneralLedgerAccountID,
            bool varOrderBlock,
            bool varDeliveryBlock,
            bool varBillingBlock,
            bool varBlockSalesSupport,
            int varCreatedbyID,
            int varModifyByID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier_AccountInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier_AccountInformation.Insert(
                 (short)varSoftwareSubComponentID,
                 varSupplierID,
                 varCompanyID,
                 varGeneralLedgerAccountID,
                 varOrderBlock,
                 varDeliveryBlock,
                 varBillingBlock,
                 varBlockSalesSupport,
                 varCreatedbyID,
                 varModifyByID);

        }

        [WebMethod]
        public int PP_MSupplier_AccountInformation_Update
            (
            int varSupplierID,
            int varCompanyID,
            int varGeneralLedgerAccountID,
            bool varOrderBlock,
            bool varDeliveryBlock,
            bool varBillingBlock,
            bool varBlockSalesSupport,
            int varModifyByID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier_AccountInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier_AccountInformation.Update(
                 varSupplierID,
                 varCompanyID,
                 varGeneralLedgerAccountID,
                 varOrderBlock,
                 varDeliveryBlock,
                 varBillingBlock,
                 varBlockSalesSupport,
                 varModifyByID);
        }

        [WebMethod]
        public int PP_MSupplier_AccountInformation_Delete
            (
                int varSupplierID,
                int varCompanyID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier_AccountInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier_AccountInformation.Delete(varSupplierID, varCompanyID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MSupplier_AccountInformation_Search
            (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varSupplierID,
            int varCompanyID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSupplier_AccountInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSupplier_AccountInformation.Search(
                (short)varSoftwareSubComponentID,
                varOrganizationLanguageID,
                varLoginLanguageid,
                varSupplierID,
                varCompanyID, out returnDataSet,
                 out returnDataAdapter);
        }
        #endregion

        #region PP_MDownload

        [WebMethod]
        public DataSet PP_MDownload_Search
            (
            int varCustomerID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MDownload();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MDownload.Search
                (
                    varCustomerID
                );
            return Sql_MyDataSet;
        }

        #endregion

        #region RPT_PP_JobOutRegister

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_JobOutRegister(System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, short varSoftwareSubComponentID, byte varOrganizationLanguageID, byte varLoginLanguageID, byte varRoleTypeID, int varOrganizationUnitID, int varLoginUserID, int varLoginReferenceID,
                    string varTrackingNo, int varDeliveryBoyID, int varCourierID, string varFromJobOutNo, string varToJobOutNo, DateTime varStartDate, DateTime varEndDate, string varOrganizationUnit, string varDeliveryBoy, string varCourier, byte varGroupByID, byte varOrderByID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_JobOutRegister(Session, page, myReportDocument, varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varOrganizationUnitID, varLoginUserID, varLoginReferenceID,
                    varTrackingNo, varDeliveryBoyID, varCourierID, varFromJobOutNo, varToJobOutNo, varStartDate, varEndDate, varOrganizationUnit, varDeliveryBoy, varCourier, varGroupByID, varOrderByID);
        }

        #endregion

        #region RPT_PP_JobEntryRegister

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_JobEntryRegister(System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, short varSoftwareSubComponentID, byte varOrganizationLanguageID, byte varLoginLanguageID, byte varRoleTypeID, int varOrganizationUnitID, int varLoginUserID, int varLoginReferenceID,
                    short varJobTypeSoftwareSubComponentID, int varCustomerID, int varReferenceCustomerID,
            int varDoctorID, int varCustomerOfficeID, string varFromImpressionNo, bool varViewAllSister, int varCourierID, string varIncomingAWBNo, string varToImpressionNo, DateTime varStartDate, DateTime varEndDate, string varOrganizationUnit, string varJobType, string varBranch, string varCustomer, string varReferenceCustomer, string varDoctor, byte varGroupByID, byte varOrderByID, DataSet varDataSet, byte varSituationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_JobEntryRegister(Session, page, myReportDocument, varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varOrganizationUnitID, varLoginUserID, varLoginReferenceID,
                    varJobTypeSoftwareSubComponentID, varCustomerID, varReferenceCustomerID, varDoctorID, varCourierID, varIncomingAWBNo, varViewAllSister, varCustomerOfficeID, varFromImpressionNo, varToImpressionNo, varStartDate, varEndDate, varOrganizationUnit, varJobType, varBranch, varCustomer, varReferenceCustomer, varDoctor, varGroupByID, varOrderByID, varDataSet, varSituationID);
        }


        #endregion

        #region RPT_PP_JobEntryRegister_laxmidental

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_JobEntryRegister_laxmidental
        (System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varLoginReferenceID,
            short varJobTypeSoftwareSubComponentID,
            int varCustomerID,
            int varReferenceCustomerID,
            int varDoctorID,
            int varCourierID,
            string varIncomingAWBNo,
            bool varViewAllSister,
            int varBranchID,
            string varFromTransactionNumber,
            string varToTransactionNumber,
            DateTime varStartDate,
            DateTime varEndDate,
            string varDataSetName,
            string varTableName,
            DataSet varxmltext,
            byte varSituationID,
            string varCustomerarea,
            string varCustomer,
            string varOrganizationUnit,
            string varJobType,
            string varCustomerOffice,
            string varFromImpressionNo,
            string varToImpressionNo,
            string varReferenceCustomer,
            string varDoctor,
            bool varDiscard
         )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_JobEntryRegister_laxmidental(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varLoginReferenceID, varJobTypeSoftwareSubComponentID, varCustomerID, varReferenceCustomerID, varDoctorID, varCourierID, varIncomingAWBNo, varViewAllSister, varBranchID, varFromTransactionNumber, varToTransactionNumber, varStartDate, varEndDate, varDataSetName, varTableName, varxmltext, varSituationID, varCustomerarea, varCustomer, varOrganizationUnit, varJobType, varCustomerOffice, varFromImpressionNo, varToImpressionNo, varReferenceCustomer, varDoctor, varDiscard);
        }


        #endregion

        #region RPT_PP_JobEntryRegister_Portal

        [WebMethod]
        public DataSet Show_RPT_PP_JobEntryRegister_Portal(
            System.Web.SessionState.HttpSessionState Session, Page page,
            short varSoftwareSubComponentID,
            byte varLoginRoleTypeID,
            int varLoginUserid,
            int varCustomerID,
            int varBranchID,
            int varDoctorID,
            DateTime varStartDate,
            DateTime varEndDate,
            byte varSituationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_JobEntryRegister_Portal(Session, page,
                (short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginUserid, varCustomerID, varBranchID, varDoctorID,
                 varStartDate, varEndDate, varSituationID);
        }



        #endregion
        #region Show_CasesCommunication_Portal

        [WebMethod]
        public DataSet Show_CasesCommunication_Portal(
            System.Web.SessionState.HttpSessionState Session, Page page,
            short varSoftwareSubComponentID,
            byte varLoginRoleTypeID,
            int varLoginUserid,
            int varCustomerID,
            int varBranchID,
            int varDoctorID,
            DateTime varStartDate,
            DateTime varEndDate,
            byte varSituationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_CasesCommunication_Portal(Session, page,
                (short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginUserid, varCustomerID, varBranchID, varDoctorID,
                 varStartDate, varEndDate, varSituationID);
        }



        #endregion
        #region RPT_PP_RedoJobEntryRegister_Portal

        [WebMethod]
        public DataSet Show_RPT_PP_RedoJobRegister_Portal(
            System.Web.SessionState.HttpSessionState Session, Page page,
            short varSoftwareSubComponentID,
            byte varLoginRoleTypeID,
            int varLoginUserid,
            int varCustomerID,
            int varBranchID,
            int varDoctorID,
            DateTime varStartDate,
            DateTime varEndDate,
            byte varSituationID,
            int varRedoReasonID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_RedoJobRegister_Portal(Session, page,
                (short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginUserid, varCustomerID, varBranchID, varDoctorID,
                 varStartDate, varEndDate, varSituationID, varRedoReasonID);
        }


        #endregion

        #region RPT_PP_CollectionJobRegister

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_CollectionJobRegister(System.Web.SessionState.HttpSessionState Session, System.Web.UI.Page page, ReportDocument myReportDocument, short varSoftwareSubComponentID, byte varOrganizationLanguageID, byte varLoginLanguageID, byte varRoleTypeID, int varOrganizationUnitID, int varLoginUserID, int varReferenceID,
                    int varCustomerID, int varCourierID, int varDeliveryBoyID, byte varCollectionModeID, string varTrackingNo, int varCustomerOfficeID, string varFromTransactionNo, string varToTransactionNo, DateTime varStartDate, DateTime varEndDate, string varOrganizationUnit, string varCourier, string varCollectingMode, string varDeliverBoy, string varCustomer, string varTrackingNumber, string varBranch, byte varGroupByID, byte varOrderByID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_CollectionJobRegister(Session, page, myReportDocument, varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varOrganizationUnitID, varLoginUserID, varReferenceID,
                    varCustomerID, varCourierID, varDeliveryBoyID, varCollectionModeID, varTrackingNo, varCustomerOfficeID, varFromTransactionNo, varToTransactionNo, varStartDate, varEndDate, varOrganizationUnit, varCourier, varCollectingMode, varDeliverBoy, varCustomer, varTrackingNumber, varBranch, varGroupByID, varOrderByID);
        }

        #endregion

        #region RPT_PP_PriceList_Register

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_PriceList_Register(System.Web.SessionState.HttpSessionState Session, System.Web.UI.Page page, ReportDocument myReportDocument, short varSoftwareSubComponentID, byte varOrganizationLanguageID, byte varLoginLanguageID, int varParentPriceListID, int varCurrencyID, int varPriceListTypeID, int varProductID, int varProductCategoryID, DateTime varDate, string varPriceList, string varProduct, string varProductCategory)//, DateTime varStartDate, DateTime varEndDate)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_PriceList_Register(Session, page, myReportDocument, varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varParentPriceListID, varCurrencyID, varPriceListTypeID, varProductID, varProductCategoryID, varDate, varPriceList, varProduct, varProductCategory);//, varStartDate, varEndDate);
        }

        #endregion

        #region RPT_PP_DispatchJobProcessRegister

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_DispatchJobProcessRegister(System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, short varSoftwareSubComponentID, byte varOrganizationLanguageID, byte varLoginLanguageID, byte varRoleTypeID, int varOrganizationUnitID, int varLoginUserID, int varLoginReferenceID,
                    int varSupplierID, byte varDispatchModeID, int varDeliveryBoyID, int varCourierID, DateTime varStartDate, DateTime varEndDate, string varOrganizationUnit, string varRecieveGroupSupplier, string varDeliveryBoy, string varDispatchMode, string varCourier, string varTrackingNo, byte varGroupByID, byte varOrderByID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_DispatchJobProcessRegister(Session, page, myReportDocument, varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varOrganizationUnitID, varLoginUserID, varLoginReferenceID,
                    varSupplierID, varDispatchModeID, varDeliveryBoyID, varCourierID, varStartDate, varEndDate, varOrganizationUnit, varRecieveGroupSupplier, varDeliveryBoy, varDispatchMode, varCourier, varTrackingNo, varGroupByID, varOrderByID);
        }

        #endregion

        #region RPT_PP_JobInRegister

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_JobInRegister(System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, short varSoftwareSubComponentID, byte varOrganizationLanguageID, byte varLoginLanguageID, byte varRoleTypeID, int varOrganizationUnitID, int varLoginUserID, int varLoginReferenceID,
                    int varCourierID, string varTrackingNo, int varDeliveryBoyEmployeeID, string varFromJobInNo, string varToJobInNo, DateTime varStartDate, DateTime varEndDate,
                    string varOrganizationUnit, string varDeliveryBoy, string varCourier, byte varGroupByID, byte varOrderByID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_JobInRegister(Session, page, myReportDocument, varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varOrganizationUnitID, varLoginUserID, varLoginReferenceID,
                    varCourierID, varTrackingNo, varDeliveryBoyEmployeeID, varFromJobInNo, varToJobInNo, varStartDate, varEndDate,
                    varOrganizationUnit, varDeliveryBoy, varCourier, varGroupByID, varOrderByID);
        }

        #endregion

        #region Pending_JobOutRegister

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Pending_JobOutRegister(System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, short varSoftwareSubComponentID, byte varOrganizationLanguageID, byte varLoginLanguageID, byte varRoleTypeID, int varOrganizationUnitID, int varLoginUserID, int varLoginReferenceID,
                    short varJobTypeSoftwaresubComponentID, int varCustomerID, DateTime varStartDate, DateTime varEndDate, string varOrganizationUnit, string varJobType, string varCustomer, byte varGroupByID, byte varOrderByID, DataSet varDataSet, byte varSituationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Pending_JobOutRegister(Session, page, myReportDocument, varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varOrganizationUnitID, varLoginUserID, varLoginReferenceID,
                    varJobTypeSoftwaresubComponentID, varCustomerID, varStartDate, varEndDate, varOrganizationUnit, varJobType, varCustomer, varGroupByID, varOrderByID, varDataSet, varSituationID);
        }

        #endregion

        //#region RPT_PP_MaterialBalanceInfoRegister

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_MaterialBalanceInfoRegister(System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, short varSoftwareSubComponentID, byte varOrganizationLanguageID, byte varLoginLanguageID, byte varRoleTypeID, int varOrganizationUnitID, short varLoginUserID, int varLoginReferenceID,
        //            string varTransactionNo, int varCourierID, string varTrackingNo, int varDeliveryBoyEmployeeID, DateTime varStartDate, DateTime varEndDate,
        //            string varOrganizationUnit, string varDeliveryType, string varDeliveryBoy, string varCourier, string varJobInNo, byte varGroupByID, byte varOrderByID)
        //{
        //    BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
        //    return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_MaterialBalanceInfoRegister(Session, page, myReportDocument, varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varOrganizationUnitID, varLoginUserID, varLoginReferenceID,
        //            varTransactionNo, varCourierID, varTrackingNo, varDeliveryBoyEmployeeID, varStartDate, varEndDate,
        //            varOrganizationUnit, varDeliveryType, varDeliveryBoy, varCourier, varJobInNo, varGroupByID, varOrderByID);
        //}

        //#endregion

        #region RPT_PP_Customer_Invoice_Register

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Customer_Invoice_Register(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varRoleTypeID,
            int varOrganizationUnitID,
            int varLoginUserID,
            int varLoginReferenceID,
            int varCustomerID,
            int varCustomerOfficeID,
            string varFromJobEntryNo,
            string varToJobEntryNo,
            DateTime varStartDate,
            DateTime varEndDate,
            bool varIncludeSisterConcern,
            string varDoctor,
            string varCustomer,
            string varCustomerOffice,
                byte varGroupByID,
                byte varOrderByID,
            int varDoctorID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Customer_Invoice_Register(Session, page, myReportDocument, varSoftwareSubComponentID, varOrganizationLanguageID,
                varLoginLanguageID, varRoleTypeID, varOrganizationUnitID, varLoginUserID, varLoginReferenceID,
                varCustomerID, varCustomerOfficeID, varFromJobEntryNo, varToJobEntryNo, varStartDate, varEndDate, varIncludeSisterConcern,
                varDoctor, varCustomer, varCustomerOffice, varGroupByID, varOrderByID, varDoctorID);
        }

        [WebMethod]
        public DataSet Show_RPT_PP_Customer_Invoice_Register1(
            System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varRoleTypeID,
            int varOrganizationUnitID,
            short varLoginUserID,
            int varLoginReferenceID,
            int varCustomerID,
            int varCustomerOfficeID,
            string varFromJobEntryNo,
            string varToJobEntryNo,
            DateTime varStartDate,
            DateTime varEndDate,
            bool varIncludeSisterConcern,
            string varDoctor,
            string varCustomer,
            string varCustomerOffice,
                byte varGroupByID,
                byte varOrderByID,
            int varDoctorID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Customer_Invoice_Register1(Session, varSoftwareSubComponentID, varOrganizationLanguageID,
                varLoginLanguageID, varRoleTypeID, varOrganizationUnitID, varLoginUserID, varLoginReferenceID,
                varCustomerID, varCustomerOfficeID, varFromJobEntryNo, varToJobEntryNo, varStartDate, varEndDate, varIncludeSisterConcern,
                varDoctor, varCustomer, varCustomerOffice, varGroupByID, varOrderByID, varDoctorID);
        }


        [WebMethod]
        public DataSet Show_RPT_PP_Customer_Invoice_Statement(
            System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varRoleTypeID,
            int varLoginUserID,
            int varLoginReferenceID,
            int varCustomerID,
            int varCustomerOfficeID,
            string varFromJobEntryNo,
            string varToJobEntryNo,
            DateTime varStartDate,
            DateTime varEndDate,
            bool varIncludeSisterConcern,
            string varDoctor,
            string varCustomer,
            string varCustomerOffice,
            int ReportType,
            byte varGroupByID,
            byte varOrderByID,
            int varDoctorID,
            int varCompanyID,
            string varSelectedOU,
            bool varAllOUs

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Customer_Invoice_Statement(Session, varSoftwareSubComponentID, varOrganizationLanguageID,
                varLoginLanguageID, varRoleTypeID, varLoginUserID, varLoginReferenceID,
                varCustomerID, varCustomerOfficeID, varFromJobEntryNo, varToJobEntryNo, varStartDate, varEndDate, varIncludeSisterConcern,
                varDoctor, varCustomer, varCustomerOffice, ReportType, varGroupByID, varOrderByID, varDoctorID, varCompanyID, varSelectedOU, varAllOUs);
        }
        #endregion

        #region RPT_PP_TInvoiceStatement_Portal

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_TInvoiceStatement_Portal(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varRoleTypeID,
            int varOrganizationUnitID,
            int varLoginUserID,
            int varLoginReferenceID,
            int varCustomerID,
            int varCustomerOfficeID,
            string varFromJobEntryNo,
            string varToJobEntryNo,
            DateTime varStartDate,
            DateTime varEndDate,
            bool varIncludeSisterConcern,
            string varDoctor,
            string varCustomer,
            string varCustomerOffice,
            byte varGroupByID,
            byte varOrderByID,
            int varDoctorID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_TInvoiceStatement_Portal(Session, page, myReportDocument, varSoftwareSubComponentID, varOrganizationLanguageID,
                varLoginLanguageID, varRoleTypeID, varOrganizationUnitID, varLoginUserID, varLoginReferenceID,
                varCustomerID, varCustomerOfficeID, varFromJobEntryNo, varToJobEntryNo, varStartDate, varEndDate, varIncludeSisterConcern,
                varDoctor, varCustomer, varCustomerOffice, varGroupByID, varOrderByID, varDoctorID);
        }

        [WebMethod]
        public DataSet Show_RPT_PP_TInvoiceStatement_Portal1(
            System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varRoleTypeID,
            int varOrganizationUnitID,
            short varLoginUserID,
            int varLoginReferenceID,
            int varCustomerID,
            int varCustomerOfficeID,
            string varFromJobEntryNo,
            string varToJobEntryNo,
            DateTime varStartDate,
            DateTime varEndDate,
            bool varIncludeSisterConcern,
            string varDoctor,
            string varCustomer,
            string varCustomerOffice,
            byte varGroupByID,
            byte varOrderByID,
            int varDoctorID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_TInvoiceStatement_Portal1(Session, varSoftwareSubComponentID, varOrganizationLanguageID,
                varLoginLanguageID, varRoleTypeID, varOrganizationUnitID, varLoginUserID, varLoginReferenceID,
                varCustomerID, varCustomerOfficeID, varFromJobEntryNo, varToJobEntryNo, varStartDate, varEndDate, varIncludeSisterConcern,
                varDoctor, varCustomer, varCustomerOffice, varGroupByID, varOrderByID, varDoctorID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Get_InvoiceStatement_Portal(
            System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varRoleTypeID,
            int varOrganizationUnitID,
            int varLoginUserID,
            int varLoginReferenceID,
            int varCustomerID,
            int varCustomerOfficeID,
            string varFromJobEntryNo,
            string varToJobEntryNo,
            DateTime varStartDate,
            DateTime varEndDate,
            bool varIncludeSisterConcern,
            string varDoctor,
            string varCustomer,
            string varCustomerOffice,
                byte varGroupByID,
                byte varOrderByID,
            int varDoctorID,

            byte varSituationID,
            out DataSet returnDataSet
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCustomerInvoice();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCustomerInvoice.Get_InvoiceStatement_Portal(Session, varSoftwareSubComponentID, varOrganizationLanguageID,
                varLoginLanguageID, varRoleTypeID, varOrganizationUnitID, varLoginUserID, varLoginReferenceID,
                varCustomerID, varCustomerOfficeID, varFromJobEntryNo, varToJobEntryNo, varStartDate, varEndDate, varIncludeSisterConcern,
                varDoctor, varCustomer, varCustomerOffice, varGroupByID, varOrderByID, varDoctorID, varSituationID, out returnDataSet);
        }
        #endregion

        #region RPT_PP_JobDeliveryRegister

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_JobDeliveryRegister(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
              short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varRoleTypeID,
                int varOrganizationUnitID,
                int varLoginUserID,
                int varLoginReferenceID, byte varJobDeliveryTypeID,
                int varCustomerID, int varReferenceCustomerID,
                int varDoctorID, int varBranchID,
                int varCourierID, int varDeliveryBoyID,
                string varFromJobDeliveryNo, string varToJobDeliveryNo,
                DateTime varStartDate,
                DateTime varEndDate,
                string varOrganizationUnit,
                string varDeliveryType,
                string varDeliveryBoy,
                string varCourier,
                string varTrackingNo,
                string varCustomer,
                string varReferenceCustomer,
                string varDoctor,
                string varBranch,
                byte varGroupByID,
                byte varOrderByID,
                DataSet varDataSet,
                byte varSituationID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_JobDeliveryRegister(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varOrganizationUnitID,
                varLoginUserID, varLoginReferenceID, varJobDeliveryTypeID,
                varCustomerID, varReferenceCustomerID, varDoctorID, varBranchID,
                varCourierID, varDeliveryBoyID,
                varFromJobDeliveryNo, varToJobDeliveryNo, varStartDate, varEndDate,
                varOrganizationUnit, varDeliveryType, varDeliveryBoy, varCourier, varTrackingNo,
                varCustomer, varReferenceCustomer, varDoctor, varBranch,
                varGroupByID, varOrderByID, varDataSet, varSituationID);
        }
        #endregion

        #region RPT_PP_TurnAroundDays

        [WebMethod]
        public DataSet Show_RPT_PP_TurnAroundDays(
            System.Web.SessionState.HttpSessionState Session,
                //Page page, ReportDocument myReportDocument,
                string varCenter,
                string varCustomerArea,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varCustomerID,
                int varReferenceCustomerID,
                int varDoctorID,
                int varBranchID,
                DateTime varFromDate,
                DateTime varToDate,
                byte varSituationID,
                string varCustomer,
                string varReferenceCustomer,
                string varDoctor,
                string varBranch,
                DataSet varDataSet
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_TurnAroundDays(Session, //page, myReportDocument,
                varCenter, varCustomerArea, varOrganizationLanguageID,
                                                                varLoginLanguageid, varCustomerID, varReferenceCustomerID, varDoctorID, varBranchID, varFromDate, varToDate, varSituationID,
                                                                varCustomer, varReferenceCustomer, varDoctor, varBranch, varDataSet);
        }
        #endregion

        #region RPT_PP_DueDate

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_DueDate(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
                string varCenter,
                string varCustomerArea,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varCustomerID,
                int varReferenceCustomerID,
                int varDoctorID,
                int varBranchID,
                string varCustomer,
                string varReferenceCustomer,
                string varDoctor,
                string varBranch,
                DateTime varFromDate,
                DateTime varToDate,
                byte varSituationID,
                DataSet varDataSet
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_DueDate(Session, page, myReportDocument, varCenter, varCustomerArea, varOrganizationLanguageID,
                                                                varLoginLanguageid, varCustomerID, varReferenceCustomerID, varDoctorID, varBranchID, varCustomer, varReferenceCustomer,
                                                                varDoctor, varBranch, varFromDate, varToDate, varSituationID, varDataSet);
        }
        #endregion

        #region RPT_PP_ReceiveFinishJob_Register

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_ReceiveFinishJob_Register(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
               short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varRoleTypeID,
                int varOrganizationUnitID,
                int varLoginUserID,
                int varLoginReferenceID,
                int varSupplierID,
                DateTime varStartDate,
                DateTime varEndDate,
                string varOrganizationUnit,
                string varSupplier,
                byte varGroupByID,
                byte varOrderByID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_ReceivedFinishJob_Register(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varOrganizationUnitID,
                varLoginUserID, varLoginReferenceID, varSupplierID, varStartDate, varEndDate,
                varOrganizationUnit, varSupplier, varGroupByID, varOrderByID);


        }
        #endregion

        #region RPT_PP_ReceiveFinishJob_Register

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_ExportRegister(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
               short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varRoleTypeID,
            int varOrganizationUnitID,
            int varLoginUserID,
            int varLoginReferenceID,
            int varCustomerAreaID,
            int varCustomerTerritoryID,
            DateTime varStartDate,
            DateTime varEndDate,
            string varCustomerArea,
            string varCustomerTerritory,
            byte varGroupByID,
            byte varOrderByID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_ExportRegister(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varOrganizationUnitID,
                varLoginUserID, varLoginReferenceID, varCustomerAreaID, varCustomerTerritoryID, varStartDate, varEndDate,
                varCustomerArea, varCustomerTerritory, varGroupByID, varOrderByID);


        }
        #endregion
        #region RPT_PP_JobReceivedForProcessing_Reg

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_JobReceivedForProcessing_Reg(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
               short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varRoleTypeID,
                int varOrganizationUnitID,
                int varLoginUserID,
                int varLoginReferenceID,
                int varIncomingCourierID,
                string varIncomingTrackingNo,
                DateTime varStartDate,
                DateTime varEndDate,
                string varOrganizationUnit,
                string varCourier,
                string varTrackingNo,
                byte varGroupByID,
                byte varOrderByID,
                DataSet varDataSet,
                byte varSituationID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_TJobReceivedForProcessing_Reg(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varOrganizationUnitID,
                varLoginUserID, varLoginReferenceID, varIncomingCourierID, varIncomingTrackingNo, varStartDate, varEndDate,
                varOrganizationUnit, varCourier, varTrackingNo, varGroupByID, varOrderByID, varDataSet, varSituationID);


        }
        #endregion

        #region RPT_PP_TMiscellaneousPurchase_Reg

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_TMiscellaneousPurchase_Reg(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
               short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserID,
                int varLoginReferenceID,
                int varPurchaseTypeID,
                byte varOneTimeRegularID,
                int varSupplierID,
                string varSupplierName,
                int varPayTermID,
                byte varDurationID,
                DateTime varStartDate,
                DateTime varEndDate,
                string varOrganizationUnit,
                string varPurchaseType,
                string varSupplierType,
                string varSupplier,
                string varPayTerm,
                byte varGroupByID,
                byte varOrderByID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_TMiscellaneousPurchase_Reg(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varLoginOrganizationUnitID,
                varLoginUserID, varLoginReferenceID, varPurchaseTypeID, varOneTimeRegularID, varSupplierID, varSupplierName, varPayTermID, varDurationID, varStartDate, varEndDate,
                varOrganizationUnit, varPurchaseType, varSupplierType, varSupplier, varPayTerm, varGroupByID, varOrderByID);


        }
        #endregion

        #region RPT_PP_Material_Balance_Info

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Material_Balance_Info(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
               byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserID,
                int varLoginReferenceID,
                int varMaterialID,
                int varCustomerID,
                string varMaterial,
                string varOrganizationUnit,
                string varCustomer,
                byte varGroupByID,
                byte varOrderByID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Material_Balance_Info(Session, page, myReportDocument,
                varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, varLoginReferenceID,
                varCustomerID, varMaterialID, varMaterial, varOrganizationUnit, varCustomer, varGroupByID, varOrderByID);
        }
        #endregion

        #region RPT_PP_CustomerStatement_Reg

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_CustomerStatement_Reg(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            short varLoginUserID,
            int varLoginReferenceID,
            string varFromCustomerCode,
            string varToCustomerCode,
            bool varIncludeSysterConcern,
            bool varIncludeZeroBalance,
            string varCustomerGroup,
            string varFromCustomer,
            string varToCustomer
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_CustomerStatement_Reg(Session, page, myReportDocument,
                varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, varLoginReferenceID,
                varFromCustomerCode, varToCustomerCode, varIncludeSysterConcern, varIncludeZeroBalance, varCustomerGroup, varFromCustomer, varToCustomer);
        }
        #endregion

        #region RPT_PP_TAccountStatement_Reg

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_TAccountStatement_Reg(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varLoginCompanyID,
            int varReferenceID,
            int varAccountGroupID,
            string varFromAccount,
            string varToAccount,
            DateTime varStartDate,
            DateTime varEndDate,
            bool varIncludezerobalance,
            //bool varIncludeSysterConcern,
            string varAccountGroup,
            byte varGroupByID,
            byte varOrderByID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_TAccountStatement_Reg(Session, page, myReportDocument,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varLoginCompanyID, varReferenceID,
                varAccountGroupID, varFromAccount, varToAccount, varStartDate, varEndDate, varIncludezerobalance, varAccountGroup,
                 varGroupByID, varOrderByID);
        }
        #endregion

        //#region RPT_PP_TJobReceivedForProcessing_Reg

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_JobReceivedForProcessing_Reg(
        //    System.Web.SessionState.HttpSessionState Session,
        //    Page page, ReportDocument myReportDocument,
        //     short varSoftwareSubComponentID,
        //    byte varOrganizationLanguageID,
        //    byte varLoginLanguageID,
        //    byte varLoginRoleTypeID,
        //    int varLoginOrganizationUnitID,
        //    short varLoginUserID,
        //    int varLoginReferenceID,
        //    int varIncomingCourierID,
        //    string varIncomingTrackingNo,
        //    DateTime varStartDate,
        //    DateTime varEndDate,
        //    string varOrganizationUnit,
        //    string varIncomingCourier,
        //    string varTrackingNo,
        //    byte varGroupByID,
        //    byte varOrderByID
        //    )
        //{
        //    BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
        //    return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_JobReceivedForProcessing_Reg(Session, page, myReportDocument,
        //        varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, 
        //        varLoginReferenceID, varIncomingCourierID, varIncomingTrackingNo, varStartDate, varEndDate, varOrganizationUnit, varIncomingCourier, varTrackingNo,
        //        varGroupByID,varOrderByID);
        //}
        //#endregion


        #region RPT_PP_TSalesAnalysis

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_TSalesAnalysis(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            short varModuleSoftwareSubComponentID,
            DateTime varStartDate,
            DateTime varEndDate,
            DateTime varCompareStartDate,
            DateTime varCompareEndDate,
            int varCustomerID,
            string varRecord,
            bool varCompareWith,
            byte varGroupByID,
            byte varOrderByID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_TSalesAnalysis(Session, page, myReportDocument,
                 varOrganizationLanguageID, varLoginLanguageID, varModuleSoftwareSubComponentID, varStartDate, varEndDate, varCompareStartDate, varCompareEndDate, varCustomerID, varRecord, varCompareWith, varGroupByID, varOrderByID);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_TSalesAnalysis_New(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,

            int varReferenceID,
            int varLoginroletype,
            int varUserID,
            int varOrganizationUnitID,

            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            short varModuleSoftwareSubComponentID,
            DateTime varStartDate,
            DateTime varEndDate,
            DateTime varCompareStartDate,
            DateTime varCompareEndDate,
            int varCustomerID,
            string varRecord,
            bool varCompareWith,
            byte varGroupByID,
            byte varOrderByID,
            string varModule
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_TSalesAnalysis_New(Session, page, myReportDocument, varReferenceID, varLoginroletype, varUserID, varOrganizationUnitID,
                 varOrganizationLanguageID, varLoginLanguageID, varModuleSoftwareSubComponentID, varStartDate, varEndDate, varCompareStartDate, varCompareEndDate, varCustomerID, varRecord, varCompareWith, varGroupByID, varOrderByID, varModule);
        }
        #endregion

        #region PP_TProductRate
        [WebMethod]
        public DataSet PP_TProductRate_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserID,
            int varJobEntryID,
            int varJobEntryReferenceID,
            int varProductID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TProductRate();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TProductRate.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID,
            varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, varJobEntryID, varJobEntryReferenceID,
            varProductID, out returnDataSet, out returnDataAdapter);
        }
        #endregion

        #region PP_MCustomer_Customer_Search
        [WebMethod]
        public DataSet PP_MCustomer_Customer_Search
        (byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserID,
            int varLoginReferenceID,
            string varCodeDescription)
        {
            DataSet Sql_MyDataSet;
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.PP_MCustomer_Customer(varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, varLoginReferenceID, varCodeDescription);
            return Sql_MyDataSet;
        }
        #endregion

        #region PP_TQualityAssurance

        [WebMethod]
        public int PP_TQualityAssurance_Insert
            (short varSoftwareSubComponentID,
                DateTime varFeedbackDate,
                int varJobEntryReferenceID,
                int varJobEntryID,
                int varProductID,
                int varCreatedbyID,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information,
                out int varQualityAssuranceID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TQualityAssurance();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TQualityAssurance.Insert(varSoftwareSubComponentID, varFeedbackDate, varJobEntryReferenceID, varJobEntryID, varProductID, varCreatedbyID, varModifyByID, SQL_MyDataSet_Detail_Information, out varQualityAssuranceID);
        }

        [WebMethod]
        public int PP_TQualityAssurance_Update
            (short varSoftwareSubComponentID,
                int varQualityAssuranceID,
                int varJobEntryReferenceID,
                int varJobEntryID,
                int varProductID,
                int varModifyByID,
                 DateTime varFeedbackDate,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TQualityAssurance();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TQualityAssurance.Update(varSoftwareSubComponentID, varQualityAssuranceID, varJobEntryReferenceID, varJobEntryID, varProductID, varFeedbackDate, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_TQualityAssurance_Delete
            (int varQualityAssuranceID,
                int varJobEntryReferenceID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TQualityAssurance();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TQualityAssurance.Delete(varQualityAssuranceID, varJobEntryReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TQualityAssurance_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varQualityAssuranceID,
                int varJobEntryReferenceID,
                int varJobEntryID,
                int varProductID,
                int varCustomerID,
                short varModuleSoftwaresubComponentID,
                string varJobEntryNo,
                string varProduct,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TQualityAssurance();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TQualityAssurance.Search(Convert.ToInt16(varSoftwareSubComponentID), varOrganizationLanguageID, varLoginLanguageid, varQualityAssuranceID, varJobEntryReferenceID, varJobEntryID, varProductID, varCustomerID, varModuleSoftwaresubComponentID, varJobEntryNo, varProduct, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet PP_TQualityAssurance_Search_Detail_Information
                (byte varOrganizationLanguageID,
                    byte varLoginLanguageID,
                    int varLoginUserID,
                    int varQualityAssuranceID,
                    int varJobEntryReferenceID,
                    int varJobEntryID,
                    int varProductID,
                    int varCustomerID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TQualityAssurance();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TQualityAssurance.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageID, varLoginUserID, varQualityAssuranceID, varJobEntryReferenceID, varJobEntryID, varProductID, varCustomerID);
            return Sql_MyDataSet;
        }

        #endregion

        #region Show_RPT_PP_OrganizationUnitPerformanceAnalysis

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_OrganizationUnitPerformanceAnalysis
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, int varLoginReferenceID,
            int varLoginUserID, byte varLoginRoleTypeID, byte varLoginLanguageID, DateTime varStartDate, DateTime varEndDate,
            string varxmltext, DataSet XML_PP_MSearchScanDocumentDetail)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_OrganizationUnitPerformanceAnalysis(Session, page, myReportDocument, varLoginReferenceID, varLoginUserID, varLoginRoleTypeID, varLoginLanguageID, varStartDate, varEndDate, varxmltext, XML_PP_MSearchScanDocumentDetail);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_OrganizationUnitPerformanceAnalysis_New
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, int varLoginReferenceID,
            int varLoginUserID, byte varLoginRoleTypeID, byte varLoginLanguageID, DateTime varStartDate, DateTime varEndDate,
            string varxmltext, byte varReportTypeID, DataSet XML_PP_MSearchScanDocumentDetail)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_OrganizationUnitPerformanceAnalysis_New(Session, page, myReportDocument, varLoginReferenceID, varLoginUserID, varLoginRoleTypeID, varLoginLanguageID, varStartDate, varEndDate, varxmltext, varReportTypeID, XML_PP_MSearchScanDocumentDetail);
        }


        #endregion

        #region Show_RPT_PP_MonthlySalesAnalysis

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_MonthlySalesAnalysis
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, int varLoginReferenceID,
            int varLoginUserID, byte varLoginRoleTypeID, byte varLoginLanguageID, string varxmltext, DataSet XML_PP_MSearchScanDocumentDetail)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_MonthlySalesAnalysis(Session, page, myReportDocument, varLoginReferenceID, varLoginUserID, varLoginRoleTypeID, varLoginLanguageID, varxmltext, XML_PP_MSearchScanDocumentDetail);
        }


        #endregion


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_Customer_Analysis_Search
            (System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varReferenceID,
            int varLoginroletype,
            int varUserID,

            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            DateTime varStartDate,
            DateTime varEndDate,
            DateTime varCompareStartDate,
            DateTime varCompareEndDate,
            decimal varFromPercentage,
            decimal varToPercentage,
            bool varFall,
            byte varLevel,
            DataSet XML_PP_MSearchScanDocumentDetail

           )
        {

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Customer_Analysis(Session, page, myReportDocument, varReferenceID, varLoginroletype, varUserID, varOrganizationLanguageID, varLoginLanguageid, varStartDate, varEndDate, varCompareStartDate, varCompareEndDate, varFromPercentage, varToPercentage, varFall, varLevel, XML_PP_MSearchScanDocumentDetail);

            // return null;
        }

        [WebMethod]
        public DataSet Search_Detail
            (

            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDispatch();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDispatch.Search_Detail();
            return Sql_MyDataSet;
        }

        #region Show_RPT_PP_LabtechnicianPerformance

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_LabtechnicianPerformance
            (System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varLoginRoleTypeID,
            int varLoginUserid,
            int varReferenceID,
            int varDepartmentID,
            int varProcessID,
            int varEmployeeID,
            int varProductID,
            int varJobDesignID,
            DateTime varFromDate,
            DateTime varToDate,
            bool varDisplaySummary,
            short varSummaryOnSSCID,
            string varDepartment,
            string varProcess,
            string varEmployee, string varProduct,
            string varJobDesign,
            byte varGroupByID,
            byte varOrderByID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_LabtechnicianPerformance
                (Session, page, myReportDocument, varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginUserid, varReferenceID, varDepartmentID,
                    varProcessID, varEmployeeID, varProductID, varJobDesignID, varFromDate, varToDate, varDisplaySummary, varSummaryOnSSCID, varDepartment, varProcess, varEmployee, varProduct, varJobDesign, varGroupByID, varOrderByID);
        }

        [WebMethod]
        public DataSet PP_LabtechnicianPerformance_Report(

            int varLoginRoleTypeID,
            int varLoginUserID,
            int varLoginReferenceID, int varReporttype,
            int varDepartmentID,
            int varProcessID,
            int varEmployeeID,
            int varProductID,
            DateTime varFromDate,
            DateTime varToDate,
            int varSituationID,
            bool varShowTime, int varLocationID,
              bool varShowShift,
            bool varShowShiftNotMatched
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_LabtechnicianPerformance_Report
                (varLoginRoleTypeID, varLoginUserID, varLoginReferenceID, varReporttype, varDepartmentID, varProcessID,
                    varEmployeeID, varProductID, varFromDate, varToDate, varSituationID, varShowTime, varLocationID, varShowShift, varShowShiftNotMatched);
        }

        #endregion

        #region Show_RPT_PP_JobProcessAnalysis

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_JobProcessAnalysis
            (System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varLoginRoleTypeID,
            int varLoginUserid,
            int varReferenceID,
            int varDepartmentID,
            int varProcessID,
            int varProductID,
            DateTime varFromDate,
            DateTime varToDate,
            string varDepartment,
            string varProcess,
            string varProduct)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_JobProcessAnalysis
                (Session, page, myReportDocument, varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginUserid, varReferenceID, varDepartmentID,
                    varProcessID, varProductID, varFromDate, varToDate, varDepartment, varProcess, varProduct);
        }

        #endregion

        #region Show_RPT_PP_LabtechnicianPerformance_LD

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_LabtechnicianPerformance_LD
            (System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varLoginRoleTypeID,
            int varLoginUserid,
            int varReferenceID,
            int varDepartmentID,
            int varProcessID,
            int varEmployeeID,
            int varProductID,
            int varJobDesignID,
            DateTime varFromDate,
            DateTime varToDate,
            bool varDisplaySummary,
            short varSummaryOnSSCID,
            string varDepartment,
            string varProcess,
            string varEmployee, string varProduct,
            string varJobDesign,
            byte varGroupByID,
            byte varOrderByID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_LabtechnicianPerformance_LD
                (Session, page, myReportDocument, varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginUserid, varReferenceID, varDepartmentID,
                    varProcessID, varEmployeeID, varProductID, varJobDesignID, varFromDate, varToDate, varDisplaySummary, varSummaryOnSSCID, varDepartment, varProcess, varEmployee, varProduct, varJobDesign, varGroupByID, varOrderByID);
        }


        #endregion

        #region Show_RPT_PP_LabtechnicianPerformance_New

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_LabtechnicianPerformance_New
            (System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varLoginRoleTypeID,
            int varLoginUserid,
            int varReferenceID,
            int varDepartmentID,
            int varProcessID,
            int varEmployeeID,
            int varProductID,
            int varJobDesignID,
            DateTime varFromDate,
            DateTime varToDate,
            bool varDisplaySummary,
            short varSummaryOnSSCID,
            string varDepartment,
            string varProcess,
            string varEmployee, string varProduct,
            string varJobDesign,
            byte varGroupByID,
            byte varOrderByID,
            string varLoginOrganizationUnit)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_LabtechnicianPerformance_New
                (Session, page, myReportDocument, varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginUserid, varReferenceID, varDepartmentID,
                    varProcessID, varEmployeeID, varProductID, varJobDesignID, varFromDate, varToDate, varDisplaySummary, varSummaryOnSSCID, varDepartment, varProcess, varEmployee, varProduct, varJobDesign, varGroupByID, varOrderByID, varLoginOrganizationUnit);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_LabtechnicianPerformance_New_1
            (System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varLoginRoleTypeID,
            int varLoginUserid,
            int varReferenceID,
            int varDepartmentID,
            int varProcessID,
            int varEmployeeID,
            int varProductID,
            int varJobDesignID,
            DateTime varFromDate,
            DateTime varToDate,
            bool varDisplaySummary,
            short varSummaryOnSSCID,
            string varDepartment,
            string varProcess,
            string varEmployee, string varProduct,
            string varJobDesign,
            byte varGroupByID,
            byte varOrderByID,
            string varLoginOrganizationUnit,
            int varLocationID,
            bool varShowTime)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_LabtechnicianPerformance_New_1
                (Session, page, myReportDocument, varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginUserid, varReferenceID, varDepartmentID,
                    varProcessID, varEmployeeID, varProductID, varJobDesignID, varFromDate, varToDate, varDisplaySummary, varSummaryOnSSCID, varDepartment, varProcess, varEmployee, varProduct, varJobDesign, varGroupByID, varOrderByID, varLoginOrganizationUnit, varLocationID, varShowTime);
        }


        #endregion

        #region Show_RPT_PP_MonthlySalesAnalysis_Customer

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_MonthlySalesAnalysis_Customer
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, int varLoginReferenceID,
            int varLoginUserID, byte varLoginRoleTypeID, byte varLoginLanguageID, int varCustomerID, DateTime varStartDate)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_MonthlySalesAnalysis_Customer(Session, page, myReportDocument, varLoginReferenceID,
            varLoginUserID, varLoginRoleTypeID, varLoginLanguageID, varCustomerID, varStartDate);
        }


        #endregion

        #region RPT_PP_CustomerStatement

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_CustomerStatement(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            int varCustomerGroupID,
            string varFromCustomerCode,
            string varToCustomerCode,
            bool varIncludeSysterConcern,
            bool varIncludeZeroBalance,
             int varBranchID,
            int varDoctorID,
            DateTime varStartDate,
            DateTime varEndDate,
            bool varGetNewReport
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_CustomerStatement(Session, page, myReportDocument,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varCustomerGroupID,
                varFromCustomerCode, varToCustomerCode, varIncludeSysterConcern, varIncludeZeroBalance, varBranchID, varDoctorID, varStartDate, varEndDate, varGetNewReport);
        }
        #endregion

        #region RPT_PP_CustomerStatement_Portal

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_CustomerStatement_Portal(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            int varCustomerGroupID,
            string varFromCustomerCode,
            string varToCustomerCode,
            bool varIncludeSysterConcern,
            bool varIncludeZeroBalance,
             int varBranchID,
            int varDoctorID,
            DateTime varStartDate,
            DateTime varEndDate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_CustomerStatement_Portal(Session, page, myReportDocument,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varCustomerGroupID,
                varFromCustomerCode, varToCustomerCode, varIncludeSysterConcern, varIncludeZeroBalance, varBranchID, varDoctorID, varStartDate, varEndDate);
        }
        #endregion


        #region RPT_PP_Customer_Invoice_Summary

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Customer_Invoice_Summary(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            DateTime varStartDate,
            DateTime varEndDate,
            int varCustomerID,
            int varCustomerOfficeID,
            string varFromJobEntryNo,
            string varToJobEntryNo,
            int varDoctorID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Customer_Invoice_Summary(Session, page, myReportDocument,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varStartDate, varEndDate,
                varCustomerID, varCustomerOfficeID, varFromJobEntryNo, varToJobEntryNo, varDoctorID);
        }

        [WebMethod]
        public DataSet Show_RPT_PP_Customer_Invoice_Summary1(
            System.Web.SessionState.HttpSessionState Session,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            short varLoginUserid,
            int varReferenceID,
            DateTime varStartDate,
            DateTime varEndDate,
            int varCustomerID,
            int varCustomerOfficeID,
            string varFromJobEntryNo,
            string varToJobEntryNo,
            int varDoctorID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Customer_Invoice_Summary1(Session,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varStartDate, varEndDate,
                varCustomerID, varCustomerOfficeID, varFromJobEntryNo, varToJobEntryNo, varDoctorID);
        }
        #endregion

        #region RPT_PP_Customer_ConsolidatedStatement
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_PP_Customer_ConsolidatedStatement(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            DateTime varStartDate,
            DateTime varEndDate,
            int varCustomerID,
            int varCustomerOfficeID,
            string varFromJobEntryNo,
            string varToJobEntryNo,
            int varDoctorID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Customer_ConsolidatedStatement(Session, page, myReportDocument,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varStartDate, varEndDate,
                varCustomerID, varCustomerOfficeID, varFromJobEntryNo, varToJobEntryNo, varDoctorID);
        }

        [WebMethod]
        public DataSet RPT_PP_Customer_ConsolidatedStatement1(
            System.Web.SessionState.HttpSessionState Session,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            short varLoginUserid,
            int varReferenceID,
            DateTime varStartDate,
            DateTime varEndDate,
            int varCustomerID,
            int varCustomerOfficeID,
            string varFromJobEntryNo,
            string varToJobEntryNo,
            int varDoctorID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Customer_ConsolidatedStatement1(Session,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varStartDate, varEndDate,
                varCustomerID, varCustomerOfficeID, varFromJobEntryNo, varToJobEntryNo, varDoctorID);
        }
        #endregion

        #region RPT_PP_Customer_ConsolidatedStatement_Portal
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_PP_Customer_ConsolidatedStatement_Portal(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            DateTime varStartDate,
            DateTime varEndDate,
            int varCustomerID,
            int varCustomerOfficeID,
            string varFromJobEntryNo,
            string varToJobEntryNo,
            int varDoctorID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Customer_ConsolidatedStatement_Portal(Session, page, myReportDocument,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varStartDate, varEndDate,
                varCustomerID, varCustomerOfficeID, varFromJobEntryNo, varToJobEntryNo, varDoctorID);
        }
        #endregion

        #region Show_RPT_PP_CustomerInvoice

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_CustomerInvoice
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            int varCustomerInvoiceID,
            int varCustomerBranchID,
            int varCompanyID,
            int varRefCustomerBranchID,
            string varDataSetName,
            string varTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            byte varInvoiceReportType,
            DateTime varTransactionDate,
            int varCustomerID,
            string varTransactionNumber,
            string varOUName,
            string varImpressionNo,
            int varCityID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_CustomerInvoice(Session, page, myReportDocument, varSoftwareSubComponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID,
            varCustomerInvoiceID, varCustomerBranchID, varCompanyID, varRefCustomerBranchID, varDataSetName, varTableName,
            XML_PP_MSearchScanDocumentDetail, varInvoiceReportType, varTransactionDate, varCustomerID, varTransactionNumber, varOUName, varImpressionNo, varCityID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_CustomerInvoice_Commercial
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, 
                ReportDocument myReportDocument,
                int varOrganizationLanguageID,
                int varLoginLanguageID,
                int varLoginOrganizationUnitID,
                int varLoginUserID,
                int varCustomerInvoiceID,
                int varReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_CustomerInvoice_Commercial(Session, page, myReportDocument,
              varOrganizationLanguageID, varLoginLanguageID, varLoginOrganizationUnitID, varLoginUserID,  varCustomerInvoiceID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_CustomerInvoice_POD
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varLoginOrganizationUnitID,
            DateTime varInvoiceDate,
           string varTransactionNumber
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_CustomerInvoicePOD(Session, page, myReportDocument, varLoginOrganizationUnitID, varInvoiceDate, varTransactionNumber);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_CustomerInvoice_Link
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            int varCustomerInvoiceID,
            int varCustomerBranchID,
            int varCompanyID,
            int varRefCustomerBranchID,
            string varDataSetName,
            string varTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            byte varInvoiceReportType,
            DateTime varTransactionDate,
            int varCustomerID,
            string varTransactionNumber
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_CustomerInvoice_Link(Session, page, myReportDocument, varSoftwareSubComponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID,
            varCustomerInvoiceID, varCustomerBranchID, varCompanyID, varRefCustomerBranchID, varDataSetName, varTableName,
            XML_PP_MSearchScanDocumentDetail, varInvoiceReportType, varTransactionDate, varCustomerID, varTransactionNumber);
        }
        [WebMethod]
        public DataSet Show_RPT_PP_CustomerInvoice_CreditCases
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            int varCustomerInvoiceID,
            int varCustomerBranchID,
            int varCompanyID,
            int varRefCustomerBranchID,
            string varDataSetName,
            string varTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            byte varInvoiceReportType,
            DateTime varTransactionDate,
            int varCustomerID,
            string varTransactionNumber
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_CustomerInvoice_CreditCases(Session, page, myReportDocument, varSoftwareSubComponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID,
            varCustomerInvoiceID, varCustomerBranchID, varCompanyID, varRefCustomerBranchID, varDataSetName, varTableName,
            XML_PP_MSearchScanDocumentDetail, varInvoiceReportType, varTransactionDate, varCustomerID, varTransactionNumber);
        }

        [WebMethod]
        public ReportDocument Export_RPT_PP_CustomerInvoice
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            int varCustomerInvoiceID,
            int varCustomerBranchID,
            int varCompanyID,
            int varRefCustomerBranchID,
            string varDataSetName,
            string varTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            byte varInvoiceReportType,
            DateTime varTransactionDate,
            int varCustomerID,
            string varTransactionNumber,
            string varOUName,
            int varCityID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Export_RPT_PP_CustomerInvoice(Session, page, myReportDocument, varSoftwareSubComponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID,
            varCustomerInvoiceID, varCustomerBranchID, varCompanyID, varRefCustomerBranchID, varDataSetName, varTableName,
            XML_PP_MSearchScanDocumentDetail, varInvoiceReportType, varTransactionDate, varCustomerID, varTransactionNumber, varOUName, varCityID);
        }
        [WebMethod]
        public ReportDocument Export_RPT_PP_CustomerInvoice_AutoInvoice
        (
            ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            int varCustomerInvoiceID,
            int varCustomerBranchID,
            int varCompanyID,
            int varRefCustomerBranchID,
            string varDataSetName,
            string varTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            byte varInvoiceReportType,
            DateTime varTransactionDate,
            int varCustomerID,
            string varTransactionNumber,
            string varOUName,
            int varCityID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Export_RPT_PP_CustomerInvoice_AutoInvoice(myReportDocument, varSoftwareSubComponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID,
            varCustomerInvoiceID, varCustomerBranchID, varCompanyID, varRefCustomerBranchID, varDataSetName, varTableName,
            XML_PP_MSearchScanDocumentDetail, varInvoiceReportType, varTransactionDate, varCustomerID, varTransactionNumber, varOUName, varCityID);
        }


        [WebMethod]
        public ReportDocument Export_RPT_PP_CustomerInvoice_Merge
       (
           System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
           int varCustomerID,
          DateTime varTransactionDate
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Export_RPT_PP_CustomerInvoice_Merge(Session,
           page, myReportDocument,
           varCustomerID,
          varTransactionDate);
        }


        //Start...Srinivas
        [WebMethod]
        public bool fn_check_EmailSMSApplicable
           (
               int varCustomerID,
               short varSituationCode,
               int varOrganisationUnitID,
               int varBranchID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.fn_check_EmailSMSApplicable(varCustomerID, varSituationCode, varOrganisationUnitID, varBranchID);
        }

        [WebMethod]
        public bool fn_check_FormApplicable
           (
               int varOrganisationUnitID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.fn_check_FormApplicable(varOrganisationUnitID);
        }

        //End...Srinivas

        //Start sudhir
        [WebMethod]
        public string fn_Set_EmailSMSPhoneNo
           (
               int varCustomerID,
               short varSituationCode,
               int varOrganisationUnitID,
               int varBranchID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.fn_Set_EmailSMSPhoneNo(varCustomerID, varSituationCode, varOrganisationUnitID, varBranchID);
        }
        //End Sudhir
        [WebMethod]
        public ReportDocument Export_RPT_PP_CustomerInvoice_ClientService
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            int varCustomerServiceInvoiceID,
            int varCustomerBranchID,
            int varCompanyID,
            int varRefCustomerBranchID,
            string varDataSetName,
            string varTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            byte varInvoiceReportType,
            int varJobEntryID,
            int varJobEntryReferenceID,
            DataSet PP_TCustomerInvoice_ClientService_DataSet
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Export_RPT_PP_CustomerInvoice_ClientService(Session, page, myReportDocument, varSoftwareSubComponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varCustomerServiceInvoiceID, varCustomerBranchID, varCompanyID, varRefCustomerBranchID, varDataSetName, varTableName, XML_PP_MSearchScanDocumentDetail, varInvoiceReportType,
        varJobEntryID, varJobEntryReferenceID, PP_TCustomerInvoice_ClientService_DataSet);
        }



        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_Print_Cover_Letter
(
    System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        int CompanyID,
        int ChartOfAccountID,
        int varOrganizationUnitID
    )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_Print_Cover_Letter(Session, page, myReportDocument, CompanyID, ChartOfAccountID, varOrganizationUnitID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_CustomerInvoice_Portal //latest
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            short varLoginUserid,
            int varReferenceID,
            int varCustomerInvoiceID,
            int varCustomerBranchID,
            int varCompanyID,
            int varRefCustomerBranchID,
            string varDataSetName,
            string varTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            byte varInvoiceReportType
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_CustomerInvoice_Portal(Session, page, myReportDocument, varSoftwareSubComponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varCustomerInvoiceID, varCustomerBranchID, varCompanyID, varRefCustomerBranchID, varDataSetName, varTableName, XML_PP_MSearchScanDocumentDetail, varInvoiceReportType);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_CustomerInvoice_Bulk
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            short varLoginUserid,
            int varReferenceID,
            int varCustomerInvoiceID,
            int varCustomerBranchID,
            int varCompanyID,
            int varRefCustomerBranchID,
            string varDataSetName,
            string varTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            byte varInvoiceReportType
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_CustomerInvoice_Bulk(Session, page, myReportDocument, varSoftwareSubComponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varCustomerInvoiceID, varCustomerBranchID, varCompanyID, varRefCustomerBranchID, varDataSetName, varTableName, XML_PP_MSearchScanDocumentDetail, varInvoiceReportType);
        }

        //rupesh
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_TCustomerInvoice_Monthly
              (
                  System.Web.SessionState.HttpSessionState Session,
                  Page page, ReportDocument myReportDocument,
                  int varCustomerId,
                  DateTime varFromDate,
                 DateTime varToDate,
                 int varLoginReferenceID,
                  int varLoginCompanyID,
                  int varLoginOrganizationUnitID
                  )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_TCustomerInvoice_Monthly(Session, page,
                myReportDocument, varCustomerId, varFromDate, varToDate, varLoginReferenceID, varLoginCompanyID, varLoginOrganizationUnitID);
        }







        #endregion


        #region Show_RPT_PP_CustomerServiceInvoice

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_CustomerServiceInvoice
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            int varCustomerServiceInvoiceID,
            int varCustomerBranchID,
            int varCompanyID,
            int varRefCustomerBranchID,
            string varDataSetName,
            string varTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            byte varInvoiceReportType,
            int varJobEntryID,
            int varJobEntryReferenceID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_CustomerServiceInvoice(Session, page, myReportDocument, varSoftwareSubComponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varCustomerServiceInvoiceID, varCustomerBranchID, varCompanyID, varRefCustomerBranchID, varDataSetName, varTableName, XML_PP_MSearchScanDocumentDetail, varInvoiceReportType,
        varJobEntryID, varJobEntryReferenceID);
        }


        [WebMethod]
        public ReportDocument Show_RPT_PP_CustomerServiceInvoice_Export
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
           byte varOrganizationLanguageID,
           byte varLoginLanguageid,
           byte varLoginRoleTypeID,
           int varLoginOrganizationUnitID,
           int varLoginUserid,
           int varReferenceID,
           int varCustomerServiceInvoiceID,
           int varCustomerBranchID,
           int varCompanyID,
           int varRefCustomerBranchID,
           string varDataSetName,
           string varTableName,
           DataSet XML_PP_MSearchScanDocumentDetail,
           byte varInvoiceReportType,
           int varJobEntryID,
           int varJobEntryReferenceID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_CustomerServiceInvoice_Export(Session, page, myReportDocument, varSoftwareSubComponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varCustomerServiceInvoiceID, varCustomerBranchID, varCompanyID, varRefCustomerBranchID, varDataSetName, varTableName, XML_PP_MSearchScanDocumentDetail, varInvoiceReportType,
        varJobEntryID, varJobEntryReferenceID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_CreateInvoice
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            short varLoginUserid,
            int varReferenceID,
            int varCustomerServiceInvoiceID,
            int varCustomerBranchID,
            int varCompanyID,
            int varRefCustomerBranchID,
            string varDataSetName,
            string varTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            byte varInvoiceReportType,
            int varJobEntryID,
            int varJobEntryReferenceID,
            string varPDFPath
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_CreateInvoice(Session, page, myReportDocument, varSoftwareSubComponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varCustomerServiceInvoiceID, varCustomerBranchID, varCompanyID, varRefCustomerBranchID, varDataSetName, varTableName, XML_PP_MSearchScanDocumentDetail, varInvoiceReportType,
        varJobEntryID, varJobEntryReferenceID, varPDFPath);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_CreateInvoice1
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            int varCustomerServiceInvoiceID,
            int varCustomerBranchID,
            int varCompanyID,
            int varRefCustomerBranchID,
            string varDataSetName,
            string varTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            byte varInvoiceReportType,
            int varJobEntryID,
            int varJobEntryReferenceID,
            string varPDFPath
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_CreateInvoice1(Session, page, myReportDocument, varSoftwareSubComponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varCustomerServiceInvoiceID, varCustomerBranchID, varCompanyID, varRefCustomerBranchID, varDataSetName, varTableName, XML_PP_MSearchScanDocumentDetail, varInvoiceReportType,
        varJobEntryID, varJobEntryReferenceID, varPDFPath);
        }


        #endregion

        #region Show_RPT_PP_Pending_Job
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Pending_Job(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserID,
            int varReferenceID,
            short varJobTypeSoftwareSubComponentID,
            int varCustomerID,
            int varReferenceCustomerID,
            int varDoctorID,
            int varBranchID,
            DateTime varStartDate,
            DateTime varEndDate,
            string varOrganizationUint,
            string varCustomer,
            string varReferenceCustomer,
            string varDoctor,
            string varBranch,
            byte varGroupByID,
            byte varOrderByID,
            DataSet varDataSet,
            byte varSituationID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Pending_Job(Session, page, myReportDocument, varOrganizationUnitID, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, varReferenceID, varJobTypeSoftwareSubComponentID,
                varCustomerID, varReferenceCustomerID, varDoctorID, varBranchID, varStartDate, varEndDate, varOrganizationUint, varCustomer, varReferenceCustomer, varDoctor, varBranch, varGroupByID, varOrderByID, varDataSet, varSituationID);
        }





        #endregion

        #region Show_RPT_PP_Pending_Job
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Pending_Job_laxmidental(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserID,
            int varReferenceID,
            short varJobTypeSoftwareSubComponentID,
            int varCustomerID,
            int varReferenceCustomerID,
            int varDoctorID,
            int varBranchID,
            DateTime varStartDate,
            DateTime varEndDate,
            string varOrganizationUint,
            string varCustomerarea,
            string varCustomer,
            string varReferenceCustomer,
            string varDoctor,
            string varBranch,
            string varjobtype,
            byte varGroupByID,
            byte varOrderByID,
            DataSet varDataSet,
            byte varSituationID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Pending_Job_laxmidental(Session, page, myReportDocument, varOrganizationUnitID, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, varReferenceID, varJobTypeSoftwareSubComponentID,
                varCustomerID, varReferenceCustomerID, varDoctorID, varBranchID, varStartDate, varEndDate, varOrganizationUint, varCustomerarea, varCustomer, varReferenceCustomer,
                varDoctor, varBranch, varjobtype, varGroupByID, varOrderByID, varDataSet, varSituationID);
        }





        #endregion


        #region Show_RPT_PP_Pending_Invoice
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Pending_Invoice(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserID,
            int varReferenceID,
            short varJobTypeSoftwareSubComponentID,
            int varCustomerID,
            DateTime varStartDate,
            DateTime varEndDate,
            string varOrganizationUint,
            string varCustomer,
            string varJobType,
            byte varGroupByID,
            byte varOrderByID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Pending_Invoice(Session, page, myReportDocument, varOrganizationUnitID, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, varReferenceID, varJobTypeSoftwareSubComponentID,
                varCustomerID, varStartDate, varEndDate, varOrganizationUint, varCustomer, varJobType, varGroupByID, varOrderByID);
        }





        #endregion

        #region Show_RPT_PP_Delivery_To_Customer
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Delivery_To_Customer(
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             short varSoftwareSubComponentID,
             byte varOrganizationLanguageID,
             byte varLoginLanguageid,
             byte varLoginRoleTypeID,
             int varOrganizationUnitID,
             int varLoginUserid,
             int varReferenceID,
             int varCustomerID,
             byte varJobDeliveryModeID,
             int varDeliveryBoyID,
             int varCourierID,
             string varOutgoingCourierAWBNo,
             DateTime varStartDate,
             DateTime varEndDate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Delivery_To_Customer(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varOrganizationUnitID, varLoginUserid, varReferenceID, varCustomerID, varJobDeliveryModeID, varDeliveryBoyID, varCourierID, varOutgoingCourierAWBNo, varStartDate, varEndDate);
        }





        #endregion

        #region Show_RPT_PP_Delivery_Challan
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Delivery_Challan(
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varJobDispatchID,
            int varCompanyID,
            int varReferenceID,
            string varDataSetName,
            string varTableName,
            bool varBasedOnJobEntry,
            int varJobEntryID,
            int varJobEntrtReferenceID,
            DataSet XML_PP_MSearchScanDocumentDetail,
            int varDeliveryZoneID,
            DateTime varTransactionDate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Delivery_Challan(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDispatchID, varCompanyID, varReferenceID, varDataSetName, varTableName, varBasedOnJobEntry, varJobEntryID, varJobEntrtReferenceID, XML_PP_MSearchScanDocumentDetail, varDeliveryZoneID, varTransactionDate);
        }




        [WebMethod]
        public ReportDocument Export_RPT_PP_TJobDelivery(
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varJobDispatchID,
            int varCompanyID,
            int varReferenceID,
            string varDataSetName,
            string varTableName,
            bool varBasedOnJobEntry,
            int varJobEntryID,
            int varJobEntrtReferenceID,
            DataSet XML_PP_MSearchScanDocumentDetail,
            DataSet PP_TJobDelivery_Detail_Export
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Export_RPT_PP_TJobDelivery(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDispatchID, varCompanyID, varReferenceID, varDataSetName, varTableName, varBasedOnJobEntry, varJobEntryID, varJobEntrtReferenceID, XML_PP_MSearchScanDocumentDetail, PP_TJobDelivery_Detail_Export);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_TCaseEntry_Completed(
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varJobDispatchID,
            int varCompanyID,
            int varReferenceID,
            string varDataSetName,
            string varTableName,
            bool varBasedOnJobEntry,
            int varJobEntryID,
            int varJobEntrtReferenceID,
            DataSet XML_PP_MSearchScanDocumentDetail
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_TCaseEntry_Completed(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDispatchID, varCompanyID, varReferenceID, varDataSetName, varTableName, varBasedOnJobEntry, varJobEntryID, varJobEntrtReferenceID, XML_PP_MSearchScanDocumentDetail);
        }
        ///start  Milind Bane

        [WebMethod]
        public bool DefaultReportStatus(int CompanyId, int OUID, int SSID, string ReportName)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.DefaultReportStatus(CompanyId, OUID, SSID, ReportName);
        }
        ///end  Milind Bane


        /////start  Milind Bane

        //[WebMethod]
        //public bool DefaultReportStatus(int CompanyId, int OUID, int SSID, string ReportName)
        //{
        //    BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
        //    return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.DefaultReportStatus(CompanyId, OUID, SSID, ReportName);
        //}
        /////end  Milind Bane

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Delivery_Challan_Bulk(
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varJobDeliveryID,
            int varCompanyID,
            int varReferenceID,
            string varDataSetName,
            string varTableName,
            bool varBasedOnJobEntry,
            int varJobEntryID,
            int varJobEntrtReferenceID,
            DataSet XML_PP_MSearchScanDocumentDetail,
             out ReportDocument myReportDocument1
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Delivery_Challan_Bulk(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDeliveryID, varCompanyID, varReferenceID, varDataSetName, varTableName, varBasedOnJobEntry, varJobEntryID, varJobEntrtReferenceID, XML_PP_MSearchScanDocumentDetail, out myReportDocument1);
        }

        [WebMethod]
        public ReportDocument Show_RPT_PP_Delivery_Challan_Bulk_Export(
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
          byte varOrganizationLanguageID,
          byte varLoginLanguageid,
          byte varLoginRoleTypeID,
          int varLoginOrganizationUnitID,
          int varLoginUserid,
          int varJobDeliveryID,
          int varCompanyID,
          int varReferenceID,
          string varDataSetName,
          string varTableName,
          bool varBasedOnJobEntry,
          int varJobEntryID,
          int varJobEntrtReferenceID,
          DataSet XML_PP_MSearchScanDocumentDetail
          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Delivery_Challan_Bulk_Export(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDeliveryID, varCompanyID, varReferenceID, varDataSetName, varTableName, varBasedOnJobEntry, varJobEntryID, varJobEntrtReferenceID, XML_PP_MSearchScanDocumentDetail);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_TCaseEntry_Challan_Bulk(
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varJobDeliveryID,
            int varCompanyID,
            int varReferenceID,
            string varDataSetName,
            string varTableName,
            bool varBasedOnJobEntry,
            int varJobEntryID,
            int varJobEntrtReferenceID,
            DataSet XML_PP_MSearchScanDocumentDetail,
             out ReportDocument myReportDocument1
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_TCaseEntry_Challan_Bulk(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDeliveryID, varCompanyID, varReferenceID, varDataSetName, varTableName, varBasedOnJobEntry, varJobEntryID, varJobEntrtReferenceID, XML_PP_MSearchScanDocumentDetail, out myReportDocument1);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Dispatch_Challan_Bulk(
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varJobDeliveryID,
            int varCompanyID,
            int varReferenceID,
            string varDataSetName,
            string varTableName,
            bool varBasedOnJobEntry,
            int varJobEntryID,
            int varJobEntrtReferenceID,
            DataSet XML_PP_MSearchScanDocumentDetail,
             out ReportDocument myReportDocument1
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Dispatch_Challan_Bulk(Session, page, myReportDocument, varSoftwareSubComponentID,
             varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDeliveryID, varCompanyID, varReferenceID, varDataSetName, varTableName, varBasedOnJobEntry, varJobEntryID, varJobEntrtReferenceID, XML_PP_MSearchScanDocumentDetail, out myReportDocument1);
        }





        #endregion


        #region
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Dispatch_Challan(
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varJobDeliveryID,
            int varCompanyID,
            int varReferenceID,
            string varDataSetName,
            string varTableName,
            bool varBasedOnJobEntry,
            int varJobEntryID,
            int varJobEntrtReferenceID,
            DataSet XML_PP_MSearchScanDocumentDetail
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Dispatch_Challan(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDeliveryID, varCompanyID, varReferenceID, varDataSetName, varTableName, varBasedOnJobEntry, varJobEntryID, varJobEntrtReferenceID, XML_PP_MSearchScanDocumentDetail);
        }
        #endregion


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Design(
             System.Web.SessionState.HttpSessionState Session,
             Page page,
             ReportDocument myReportDocument,
             string varCaseEntry,
             DataSet XML_PP_MSearchScanDocumentDetail,
             int SituationID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Design(Session, page, myReportDocument,
                 varCaseEntry, XML_PP_MSearchScanDocumentDetail, SituationID);
        }

        #region
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_JobOut_Challan(
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varJobDeliveryID,
            int varCompanyID,
            int varReferenceID,
            string varDataSetName,
            string varTableName,
            bool varBasedOnJobEntry,
            int varJobEntryID,
            int varJobEntrtReferenceID,
            DataSet XML_PP_MSearchScanDocumentDetail
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_JobOut_Challan(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDeliveryID, varCompanyID, varReferenceID, varDataSetName, varTableName, varBasedOnJobEntry, varJobEntryID, varJobEntrtReferenceID, XML_PP_MSearchScanDocumentDetail);
        }
        #endregion

        #region Show_RPT_PP_Delivery_Challan_Portal
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Delivery_Challan_Portal(
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varJobDeliveryID,
            int varCompanyID,
            int varReferenceID,
            string varDataSetName,
            string varTableName,
            bool varBasedOnJobEntry,
            int varJobEntryID,
            int varJobEntrtReferenceID,
            DataSet XML_PP_MSearchScanDocumentDetail
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Delivery_Challan_Portal(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varJobDeliveryID, varCompanyID, varReferenceID, varDataSetName, varTableName, varBasedOnJobEntry, varJobEntryID, varJobEntrtReferenceID, XML_PP_MSearchScanDocumentDetail);
        }





        #endregion


        #region Show_RPT_PP_Pending_JobIn
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Pending_JobIn(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            int varCustomerID,
            int varCustomerBranchID,
            DateTime varStartDate,
            DateTime varEndDate,
            string varOrganizationUnit,
            string varCustomer,
            string varBranch,
            byte varGroupByID,
            byte varOrderByID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Pending_JobIn(Session, page, myReportDocument, varOrganizationLanguageID,
                varLoginLanguageid, varLoginRoleTypeID, varOrganizationUnitID, varLoginUserid, varReferenceID, varCustomerID, varCustomerBranchID,
                varStartDate, varEndDate, varOrganizationUnit, varCustomer, varBranch, varGroupByID, varOrderByID);
        }





        #endregion

        #region RPT_PP_TurnAroundDays




        #endregion


        #region Check_Customer_Account_Block
        [WebMethod]
        public void PP_Check_Customer_Account_Block
        (int varCustomerID, int varCompanyID, int varOrganizationUnitID, out bool varOrderBlock, out bool varDeliveryBlock, out bool varBillingBlock, out bool varAccountDefined)
        {
            BL_ProductionPlanning.ProductionPlanning.Check_Customer_Account_Block(varCustomerID, varCompanyID, varOrganizationUnitID, out varOrderBlock, out varDeliveryBlock, out varBillingBlock, out varAccountDefined);
        }
        #endregion

        #region Show_RPT_PP_Impression_Image

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Impression_Image
    (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, string varImpressionNo,
        int varLoginUserID,
        byte varLoginRoleTypeID,
        int varLoginOrganizationUnitID,
        string varDBCode
    )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_JobEntry_Image(Session, page, myReportDocument, varImpressionNo, varLoginUserID, varLoginRoleTypeID, varLoginOrganizationUnitID, varDBCode);
        }

        #endregion

        #region RPT_PP_RedoJobsRegister_laxmidental

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_RedoJobRegister_laxmidental
        (System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varLoginReferenceID,
            int varRedoReasonID,
            int varCustomerID,
            int varReferenceCustomerID,
            int varDoctorID,
            int varCourierID,
            string varIncomingAWBNo,
            bool varViewAllSister,
            int varBranchID,
            string varFromTransactionNumber,
            string varToTransactionNumber,
            DateTime varStartDate,
            DateTime varEndDate,
            //string varDataSetName,
            //string varTableName,
            //DataSet varxmltext,
            byte varSituationID,
            string varCustomerarea,
            string varCustomer,
            string varOrganizationUnit,
            string varJobType,
            string varCustomerOffice,
            string varFromImpressionNo,
            string varToImpressionNo,
            string varDoctor,
            string varRedoReason,
            string varReferenceCustomer
         )
        {
            //varDataSetName, varTableName, varxmltext,
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_RedoJobRegister_laxmidental(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varLoginReferenceID, varRedoReasonID, varCustomerID, varReferenceCustomerID, varDoctorID, varCourierID, varIncomingAWBNo, varViewAllSister, varBranchID, varFromTransactionNumber, varToTransactionNumber, varStartDate, varEndDate, varSituationID, varCustomerarea, varCustomer, varOrganizationUnit, varJobType, varCustomerOffice, varFromImpressionNo, varToImpressionNo, varDoctor, varRedoReason, varReferenceCustomer);
        }


        #endregion

        #region PP_MCustomerPortal_Branch
        [WebMethod]
        public DataSet PP_MCustomerPortal_Branch
        (
            int varCustomerID,
            int varCustomerPortalID,
            int varCustomerBranchID)
        {
            DataSet returnDataSet = new DataSet();
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerPortal_Branch();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerPortal_Branch.Search_PP_MCustomerPortal_Branch_Information(Session, varCustomerID, varCustomerPortalID, varCustomerBranchID);
        }
        [WebMethod]
        public DataSet PP_MCustomerPortal_Branch_Doctor
        (
            int varCustomerID,
            int varCustomerPortalID,
            int varCustomerBranchID)
        {
            DataSet returnDataSet = new DataSet();
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerPortal_Branch();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerPortal_Branch.Search_PP_MCustomerPortal_Branch_Doctor_Information(Session, varCustomerID, varCustomerPortalID, varCustomerBranchID);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomer_PortalInfo_Branch_quicksearch
        (
            int varCustomerID,
            int varCustomerPortalID,
            int varCustomerBranchID,
            string varCodeDescription,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerPortal_Branch();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerPortal_Branch.PP_MCustomer_PortalInfo_Branch_quicksearch(Session, varCustomerID, varCustomerPortalID, varCustomerBranchID, varCodeDescription, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomer_PortalInfo_Branch_Doctor_quicksearch
        (
            int varCustomerID,
            int varCustomerPortalID,
            int varCustomerBranchID,
            string varCodeDescription,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomerPortal_Branch();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomerPortal_Branch.PP_MCustomer_PortalInfo_Branch_Doctor_quicksearch(Session, varCustomerID, varCustomerPortalID, varCustomerBranchID, varCodeDescription, out returnDataSet, out returnDataAdapter);
        }

        #endregion


        #region RPT_PP_InvoiceAnalysis

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_InvoiceAnalysis(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
               short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varRoleTypeID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varLoginUserID,
                int varLoginReferenceID,
                DateTime varStartDate,
                DateTime varEndDate,
                string varOrganizationUnit
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_InvoiceAnalysis(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varCompanyID, varOrganizationUnitID,
                varLoginUserID, varLoginReferenceID, varStartDate, varEndDate,
                varOrganizationUnit);
        }
        [WebMethod]
        public DataSet Get_RPT_PP_InvoiceAnalysis(
            System.Web.SessionState.HttpSessionState Session,


               short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varRoleTypeID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varLoginUserID,
                int varLoginReferenceID,
                DateTime varStartDate,
                DateTime varEndDate,
                string varOrganizationUnit
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Get_RPT_PP_InvoiceAnalysis(Session, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varCompanyID, varOrganizationUnitID,
                varLoginUserID, varLoginReferenceID, varStartDate, varEndDate,
                varOrganizationUnit);
        }

        #endregion
        #region CreateInvoice

        [WebMethod]
        public DataSet CreateInvoice_Search
            (
                short varSoftwareSubComponentID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                DateTime varTransactionDate,
                DateTime varJobEntryUpToDate
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCreateInvoice();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TCreateInvoice.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varLoginOrganizationUnitID, varLoginReferenceID, varTransactionDate, varJobEntryUpToDate);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet CreateInvoice_Insert
        (
           int varOrganizationUnitID,
           string varPreFix,
           string varSufFix,
           int varStartingFrom,
           DateTime varTransactionDate,
            int varNumberingSystemID,
           string varDataBaseName,
           string varTableName,
           DataSet XML_PP_MSearchScanDocumentDetail,
            out int returnval
         )
        {
            DataSet Sql_MyDataSet;

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCreateInvoice();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TCreateInvoice.Insert(Session, varOrganizationUnitID, varPreFix, varSufFix, varStartingFrom, varTransactionDate, varNumberingSystemID, varDataBaseName, varTableName, XML_PP_MSearchScanDocumentDetail, out returnval);
            return Sql_MyDataSet;
        }

        #endregion


        #region PP_TGenerateBarcodeForImpression

        [WebMethod]
        public int GenerateBarcodeForImpression_Insert
        (
           short varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                int varCreatedbyID,
                DataSet SQL_MyDataSet_Detail_Information
         )
        {

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TGenerateBarcodeForImpression();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TGenerateBarcodeForImpression.Insert(varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varReferenceID, varNumberingsystemDetailID, varTransactionnumber, varTransactiondate, varCreatedbyID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet GenerateBarcodeForImpression_Search_Reprint
            (
               short varSoftwareSubComponentID,
               int varLoginUserid,
               byte varLoginRoleTypeID,
               int varReferenceID,
               int varOrganizationUnitID,
               string varCodeFrom,
               string varCodeTo,
               byte varSituationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TGenerateBarcodeForImpression();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_TGenerateBarcodeForImpression.Search_Reprint(varSoftwareSubComponentID, varLoginUserid, varLoginRoleTypeID, varReferenceID, varOrganizationUnitID, varCodeFrom, varCodeTo, varSituationID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_GenerateBarcode(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
               int varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varRoleTypeID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varLoginUserID,
                int varLoginReferenceID,
              bool IncludeExist,
                DataSet SQL_MyDataSet_Detail_Information,
                string varOrganizationUnit,
                byte varNoofLabels
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_GenerateBarcodeForImpression(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varCompanyID, varOrganizationUnitID,
                varLoginUserID, varLoginReferenceID, IncludeExist, SQL_MyDataSet_Detail_Information,
                varOrganizationUnit, varNoofLabels);

        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_JobCardBarcode(
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
                DataSet SQL_MyDataSet_Detail_Information
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_JobCardBarcode(Session, page, myReportDocument, SQL_MyDataSet_Detail_Information);

        }


        #endregion

        [WebMethod]
        public int GenerateCouponForCustomer_Insert
        (
                int varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                int varCreatedbyID,
                DataSet SQL_MyDataSet_Detail_Information,
                int varCustomerID,
                string varDiscountName,
                int varDiscounttype,
                Boolean varUsePercentage,
                decimal varDiscountAmt,
                decimal varDiscountPercentage,
                DateTime varStartDate,
                DateTime varEndDate,
                Boolean varCouponRequired,
                int varPreUnits,
                out int varCouponID,
                DataSet SQL_MyDataSet_Product_Information,
                int varEvents,
                decimal varDiscountFlatCharge,
                string varRemarks,
                string varTransactionNumber,
                decimal varCouponAmount
         )
        {

            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_GenerateCouponForCustomer();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_GenerateCouponForCustomer.Insert(varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varReferenceID, varNumberingsystemDetailID, varTransactionnumber, varTransactiondate, varCreatedbyID, SQL_MyDataSet_Detail_Information, varCustomerID,
                varDiscountName, varUsePercentage, varDiscountAmt, varDiscountPercentage, varStartDate, varEndDate, varCouponRequired, varPreUnits, varDiscounttype, out varCouponID, SQL_MyDataSet_Product_Information, varEvents, varDiscountFlatCharge, varRemarks,varTransactionNumber, varCouponAmount);
        }
        [WebMethod]
        public DataSet GetTransactionDetail(string varTransactionNumber)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_GenerateCouponForCustomer();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_GenerateCouponForCustomer.GetTransactionDetail(varTransactionNumber);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet GenerateBarcodeForCustomer_Search_Reprint
            (
               short varSoftwareSubComponentID,
               int varLoginUserid,
               byte varLoginRoleTypeID,
               int varReferenceID,
               int varOrganizationUnitID,
               string varCodeFrom,
               string varCodeTo,
               byte varSituationID,
               int varCustomerID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_GenerateCouponForCustomer();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_GenerateCouponForCustomer.Search_Reprint(varSoftwareSubComponentID, varLoginUserid, varLoginRoleTypeID, varReferenceID, varOrganizationUnitID, varCodeFrom, varCodeTo, varSituationID, varCustomerID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_GenerateCoupon(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varRoleTypeID,
            int varCompanyID,
            int varOrganizationUnitID,
            int varLoginUserID,
            int varLoginReferenceID,
            int varCustomerID,
            int varCouponID,
            string varOrganizationUnit
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_GenerateCouponForCustomer(Session, page, myReportDocument, varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageID, varRoleTypeID, varCompanyID, varOrganizationUnitID,
                varLoginUserID, varLoginReferenceID, varCustomerID, varCouponID, varOrganizationUnit);

        }


        [WebMethod]
        public int Save_Coupon
        (
            int varCustomerID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_GenerateCouponForCustomer();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_GenerateCouponForCustomer.Coupon_AddAdditionalInformation_Save_Detail_Information(varCustomerID, varCreatedByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet Coupon_Search(
           int varCouponID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_GenerateCouponForCustomer();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_GenerateCouponForCustomer.Coupon_Search(varCouponID);
        }

        #region PP_MCreditProfile

        [WebMethod]
        public int PP_MCreditProfile_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varIsCurrent,
                decimal varCurrentOutstanding,
                bool varIsPhase1,
                decimal varPhase1Outstanding,
                bool varIsPhase2,
                decimal varPhase2Outstanding,
                bool varIsPhase3,
                decimal varPhase3Outstanding,
                bool varIsPhase4,
                decimal varPhase4Outstanding,
                bool varIsPhase5,
                decimal varPhase5Outstanding,
                bool varIsPhase6,
                decimal varPhase6Outstanding,
                bool varIsPhase7,
                decimal varPhase7Outstanding,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varCreditProfileCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCreditProfile();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCreditProfile.Insert((short)varSoftwareSubComponentID, varLoginLanguageID,
            varCode, varDescription, varIsCurrent, varCurrentOutstanding, varIsPhase1, varPhase1Outstanding, varIsPhase2, varPhase2Outstanding,
            varIsPhase3, varPhase3Outstanding, varIsPhase4, varPhase4Outstanding, varIsPhase5, varPhase5Outstanding,
            varIsPhase6, varPhase6Outstanding, varIsPhase7, varPhase7Outstanding, varCreatedbyID, varModifyByID,
            varAutomaticNumberingSystem, out varCreditProfileCode);
        }

        [WebMethod]
        public int PP_MCreditProfile_Update
            (int varCreditProfileID,
                string varCode,
                string varDescription,
                bool varIsCurrent,
                decimal varCurrentOutstanding,
                bool varIsPhase1,
                decimal varPhase1Outstanding,
                bool varIsPhase2,
                decimal varPhase2Outstanding,
                bool varIsPhase3,
                decimal varPhase3Outstanding,
                bool varIsPhase4,
                decimal varPhase4Outstanding,
                bool varIsPhase5,
                decimal varPhase5Outstanding,
                bool varIsPhase6,
                decimal varPhase6Outstanding,
                bool varIsPhase7,
                decimal varPhase7Outstanding,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCreditProfile();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCreditProfile.Update(varCreditProfileID, varCode, varDescription,
            varIsCurrent, varCurrentOutstanding, varIsPhase1, varPhase1Outstanding, varIsPhase2, varPhase2Outstanding,
            varIsPhase3, varPhase3Outstanding, varIsPhase4, varPhase4Outstanding, varIsPhase5, varPhase5Outstanding,
            varIsPhase6, varPhase6Outstanding, varIsPhase7, varPhase7Outstanding, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int PP_MCreditProfile_Delete
            (int varCreditProfileID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCreditProfile();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCreditProfile.Delete(varCreditProfileID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCreditProfile_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varCreditProfileID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCreditProfile();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCreditProfile.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID,
            varLoginLanguageid, varCreditProfileID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region RPT_PP_CustomerOutstanding

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_PP_CustomerOutstanding(
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            short varLoginUserid,
            int varReferenceID,
            int varCustomerGroupID,
            string varFromCustomerCode,
            string varToCustomerCode,
            bool varIncludeSysterConcern,
            bool varIncludeZeroBalance,
             int varBranchID,
            int varDoctorID,
            DateTime varStartDate,
            DateTime varEndDate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.RPT_PP_CustomerOutstanding(Session, page, myReportDocument,
                varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID, varCustomerGroupID,
                varFromCustomerCode, varToCustomerCode, varIncludeSysterConcern, varIncludeZeroBalance, varBranchID, varDoctorID, varStartDate, varEndDate);
        }
        #endregion

        #region RPT_PP_CustomerOutstanding_Details

        [WebMethod]
        public DataSet RPT_PP_CustomerOutstanding_Details(int custID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.RPT_PP_CustomerOutstanding_Details(custID, Session);
        }
        #endregion

        #region HR_MShift

        [WebMethod]
        public int HR_MShift_Insert
            (
                string varCode,
                string varDescription,
                DateTime varTimeIn,
                DateTime varTimeOut,
                bool varDeactivate,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varShiftCode,
                bool varIsNightShift

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsHR_MShift();
            return BL_ProductionPlanning.ProductionPlanning.ClsHR_MShift.Insert(Session, varCode, varDescription, varTimeIn, varTimeOut, varDeactivate, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varShiftCode, varIsNightShift);
        }

        [WebMethod]
        public int HR_MShift_Update
            (
                int varShiftID,
                string varCode,
                string varDescription,
                DateTime varTimeIn,
                DateTime varTimeOut,
                bool varDeactivate,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varIsNightShift
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsHR_MShift();
            return BL_ProductionPlanning.ProductionPlanning.ClsHR_MShift.Update(Session, varShiftID, varCode, varDescription, varTimeIn, varTimeOut, varDeactivate, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, varIsNightShift);
        }

        [WebMethod]
        public int HR_MShift_Delete
            (int varShiftID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsHR_MShift();
            return BL_ProductionPlanning.ProductionPlanning.ClsHR_MShift.Delete(varShiftID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MShift_Search
            (
                string varCode,
                string varDescription,
                bool varDeactivate,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsHR_MShift();
            return BL_ProductionPlanning.ProductionPlanning.ClsHR_MShift.Search(Session, varCode, varDescription, varDeactivate, varShowAll, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MShift_QuickSearch
            (
                    string varCodeDescription,
                    bool varDeactivate,
                    bool varShowAll,
                    Byte varSituationID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsHR_MShift();
            return BL_ProductionPlanning.ProductionPlanning.ClsHR_MShift.QuickSearch(Session, varCodeDescription, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool HR_MShift_Check
        (
        int varSalaryHeadID

        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsHR_MShift();
            return BL_ProductionPlanning.ProductionPlanning.ClsHR_MShift.check_HR_MShift(varSalaryHeadID);
        }
        #endregion

        #region HR_MLocation

        [WebMethod]
        public int HR_MLocation_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                int varLocationType,
                out string varShiftCode
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsHR_MLocation();
            return BL_ProductionPlanning.ProductionPlanning.ClsHR_MLocation.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, varLocationType, out varShiftCode);
        }

        [WebMethod]
        public int HR_MLocation_Update
            (
                int varLocationID,
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                int varLocationType,
                bool varIsDeactivate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsHR_MLocation();
            return BL_ProductionPlanning.ProductionPlanning.ClsHR_MLocation.Update(Session, varLocationID, varCode, varDescription, varAutomaticNumberingSystem, varLocationType, varIsDeactivate);
        }

        [WebMethod]
        public int HR_MLocation_Delete
            (int varLocationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsHR_MLocation();
            return BL_ProductionPlanning.ProductionPlanning.ClsHR_MLocation.Delete(varLocationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MLocation_Search
            (
                string varCode,
                string varDescription,
                int varLocationtype,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsHR_MLocation();
            return BL_ProductionPlanning.ProductionPlanning.ClsHR_MLocation.Search(Session, varCode, varDescription, varLocationtype, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MLocation_QuickSearch
            (
                    string varCodeDescription,
                    Byte varSituationID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsHR_MLocation();
            return BL_ProductionPlanning.ProductionPlanning.ClsHR_MLocation.QuickSearch(Session, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }
        #endregion

        #region PP_Dashboard

        [WebMethod]
        public DataSet PP_Duedate_Dashboard(
             short varSoftwareSubComponentID,
            byte varNatureOfBusinessID,
            int varCustomerID,
            int varBranchID,
            byte varDays,
            byte varSituationID,
            int varLoginUserid,
            byte varLoginRoleTypeID,
            int varReferenceID,
            int varOrganizationUnitID,
            string varSelectedOU,
            bool varAllOUs,
            bool varConsiderFinancialYear,
             int varDigitalOrImportant, int varCaseTypeID,
             int varJobEntayLocationID

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_Duedate_Dashboard(
                varSoftwareSubComponentID, varNatureOfBusinessID, varCustomerID, varBranchID, varDays, varSituationID,
                varLoginUserid, varLoginRoleTypeID, varReferenceID, varOrganizationUnitID, varSelectedOU, varAllOUs,
                varConsiderFinancialYear, varDigitalOrImportant, varCaseTypeID, varJobEntayLocationID);
        }

        [WebMethod]
        public DataSet PP_CasesAnalysis(
            DateTime varDays,
            byte varSituationID,
            int varOrganizationUnitID,
            string varSelectedOU,
            bool varAllOUs,
            string varStatus,
            int varCustomerID,
            int varDigitalOrImportant
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_CasesAnalysis(
                varDays, varSituationID,
                varOrganizationUnitID, varSelectedOU, varAllOUs, varStatus, varCustomerID, varDigitalOrImportant);
        }
        [WebMethod]
        public DataSet PP_CasesAnalysis_India(
           DateTime varDays,
           byte varSituationID,
           int varOrganizationUnitID,
           string varSelectedOU,
           bool varAllOUs,
           string varStatus,
           int varCustomerID,
           int varDigitalOrImportant
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_CasesAnalysis_India(
                varDays, varSituationID,
                varOrganizationUnitID, varSelectedOU, varAllOUs, varStatus, varCustomerID, varDigitalOrImportant);
        }


        [WebMethod]
        public DataSet PP_DepartmentWiseLiveCases(
            int DepartmentID,
            int LoginOUID,
            int LocationID,
            byte varSituationID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_DepartmentWiseLiveCases(
                 DepartmentID, LoginOUID, LocationID, varSituationID);
        }


        [WebMethod]
        public DataSet PP_PendingCases_Dashboard(
             short varSoftwareSubComponentID,
            byte varNatureOfBusinessID,
            int varCustomerID,
            int varBranchID,
            byte varDays,
            byte varSituationID,
            int varLoginUserid,
            byte varLoginRoleTypeID,
            int varReferenceID,
            int varOrganizationUnitID,
            string varSelectedOU,
            bool varAllOUs,
            bool varConsiderFinancialYear,
            int varDigitalOrImportant,
            int varJobEntryLocationID

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_PendingCases_Dashboard(
                varSoftwareSubComponentID, varNatureOfBusinessID, varCustomerID, varBranchID, varDays, varSituationID,
                 varLoginUserid, varLoginRoleTypeID, varReferenceID, varOrganizationUnitID, varSelectedOU, varAllOUs,
                varConsiderFinancialYear, varDigitalOrImportant, varJobEntryLocationID);
        }
        [WebMethod]
        public DataSet PP_PendingCases_Dashboard_New(
             short varSoftwareSubComponentID,
            byte varNatureOfBusinessID,
            int varCustomerID,
            int varBranchID,
            byte varDays,
            byte varSituationID,
            int varLoginUserid,
            byte varLoginRoleTypeID,
            int varReferenceID,
            int varOrganizationUnitID,
            string varSelectedOU,
            bool varAllOUs,
            bool varConsiderFinancialYear,
            int varDigitalOrImportant,
            int varJobEntryLocationID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_PendingCases_Dashboard_New(
                varSoftwareSubComponentID, varNatureOfBusinessID, varCustomerID, varBranchID, varDays, varSituationID,
                 varLoginUserid, varLoginRoleTypeID, varReferenceID, varOrganizationUnitID, varSelectedOU, varAllOUs,
                varConsiderFinancialYear, varDigitalOrImportant, varJobEntryLocationID);
        }

        [WebMethod]
        public DataSet PP_RedoCases_Dashboard(
             short varSoftwareSubComponentID,
            byte varNatureOfBusinessID,
            int varCustomerID,
            int varBranchID,
            int varDays,
            byte varSituationID,
            int varLoginUserid,
            byte varLoginRoleTypeID,
            int varReferenceID,
            int varOrganizationUnitID,
            bool varConsiderFinancialYear,
            byte varSelectedHeaderType,
            string varSelectedHeaders,
            int varReportType,
            int varDigitalOrImportant
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_RedoCases_Dashboard(
                varSoftwareSubComponentID, varNatureOfBusinessID, varCustomerID, varBranchID, varDays, varSituationID,
                 varLoginUserid, varLoginRoleTypeID, varReferenceID, varOrganizationUnitID,
                varConsiderFinancialYear, varSelectedHeaderType, varSelectedHeaders, varReportType, varDigitalOrImportant);
        }

        [WebMethod]
        public DataSet PP_RedoCases_Dashboard_Details(
             short varSoftwareSubComponentID,
            byte varNatureOfBusinessID,
            int varCustomerID,
            int varBranchID,
            int varDoctorID,
            int varDays,
            byte varSituationID,
            int varLoginUserid,
            byte varLoginRoleTypeID,
            int varReferenceID,
            int varOrganizationUnitID,
            bool varConsiderFinancialYear,
            byte varSelectedHeaderType,
            string varSelectedHeaders,
            string varSelectedFilters,
            int varReportType,
            string varCustCode
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_RedoCases_Dashboard_Details(
                varSoftwareSubComponentID, varNatureOfBusinessID, varCustomerID, varBranchID, varDoctorID, varDays, varSituationID,
                 varLoginUserid, varLoginRoleTypeID, varReferenceID, varOrganizationUnitID,
                varConsiderFinancialYear, varSelectedHeaderType, varSelectedHeaders, varSelectedFilters, varReportType, varCustCode);
        }
        [WebMethod]
        public DataSet PP_RedoCases_Dashboard_CaseDetails(
           short varSoftwareSubComponentID,
          byte varNatureOfBusinessID,
          string varBranch,
          string varDoctor,
          int varDays,
          byte varSituationID,
          int varLoginUserid,
          byte varLoginRoleTypeID,
          int varReferenceID,
          int varOrganizationUnitID,
          bool varConsiderFinancialYear,
          byte varSelectedHeaderType,
          string varSelectedHeaders,
          int varReportType,
          string varCustCode
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_RedoCases_Dashboard_CaseDetails(
                varSoftwareSubComponentID, varNatureOfBusinessID, varBranch, varDoctor, varDays, varSituationID,
                 varLoginUserid, varLoginRoleTypeID, varReferenceID, varOrganizationUnitID,
                varConsiderFinancialYear, varSelectedHeaderType, varSelectedHeaders, varReportType, varCustCode);
        }



        [WebMethod]
        public DataTable PP_TodayDelivery_Dashboard(
             short varSoftwareSubComponentID,
            byte varNatureOfBusinessID,
            int varCustomerID,
            int varBranchID,
            int varCustomerAreaID,
            byte varDays,
            byte varSituationID,
            int varLoginUserid,
            byte varLoginRoleTypeID,
            int varReferenceID,
            int varOrganizationUnitID,
            bool varConsiderFinancialYear,
            int varStatusID,
            int varFilterID,
            string varSelectedOU,
            bool varAllOUs,
            DateTime varDueDate,
            int varToDayStatusID,
            int varCityGroupID,
            int varDigitalOrImportant,
            int varAttentionID, int varcaseTypeID,
             int varJobEntryLocationID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_TodayDelivery_Dashboard(
                varSoftwareSubComponentID, varNatureOfBusinessID, varCustomerID, varBranchID, varCustomerAreaID, varDays, varSituationID,
                varLoginUserid, varLoginRoleTypeID, varReferenceID, varOrganizationUnitID,
                varConsiderFinancialYear, varStatusID, varFilterID, varSelectedOU, varAllOUs, varDueDate, varToDayStatusID, varCityGroupID, varDigitalOrImportant,
                varAttentionID, varcaseTypeID, varJobEntryLocationID);
        }

        [WebMethod]
        public DataSet PP_MissedDelivery_Dashboard(
           short varSoftwareSubComponentID,
          byte varNatureOfBusinessID,
          int varCustomerID,
          int varBranchID,
          int varCustomerAreaID,
          byte varDays,
          byte varSituationID,
          int varLoginUserid,
          byte varLoginRoleTypeID,
          int varReferenceID,
          int varOrganizationUnitID,
          bool varConsiderFinancialYear,
          int varStatusID,
          int varFilterID,
          string varSelectedOU,
          bool varAllOUs,
          DateTime varDueDate,
          int varToDayStatusID,
          int varCityGroupID,
          int varDigitalOrImportant,
          int varCaseTypeID,
           int varJobEntryLocationID
          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_MissedDelivery_Dashboard(
                varSoftwareSubComponentID, varNatureOfBusinessID, varCustomerID, varBranchID, varCustomerAreaID, varDays, varSituationID,
                varLoginUserid, varLoginRoleTypeID, varReferenceID, varOrganizationUnitID,
                varConsiderFinancialYear, varStatusID, varFilterID, varSelectedOU, varAllOUs, varDueDate, varToDayStatusID, varCityGroupID, varDigitalOrImportant,
                varCaseTypeID, varJobEntryLocationID);
        }


        [WebMethod]
        public int PP_TodayDelivery_Dashboard_Print(System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             short varSoftwareSubComponentID,
            byte varNatureOfBusinessID,
            int varCustomerID,
            int varBranchID,
            int varCustomerAreaID,
            byte varDays,
            byte varSituationID,
            int varLoginUserid,
            byte varLoginRoleTypeID,
            int varReferenceID,
            int varOrganizationUnitID,
            bool varConsiderFinancialYear,
            DataTable SQL_ReportDataSet
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_TodayDelivery_Dashboard_Print(Session, page, myReportDocument,
                varSoftwareSubComponentID, varNatureOfBusinessID, varCustomerID, varBranchID, varCustomerAreaID, varDays, varSituationID,
                varLoginUserid, varLoginRoleTypeID, varReferenceID, varOrganizationUnitID,
                varConsiderFinancialYear, SQL_ReportDataSet);
        }

        #endregion


        [WebMethod]
        public int Update_DueDate
            (
                string varImpression,
                DateTime varDueDate,
                string varRemark,
                int varModifyByID,
                int varRescheduleReason)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Update_DueDate(varImpression, varDueDate, varRemark, varModifyByID, varRescheduleReason);

        }
        [WebMethod]
        public int Insert_JobEntryRelatedInfo //rupesh 31Oct2020
           (

               int varJobEntryID,
               int varReferenceID,
               bool varChkholdPayment
               )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Insert_JobEntryRelatedInfo(varJobEntryID, varReferenceID, varChkholdPayment);

        }

        #region Show_DueDateCase

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_DueDateCase
        (
             System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varOption,
            string varTitle,
            DataTable SQL_ReportDataSet
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_DueDateCase(Session, page, myReportDocument, varOption, varTitle, SQL_ReportDataSet);
        }


        #endregion

        #region RPT_PP_Item_Details

        [WebMethod]
        public DataSet RPT_PP_Item_Details(
            int varLoginCompanyID,
            int varLoginOrganizationUnitID,
            int varLoginReferenceID,
            byte varLoginRoleTypeID,
            DateTime varFromDate,
            DateTime varToDate,
            int varItemID,
            int varItemGroupID,
            int varItemTypeID,
            int varItemCategoryID,
            int varSituationID,
            int varReportTypeID,
            bool varIncludeZeroBalanceItem,
            int varReorderLevelID,
            int varItemstype,
            bool varIsTime1,
            string varOwnName,
            bool varShowDeactiveItem, int varLoginUserId
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.RPT_PP_Item_Details(varLoginCompanyID,
             varLoginOrganizationUnitID, varLoginReferenceID, varLoginRoleTypeID, varFromDate,
             varToDate, varItemID, varItemGroupID, varItemTypeID, varItemCategoryID,
             varSituationID, varReportTypeID, varIncludeZeroBalanceItem, varReorderLevelID, varItemstype, varIsTime1, varOwnName, varShowDeactiveItem, varLoginUserId);
        }


        [WebMethod]
        public DataSet RPT_PP_TAlloy_Details(
    int varLoginCompanyID,
    int varLoginOrganizationUnitID,
    int varLoginReferenceID,
    byte varLoginRoleTypeID,
    DateTime varFromDate,
    DateTime varToDate,
    int varItemID,
    int varSituationID,
    int varItemstype
    )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.RPT_PP_TAlloy_Details(varLoginCompanyID,
             varLoginOrganizationUnitID, varLoginReferenceID, varLoginRoleTypeID, varFromDate,
             varToDate, varItemID, varSituationID, varItemstype);
        }

        [WebMethod]
        public DataSet RPT_PP_Item_ReOrderLevel_Details(
            int varLoginCompanyID,
            int varLoginOrganizationUnitID,
            int varLoginReferenceID,
            byte varLoginRoleTypeID,
            DateTime varFromDate,
            DateTime varToDate,
            int varItemID,
            int varItemGroupID,
            int varItemTypeID,
            int varItemCategoryID,
            int varSituationID,
            int varReportTypeID,
            bool varIncludeZeroBalanceItem,
            int varReorderLevelID,
            int varItemstype,
            bool varIsTime1,
            int varSupplierID,
            bool varIsT1,
            decimal varOrderForMonth, int varItemSubGroupID, string VarOwnName, int varTypeID,
            string VARStatus

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.RPT_PP_Item_ReOrderLevel_Details(varLoginCompanyID,
             varLoginOrganizationUnitID, varLoginReferenceID, varLoginRoleTypeID, varFromDate,
             varToDate, varItemID, varItemGroupID, varItemTypeID, varItemCategoryID,
             varSituationID, varReportTypeID, varIncludeZeroBalanceItem, varReorderLevelID, varItemstype, varIsTime1, varSupplierID, varIsT1, varOrderForMonth, varItemSubGroupID, VarOwnName,
             varTypeID, VARStatus);
        }
        // ------------- Milind Bane Add -----------------------


        [WebMethod]
        public DataSet GetStockRequestReport(string ItemCode, string TransactionNo, string StockStatus, int StatusId, DateTime startingdate, DateTime endingdate)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.GetStockRequestReport(ItemCode, TransactionNo, StockStatus, StatusId, startingdate, endingdate);
        }

        [WebMethod]
        public DataSet GetTrasactionDetails(string TransactionNo)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.GetStockRequestReport2(TransactionNo);
        }
        [WebMethod]
        public DataSet GetChangeQuantityHistory(string TransactionNo)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.GetChangeQuantityHistory(TransactionNo);
        }


        // ------------- Milind Bane Add -----------------------

        [WebMethod]
        public int UpdateStockRequestDetails(DataSet dataSet, int loginUserId)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.UpdateStockRequestDetails(dataSet, loginUserId);
        }

        [WebMethod]
        public DataSet RPT_PP_Item_Outward_Details(
            int varLoginCompanyID,
            int varLoginOrganizationUnitID,
            int varLoginReferenceID,
            byte varLoginRoleTypeID,
            DateTime varFromDate,
            DateTime varToDate,
            int varTransactionTypeID,
            int varItemID,
            int varItemGroupID,
            int varItemTypeID,
            int varItemCategoryID,
            int varTransferToOUID,
            int varCustomerID,
            int varSupplierID,
            int varStatusID,
            string varBarcodeNo,
            string varOwnName,
            string TransactionNumber,
            int varStockStatusID,
            int varLoginUserID,
            bool varIsT1
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.RPT_PP_Item_Outward_Details(varLoginCompanyID,
             varLoginOrganizationUnitID, varLoginReferenceID, varLoginRoleTypeID, varFromDate,
             varToDate, varTransactionTypeID, varItemID, varItemGroupID, varItemTypeID, varItemCategoryID, varTransferToOUID, varCustomerID, varSupplierID, varStatusID, varBarcodeNo, varOwnName, TransactionNumber, varStockStatusID, varLoginUserID, varIsT1);
        }

        [WebMethod]
        public DataSet PP_Transaction_Within_Shelves_Details(
            int varLoginOrganizationUnitID,
            DateTime varFromDate,
            DateTime varToDate,
            int varTransactionTypeID,
            int varItemID,
            int varItemGroupID,
            int varItemTypeID,
            int varItemCategoryID,
            string varBarcodeNo, int varsituationid, int varShalvesID, string varTransactionNumber, int varSelectedValue
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_Transaction_Within_Shelves_Details(
             varLoginOrganizationUnitID, varFromDate,
             varToDate, varTransactionTypeID, varItemID, varItemGroupID, varItemTypeID, varItemCategoryID, varBarcodeNo, varsituationid, varShalvesID, varTransactionNumber, varSelectedValue);
        }

        [WebMethod]
        public DataSet PP_Transaction_Within_Shelves_Details_Import(
            int varLoginOrganizationUnitID,
            DateTime varFromDate,
            DateTime varToDate,
            int varTransactionTypeID,
            int varItemID,
            int varItemGroupID,
            int varItemTypeID,
            int varItemCategoryID,
            string varBarcodeNo, int varsituationid, int varShalvesID, string varTransactionNumber, int varSelectedValue,
             string varFileType,
               string varFilePath
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Import_Information(
             varLoginOrganizationUnitID, varFromDate,
             varToDate, varTransactionTypeID, varItemID, varItemGroupID, varItemTypeID, varItemCategoryID, varBarcodeNo, varsituationid, varShalvesID, varTransactionNumber, varSelectedValue
             , varFileType, varFilePath);
        }


        [WebMethod]
        public DataSet PO_Import(
            int varCompanyID,
            int varOrganizationUnitID,
            string varBarcodeNo, int varsituationid,
            string varFileType,
            string varFilePath,
            string varRefDocNoForm,
            int varRefDocID, int varRefDocReferenceID, int varRefDocSSCID, int varSupplierID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PO_Import(
            varCompanyID, varOrganizationUnitID, varBarcodeNo,
            varsituationid, varFileType, varFilePath, varRefDocNoForm, varRefDocID, varRefDocReferenceID, varRefDocSSCID, varSupplierID);

        }
        [WebMethod]
        public int Assign_Shelvesto_Update(DataSet SQL_MyDataSet_Detail_Information, short varModifyByID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Assign_Shelvesto_Update(Session, SQL_MyDataSet_Detail_Information, varModifyByID);
        }
        [WebMethod]
        public int Assign_Shelvesto_Update_New(DataSet AssignSelves, string varDataSetName, string varTableName, int varModifyByID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Assign_Shelvesto_Update_New(Session, AssignSelves, varDataSetName, varTableName, varModifyByID);
        }

        [WebMethod]
        public int AssignMultiple_Save_Update(DataSet SQL_MyDataSet_Detail_Information, string varBarcodeNo, int BarcodeID, int BarcodeDetailID, int OrganizationUnitID, int UnAssignUnit, int varModifyByID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Save_Detail_Information(SQL_MyDataSet_Detail_Information, varBarcodeNo, BarcodeID, BarcodeDetailID, OrganizationUnitID, UnAssignUnit, varModifyByID);
        }

        #endregion

        #region RPT_MM_VerifyInwardOutward_Details
        [WebMethod]
        public DataSet MM_RPT_VerifyInwardOutward(
            int varOUID,
            string varItemCode,
            int varSituationID,
            string varBarcodeNo,
            string varTransactionType,
            DateTime varFromDate,
            DateTime varToDate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.MM_RPT_VerifyInwardOutward(varOUID, varItemCode, varSituationID, varBarcodeNo, varTransactionType, varFromDate, varToDate);
        }
        #endregion


        #region RPT_Challan_No_Report
        [WebMethod]
        public DataSet RPT_Challan_No_Report(
            string varTrackingno,
            string varChallanNo,
            int LoginUserID,
            int varLoginReferenceID,
            byte varLoginRoleTypeID,
            int varOrganizationUnit,
            DateTime varRefDocDate,
            int varVerifyStatus,
            DateTime varFromDate,
            DateTime varToDate,
            string varImpressionNo
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Challan_No_Report(varTrackingno, varChallanNo, LoginUserID, varLoginReferenceID, varLoginRoleTypeID, varOrganizationUnit, varRefDocDate, varVerifyStatus,
                 varFromDate, varToDate, varImpressionNo);
        }
        #endregion

        #region RPT_PP_Asset_Movement_Report

        [WebMethod]
        public DataSet RPT_PP_Asset_Movement_Report(
            int varLoginCompanyID,
            int varLoginOrganizationUnitID,
            int varLoginReferenceID,
            byte varLoginRoleTypeID,
            DateTime varFromDate,
            DateTime varToDate,
            int varItemID,
            int varItemGroupID,
            int varItemTypeID,
            int varItemCategoryID,
            byte varStatusID,
            byte varIssueTypeID,
            int varEmployeeID,
            string varSerialNo,
            int varSituationID,
            int varReportTypeID,
            bool varIncludeZeroBalanceItem,
            string varBarcode
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.RPT_PP_Asset_Movement_Report(varLoginCompanyID,
             varLoginOrganizationUnitID, varLoginReferenceID, varLoginRoleTypeID, varFromDate,
             varToDate, varItemID, varItemGroupID, varItemTypeID, varItemCategoryID, varStatusID,
             varIssueTypeID, varEmployeeID, varSerialNo,
             varSituationID, varReportTypeID, varIncludeZeroBalanceItem, varBarcode);
        }
        #endregion


        #region RPT_Show_TM_Report

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_Show_TM_Report
        (
             System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            DataSet SQL_ReportDataSet
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.RPT_Show_TM_Report(Session, page, myReportDocument, SQL_ReportDataSet);
        }


        #endregion


        #region RPT_PP_Item_Details

        [WebMethod]
        public DataSet RPT_PP_LabTechnician_Live_Count(
            int varDepartmentID,
            int varSelctedProcessID,
            string varSelctedProcess,
            string varSelctedDay,
            string varEmployee,
            DateTime varTransactionDate,
            DateTime varFromDate,
            DateTime varToDate,
            int varEmployeeID,
            int varLocation,
            byte varSituationID,
            string varSessionID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.RPT_PP_LabTechnician_Live_Count(varDepartmentID,
                varSelctedProcessID, varSelctedProcess, varSelctedDay, varEmployee, varTransactionDate,
             varFromDate, varToDate, varEmployeeID,
             varLocation, varSituationID, varSessionID);
        }
        [WebMethod]
        public DataSet RPT_PP_LabTechnician_Live_Count_SingleProcess(
            int varDepartmentID,
            string varSelctedProcess,
            string varSelctedDay,
            string varEmployee,
            int varLocation,
            byte varSituationID,
            string varJobType,
            bool varShowHourlyReport
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.RPT_PP_LabTechnician_Live_Count_SingleProcess(varDepartmentID,
            varSelctedProcess, varSelctedDay, varEmployee,
             varLocation, varSituationID, varJobType, varShowHourlyReport);
        }
        #endregion

        #region RPT_PP_CustomerAnalysis

        [WebMethod]
        public DataSet RPT_PP_CustomerAnalysis(
            byte varReportTypeID,
            string varSelectedTerritory,
            string varSelectedArea,
            byte varSelectedHeaderType,
            string varSelectedHeaders,
            string varSelectedMonth,
            string varSelectedYear,
            int varSelectedCustomer,
            int varOUID,
             int varLoginReferenceID,
            int varLoginUserID,
            int varLoginRoleTypeID,
            byte varNatureOfBusiness,
            string varSelectedOU,
            bool varAllProduct,
            bool varAllMonths,
            bool varAllOUs,
            int varWeekID,
            int varVariationTypeID,
            decimal varPercentage,
            int varCriteriaID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.RPT_PP_CustomerAnalysis(varReportTypeID,
             varSelectedTerritory,
             varSelectedArea,
             varSelectedHeaderType,
             varSelectedHeaders,
             varSelectedMonth,
             varSelectedYear,
             varSelectedCustomer,
             varOUID,
             varLoginReferenceID,
             varLoginUserID,
             varLoginRoleTypeID, varNatureOfBusiness, varSelectedOU, varAllProduct,
             varAllMonths,
             varAllOUs,
             varWeekID,
             varVariationTypeID,
             varPercentage,
             varCriteriaID
             );
        }

        //Neha
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful View_ProductCategoryDetails_Report
         (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varLoginOrganizationUnitID,
                int varCustomerID,
                int varMonth,
                string varYear,
                string varProductCategory,
                byte varSituationID,
                out DataSet returnDataSet
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.View_ProductCategoryDetails_Report(varSoftwareSubComponentID, varLoginOrganizationUnitID,
                varCustomerID, varMonth, varYear, varProductCategory, varSituationID, out returnDataSet);
        }

        #endregion


        #region  PP_CreditCasesDetail

        [WebMethod]
        public int PP_TCreditCases_Save_Information(System.Web.SessionState.HttpSessionState Session, DateTime varTransactionDate,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCreditCases();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCreditCases.Save_CreditCaseDetail_Information(Session, varTransactionDate, SQL_MyDataSet_Detail_Information);
        }
        [WebMethod]
        public int PP_TCreditCases_Save_Information_LateFee(System.Web.SessionState.HttpSessionState Session, DateTime varTransactionDate,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCreditCases();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCreditCases.Save_CreditCaseDetail_Information_LateFee(Session, varTransactionDate, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TCreditCases_Search_Information(
               System.Web.SessionState.HttpSessionState Session,
                string varJobEntryNo,
                byte varSituationID,
                DateTime varSelectedDate,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCreditCases();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCreditCases.Search_CreditCaseDetail_Information(Session,
                 varJobEntryNo,
                 varSituationID,
                  varSelectedDate,
                out returnDataSet,
                out returnDataAdapter);
        }
        #endregion


        #region PP_MShipmentRateSheet

        [WebMethod]
        public int PP_MShipmentRateSheet_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                decimal varWeight,
                decimal varRate,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varShiftCode
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MShipmentRateSheet();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MShipmentRateSheet.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, varWeight, varRate, SQL_MyDataSet_Detail_Information, out varShiftCode);
        }

        [WebMethod]
        public int PP_MShipmentRateSheet_Update
            (
                int varLocationID,
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                decimal varWeight,
                decimal varRate,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MShipmentRateSheet();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MShipmentRateSheet.Update(Session, varLocationID, varCode, varDescription, varAutomaticNumberingSystem, varWeight, varRate, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_MShipmentRateSheet_Delete
            (int varLocationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MShipmentRateSheet();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MShipmentRateSheet.Delete(varLocationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MShipmentRateSheet_Search
            (
                string varCode,
                string varDescription,
                decimal varWeight,
                decimal varRate,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MShipmentRateSheet();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MShipmentRateSheet.Search(Session, varCode, varDescription, varWeight, varRate, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MShipmentRateSheet_QuickSearch
            (
                    string varCodeDescription,
                    decimal varWeight,
                    decimal varRate,
                    Byte varSituationID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MShipmentRateSheet();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MShipmentRateSheet.QuickSearch(Session, varCodeDescription, varWeight, varRate, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet PP_MShipmentRateSheet_DetailSearch(
               System.Web.SessionState.HttpSessionState Session,
                int varShipmentRateSheetID,
                DateTime varTransactionDate,
                byte varSituationID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MShipmentRateSheet();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MShipmentRateSheet.PP_MShipmentRateSheet_DetailSearch(Session,
                varShipmentRateSheetID,
                varTransactionDate,
                varSituationID);
        }

        [WebMethod]
        public DataSet PP_TCustomerInvoice_OtherCharges(
               System.Web.SessionState.HttpSessionState Session,
                int varCustomerID,
                DateTime varTransactionDate,
                byte varSituationID,
             string varTransactionNumber
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MShipmentRateSheet();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MShipmentRateSheet.PP_TCustomerInvoice_OtherCharges(Session,
                varCustomerID,
                varTransactionDate,
                varSituationID, varTransactionNumber);
        }
        #endregion

        #region Verify Job Out - Vikash
        [WebMethod]
        public DataSet Show_PP_Verify_JobCart(
            System.Web.SessionState.HttpSessionState Session,
            Page page,
            short varSoftwareSubComponentID,
            byte varLoginRoleTypeID,
            int varLoginUserid,
            int varCustomerID,
            int varReferenceCustomerID,
            int varBranchID,
            int varDoctorID,
            DateTime varStartDate,
            DateTime varEndDate,
            int varLoginOrgUnitID,
            int varLoginReferenceID,
            int varJobTypeSoftSubComponentID,
            int varVerifyStatus,
            int varState,
            int varCity,
            int varStation,
            int varArea
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_PP_Verify_JobCart(Session, page,
                (short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginUserid, varCustomerID, varReferenceCustomerID, varBranchID, varDoctorID,
                 varStartDate, varEndDate, varLoginOrgUnitID, varLoginReferenceID, varJobTypeSoftSubComponentID, varVerifyStatus, varState, varCity, varStation, varArea);
        }



        [WebMethod]
        public DataSet Show_PP_CustomerOutstandingLocal(
            System.Web.SessionState.HttpSessionState Session,
            Page page,
            //short varSoftwareSubComponentID,
            byte varLoginRoleTypeID,
            int varLoginUserid,
            int varLoginOrgUnitID,
            int varLoginReferenceID,
            int varCompanyID,
            int varCustomerID,
            int varState,
            int varCity,
            int varStation
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_PP_CustomerOutstandingLocal(Session, page,
                //(short)varSoftwareSubComponentID, 
                varLoginRoleTypeID, varLoginUserid,
                varLoginOrgUnitID, varLoginReferenceID, varCompanyID, varCustomerID, varState, varCity, varStation);
        }



        public int Insert_PP_TJobEntry_Verification(string varImpressionNo, int varVerifyById)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Insert_PP_TJobEntry_Verification(varImpressionNo, varVerifyById);
        }
        //=====
        public int Insert_PP_TDelivery_Verification(string varImpressionNo, int varVerifyById)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobDelivery();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobDelivery.Insert_PP_TDelivery_Verification(varImpressionNo, varVerifyById);
        }
        //======
        public int Update_PP_TJobEntry_EntryDate(DataSet ds, DateTime varNewEntryDate, int varUserID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Update_PP_TJobEntry_EntryDate(ds, varNewEntryDate, varUserID);
        }
        #endregion

        [WebMethod]
        public DataSet Show_PP_CustomerReceipt(
            System.Web.SessionState.HttpSessionState Session,
            Page page,
            int varCustomerID,
            DateTime varStartDate,
            DateTime varEndDate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_PP_CustomerReceipt(Session, page, varCustomerID, varStartDate, varEndDate);
        }


        [WebMethod]
        public DataSet Show_PP_VerifyStockBarcode(
    System.Web.SessionState.HttpSessionState Session,

        int varOUID,
         int varSituationID
    )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_PP_VerifyStockBarcode(Session, varOUID, varSituationID);
        }

        [WebMethod]
        public DataSet Show_New_CustomerDashboard(
        System.Web.SessionState.HttpSessionState Session,
        int varOUID
        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_New_CustomerDashboard(Session, varOUID);
        }

        [WebMethod]
        public DataSet Show_PP_ItemMoving(
            System.Web.SessionState.HttpSessionState Session,
            Page page,
            int varsourceID,
            int varDurationID,
            int varItemID,
            int varItemCodeTypeID,
            int varItemGroupID,
            int varItemCategoryID,
            int varOUID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_PP_ItemMoving(Session, page, varsourceID, varDurationID, varItemID,
            varItemCodeTypeID, varItemGroupID, varItemCategoryID, varOUID);
        }
        [WebMethod]
        public int Delete_PP_Dashboard_Coupon
            (
            int varDeletedCustomerID,
            int varDeletedCouponID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Delete_PP_Dashboard_Coupon(varDeletedCustomerID, varDeletedCouponID);
        }

        [WebMethod]
        public bool fn_check_couponexist
            (
            int varDeletedCouponID,
            int varDeletedCustomerID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.fn_check_couponexist(varDeletedCouponID, varDeletedCustomerID);
        }


        [WebMethod]
        public DataSet Show_PP_Dashboard_Coupon(
            System.Web.SessionState.HttpSessionState Session,
            Page page,
            DateTime varStartDate,
            DateTime varEndDate,
            int varCustomer,
            int varCouponID,
            int varSituationID,
            bool varShowAvaliableCoupon,
            int varOrganizationUnitID, int varLoginUserID
            , int VarLoginCompanyID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_PP_Dashboard_Coupon(Session, page, varStartDate, varEndDate, varCustomer, varCouponID, varSituationID, varShowAvaliableCoupon, varOrganizationUnitID, varLoginUserID, VarLoginCompanyID);
        }
        [WebMethod]
        public DataSet Show_PP_Dashboard_VerifiedJobCardUser(
         DateTime varStartDate,
           DateTime varEndDate,
           int varUserID,
           int varLoginUserID,
           int varCompanyID,
           int varLoginReferenceID,
           int varSituationID
          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_PP_Dashboard_VerifiedJobCard(varStartDate, varEndDate, varUserID,
                varLoginUserID, varCompanyID, varLoginReferenceID, varSituationID);
        }

        public DataSet Get_SD_SalesOrderDashboardDetailsData(
          System.Web.SessionState.HttpSessionState Session, Page page,
          DateTime varStartDate,
          DateTime varEndDate,
          int varSaleOrderID,
          int vaCustomerID,
          string varTransactionNumber,
          bool varShowLessClosingStock,
           int varOUID,
           int varSaleOrderReferenceID,
            int varItemID
         )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Get_SD_SalesOrderDashboardDetailsData(Session, page, varStartDate,
                varEndDate, varSaleOrderID, vaCustomerID, varTransactionNumber, varShowLessClosingStock, varOUID, varSaleOrderReferenceID, varItemID);
        }
        public DataSet Get_SD_SalesOrderDashboardDeliveryDetailsData(
         System.Web.SessionState.HttpSessionState Session, Page page,
         DateTime varStartDate,
         DateTime varEndDate,
         int varSaleOrderID,
         int vaCustomerID,
         string varTransactionNumber,
         bool varShowLessClosingStock,
          int varOUID,
          int varSaleOrderReferenceID,
          int varItemID,
          int varSituationID
        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Get_SD_SalesOrderDashboardDeliveryDetailsData(Session, page,
                varStartDate, varEndDate, varSaleOrderID, vaCustomerID, varTransactionNumber, varShowLessClosingStock, varOUID, varSaleOrderReferenceID, varItemID, varSituationID);
        }

        [WebMethod]
        public DataSet Get_SD_SalesOrderDashboardData(
           System.Web.SessionState.HttpSessionState Session,
           Page page,
           DateTime varStartDate,
           DateTime varEndDate,
           int varCustomerID,
           int varOUID,
           int varSalesPersonID,
           int varItemID,
           bool varShowLessClosingStock,
           int varReportTypeID,
           int varStatusID,
           int varLoginUserID,
            int varLoginReferenceID,
            int varSoftwareSubComponentID,
           int varLoginRoleTypeID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Get_SD_SalesOrderDashboardData(Session, page, varStartDate, varEndDate, varCustomerID,
            varOUID,
            varSalesPersonID,
            varItemID,
            varShowLessClosingStock,
            varReportTypeID,
            varStatusID,
            varLoginUserID,
            varLoginReferenceID,
            varSoftwareSubComponentID,
            varLoginRoleTypeID
            );
        }


        #region PP_ReceivedCasesDashboard
        [WebMethod]
        public DataSet PP_ReceivedCasesDashboard(
            string varSelectedMonth,
            string varSelectedYear,
            int varSelectedCustomer,
             int varLoginReferenceID,
            int varLoginUserID,
            int varLoginRoleTypeID,
            byte varNatureOfBusiness,
            string varSelectedOU,
            bool varAllOUs,
            int varDigitalOrImportant
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_ReceivedCasesDashboard(
             varSelectedMonth,
             varSelectedYear,
             varSelectedCustomer,
             varLoginReferenceID,
             varLoginUserID,
             varLoginRoleTypeID, varNatureOfBusiness, varSelectedOU, varAllOUs, varDigitalOrImportant);
        }
        #endregion


        #region PP_TCourierRegister
        [WebMethod]
        public DataSet Search_Detail_Information(
            byte varLoginRoleTypeID,
            int varLoginUserID,
            int varLoginReferenceID,
            int varOrganizationUnitID,
            int varDuration,
            byte varStatusID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCourierRegister();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCourierRegister.PP_TCourierRegister_Search_Detail_Information(varLoginRoleTypeID, varLoginUserID, varLoginReferenceID, varOrganizationUnitID, varDuration, varStatusID);
        }

        [WebMethod]
        public int Save_Detail_Information(
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCourierRegister();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCourierRegister.PP_TCourierRegister_Save_Detail_Information(varCreatedByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet View_CourierRegister_Report(
            byte varLoginRoleTypeID,
            int varLoginUserID,
            int varLoginReferenceID,
            int varOrganizationUnitID,
            int varDuration,
            byte varStatusID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCourierRegister();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCourierRegister.PP_TCourierRegister_Search_Detail_Information(varLoginRoleTypeID, varLoginUserID, varLoginReferenceID, varOrganizationUnitID, varDuration, varStatusID);
        }
        #endregion

        // Sudhir
        [WebMethod]
        public DataSet ViewChechSMSEmail_Report(
            //byte varLoginRoleTypeID,
            //int varLoginUserID,
            //int varLoginReferenceID,
            //int varOrganizationUnitID,
            int varType,
            int varStatusID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_Clspp_TCheckSMSEmailStatus();
            return BL_ProductionPlanning.ProductionPlanning.Clspp_TCheckSMSEmailStatus.pp_TCheckSMSEmailStatus_Search_Detail_Information(varType, varStatusID);
        }

        //Neha
        #region TJobProcessNew

        [WebMethod]
        public DataSet RPT_PP_LabTechnician_Live_Count_SingleProcessNew(
            int varDepartmentID,
            int varSelctedProcessID,
            string varSelctedProcess,
            string varSelctedDay,
            string varEmployee,
            DateTime varTransactionDate,
            DateTime varFromDate,
            DateTime varToDate,
            int varEmployeeID,
            int varLocation,
            byte varSituationID,
            string varSessionID,
            int varFixProcessID,
            string varSelectedDay
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.RPT_PP_LabTechnician_Live_Count_SingleProcessNew(varDepartmentID,
                varSelctedProcessID, varSelctedProcess, varSelctedDay, varEmployee, varTransactionDate,
             varFromDate, varToDate, varEmployeeID,
             varLocation, varSituationID, varSessionID, varFixProcessID, varSelectedDay);
        }
        [WebMethod]
        public DataSet RPT_PP_LabTechnician_Live_Count_SingleProcessNew1(
           int varDepartmentID,
           int varSelctedProcessID,
           string varSelctedProcess,
           string varSelctedDay,
           string varEmployee,
           DateTime varTransactionDate,
           DateTime varFromDate,
           DateTime varToDate,
           int varEmployeeID,
           int varLocation,
           int varcmbOrganizationUnitID,
           byte varSituationID,
           string varSessionID,
           int varFixProcessID,
           string varSelectedDay, int varemployeeStatus, int varShowColumn
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.RPT_PP_LabTechnician_Live_Count_SingleProcessNew1(varDepartmentID,
                varSelctedProcessID, varSelctedProcess, varSelctedDay, varEmployee, varTransactionDate,
             varFromDate, varToDate, varEmployeeID,
             varLocation, varcmbOrganizationUnitID, varSituationID, varSessionID, varFixProcessID, varSelectedDay, varemployeeStatus, varShowColumn);
        }

        #endregion

        //Neha
        #region PP_TSupply
        [WebMethod]
        public int PP_TSupply_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varLoginOrganizationUnitID,
                int varLoginCompanyID,
                byte varSupplyTypeID,
                int varCustomerID,
                int varOfficeID,
                int varDoctorID,
                int varNoOfQuantity,
                int varStartNo,
                int varLastNo,
                int varCreatedByID,
                int varModifyByID,
                DataSet PP_TSupply_DashBoardDetails_AWB,
                out string varMessage
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TSupply();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TSupply.Insert(varSoftwareSubComponentID, varLoginOrganizationUnitID,
                varLoginCompanyID, varSupplyTypeID, varCustomerID, varOfficeID, varDoctorID, varNoOfQuantity, varStartNo, varLastNo,
                varCreatedByID, varModifyByID, PP_TSupply_DashBoardDetails_AWB, out varMessage);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_Select_PP_TSupply
         (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varLoginOrganizationUnitID,
                int varLoginCompanyID,
                int varCustomerID,
                int varOfficeID,
                int varDoctorID,
                byte varSituationID,
                byte VarNatureOfBusinessID,
                out DataSet returnDataSet,
                int varSupplyTypeID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TSupply();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TSupply.Search(varSoftwareSubComponentID, varLoginOrganizationUnitID,
                varLoginCompanyID, varCustomerID, varOfficeID, varDoctorID, varSituationID, VarNatureOfBusinessID, out returnDataSet, varSupplyTypeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Print_Supply_Report
       (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
              int varLoginOrganizationUnitID,
              int varLoginCompanyID,
              int varCustomerID,
              int varOfficeID,
              int varDoctorID,
              byte varSituationID,
              byte VarNatureOfBusinessID,
              int varSupplyTypeID
          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Print_Supply_Report(Session, page, myReportDocument, varSoftwareSubComponentID, varLoginOrganizationUnitID,
                varLoginCompanyID, varCustomerID, varOfficeID, varDoctorID, varSituationID, VarNatureOfBusinessID, varSupplyTypeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful View_SupplyDetails_Report
         (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varLoginOrganizationUnitID,
                int varLoginCompanyID,
                int varCustomerID,
                int varOfficeID,
                int varDoctorID,
                byte varSituationID,
                out DataSet returnDataSet,
                int varSupplyTypeID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TSupply();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TSupply.View_SupplyDetails_Report(varSoftwareSubComponentID, varLoginOrganizationUnitID,
                varLoginCompanyID, varCustomerID, varOfficeID, varDoctorID, varSituationID, out returnDataSet, varSupplyTypeID);
        }

        //============================================================================================================
        //Vishal
        [WebMethod]
        public DataSet View_EmployeeInOutDetails_Report
         (
               int employeeID,
               DateTime dtSelectedDate,
               out DataSet SearchResult
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_Attendance();

            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_Attendance.View_EmployeeInOutDetails_Report(employeeID, dtSelectedDate, out SearchResult);
        }

        [WebMethod]
        public DataSet View_EmployeeAdjustmentDetails_Report
       (
             int employeeID,
             DateTime dtSelectedDate,
             out DataSet SearchResult
          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_Attendance();

            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_Attendance.View_EmployeeAdjustmentDetails_Report(employeeID, dtSelectedDate, out SearchResult);
        }
        //============================================================================================================


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TSupplyDetail_Validate
          (

                byte varSituationID,
                string varAWBNo,
                out DataSet returnDataSet
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TSupply();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TSupply.PP_TSupplyDetail_Validate(varSituationID, varAWBNo, out returnDataSet);
        }
        #endregion

        #region PP_TWeightBook
        [WebMethod]
        public int PP_TWeightBook_Save_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varLoginOrganizationUnitID,
                int varLoginCompanyID,
                int varAlloyID,
                int varCreatedbyID,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TSupply();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TSupply.PP_TWeightBook_Save_Detail_Information(varSoftwareSubComponentID, varLoginOrganizationUnitID,
                varLoginCompanyID, varAlloyID, varCreatedbyID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public int Update_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varLoginOrganizationUnitID,
                int varLoginCompanyID,
                int varAlloyID,
                short varCreatedbyID,
                short varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TSupply();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TSupply.PP_TWeightBook_Update_Detail_Information(varSoftwareSubComponentID, varLoginOrganizationUnitID,
                varLoginCompanyID, varAlloyID, varCreatedbyID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TWeightBook_Search_Detail_Information
         (
             BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
             int varLoginOrganizationUnitID,
             int varLoginCompanyID,
             int varCustomerID,
             int varRefCustomerID,
             int varAlloyID,
             int varSituationID,
             string varTransactionNo,
             DateTime varFromDate,
             DateTime varToDate,
             out DataSet returnDataSet
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TSupply();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TSupply.PP_TWeightBook_Search_Detail_Information(varSoftwareSubComponentID, varLoginOrganizationUnitID, varLoginCompanyID, varCustomerID, varRefCustomerID, varAlloyID, varSituationID, varTransactionNo, varFromDate, varToDate, out returnDataSet);
        }

        [WebMethod]
        public DataSet PP_ArticulatorIR_Search_Detail_Information
         (
             BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
             int varLoginOrganizationUnitID,
             int varLoginCompanyID,
             int varSituationID,
             string varTransactionNo,
             DateTime varFromDate,
             DateTime varToDate,
             out string CaseNotAvailable
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Articulator();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Articulator.PP_ArticulatorIR_Search_Detail_Information(varSoftwareSubComponentID, varLoginOrganizationUnitID, varLoginCompanyID, varSituationID, varTransactionNo, varFromDate, varToDate, out CaseNotAvailable);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TWeightBook_Validate
          (
                string varAWBNo,
                out DataSet returnDataSet
          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TSupply();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TSupply.PP_TWeightBook_Validate(varAWBNo, out returnDataSet);
        }
        #endregion

        //
        #region PP_TScanRx
        [WebMethod]
        public int PP_TScanRx_Save_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varReceiveRowJobID,
                int varReferenceID,
                int varReceivingJobDetailID,
                int varModifyByID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TScanRx();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TScanRx.PP_TScanRx_Save_Detail_Information(varSoftwareSubComponentID, varReceiveRowJobID,
                varReferenceID, varReceivingJobDetailID, varModifyByID);
        }

        //[WebMethod]
        //public DataSet PP_TScanRx_Search(int varCustomerID, int varOfficeID, string varBarcodeNo)
        //{
        //    BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TScanRx();
        //    return BL_ProductionPlanning.ProductionPlanning.ClsPP_TScanRx.PP_TScanRx_Search(varCustomerID, varOfficeID, varBarcodeNo);
        //}

        [WebMethod]
        public DataSet PP_TScanRx
        (
           int varReceiveRowJobID,
           int varReferenceID,
           int varReceivingJobDetailID,
           int varCustomerID,
           int varOfficeID,
           string varBarcodeNo,
           int varSituationID
           )
        {
            DataSet returnDataSet = new DataSet();
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TScanRx();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TScanRx.Search_PP_TScanRx(Session, varReceiveRowJobID, varReferenceID, varReceivingJobDetailID, varCustomerID, varOfficeID, varBarcodeNo, varSituationID);
        }

        #endregion

        #region PP_MSaleType

        [WebMethod]
        public int PP_MSaleType_Insert
            (
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                int varGeneralLedgerAccountID,
                out string varPurchaseTypeCode,
                DataSet SQL_MyDataSet_Detail_Information,
                int varParentTCDID,
                int varTaxType,
                decimal varTaxTypePercentage
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSaleType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSaleType.Insert(Session, varCode, varDescription, varOrganizationUnitID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, varGeneralLedgerAccountID, out varPurchaseTypeCode, SQL_MyDataSet_Detail_Information, varParentTCDID, varTaxType, varTaxTypePercentage);
        }

        [WebMethod]
        public int PP_MSaleType_Update
            (
                int varPurchaseTypeID,
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                int varGeneralLedgerAccountID,
                DataSet SQL_MyDataSet_Detail_Information,
                int varParentTCDID,
                int varTaxType,
                decimal varTaxTypePercentage
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSaleType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSaleType.Update(Session, varPurchaseTypeID, varCode, varDescription, varOrganizationUnitID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, varGeneralLedgerAccountID, SQL_MyDataSet_Detail_Information, varParentTCDID, varTaxType, varTaxTypePercentage);
        }

        [WebMethod]
        public int PP_MSaleType_Delete
            (int varPurchaseTypeID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSaleType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSaleType.Delete(varPurchaseTypeID);
        }


        [WebMethod]
        public int usp_Check_ReferenceSaleTypeGroup_exist(int varSalesTypeID, int varHeaderOrganizationUnitID,
            int varSituationID, out string varMessage)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSaleType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSaleType.usp_Check_ReferenceSaleTypeGroup_exist(varSalesTypeID, varHeaderOrganizationUnitID, varSituationID, out varMessage);
        }


        [WebMethod]
        public decimal PP_MSaleType_SavingValidations
            (
            int varPurchaseCategory,
            int varLoginUserID,
            int varSituationID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSaleType();

            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSaleType.Check_For_PP_MSaleType(varPurchaseCategory, varLoginUserID, varSituationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MSaleType_Search
            (
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                int varGeneralLedgerAccountID,
                int varCompanyID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSaleType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSaleType.PP_MSaleType_Search(Session, varCode, varDescription, varOrganizationUnitID, varGeneralLedgerAccountID, varCompanyID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MSaleType_QuickSearch
            (
                int varPurchaseTypeID,
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                int varOrganizationUnitID,
                string varTaxType
              )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSaleType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSaleType.QuickSearch(Session, varPurchaseTypeID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter, varOrganizationUnitID, varTaxType);
        }

        public DataSet PP_MSaleType_Search_Detail_Information
   (
       byte varOrganizationLanguageID,
       byte varLoginLanguageid,
       int varTCDAccountDefinationDetailID,
       int varTCDAccountDefinationID,
       int varLogingChartOfAccountID
   )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSaleType();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MSaleType.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageid, varTCDAccountDefinationDetailID, varTCDAccountDefinationID, varLogingChartOfAccountID);
            return Sql_MyDataSet;
        }
        #endregion
        #region pg_pp_MCustomer_AddAdditionalInformation

        [WebMethod]
        public int Save_Detail_Information_AddAdditionalInformation(
            int varCustomerID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.MCustomer_AddAdditionalInformation_Save_Detail_Information(varCustomerID, varCreatedByID, SQL_MyDataSet_Detail_Information);
        }
        //rupesh






        [WebMethod]
        public int Save_Detail_InformationUser_BranchMapp(
      int varCustomerID,
      int varCreatedByID,
      DataSet SQL_MyDataSet_Detail_Information,
      DataSet DataSet_Customer_Role_Mapping
      )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.MUser_MappingBranch_Save_Detail_Information(varCustomerID, varCreatedByID, SQL_MyDataSet_Detail_Information, DataSet_Customer_Role_Mapping);
        }




        [WebMethod]
        public int Save_Detail_InformationUser(
      int varCustomerID,
      int varCreatedByID,
      DataSet SQL_MyDataSet_Detail_Information
      )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.MUser_AddAdditionalInformation_Save_Detail_Information(varCustomerID, varCreatedByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int Save_Detail_InformationEmployee(
    int varCustomerID,
    int varCreatedByID,
    DataSet SQL_MyDataSet_Detail_Information
    )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.MEmployee_AddAdditionalInformation_Save_Detail_Information(varCustomerID, varCreatedByID, SQL_MyDataSet_Detail_Information);
        }




        [WebMethod]
        public int Save_Detail_InformationProduct(
        int varProductID,
        int varCreatedByID,
          DataSet SQL_MyDataSet_Detail_Information
         )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.MProduct_AddAdditionalInformation_Save_Detail_Information(varProductID, varCreatedByID, SQL_MyDataSet_Detail_Information);
        }





        [WebMethod]
        public int Save_Detail_Information_remarks(
            int varCustomerID,
           int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_LabguruRequirements();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_LabguruRequirements.PP_LabguruRequirements_Remark_Save_Detail_Information(varCustomerID, varCreatedByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet View_AdditionalInformation_remark(
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varLoginOrganizationUnitID,
            byte varLoginLanguageID,
            int varCustomerID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_LabguruRequirements();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_LabguruRequirements.PP_LabguruRequirements_Remark_Search_Detail_Information(varSoftwareSubComponentID,
            varLoginOrganizationUnitID, varLoginLanguageID, varCustomerID);
        }


        [WebMethod]
        public DataSet View_AdditionalInformation(
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varLoginOrganizationUnitID,
            byte varLoginLanguageID,
            int varCustomerID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.MCustomer_AddAdditionalInformation_Search_Detail_Information(varSoftwareSubComponentID,
            varLoginOrganizationUnitID, varLoginLanguageID, varCustomerID);
        }


        [WebMethod]
        public DataSet Search_Detail_Information_MCustomer_BDE_DeliveryBoy_Mapping(
          int varCustomerID,
          int varTypeID
          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.MCustomer_BDE_DeliveryBoy_Mapping(varCustomerID, varTypeID);
        }

        [WebMethod]
        public DataSet Search_Detail_Information_PP_MProduct_Warranty_Mapping(
         int varProductID

         )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.MProduct_Warranty_Mapping(varProductID);
        }

        [WebMethod]
        public DataSet Search_Detail_Information_MCustomer_CreditCardAndeChecks(
          int varCustomerID

          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.MCustomer_CreditCardAndeChecks(varCustomerID);
        }

        [WebMethod]
        public DataSet Search_Detail_Information_MCustomer_eChecks(
         int varCustomerID

         )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.MCustomer_eChecks(varCustomerID);
        }



        [WebMethod]
        public int Save_Detail_Information_MCustomer_BDE_DeliveryBoy_Mapping(System.Web.SessionState.HttpSessionState Session, int varCustomerID, int vartypeID, string vartype, int varCreatedByID, int varModifyByID,
          DataSet SQL_MyDataSet_Detail_Information
          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.Save_Information_MCustomer_BDE_DeliveryBoy_Mapping(Session, varCustomerID, vartypeID, vartype, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int Save_Detail_Information_PP_MProduct_Warranty_Mapping(System.Web.SessionState.HttpSessionState Session, int varProductID, int varCreatedByID, int varModifyByID,
         DataSet SQL_MyDataSet_Detail_Information
         )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.Save_Information_PP_MProduct_Warranty_Mapping(Session, varProductID, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int Save_Detail_Information_MCustomer_CreditCard(System.Web.SessionState.HttpSessionState Session, int varCustomerID, int varCreatedByID, int varModifyByID,
          DataSet SQL_MyDataSet_Detail_Information
          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.Save_Information_MCustomer_CreditCard(Session, varCustomerID, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int Save_Detail_Information_MCustomer_eChakes(System.Web.SessionState.HttpSessionState Session, int varCustomerID, int varCreatedByID, int varModifyByID,
         DataSet SQL_MyDataSet_Detail_Information
         )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.Save_Information_MCustomer_echakes(Session, varCustomerID, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }






        [WebMethod]
        public DataSet Search_Detail_Information_MSalesZone_Mapping(
         int varSalesZoneID
         )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSalesZone();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSalesZone.MSalesZones_mapping(varSalesZoneID);
        }












        //rupesh
        [WebMethod]
        public DataSet View_AdditionalInformationUser(
           BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
           int varLoginOrganizationUnitID,
           byte varLoginLanguageID,
           int varUserID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.MUser_AddAdditionalInformation_Search_Detail_Information(varSoftwareSubComponentID,
            varLoginOrganizationUnitID, varLoginLanguageID, varUserID);
        }



        [WebMethod]
        public DataSet View_AdditionalInformationUser_Branch_Mapping(
           BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
           int varLoginOrganizationUnitID,
           byte varLoginLanguageID,
           int varUserID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.MUser_MappingBranch_Search_Detail_Information(varSoftwareSubComponentID,
            varLoginOrganizationUnitID, varLoginLanguageID, varUserID);
        }




        [WebMethod]
        public DataSet View_AdditionalInformationEmployee(
         BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
         int varLoginOrganizationUnitID,
         byte varLoginLanguageID,
         int varEmployeeID
         )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.MEmployee_AddAdditionalInformation_Search_Detail_Information(varSoftwareSubComponentID,
            varLoginOrganizationUnitID, varLoginLanguageID, varEmployeeID);
        }


        [WebMethod]
        public DataSet View_AdditionalInformationProduct(
     int varSoftwareSubComponentID,
      int varLoginOrganizationUnitID,
      byte varLoginLanguageID,
      int varProductID
      )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.MProduct_AddAdditionalInformation_Search_Detail_Information(0,
            varLoginOrganizationUnitID, varLoginLanguageID, varProductID);
        }

        #endregion


        #region pg_rpt_pp_CustomerAnalysis_New_Attempts
        [WebMethod]
        public DataSet PP_CustomerAnalysis_New_Attempts_Search_Attempt_Information
            (
                  byte varTypeOfReportID,
        byte varHeaderTypeID,
        string varCode,
        string varMonth,
        string varYear
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_CustomerAnalysis_New_Attempts();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_CustomerAnalysis_New_Attempts.Search_Attempt_Detail_Information(varTypeOfReportID,
         varHeaderTypeID, varCode, varMonth, varYear);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int Save_CustomerAnalysis_New_Attempt_Information
            (byte varTypeOfReportID,
             byte varHeaderTypeID,
             string varCustomerCode,
             string varMonth,
             string varYear,
             int varCreatedByID,
             DataSet SQL_MyDataSet_Detail_Information,
             string varHeaderName)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_CustomerAnalysis_New_Attempts();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_CustomerAnalysis_New_Attempts.Save_Prospect_Attempt_Information(varTypeOfReportID, varHeaderTypeID, varCustomerCode, varMonth, varYear, varCreatedByID, SQL_MyDataSet_Detail_Information, varHeaderName);
        }

        [WebMethod]
        public DataSet Search_CustomerFollowUp_Detail_Information
            (
            int varCustomerID,
            DateTime varFrom,
            DateTime varTo
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_CustomerAnalysis_New_Attempts();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_CustomerAnalysis_New_Attempts.Search_CustomerFollowUp_Detail_Information(varCustomerID,
            varFrom, varTo);
            return Sql_MyDataSet;
        }
        #endregion

        #region pg_Shipment_Dashboard
        [WebMethod]
        public DataSet ViewShipmentDashboard_ReportSet(
            byte varLoginRoleTypeID,
            int varLoginUserID,
            int varLoginReferenceID,
            int varOrganizationUnitID,
            int varDuration,
            string varSelectedOU,
            bool varAllOUs
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TCourierRegister();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TCourierRegister.ViewShipmentDashboard_Search_Detail_Information(varLoginRoleTypeID, varLoginUserID, varLoginReferenceID, varOrganizationUnitID, varDuration, varSelectedOU,
            varAllOUs);
        }
        #endregion

        #region pg_RescheduledCases_Dashboard
        [WebMethod]
        public DataTable PP_RescheduledCases_Dashboard(
            short varSoftwareSubComponentID,
            byte varNatureOfBusinessID,
            int varCustomerID,
            int varBranchID,
            int varCustomerAreaID,
            byte varDays,
            byte varSituationID,
            int varLoginUserid,
            byte varLoginRoleTypeID,
            int varReferenceID,
            int varOrganizationUnitID,
            bool varConsiderFinancialYear,
            int varRefCustomerID,
            string varImpNo,
            DateTime varFromDate,
            DateTime varToDate,
            int varRescResonID,
            string varSelectedOU,
            bool varAllOUs,
            int varDigitalOrImportant,
            int varJobEntryLocationID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_RescheduledCases_Dashboard(
                varSoftwareSubComponentID, varNatureOfBusinessID, varCustomerID, varBranchID, varCustomerAreaID, varDays, varSituationID,
                varLoginUserid, varLoginRoleTypeID, varReferenceID, varOrganizationUnitID,
                varConsiderFinancialYear, varRefCustomerID, varImpNo, varFromDate, varToDate, varRescResonID, varSelectedOU, varAllOUs, varDigitalOrImportant,
                varJobEntryLocationID);
        }
        #endregion

        #region pg_pp_CustomerFeedback_Portal
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_CustomerFeedback_Portal_Select
         (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varLoginOrganizationUnitID,
                int varLoginCompanyID,
                int varCustomerID,
                int varOfficeID,
                int varRefCustomerID,
                string varPatient,
                string varImpNo,
                DateTime varFromDate,
                DateTime varToDate,
                out DataSet returnDataSet
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_CustomerFeedback_Portal();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_CustomerFeedback_Portal.Search(varSoftwareSubComponentID, varLoginOrganizationUnitID,
                varLoginCompanyID, varCustomerID, varOfficeID, varRefCustomerID, varPatient, varImpNo, varFromDate, varToDate, out returnDataSet);
        }
        #endregion

        #region PP_JobDelivery_Dashboard

        [WebMethod]
        public DataTable PP_JobDelivery_Dashboard(
            short varSoftwareSubComponentID,
            byte varNatureOfBusinessID,
            int varCustomerID,
            int varBranchID,
            int varCustomerAreaID,
            byte varDays,
            byte varSituationID,
            int varLoginUserid,
            byte varLoginRoleTypeID,
            int varReferenceID,
            int varOrganizationUnitID,
            bool varConsiderFinancialYear,
            int varRefCustomerID,
            string varImpNo,
            DateTime varFromDate,
            DateTime varToDate,
            int varDoctorID,
            bool varAllOUs,
            string varSelectedOU,
            int varDigitalOrImportant
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_JobDelivery_Dashboard(
                varSoftwareSubComponentID, varNatureOfBusinessID, varCustomerID, varBranchID, varCustomerAreaID, varDays, varSituationID,
                varLoginUserid, varLoginRoleTypeID, varReferenceID, varOrganizationUnitID,
                varConsiderFinancialYear, varRefCustomerID, varImpNo, varFromDate, varToDate, varDoctorID, varAllOUs, varSelectedOU, varDigitalOrImportant);
        }
        #endregion

        //rupesh DuedateDepartmentWise
        //PP_DueDateDepartmetWise_Dashboard


        #region PP_DueDateDepartmetWise_Dashboard

        [WebMethod]
        public DataTable PP_DueDateDepartmetWise_Dashboard(

            int varOrganizationUnitID,
            int varCustomerID,
            int varFilterID,
            int varSituationID,
            int varDepartmentID,
            int varDueFlag,
            int varJobEntryLocID,
            int varLoginUserID,
            int varAttentionID,
            int varCaseTypeID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_DueDateDepartmetWise_Dashboard(
                varOrganizationUnitID, varCustomerID, varFilterID, varSituationID, varDepartmentID, varDueFlag, varJobEntryLocID, varLoginUserID, varAttentionID, varCaseTypeID);

        }
        #endregion



        #region pg_pp_TnternalRedo
        [WebMethod]
        public DataSet Search_Detail_Information_pp_TnternalRedo(
                  DateTime varFromDate,
                   DateTime varToDate


                  )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TInternalRedo();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TInternalRedo.Get_PP_TInternalRedo(varFromDate, varToDate);
        }

        [WebMethod]
        public int Save_Detail_Information_pp_TnternalRedo(System.Web.SessionState.HttpSessionState Session, int varCreatedByID, int varModifyByID,
        DataSet SQL_MyDataSet_Detail_Information
        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TInternalRedo();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TInternalRedo.Save_Information_pp_TnternalRedo(Session, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        public DataSet Select_PP_MBasePoint_Setup
        (
         int varSituationID,
         int varBasePointID,
         int varTypeID
        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TInternalRedo();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TInternalRedo.Select_PP_MBasePoint_Setup(varSituationID, varBasePointID, varTypeID);

        }

        [WebMethod]
        public int PP_MBasePoint_Setup_save(int varSituationID,
         int varBasePointID,
         int varTypeID,
        DataSet varDataset
       )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TInternalRedo();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TInternalRedo.PP_MBasePoint_Setup_Update(Session, varSituationID, varBasePointID, varTypeID, varDataset);
        }







        #endregion




        //Vishal

        //[WebMethod]
        //public int PP_LabguruRequirements_Save_Information(System.Web.SessionState.HttpSessionState Session, int varCreatedByID, int varModifyByID,
        //    DataSet SQL_MyDataSet_Detail_Information
        //    )
        //{
        //    //BL_HR.HR.Initialize_ClsHr_TEmployeeAdvance();
        //    BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_LabguruRequirements();
        //    //return BL_HR.HR.ClsPP_TEmployeeAdvance.Save_LabguruRequirement_Information(Session, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        //    return BL_ProductionPlanning.ProductionPlanning.ClsPP_LabguruRequirement.Save_LabguruRequirement_Information(Session, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        //}

        //Vishal  

        #region RPT_PP_DeactivatedCustomers

        [WebMethod]
        public DataSet ViewDeactivatedCustomers_Report(
            int varLoginRoleTypeID,
            int varLoginUserID,
            int varLoginReferenceID,
            int varOUID,
            string varSelectedOU,
            bool varAllOUs,
            int varCustomerID,
            int varStateID,
            int varAreaID,
            int varCityID,
            int varStationID,
            int varDuraion
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.ViewDeactivatedCustomers_Report(
             varLoginRoleTypeID,
             varLoginUserID,
             varLoginReferenceID,
             varOUID,
             varSelectedOU,
             varAllOUs,
             varCustomerID,
             varStateID,
             varAreaID,
             varCityID,
             varStationID,
             varDuraion
             );
        }

        #endregion

        #region RPT_PP_CustomerEntryReport

        [WebMethod]
        public DataSet ViewCustomerEntry_Report(
            int varLoginRoleTypeID,
            int varLoginUserID,
            int varLoginReferenceID,
            int varOUID,
            string varSelectedOU,
            bool varAllOUs,
            int varStateID,
            int varAreaID,
            int varCityID,
            int varStationID,
            DateTime varFromDate,
            DateTime varToDate,
            int varCustomerID,
            byte varNatureOfBusiness,
            byte varWeek,
            byte varSituationID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.ViewCustomerEntry_Report(
             varLoginRoleTypeID,
             varLoginUserID,
             varLoginReferenceID,
             varOUID,
             varSelectedOU,
             varAllOUs,
             varStateID,
             varAreaID,
             varCityID,
             varStationID,
             varFromDate,
             varToDate,
             varCustomerID,
             varNatureOfBusiness,
             varWeek,
             varSituationID
             );
        }

        #endregion

        #region pg_QueryOtherInstructions

        [WebMethod]
        public DataSet ViewQueryOtherInstructions_Report(
            int varLoginRoleTypeID,
            int varLoginUserID,
            int varLoginReferenceID,
            int varOrganizationUnitID,
            int SituationID,
            string varQueryInfo,
            DateTime varFromDate,
            DateTime varToDate,
            int varDepartment,
            string varCode
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.ViewQueryOtherInstructions_Report(
             varLoginRoleTypeID,
             varLoginUserID,
             varLoginReferenceID,
             varOrganizationUnitID,
             SituationID,
             varQueryInfo, varFromDate, varToDate, varDepartment, varCode
             );
        }

        #endregion

        #region PP_MCity

        [WebMethod]
        public int PP_MCity_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                string varCode,
                string varDescription,
                string varEmailID,
                string varMobileNo,
               string varSMSFormatforJobdispatch,
            bool varAutomaticNumberingSystem,
            out string varCityCode,
            string SMSFormatforJobEntry,
            string varAlignerCommEmailID,
                string varAlignerCommMobileNo,
                int varDeliveryDay,
                int varSkillID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Insert((short)varSoftwareSubcomponentID, varCode, varDescription, varEmailID, varMobileNo, varSMSFormatforJobdispatch, varAutomaticNumberingSystem, out varCityCode,
                SMSFormatforJobEntry, varAlignerCommEmailID, varAlignerCommMobileNo, varDeliveryDay, varSkillID);
        }

        [WebMethod]
        public int PP_MCity_Update
            (int varCityID,
                string varCode,
                string varDescription,
                string varEmailID,
                string varMobileNo,
                string varSMSFormatforJobdispatch,
            bool varAutomaticNumberingSystem,
            string SMSFormatforJobEntry,
             string varAlignerCommEmailID,
                string varAlignerCommMobileNo,
                int varDeliveryDay,
                bool varIsDeactivate,
                int varSkillID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Update(varCityID, varCode, varDescription, varEmailID, varMobileNo, varSMSFormatforJobdispatch, varAutomaticNumberingSystem,
                SMSFormatforJobEntry, varAlignerCommEmailID, varAlignerCommMobileNo, varDeliveryDay, varIsDeactivate, varSkillID);
        }

        [WebMethod]
        public int PP_MCity_Delete
            (int varCityID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Delete(varCityID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCity_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varOrganizationUnitID,
                string varCode,
                string varDescription,
                string varEmailID,
                string varMobileNo,
                string varSMSFormatForJobDispatch,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                string SMSFormatforJobEntry,
                 string varAlignerCommEmailID,
                string varAligenerCommMobileNo,
                int varDeliveryDays
                )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Search((short)varSoftwareSubcomponentID, varOrganizationUnitID, varCode, varDescription, varEmailID, varMobileNo, varSMSFormatForJobDispatch, varForQuickSearch, out returnDataSet, out returnDataAdapter,
                SMSFormatforJobEntry,
                varAlignerCommEmailID, varAligenerCommMobileNo,
                varDeliveryDays);
        }

        #endregion

        #region PP_MStation

        [WebMethod]
        public int PP_MStation_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                out string varStationCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MStation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MStation.Insert((short)varSoftwareSubcomponentID, varCode, varDescription, varAutomaticNumberingSystem, out varStationCode);
        }

        [WebMethod]
        public int PP_MStation_Update
            (int varStationID,
                string varCode,
                string varDescription,
            bool varAutomaticNumberingSystem,
            bool varIsDeactivate)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MStation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MStation.Update(varStationID, varCode, varDescription, varAutomaticNumberingSystem, varIsDeactivate);
        }

        [WebMethod]
        public int PP_MStation_Delete
            (int varStationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MStation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MStation.Delete(varStationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MStation_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varOrganizationUnitID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MStation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MStation.Search((short)varSoftwareSubcomponentID, varOrganizationUnitID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PP_TerritoryCity_Mapping

        [WebMethod]
        public void City_Station_IsExist
        (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                string varCity,
                string varStation,
            out bool IsExist)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TerritoryCity_Mapping();
            BL_ProductionPlanning.ProductionPlanning.ClsPP_TerritoryCity_Mapping.City_Station_IsExist((short)varSoftwareSubcomponentID, varCity, varStation, out IsExist);
        }


        [WebMethod]
        public int PP_TerritoryCity_Mapping_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varStateID,
                int varCityID,
                int varStationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TerritoryCity_Mapping();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TerritoryCity_Mapping.Insert((short)varSoftwareSubcomponentID, varStateID, varCityID, varStationID);
        }

        [WebMethod]
        public int PP_TerritoryCity_Mapping_Update
            (
                int varMappingID,
                int varStateID,
                int varCityID,
                int varStationID
               )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TerritoryCity_Mapping();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TerritoryCity_Mapping.Update(varMappingID, varStateID, varCityID, varStationID);
        }

        [WebMethod]
        public int PP_TerritoryCity_Mapping_Delete
            (int varMappingID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TerritoryCity_Mapping();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TerritoryCity_Mapping.Delete(varMappingID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TerritoryCity_Mapping_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varOrganizationUnitID,
                int varMappingID,
                int varStateID,
                int varCityID,
                int varStationID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TerritoryCity_Mapping();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TerritoryCity_Mapping.Search((short)varSoftwareSubcomponentID, varOrganizationUnitID, varMappingID, varStateID, varCityID, varStationID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region RPT_PPTurnAroundDays_New
        [WebMethod]
        public DataSet GetTurnAroundDaysDetails(
            int varOrganizationUnitID,
            string varSelectedOU,
            bool varAllOUs,
            byte varNatureofBusinessID,
            int varUnits,
            int varDays,
            DateTime varFromDate,
            DateTime varToDate,
            int varCustomerID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.GetTurnAroundDaysDetails(varOrganizationUnitID,
             varSelectedOU,
             varAllOUs,
             varNatureofBusinessID,
             varUnits,
             varDays,
             varFromDate,
             varToDate,
             varCustomerID
             );
        }
        #endregion

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_PrintWarrantyCard
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            DataSet DS
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_PrintWarrantyCard(Session, page, myReportDocument, DS);
        }

        #region PP_Cad_Cam_Dashboard

        [WebMethod]
        public DataSet View_CadCam_Dashboard(
             short varSoftwareSubComponentID,
            byte varNatureOfBusinessID,
            int varCustomerID,
            int varBranchID,
            string varDoctor,
            int varDashboardType,
            DateTime varFromDate,
            DateTime varToDate,
            byte varDays,
            byte varSituationID,
            int varLoginUserid,
            byte varLoginRoleTypeID,
            int varReferenceID,
            int varOrganizationUnitID,
            bool varConsiderFinancialYear,
            int varProductHours
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.View_CadCam_Dashboard(
                varSoftwareSubComponentID, varNatureOfBusinessID, varCustomerID, varBranchID, varDoctor,
                varDashboardType, varFromDate, varToDate, varDays, varSituationID,
                varLoginUserid, varLoginRoleTypeID, varReferenceID, varOrganizationUnitID,
                varConsiderFinancialYear, varProductHours);
        }

        #endregion

        #region PP_TWarrantyCard_Configuration
        [WebMethod]
        public DataSet WarrantyCard_Configuration_Update
            (
             int varLoginCompanyID,
             int varLoginUserID,
             int varLoginOrganizationUnitID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TWarrantyCard_Configuration();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.Clspp_WarrantyCard_Configuration.Search(
                 varLoginCompanyID,
              varLoginUserID,
              varLoginOrganizationUnitID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int WarrantyCard_Configuration_Insert(
              int varCreatedByID,
              DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TWarrantyCard_Configuration();
            return BL_ProductionPlanning.ProductionPlanning.Clspp_WarrantyCard_Configuration.Insert(varCreatedByID, SQL_MyDataSet_Detail_Information);
        }
        #endregion

        #region PP_MEmployeeGroup

        [WebMethod]
        public int PP_MEmployeeGroup_Insert(
             BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
              string varGroupCode,
              string varGroupDescription,
              int varCreatedByID,
              int varModifyByID,
              bool varAutomaticNumberingSystem,
              DataSet SQL_MyDataSet_Detail_Information,
              out string varCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployeeGroup();
            return BL_ProductionPlanning.ProductionPlanning.Clspp_MEmployeeGroup.Insert(varSoftwareSubComponentID, varGroupCode, varGroupDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varCode);
        }

        [WebMethod]
        public int PP_MEmployeeGroup_Update(
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varGroupID,
             string varGroupCode,
              string varGroupDescription,
              int varModifyByID,
            bool varAutomaticNumberingSystem,
              DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployeeGroup();
            return BL_ProductionPlanning.ProductionPlanning.Clspp_MEmployeeGroup.Update(varSoftwareSubComponentID, varGroupID, varGroupCode, varGroupDescription, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public int PP_MEmployeeGroup_Delete
            (int varGroupID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployeeGroup();
            return BL_ProductionPlanning.ProductionPlanning.Clspp_MEmployeeGroup.Delete(varGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MEmployeeGroup_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varNumberingSystemDetailID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            //DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployeeGroup();
            return BL_ProductionPlanning.ProductionPlanning.Clspp_MEmployeeGroup.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varNumberingSystemDetailID, varForQuickSearch, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet PP_MEmployeeGroup_Search_Detail_Information
            (
               int varGroupID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployeeGroup();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.Clspp_MEmployeeGroup.Search_Detail_Information(varGroupID);
            return Sql_MyDataSet;
        }

        #endregion

        #region Product_Details_Insert
        [WebMethod]
        public int Product_Details_Insert(
            int varCustomerID,
            int varCouponID,
            DataSet SQL_MyDataSet_Product_Information,
            int varReferenceID,
            int varNumberingsystemDetailID,
            DateTime varTransactiondate,
            int varCreatedByID,
            int varLoginRoleTypeID,
            DataSet SQL_MyDataSet_Detail_Information,
            string varDiscountName,
            Boolean varUsePercentage,
            decimal varDiscountAmt,
            decimal varDiscountPercentage,
            DateTime varStartDate,
            DateTime varEndDate,
            Boolean varCouponRequired,
            int varPreUnits,
            int varDiscounttype,
            int varEvents,
            int varLoginOrganizationUnitID,
            decimal varDiscountFlatCharge)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Product_Details();
            return BL_ProductionPlanning.ProductionPlanning.Clspp_Product_Details.Save_Detail_Information_1(varCustomerID, varCouponID, SQL_MyDataSet_Product_Information, varReferenceID, varNumberingsystemDetailID, varTransactiondate,
                varCreatedByID, varLoginRoleTypeID, SQL_MyDataSet_Detail_Information, varDiscountName, varUsePercentage, varDiscountAmt, varDiscountPercentage, varStartDate, varEndDate, varCouponRequired, varPreUnits, varDiscounttype, varEvents, varLoginOrganizationUnitID, varDiscountFlatCharge);
        }
        #endregion

        [WebMethod]
        public DataSet Product_Details_SearchDetail
            (
            int varCouponID,
            int varCustomerID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Product_Details();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.Clspp_Product_Details.Search(varCouponID, varCustomerID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Product_Details_Search
            (
                int varCouponID,
                int varCustomerID

            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Product_Details();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.Clspp_Product_Details.Search1(varCouponID, varCustomerID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public int Save_Detail_Information_Update(
             int varCustomerID,
            int varCouponID,
            DataSet SQL_MyDataSet_Product_Information,
            int varReferenceID,
            int varNumberingsystemDetailID,
            DateTime varTransactiondate,
            int varCreatedByID,
            int varLoginRoleTypeID,
            DataSet SQL_MyDataSet_Detail_Information,
            string varDiscountName,
            Boolean varUsePercentage,
            decimal varDiscountAmt,
            decimal varDiscountPercentage,
            DateTime varStartDate,
            DateTime varEndDate,
            Boolean varCouponRequired,
            int varPreUnits,
            int varDiscounttype,
            int varEvents,
            int varLoginOrganizationUnitID,
            decimal varDiscountFlatCharge
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Product_Details();
            return BL_ProductionPlanning.ProductionPlanning.Clspp_Product_Details.Save_Detail_Information_Update(varCustomerID, varCouponID, SQL_MyDataSet_Product_Information, varReferenceID, varNumberingsystemDetailID, varTransactiondate,
                varCreatedByID, varLoginRoleTypeID, SQL_MyDataSet_Detail_Information, varDiscountName, varUsePercentage, varDiscountAmt, varDiscountPercentage, varStartDate, varEndDate, varCouponRequired, varPreUnits, varDiscounttype, varEvents, varLoginOrganizationUnitID, varDiscountFlatCharge);
        }
        [WebMethod]
        public int Save_Product_ItemMapping_Insert(
             int varProductID,
            int varUserID,
            DataSet SQL_MyDataSet_Product_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_ItemMapping();
            return BL_ProductionPlanning.ProductionPlanning.Clspp_Product_Item_mapping.Product_Details_Insert(varProductID, varUserID, SQL_MyDataSet_Product_Information);
        }

        [WebMethod]
        public DataSet Process_Details_SearchDetail
            (
            int varProductID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_ItemMapping();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.Clspp_Product_Item_mapping.Search(varProductID);
            return Sql_MyDataSet;
        }



        [WebMethod]
        public DataSet MaterialMapping_Search
           (
           int varProductID
           )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_ItemMapping();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.Clspp_Product_Item_mapping.MaterialMapping_Search(varProductID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int MaterialMapping_Insert(
             int varProductID,
            int varUserID,
            DataSet SQL_MyDataSet_Product_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_ItemMapping();
            return BL_ProductionPlanning.ProductionPlanning.Clspp_Product_Item_mapping.MaterialMapping_Insert(varProductID, varUserID, SQL_MyDataSet_Product_Information);
        }

        //Start...Added by srinivas
        #region PP_TDataArchive
        [WebMethod]
        public int PP_TDataArchive_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                byte varProcessTypeID,
                int varDataTypeID,
                string varTransactionNo,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varTransactionCode,
                out string varErrorMsg)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TDataArchive();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TDataArchive.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varProcessTypeID,
                varDataTypeID, varTransactionNo, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varTransactionCode, out varErrorMsg);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TDataArchive_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varProcessTypeID,
                int varDataTypeID,
                string varTransactionNo,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TDataArchive();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TDataArchive.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID,
                varProcessTypeID, varDataTypeID, varTransactionNo, out returnDataSet, out returnDataAdapter);
        }

        #endregion
        //End...Added by srinivas

        #region pg_rpt_pp_InvalidTransactions
        [WebMethod]
        public DataSet ViewInvalidTransactions_Report(
        int varLoginCompanyID,
        int varLoginRoleTypeID,
        int varLoginUserID,
        int varLoginReferenceID,
        int varLoginOUID,
        string varTransactionNumber,
        int varTransactionNumberID,
        int varTransactionNumberRefID,
        DateTime varFromDate,
        DateTime varToDate,
        int varSituationID
        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.ViewInvalidTransactions_Report(
             varLoginCompanyID,
             varLoginRoleTypeID,
             varLoginUserID,
             varLoginReferenceID,
             varLoginOUID,
             varTransactionNumber,
             varTransactionNumberID,
             varTransactionNumberRefID,
             varFromDate,
             varToDate,
             varSituationID
             );
        }
        #endregion




        #region PP_MCityGroup
        public int PP_MCityGroup_Insert(
             BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
              string varGroupCode,
              string varGroupDescription,
              int varCreatedByID,
              int varModifyByID, bool varAutomaticNumberingSystem,
              int varOrganizationUnitID,
              int varGroupTypeID,
              int varLocationID,
            DataSet SQL_MyDataSet_Detail_Information,
              out string varCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Group_Insert(varSoftwareSubComponentID, varGroupCode, varGroupDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, varOrganizationUnitID, varGroupTypeID, varLocationID, SQL_MyDataSet_Detail_Information, out varCode);
        }
        [WebMethod]
        public int PP_MCityGroup_Update(
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varGroupID,
                string varGroupCode,
                string varGroupDescription,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                int varOrganizationUnitID,
                int varGroupTypeID,
                int varLocationID,
              DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Group_Update(varSoftwareSubComponentID, varGroupID, varGroupCode, varGroupDescription, varModifyByID, varAutomaticNumberingSystem, varOrganizationUnitID, varGroupTypeID, varLocationID, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public int PP_MCityGroup_Delete
            (
            int varGroupID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Group_Delete(varGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCityGroup_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            string varCode,
            string varDescription,
            int varNumberingSystemDetailID,
            int varOrganizationUnitID,
            int varGroupTypeID,
            bool varForQuickSearch,
          out DataSet returnDataSet,
          out SqlDataAdapter returnDataAdapter
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Group_Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varNumberingSystemDetailID, varOrganizationUnitID, varGroupTypeID, varForQuickSearch, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet PP_MCityGroup_Search_Detail_Information
            (
               int varGroupID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Search_Detail_Information(varGroupID);
            return Sql_MyDataSet;
        }
        #endregion


        #region 3Shape 
        public int PP_M3Shape_Insert(
                int varCustomerID,
                DateTime EffectiveFromDate,
                int varCreatedByID,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varIsDeactivate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Shape_Insert(varCustomerID, EffectiveFromDate, varCreatedByID, varModifyByID,
                SQL_MyDataSet_Detail_Information, varIsDeactivate);
        }

        [WebMethod]
        public int PP_M3Shape_Update(
            int varShapeID,
            int varCustomerID,
            DateTime EffectiveFromDate,
            int varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information,
             bool varIsDeactivate
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Shape_Update(varShapeID, varCustomerID, EffectiveFromDate, varModifyByID, SQL_MyDataSet_Detail_Information, varIsDeactivate);
        }


        [WebMethod]
        public int PP_MProductCategorySetup_Insert
           (
               string varCode,
               string varDescription,
               bool varAutomaticNumberingSystem,
               out string varMaterialUsedprojectCode,
               DataSet SQL_MyDataSet_Detail_Information
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Shape_Product_CategorySetup_Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, out varMaterialUsedprojectCode, SQL_MyDataSet_Detail_Information);
        }



        public int PP_MProductCategorySetup_Update
            (
                int varMaterialUsedprojectID,
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Shape_Product_CategorySetup_Update(Session, varMaterialUsedprojectID, varCode, varDescription, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }
        [WebMethod]
        public int PP_MProductCategorySetup_Delete
           (int varPurchaseTypeID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Shape_Product_CategorySetup_Delete(varPurchaseTypeID);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MProductCategorySetup_Search
            (
                string varCode,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Shape_Product_CategorySetup_Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);
        }


        public DataSet PP_MProductCategorySetup_Search_Detail_Information
         (
            int varDetailID,
              int varTCDAccountDefinationID
         )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Shape_Product_CategorySetup_Search_Detail_Information(varDetailID, varTCDAccountDefinationID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MProductCategorySetup_Search_QuickSearch
           (

                    string varCode,
                    string varDescription,
                     Byte varSituationID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.QuickSearch(varCode, varDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        public bool fn_check_PP_MProductCategorySetup(int varMaterialUsedprojectID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.fn_check_PP_MProductCategorySetup(varMaterialUsedprojectID);
        }

        [WebMethod]
        public int PP_M3Shape_Delete
            (
            int varGroupID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Shape_Delete(varGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_M3Shape_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            int varCustomerID,
            int varNumberingSystemDetailID,
            bool varForQuickSearch,
          out DataSet returnDataSet,
          out SqlDataAdapter returnDataAdapter
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Shape_Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCustomerID, out returnDataSet, out returnDataAdapter);

        }



        [WebMethod]
        public DataSet PP_M3Shape_Search_Detail_Information
            (
               int varShapeID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCity();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MCity.Search_Detail_Information_3Shape(varShapeID);
            return Sql_MyDataSet;
        }

        #endregion
        #region PP_MPriceListCategory

        [WebMethod]
        public int PP_MPriceListCategory_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varJobDesignCode,
            bool varIsDefault)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceListCategory();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceListCategory.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varJobDesignCode, varIsDefault);
        }

        [WebMethod]
        public int PP_MPriceListCategory_Update
            (int varJobDesignID,
                string varCode,
                string varDescription,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                bool varIsDefault)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceListCategory();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceListCategory.Update(varJobDesignID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem, varIsDefault);
        }

        [WebMethod]
        public int PP_MPriceListCategory_Delete
            (int varJobDesignID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceListCategory();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceListCategory.Delete(varJobDesignID);
        }

        public bool fn_check_IsPriceListMapped
         (
           int varPriceListCategoryID
         )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceListCategory();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceListCategory.fn_check_IsPriceListMapped(varPriceListCategoryID);
        }

        public bool PP_MPriceListCategory_Check_For_Default_Exists(int varPriceListCategoryID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceListCategory();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceListCategory.Check_For_Default_Exists(varPriceListCategoryID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MPriceListCategory_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
            bool varIsDefault,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceListCategory();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceListCategory.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, varIsDefault, out returnDataSet, out returnDataAdapter);
        }

        #endregion



        #region
        [WebMethod]
        public int Save_Product_PricelstCategroy_Mapping_Insert(
            int StatusID,
            int varVersionNo,
            DateTime varEffectiveForm,
            DateTime varEffectiveTo,
            string varRemarks,
            DataSet SQL_MyDataSet_Product_Information,
            int varProductID,
            int varUserID,
            bool varAmend,
            bool varFromAuthorized,
            out int varProductPricelistCategory1ID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProduct_PricelstCategroy_Mapping();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProduct_PricelstCategroy_Mapping.MProduct_PricelistCategory_Mapping(Session, StatusID, varVersionNo,
             varEffectiveForm,
             varEffectiveTo, varRemarks, SQL_MyDataSet_Product_Information, varProductID, varUserID, varAmend, varFromAuthorized, out varProductPricelistCategory1ID);
        }

        [WebMethod]
        public int PP_MPricelstCategroy_Mapping_Update
            (
                int varProductPricelistCategory1ID,
                int StatusID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                int varModifyByID,
                string varRemark,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varAuthorize,
                int varProductID,
                int varVersionno
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProduct_PricelstCategroy_Mapping();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProduct_PricelstCategroy_Mapping.Update(Session, varProductPricelistCategory1ID, StatusID, varEffectiveFrom, varEffectiveTo,
               varModifyByID, varRemark, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information, varAuthorize, varProductID, varVersionno);
        }


        [WebMethod]
        public DataSet Product_PriceList_Mapping_SearchDetail
            (
            int varProductID,
            int varProductPricelistCategory1ID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProduct_PricelstCategroy_Mapping();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MProduct_PricelstCategroy_Mapping.Search(varProductID, varProductPricelistCategory1ID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Product_PriceList_Mapping_Search
            (
            int varProductID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter,
            int varStatusID,
            int varVersionNo,
            DateTime varEffectiveFromDate,
            DateTime varEffectiveToDate,
            bool varVersionWise,
            int varProductPricelistCategory1ID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProduct_PricelstCategroy_Mapping();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProduct_PricelstCategroy_Mapping.Search_Header(varProductID, out returnDataSet, out returnDataAdapter, varStatusID,
             varVersionNo,
             varEffectiveFromDate,
             varEffectiveToDate, varVersionWise, varProductPricelistCategory1ID);
        }
        #endregion
        #region
        [WebMethod]
        public DataSet Get_PP_TrialBalance(
            System.Web.SessionState.HttpSessionState Session,
            Page page,
            int varAccountGroup,
            int varCalendarYear
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Get_PP_TrialBalance(Session, page, varAccountGroup, varCalendarYear);
        }
        #endregion

        public int HR_TEmployee_AccountRole_Definition(int varEmployeeID, int varCreatedbyID, int varModifyByID, DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.HR_TEmployee_AccountRole_Definition(Session, varEmployeeID, varCreatedbyID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }
        [WebMethod]
        public DataSet Employee_AccountRole_Definition_SearchDetail(int varEmployeeID, byte varLoginLanguageid)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Search(varEmployeeID, varLoginLanguageid);
            return Sql_MyDataSet;
        }

        #region Not Dispatch Case
        [WebMethod]
        public DataSet PP_NotDispatchCase(
            string varSelectedOU,
            bool varAllOUs,
            int varSelectedCustomer,
            DateTime varFromDate,
            DateTime varToDate,
            int varDigitalOrImportant,
            int varJobentryLocationID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_NotDispatchCase(varSelectedOU, varAllOUs,
             varSelectedCustomer, varFromDate, varToDate, varDigitalOrImportant, varJobentryLocationID);
        }
        #endregion

        #region
        [WebMethod]
        public DataSet PP_Finance_Transaction_Report(
            int varLoginCompanyID,
            int varLoginOrganizationUnitID,
            int varLoginReferenceID,
            int varLoginRoleTypeID,
            int varLoginLanguageID,
            int varLoginUserID,
            int varTypeID,
            int varTransactionTypeID,
            DateTime varFromDate,
            DateTime varToDate,
            int varEmployeeID,
            int varCustomerID,
            int varSupplierID,
            int varStatusID,
            byte varPaymentReceiptRouteID,
            byte varReceiptModeID,
            int varCashDetailID,
            int varBankDetailID,
            int varPageID,
            byte varShowMismatchData,
            bool varChkIncludeShippingGST
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_Finance_Transaction_Report(varLoginCompanyID,
             varLoginOrganizationUnitID, varLoginReferenceID, varLoginRoleTypeID, varLoginLanguageID, varLoginUserID, varTypeID, varTransactionTypeID, varFromDate,
             varToDate, varEmployeeID, varCustomerID, varSupplierID, varStatusID, varPaymentReceiptRouteID, varReceiptModeID, varCashDetailID, varBankDetailID, varPageID, varShowMismatchData, varChkIncludeShippingGST);
        }
        #endregion

        #region
        public DataSet PP_GSTReturnReport_Report(int varGSTReportTypeID,
                   int varGSTSheetID,
                   int varLoginCompanyID,
                   int varLoginOrganizationUnitID,
                    DateTime varFromDate,
                   DateTime varToDate,
                   int varLoginUserID,
                   int varSituationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_GSTReturns_Report
            (

                 varGSTReportTypeID,
                    varGSTSheetID,
                    varLoginCompanyID,
                    varLoginOrganizationUnitID,
                     varFromDate,
                    varToDate,
                     varLoginUserID,
                    varSituationID
             );
        }
        public DataSet PP_GSTReturns_Configuration(int varGSTReportTypeID,
                  int varSituationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_GSTReturns_Configuration
            (
                    varGSTReportTypeID,
                    varSituationID
             );
        }



        #endregion

        #region EmployeeProcessTargetUnits
        [WebMethod]
        public DataSet PP_MProcessTargetUnits_Search_Detail_Information
         (

             int varEmployeeID, int varLoginUserID, int varLoginCompanyID, int varLoginOrganizationUnitID
         )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcessTargetUnits();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcessTargetUnits.Search_Detail_Information(varEmployeeID, varLoginUserID, varLoginCompanyID, varLoginOrganizationUnitID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet PP_MEmployeeTargetPoint_Search_Detail_Information
         (

             int varEmployeeID, int varLoginUserID, int VarLoginCompanyID, int OUID
         )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcessTargetUnits();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcessTargetUnits.Search_Detail_Information_PP_MEmployeeTargetPoint(varEmployeeID, varLoginUserID, VarLoginCompanyID, OUID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet HR_TrackPaySlip_Search_Detail_Information
        (

            int varEmployeeID,
            int varTypeID,
            string varMonthYear,
            int varLoginCompanyID,
            int varLoginOrganizationUnitID,
            int varLoginUserID
        )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcessTargetUnits();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcessTargetUnits.Search_Detail_Information_HR_TraclPaySlip(
                varEmployeeID, varTypeID, varMonthYear, varLoginCompanyID, varLoginOrganizationUnitID, varLoginUserID);
            return Sql_MyDataSet;
        }




        [WebMethod]
        public int PP_MProcessTargetUnits_Update
        (
         short varModifyByID,
         DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcessTargetUnits();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcessTargetUnits.Update(Session, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_MProcessTargetUnits_Insert
       (
           int varCreatedbyID,
           DataSet SQL_MyDataSet_Detail_Information
     )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcessTargetUnits();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcessTargetUnits.Insert(Session, varCreatedbyID, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public int PP_MEmployeeTargetPoint_Insert
      (
          int varCreatedbyID,
          DataSet SQL_MyDataSet_Detail_Information
    )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcessTargetUnits();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcessTargetUnits.InsertEmployeeTargetPoint(Session, varCreatedbyID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_MProcessTargetUnits_Delete
         (int varEmployeeID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProcessTargetUnits();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProcessTargetUnits.Delete(varEmployeeID);
        }
        #endregion

        #region PP_MSaleTypeGroup

        [WebMethod]
        public int PP_MSaleTypeGroup_Insert
            (
                string varCode,
                string varDescription,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Detail_Information

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSaleTypeGroup();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSaleTypeGroup.Insert(Session, varCode, varDescription, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_MSaleTypeGroup_Update
            (
                int varSaleTypeGroupID,
                string varCode,
                string varDescription,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Detail_Information

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSaleTypeGroup();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSaleTypeGroup.Update(Session, varSaleTypeGroupID, varCode, varDescription, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int PP_MSaleTypeGroup_Delete
            (int varSaleTypeGroupID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSaleTypeGroup();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSaleTypeGroup.Delete(varSaleTypeGroupID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MSaleTypeGroup_QuickSearch
            (
                int varSaleTypeGroupID,
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                int varOrganizationUnitID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSaleTypeGroup();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSaleTypeGroup.QuickSearch(Session, varSaleTypeGroupID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter, varOrganizationUnitID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MSaleTypeGroup_Search
            (
                string varCode,
                string varDescription,

                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSaleTypeGroup();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSaleTypeGroup.PP_MSaleTypeGroup_Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);
        }

        public DataSet PP_MSaleTypeGroup_Search_Detail_Information
        (
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varSaleTypeGroupDetailID,
            int varSaleTypeGroupID,
            int varLogingChartOfAccountID
        )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSaleTypeGroup();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MSaleTypeGroup.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageid, varSaleTypeGroupDetailID, varSaleTypeGroupID, varLogingChartOfAccountID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public decimal PP_MSaleTypeGroup_SavingValidations
          (
          int varPP_MSaleTypeGroupID,
          int varLoginUserID,
          int varSituationID
          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSaleTypeGroup();

            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSaleTypeGroup.Check_For_PP_MSaleTypeGroup(varPP_MSaleTypeGroupID, varLoginUserID, varSituationID);
        }
        #endregion

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TTeethstructure_Search
            (
                string varCode,
                string varDescription,
             out DataSet returnDataSet
               )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.PP_TTeethstructure_Search(varCode, varDescription, out returnDataSet);
        }

        #region PP_TProductType

        [WebMethod]
        public int PP_TProductType_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varIsPrimary,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet Department_MapplingDetail,
                out int varProductGroupID,
                out string varProductGroupCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductType.Insert(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varIsPrimary, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, Department_MapplingDetail, out varProductGroupID, out varProductGroupCode);
        }

        [WebMethod]
        public int PP_TProductType_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varProductGroupID,
                string varCode,
                string varDescription,
                bool varIsPrimary,
                int varModifyByID, DataSet Department_MapplingDetail,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductType.Update(Session, (short)varSoftwareSubComponentID, varProductGroupID, varCode, varDescription, varIsPrimary, varModifyByID, Department_MapplingDetail, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int PP_TProductType_Delete
            (int varProductGroupID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductType.Delete(varProductGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TProductType_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varIsPrimary,
                bool varIsLastNode,
                bool varShowAll,
                bool varForQuickSearch,
                int varExcludeProductGroupID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductType();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductType.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varIsPrimary, varIsLastNode, varShowAll, varForQuickSearch, varExcludeProductGroupID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_Product_type_IsMapped
            (
               int varProductGroupID
            )
        {
            bool retValue;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductType();
            retValue = BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductType.Check_Product_type_IsMapped(varProductGroupID);
            return retValue;
        }

        #endregion
        public DataSet PP_MProductType_Search_Detail_Information
            (
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varProductTypeID,
                int varDepartmentID
            )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MProductType();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MProductType.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageID, varProductTypeID, varDepartmentID);
            return Sql_MyDataSet;
        }

        #region
        [WebMethod]
        public DataSet PP_Check_Invoice_Reference(int varTypeID, int varTransactionTypeID, string varInvoiveReference)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_Check_Invoice_Reference(varTypeID, varTransactionTypeID, varInvoiveReference);
        }
        #endregion
        public DataSet PM_RM_Pending_Invoice(int varLoginOrganizationUnitID, DateTime varFromDate, DateTime varToDate, int varSituation)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PM_RM_Pending_Invoice(varLoginOrganizationUnitID, varFromDate, varToDate, varSituation);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_CustomerInvoice_Archice
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            int varCustomerInvoiceID,
            int varCustomerBranchID,
            int varCompanyID,
            int varRefCustomerBranchID,
            string varDataSetName,
            string varTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            byte varInvoiceReportType,
            DateTime varTransactionDate,
            int varCustomerID,
            string varTransactionNumber,
            string varOUName,
            string varImpressionNo
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_CustomerInvoice_Archice(Session, page, myReportDocument, varSoftwareSubComponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID,
            varCustomerInvoiceID, varCustomerBranchID, varCompanyID, varRefCustomerBranchID, varDataSetName, varTableName,
            XML_PP_MSearchScanDocumentDetail, varInvoiceReportType, varTransactionDate, varCustomerID, varTransactionNumber, varOUName, varImpressionNo);
        }

        [WebMethod]
        public ReportDocument Export_RPT_PP_CustomerInvoice_archive
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            int varCustomerInvoiceID,
            int varCustomerBranchID,
            int varCompanyID,
            int varRefCustomerBranchID,
            string varDataSetName,
            string varTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            byte varInvoiceReportType,
            DateTime varTransactionDate,
            int varCustomerID,
            string varTransactionNumber,
            string varOUName
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Export_RPT_PP_CustomerInvoice_archive(Session, page, myReportDocument, varSoftwareSubComponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varReferenceID,
            varCustomerInvoiceID, varCustomerBranchID, varCompanyID, varRefCustomerBranchID, varDataSetName, varTableName,
            XML_PP_MSearchScanDocumentDetail, varInvoiceReportType, varTransactionDate, varCustomerID, varTransactionNumber, varOUName);
        }


        //CouponviewDetail
        [WebMethod]
        public int Save_CouponViewDetail_Information_Update(
         int varCouponID,
         int varCustomerID,
         int varLoginUserID,
          DataSet SQL_MyDataSet_Product_Information

          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Product_Details();
            return BL_ProductionPlanning.ProductionPlanning.Clspp_Product_Details.Save_CouponViewDetail_Information_Update(varCouponID, varCustomerID, varLoginUserID, SQL_MyDataSet_Product_Information);

        }

        [WebMethod]
        public DataSet Rpt_PP_M3Shape(
           int varLoginCompanyID,
            int varLoginOrganizationUnitID,
            int varLoginReferenceID,
            int varLoginRoleTypeID,
            int varLoginLanguageID,
            int varLoginUserID,
             DateTime varFromDate,
            DateTime varToDate,
            int varCustomerID,
            int varSituationID,
           int varShapeProductCategorySetupID
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Rpt_PP_M3Shape(varLoginCompanyID,
             varLoginOrganizationUnitID, varLoginReferenceID, varLoginRoleTypeID, varLoginLanguageID, varLoginUserID, varFromDate,
             varToDate, varCustomerID, varSituationID, varShapeProductCategorySetupID);
        }





        #region
        [WebMethod]
        public int PP_MMaterialUsedproject_Insert
           (
               string varCode,
               string varDescription,
               bool varAutomaticNumberingSystem,
               out string varMaterialUsedprojectCode,
               DataSet SQL_MyDataSet_Detail_Information
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MMaterialUsedproject();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MMaterialUsedproject.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, out varMaterialUsedprojectCode, SQL_MyDataSet_Detail_Information);
        }


        public int PP_MMaterialUsedproject_Update
            (
                int varMaterialUsedprojectID,
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MMaterialUsedproject();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MMaterialUsedproject.Update(Session, varMaterialUsedprojectID, varCode, varDescription, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MMaterialUsedproject_Search
            (
                string varCode,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MMaterialUsedproject();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MMaterialUsedproject.PP_MMaterialUsedproject_Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);
        }



        public DataSet PP_MMaterialUsedproject_Search_Detail_Information
  (
     int varTCDAccountDefinationDetailID,
       int varTCDAccountDefinationID
  )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MMaterialUsedproject();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MMaterialUsedproject.Search_Detail_Information(varTCDAccountDefinationDetailID, varTCDAccountDefinationID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MMaterialUsedproject_QuickSearch
           (

                    string varCode,
                    string varDescription,
                     Byte varSituationID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MMaterialUsedproject();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MMaterialUsedproject.QuickSearch(varCode, varDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }
        [WebMethod]
        public int PP_MMaterialUsedproject_Delete
            (int varPurchaseTypeID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MMaterialUsedproject();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MMaterialUsedproject.Delete(varPurchaseTypeID);
        }

        public bool fn_check_PP_MMaterialUsedproject(int varMaterialUsedprojectID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MMaterialUsedproject();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MMaterialUsedproject.fn_check_PP_MMaterialUsedproject(varMaterialUsedprojectID);
        }
        #endregion
        #region Mobile Chat
        #region Tag
        [WebMethod]
        public int Chat_MTag_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                string varCode,
                string varDescription,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varJobDesignCode)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            return BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.Insert((short)varSoftwareSubComponentID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varJobDesignCode);
        }

        [WebMethod]
        public int Chat_MTag_Update
            (int varTagID,
                string varCode,
                string varDescription,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            return BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.Update(varTagID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Chat_MTag_Search
            (
                string varCode,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            return BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);
        }
        [WebMethod]
        public int Delete
            (int varTagID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            return BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.Delete(varTagID);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Chat_MTag_QuickSearch
           (
            string varCode,
                    string varDescription,
                     Byte varSituationID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            return BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.QuickSearch(varCode, varDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }
        #endregion
        #region Login
        [WebMethod]
        public int Chat_MLogin_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                string varCode,
                string varDescription,
                string varPassword, int TagID,
                int varCreatedByID,
                int varModifyByID,
                 string varEmailID,
                string varPhoneNo,
                bool varAutomaticNumberingSystem, DataSet SQL_MyDataSet_Detail_Information,
                out string varJobDesignCode,
                int RoleID,
                bool chkPayrollAllow,
                string EmpCode,
                int cmbCompanyNameID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            return BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.Login_Insert(Session, (short)varSoftwareSubComponentID, varCode, varDescription, varPassword, TagID, varCreatedByID, varModifyByID, varEmailID, varPhoneNo, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varJobDesignCode,
                 RoleID, chkPayrollAllow, EmpCode, cmbCompanyNameID);
        }


        [WebMethod]
        public int Chat_MLogin_Update
            (int varTagID,
                string varCode,
                string varDescription, int TagID,
                int varModifyByID,
                bool varDeactivate,
                string varEmailID,
                string varPhoneNo,
                bool varAutomaticNumberingSystem, DataSet SQL_MyDataSet_Detail_Information, int varCreatedByID,
                int RoleID,
                bool chkPayrollAllow,
                string EmpCode,
                int cmbCompanyNameID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            return BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.Login_Update(Session, varTagID, varCode, varDescription, TagID, varModifyByID, varDeactivate, varEmailID, varPhoneNo, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, varCreatedByID,
                 RoleID, chkPayrollAllow, EmpCode, cmbCompanyNameID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Chat_MLogin_Search
           (
               string varCode,
               string varDescription,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            return BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.Login_Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Chat_MLogin_QuickSearch
          (
           string varCode,
                   string varDescription,
                    Byte varSituationID,
                   out DataSet returnDataSet,
                   out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            return BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.Login_QuickSearch(varCode, varDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public int Chat_MLogin_Delete
            (int varLoginuserID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            return BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.Login_Delete(varLoginuserID);
        }


        public DataSet Chat_MLogin_Search_Detail_Information
           (
              int varGroupDetailID,
               int varGroupID
           )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.Chat_MLogin_Search_Detail_Information(varGroupDetailID, varGroupID);
            return Sql_MyDataSet;
        }

        #endregion
        #region Group
        public DataSet Chat_MGroup_Search_Detail_Information
           (
              int varGroupDetailID,
               int varGroupID
           )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.Search_Detail_Information(varGroupDetailID, varGroupID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Chat_MGroup_Search
                    (
                        string varCode,
                        string varDescription,
                        out DataSet returnDataSet,
                        out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            return BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.Group_Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);
        }
        public int Chat_MGroup_Insert
                   (
                       string varCode,
                       string varDescription,
                       bool varAutomaticNumberingSystem,
                       out string varMaterialUsedprojectCode,
                       DataSet SQL_MyDataSet_Detail_Information,
                       out int GroupID,
                       out int TopicID
                   )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            return BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.Group_Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, out varMaterialUsedprojectCode, SQL_MyDataSet_Detail_Information, out GroupID,
                       out TopicID);
        }
        public int Group_Update
           (
               int varGroupID,
               string varCode,
               string varDescription,
               bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information,
               int TopicID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            return BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.Group_Update(Session, varGroupID, varCode, varDescription, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, TopicID);
        }



        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Chat_MGroup_QuickSearch
          (
           string varCode,
                   string varDescription,
                    Byte varSituationID,
                   out DataSet returnDataSet,
                   out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            return BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.Group_QuickSearch(varCode, varDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public int Chat_MGroup_Delete
            (int varGroupID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            return BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.Group_Delete(varGroupID);
        }

        public bool check_Tag_LoginIsExist(int varTagID, int varLoginID, int varSituationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsChat_MTag();
            return BL_ProductionPlanning.ProductionPlanning.ClsChat_MTag.fn_check_Tag_LoginIsExist(varTagID, varLoginID, varSituationID);
        }

        #endregion
        #endregion
        #region
        [WebMethod]
        public DataSet BarcodeWise_ClosingStock(int varOrganizationUnitID, int varitemID, int varSituationID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.BarcodeWise_ClosingStock(varOrganizationUnitID, varitemID, varSituationID);
        }
        #endregion


        public DataSet PendingCreditNoteInvoice(int varLoginOrganizationUnitID, DateTime varFromDate, DateTime varToDate, int cmbStatus, int LoginUserID, int varLoginCompanyId)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PendingCreditNoteInvoice(varLoginOrganizationUnitID, varFromDate, varToDate, cmbStatus, LoginUserID, varLoginCompanyId);
        }
        #region SalesZone rupesh
        [WebMethod]
        public int PP_MSalesZone_Insert
          (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
              byte varLoginLanguageID,
              string varCode,
              string varDescription,

              int varCreatedByID,
              int varModifyByID,
              bool varAutomaticNumberingSystem,
              DataSet SQL_MyDataSet_Detail_Information,
              out string varSalesZoneCode,
           out int varSalesZoneID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSalesZone();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSalesZone.Insert(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varSalesZoneCode, out varSalesZoneID);
        }

        [WebMethod]
        public int PP_MSalesZone_Update
           (int varDepartmentID,
               string varCode,
               string varDescription,

               int varModifyByID,
               bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information,
               bool varIsDeactivate)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSalesZone();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSalesZone.Update(Session, varDepartmentID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, varIsDeactivate);
        }


        [WebMethod]
        public int PP_MSalesZone_Delete
          (int varSalesZoneID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSalesZone();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSalesZone.Delete(varSalesZoneID);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MSalesZone_Search
          (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
              byte varOrganizationLanguageID,
              byte varLoginLanguageID,
              string varCode,
              string varDescription,
              bool varForQuickSearch,
              out DataSet returnDataSet,
              out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSalesZone();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSalesZone.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public string fn_check_SalesZoneExist
          (int varSalesZoneID, int varEmployeeID, int varSituationID, DateTime varEffectiveFrom, DateTime varEffectiveTo)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSalesZone();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSalesZone.fn_check_SalesZoneExist(varSalesZoneID, varEmployeeID, varSituationID
                , varEffectiveFrom, varEffectiveTo);
        }



        [WebMethod]
        public DataSet Search_Detail_Information_MCustomer_Branch_ZoneMapping(
      int varCustomerBranchID

      )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSalesZone();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSalesZone.Search_Detail_Information_MCustomer_Branch_ZoneMapping(varCustomerBranchID);
        }


        [WebMethod]
        public int Save_Detail_Information_MCustomer_Branch_ZoneMapping(System.Web.SessionState.HttpSessionState Session, int varCustomerBranchID, int varCreatedByID, int varModifyByID,
       DataSet SQL_MyDataSet_Detail_Information
       )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSalesZone();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MSalesZone.Save_Information_MCustomer_Branch_ZoneMapping(Session, varCustomerBranchID, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }





        [WebMethod]
        public DataSet Sale_Executive_Target_Search_Detail_Information
(
       int varEmployeeID,
       int varCalendarID,
       decimal varLastFinancialYearTarget,
       decimal varCurrentFinancialYearTarget,
       string varRemark, int varSituationID, int varPreviousCalendarID, decimal varGrowth, out decimal varLastYearSale
            , int varSalesTargetTypeID
)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSalesZone();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MSalesZone.Search_Detail_Information_target(Session, varEmployeeID, varCalendarID, varLastFinancialYearTarget,
                varCurrentFinancialYearTarget, varRemark, varSituationID, varPreviousCalendarID, varGrowth, out varLastYearSale, varSalesTargetTypeID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public int Target_Save_Detail_Information
        (
            DataSet SQL_MyDataSet_Detail_Information,
            int varCalendarID,
            int varSalesTargetTypeID
        )
        {
            int returnVal;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSalesZone();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_MSalesZone.target_Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information, varCalendarID, varSalesTargetTypeID);
            return returnVal;
        }


        [WebMethod]
        public DataSet Cagetory_target_Search_Detail_Information(int varTargetID, int varMonth, int varYear, int varCalendarID,
            decimal varTarget, string varRemark, int varPCagetory_TargetID, int varSalePersonID, int varPreviousCalendarID)
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSalesZone();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MSalesZone.Search_Detail_Information_Cagetory_target(Session, varTargetID, varMonth, varYear,
                varCalendarID, varTarget, varRemark, varPCagetory_TargetID, varSalePersonID, varPreviousCalendarID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public int Cagetory_Target_Save_Detail_Information
        (
            DataSet SQL_MyDataSet_Detail_Information, int varSalePersonID)
        {
            int returnVal;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MSalesZone();
            returnVal = BL_ProductionPlanning.ProductionPlanning.ClsPP_MSalesZone.Cagetory_target_Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information, varSalePersonID);
            return returnVal;
        }
        #endregion



        [WebMethod]
        public DataSet StockReport_Verification_T1(int varOrganizationUnitID, int varTypeID, DateTime varFromDate, DateTime varToDate,
            int varchkOuWise, string Type, int varLoginCompanyID)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.StockReport_Verification_T1(varOrganizationUnitID,
             varTypeID, varFromDate, varToDate, varchkOuWise, Type, varLoginCompanyID);
        }
        [WebMethod]
        public int Save_Detail_Information_MCustomer_FaceBow(int varCreatedByID,
       DataSet SQL_MyDataSet_Detail_Information
       )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.Save_Information_PP_MCustomer_FaceBow(varCreatedByID, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public DataSet Search_Detail_Information_MCustomer_FaceBow(
        int varCustomerID

        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.PP_MCustomer_FaceBow(varCustomerID);
        }

        [WebMethod]
        public int Save_Detail_Information_PP_MProduct_Digital_Model(int varCreatedByID,
      DataSet SQL_MyDataSet_Detail_Information
      )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.Save_Information_PP_MProduct_Digital_Model(varCreatedByID, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public DataSet Search_Detail_InformationPP_MProduct_Digital_Model(
        int varCustomerID

        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AddAdditionalInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AddAdditionalInformation.PP_MProduct_Digital_Model(varCustomerID);
        }

        [WebMethod]
        public DataSet Get_PackingBarcodeDetails(
        string varBarcodeNo,
        int varPageSSCID
        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Get_TrackPackingBarcode_Details(varBarcodeNo, varPageSSCID);

        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Get_PP_GetImpressionDetails
            (
                string ImpressionNo,
                int varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter

            )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_TJobEntry();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_TJobEntry.Get_PP_GetImpressionDetails(ImpressionNo, varSituationID,
               out returnDataSet,
            out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PriceList_Search
            (string varDescription, int varProductID,
            out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer.PriceList_Search(varDescription, varProductID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_Customer_PL
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           int varCustomerID
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_RPT_PP_Customer_PL(Session, page, myReportDocument, varCustomerID);
        }

        [WebMethod]
        public DataSet Search_Detail_Information_HR_TEmployeeShortFallAdjustment
         (
          int varAdjustmentTypeID,
          int varOUID,
          int varEmployeeID,

          int varYear,
          string varMonth,
          bool varShowAdjust,
           int varSituationID,
            int varLocationID,
            out string varGetValidationMsg, int varLoginUserID
            , int VarLoginCompanyID

         )
        {
            DataSet Sql_MyDataSet;
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_Attendance();
            Sql_MyDataSet = BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_Attendance.Search_Detail_Information_HR_TEmployeeShortFallAdjustment(
              varAdjustmentTypeID, varOUID, varEmployeeID, varYear, varMonth, varShowAdjust, varSituationID, varLocationID, out varGetValidationMsg, varLoginUserID, VarLoginCompanyID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Save_Detail_Information_HR_TEmployeeShortFallAdjustment
           (
              int varCreatedByID,
              DataSet SQL_MyDataSet_Detail_Information,
              int varAdjustmentTypeID,
               bool varShowAdjust
           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee_Attendance();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee_Attendance.Save_Detail_Information_HR_TEmployeeShortFallAdjustment(Session,
                varCreatedByID, SQL_MyDataSet_Detail_Information, varAdjustmentTypeID, varShowAdjust);
        }


        [WebMethod]
        public int Save_Detail_Information_CustomerAccountInformation(System.Web.SessionState.HttpSessionState Session, int varCustomerID, int varCompanyID, int varCreatedByID, int varModifyByID,
          DataSet SQL_MyDataSet_Detail_Information
          )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AccountInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AccountInformation.Save_Information_CustomerAccountInformation(Session, varCustomerID, varCompanyID, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }



        [WebMethod]
        public DataSet Search_Detail_Information_CustomerAccountInformation(
         int varCompanyID,
         int varCustomerID,
         int varOUID
        )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MCustomer_AccountInformation();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_MCustomer_AccountInformation.CustomerAccountInformation(varCompanyID, varCustomerID, varOUID);
        }


        [WebMethod]
        public DataSet Show_PP_MerageInvoice(

           DateTime varDate,
           int varCustomerID,
            int varSituationID


           )
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.Show_PP_MerageInvoice(varDate, varCustomerID, varSituationID);
        }


        [WebMethod]
        public int PP_TCustomerInvoice_Merge_Insert
           (
              int varCustomerID,
                DateTime varTransactiondate,
                string varFilePath,
                string varMergeFilePath,
                int varSituationID,
                string varFileName,
                string varTransactionnumber)
        {
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_Common_Reports();
            return BL_ProductionPlanning.ProductionPlanning.ClsPP_Common_Reports.PP_TCustomerInvoice_Merge_Insert(varCustomerID,
                varTransactiondate, varFilePath, varMergeFilePath, varSituationID,
                 varFileName,
                 varTransactionnumber);
        }

    }
}
