using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Web.UI;

namespace WS_DentaSoft
{
    /// <summary>
    /// Summary description for WS_Reports
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]

    public class WS_Reports : System.Web.Services.WebService
    {
        #region Get_Screen_Initial_Information

        [WebMethod]
        public DataSet Get_Screen_Initial_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID)
        {
            DataSet Sql_MyDataSet;
            BL_Common.Common clsCommon = new BL_Common.Common();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Sql_MyDataSet = clsCommon.Get_Screen_Initial_Information(Session, (short)varSoftwareSubComponentID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);

            return Sql_MyDataSet;
        }

        #endregion


        # region Stock

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Itemwise_OUwise_Transaction
       (
               System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                string varScopeLevelSelectionType,
                int varItemID,
                int varItemtypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemgroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemcategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                byte varCompanySelectionTypeID,
                int varCompanyID,
                string varCompanyDataSetName,
                string varCompanyTableName,
                DataSet varCompanyxmlText,
                byte varOUSelectionTypeID,
                int varOrganizationUnitID,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText,
                byte varWHSelectionTypeID,
                int varWarehouseID,
                string varWHDataSetName,
                string varWHTableName,
                DataSet varWHxmlText,
                bool varIndividualPages,
                bool varIncludeZeroInformation,
                bool varIncludeNonMovingItem,
                bool varConsiderActualStock,
                DateTime varFromDate,
                DateTime varToDate
       )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Itemwise_OUwise_Transaction(Session, page, myReportDocument, varScopeLevelID, varScopeLevel, varScopeLevelSelectionType, varItemID, varItemtypeID, varItemTypeCode, varItemType, varItemgroupID, varItemGroupCode, varItemGroup, varItemcategoryID, varItemCategoryCode, varItemCategory, varItemSelectionTypeID, varItemSelectionType, varItemDataSetName, varItemTableName, varItemxmlText, varCompanySelectionTypeID, varCompanyID, varCompanyDataSetName, varCompanyTableName, varCompanyxmlText, varOUSelectionTypeID, varOrganizationUnitID, varOUDataSetName, varOUTableName, varOUxmlText, varWHSelectionTypeID, varWarehouseID, varWHDataSetName, varWHTableName, varWHxmlText, varIndividualPages, varIncludeZeroInformation, varIncludeNonMovingItem, varConsiderActualStock, varFromDate, varToDate);


        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Inventory_Difference_Summary
       (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                int varItemID,
                int varItemtypeID,
                string varItemtypeCode,
                string varItemtype,
                int varItemgroupID,
                string varItemgroupCode,
                string varItemgroup,
                int varItemcategoryID,
                string varItemcategoryCode,
                string varItemcategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                byte varAdjustmentTypeID,
                string varAdjustmentType,
                byte varAdjustmentCategoryID,
                string varAdjustmentCategory,
                int varRefDocID,
                int varRefDocReferenceID,
                string varInventoryPlanNo,
                DateTime varFromDate,
                DateTime varToDate,
                bool varIncludeItemInformation

       )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();

            return BL_Reports.Reports.ClsMM_Reports.Inventory_Difference_Summary(Session, page, myReportDocument, varScopeLevelID, varScopeLevel, varItemID, varItemtypeID, varItemtypeCode, varItemtype, varItemgroupID, varItemgroupCode, varItemgroup, varItemcategoryID, varItemcategoryCode, varItemcategory, varItemSelectionTypeID, varItemSelectionType, varItemDataSetName, varItemTableName, varItemxmlText, varCompanyID, varOrganizationUnitID, varWarehouseID, varAdjustmentTypeID, varAdjustmentType, varAdjustmentCategoryID, varAdjustmentCategory,
                varRefDocID, varRefDocReferenceID, varInventoryPlanNo, varFromDate, varToDate, varIncludeItemInformation);

        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Inventory_Difference_Detail
       (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                int varItemID,
                int varItemtypeID,
                string varItemtypeCode,
                string varItemtype,
                int varItemgroupID,
                string varItemgroupCode,
                string varItemgroup,
                int varItemcategoryID,
                string varItemcategoryCode,
                string varItemcategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                byte varAdjustmentTypeID,
                string varAdjustmentType,
                byte varAdjustmentCategoryID,
                string varAdjustmentCategory,
                int varRefDocID,
                int varRefDocReferenceID,
                string varInventoryPlanNo,
                DateTime varFromDate,
                DateTime varToDate,
                bool varIncludeItemInformation

       )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();

            return BL_Reports.Reports.ClsMM_Reports.Inventory_Difference_Detail(Session, page, myReportDocument, varScopeLevelID,
                varScopeLevel, varItemID, varItemtypeID, varItemtypeCode, varItemtype, varItemgroupID, varItemgroupCode, varItemgroup,
                varItemcategoryID, varItemcategoryCode, varItemcategory, varItemSelectionTypeID, varItemSelectionType, varItemDataSetName,
                varItemTableName, varItemxmlText, varCompanyID, varOrganizationUnitID, varWarehouseID, varAdjustmentTypeID, varAdjustmentType,
                varAdjustmentCategoryID, varAdjustmentCategory, varRefDocID, varRefDocReferenceID, varInventoryPlanNo, varFromDate, varToDate, varIncludeItemInformation);

        }



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Pending_Issue_Receipt
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varScopeLevelID,
            string varScopeLevel,
            string varSelectionTypeScopeLevel,
            int varItemID,
            string varItemCode,
            string varItem,
            int varItemtypeID,
            string varItemtypeCode,
            string varItemtype,
            int varItemgroupID,
            string varItemgroupCode,
            string varItemgroup,
            int varItemcategoryID,
            string varItemcategoryCode,
            string varItemcategory,
            byte varItemSelectionTypeID,
            string varItemSelectionType,
            string varItemDataSetName,
            string varItemTableName,
            DataSet varItemxmlText,
            byte varCompanySelectionTypeID,
            int varCompanyID,
            string varCompanyCode,
            string varCompany,
            string varCompanyDataSetName,
            string varCompanyTableName,
            DataSet varCompanyxmlText,
            byte varOUSelectionTypeID,
            int varOrganizationUnitID,
            string varOrganizationUnitCode,
            string varOrganizationUnit,
            string varOUDataSetName,
            string varOUTableName,
            DataSet varOUxmlText,
            byte varWHSelectionTypeID,
            int varWarehouseID,
            string varWarehouseCode,
            string varWarehouse,
            string varWHDataSetName,
            string varWHTableName,
            DataSet varWHxmlText,
            DateTime varFromDate,
            DateTime varToDate,
            DateTime varAsonDate,
            string varSSCDataSetName,
            string varSSCTableName,
            DataSet varSSCxmlText,
            bool varPendingIssue,
            bool varPendingReceipt
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();

            return BL_Reports.Reports.ClsMM_Reports.Pending_Issue_Receipt(Session, page, myReportDocument, varScopeLevelID, varScopeLevel, varSelectionTypeScopeLevel, varItemID, varItemCode, varItem, varItemtypeID, varItemtypeCode, varItemtype, varItemgroupID, varItemgroupCode, varItemgroup, varItemcategoryID, varItemcategoryCode, varItemcategory, varItemSelectionTypeID, varItemSelectionType, varItemDataSetName, varItemTableName, varItemxmlText, varCompanySelectionTypeID, varCompanyID, varCompanyCode, varCompany, varCompanyDataSetName, varCompanyTableName, varCompanyxmlText, varOUSelectionTypeID, varOrganizationUnitID, varOrganizationUnitCode, varOrganizationUnit, varOUDataSetName, varOUTableName, varOUxmlText, varWHSelectionTypeID, varWarehouseID, varWarehouseCode, varWarehouse, varWHDataSetName, varWHTableName, varWHxmlText, varFromDate, varToDate, varAsonDate, varSSCDataSetName, varSSCTableName, varSSCxmlText, varPendingIssue, varPendingReceipt);
        }

        //   public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Current_Stock
        //(
        //    System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        //    byte varItemSelectionTypeID,
        //    int varItemID,
        //    int varItemTypeID,
        //    int varItemGroupID,
        //    int varItemCategoryID,
        //    int varOrganizationUnitID,
        //    string varOUcode,
        //    string varOU,
        //    string varItemGroupcode,
        //    string varItemGroup,
        //    string varItemTypecode,
        //    string varItemType,
        //    string varItemCategorycode,
        //    string varItemCategory,
        //    DateTime varFromDate,
        //    DateTime varToDate,
        //    bool varIndividualPages,
        //    bool varIncludeZeroInformation,
        //    string varItemDataSetName,
        //    string varItemTableName,
        //    DataSet varItemxmlText
        //)
        //   {
        //       BL_Reports.Reports.Initialize_ClsMM_Reports();

        //       return BL_Reports.Reports.ClsMM_Reports.CurrentStock(Session, page, myReportDocument, varItemSelectionTypeID, varItemID, varItemTypeID, varItemGroupID, varItemCategoryID, varOrganizationUnitID, varOUcode, varOU, varItemGroupcode, varItemGroup, varItemTypecode, varItemType, varItemCategorycode, varItemCategory, varFromDate, varToDate, varIndividualPages, varIncludeZeroInformation, varItemDataSetName, varItemTableName, varItemxmlText);
        //   }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Transaction
 (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                string varScopeLevelSelectionType,
                int varItemID,
                int varItemtypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemgroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemcategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                byte varCompanySelectionTypeID,
                int varCompanyID,
                string varCompanyDataSetName,
                string varCompanyTableName,
                DataSet varCompanyxmlText,
                byte varOUSelectionTypeID,
                int varOrganizationUnitID,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText,
                byte varWHSelectionTypeID,
                int varWarehouseID,
                string varWHDataSetName,
                string varWHTableName,
                DataSet varWHxmlText,
                bool varIndividualPages,
                bool varIncludeZeroInformation,
                bool varIncludeNonMovingItem,
                bool varConsiderActualStock,
                DateTime varFromDate,
                DateTime varToDate


 )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();

            return BL_Reports.Reports.ClsMM_Reports.Item_Transaction(Session, page, myReportDocument, varScopeLevelID, varScopeLevel, varScopeLevelSelectionType, varItemID, varItemtypeID, varItemTypeCode, varItemType, varItemgroupID, varItemGroupCode, varItemGroup, varItemcategoryID, varItemCategoryCode, varItemCategory, varItemSelectionTypeID, varItemSelectionType, varItemDataSetName, varItemTableName, varItemxmlText, varCompanySelectionTypeID,
                            varCompanyID, varCompanyDataSetName, varCompanyTableName, varCompanyxmlText, varOUSelectionTypeID, varOrganizationUnitID, varOUDataSetName, varOUTableName, varOUxmlText, varWHSelectionTypeID, varWarehouseID, varWHDataSetName, varWHTableName, varWHxmlText, varIndividualPages, varIncludeZeroInformation, varIncludeNonMovingItem, varConsiderActualStock, varFromDate, varToDate);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Price_List
        (
            System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                int varCompanyID,
                string varCompanyCode,
                string varCompany,
                int varItemID,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                int varItemTypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemGroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemCategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                int varWholeSalePriceListID,
                string varWholeSalePriceListCode,
                string varWholeSalePriceList,
                int varRetailPriceListID,
                string varRetailPriceListCode,
                string varRetailPriceList,
                bool varIncludeCost,
                bool varIncludeCurrentStock,
                bool varIncludeActualStock,
                bool varIncludeCommission,
                bool varIncludeWholeSalePriceList,
                bool varIncludeRetailPriceList,
                DateTime varAsOnDate,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_ItemDetail
        )
        {
            //BL_Reports.Reports.Initialize_ClsSD_Reports();

            //return BL_Reports.Reports.ClsSD_Reports.Item_Price_List(Session, page, myReportDocument, varSalesOrganizationID,
            //    varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode,
            //    varDistributionChannel, varCompanyID, varCompanyCode, varCompany, varItemID, varItemSelectionTypeID, varItemSelectionType,
            //    varItemTypeID, varItemTypeCode, varItemType, varItemGroupID, varItemGroupCode, varItemGroup, varItemCategoryID,
            //    varItemCategoryCode, varItemCategory, varWholeSalePriceListID, varWholeSalePriceListCode, varWholeSalePriceList,
            //    varRetailPriceListID, varRetailPriceListCode, varRetailPriceList,
            //    varIncludeCost, varIncludeCurrentStock, varIncludeActualStock, varIncludeCommission,
            //    varIncludeWholeSalePriceList, varIncludeRetailPriceList, varAsOnDate,
            //    varItemDataSetName, varItemTableName, XML_ItemDetail
            //    );
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Repricing
        (
            System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varCompanyID,
                string varCompanyCode,
                string varCompany,
                int varItemID,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                int varItemTypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemGroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemCategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                int varWholeSalePriceListID,
                string varWholeSalePriceListCode,
                string varWholeSalePriceList,
                int varRetailPriceListID,
                string varRetailPriceListCode,
                string varRetailPriceList,
                bool varIncludeCost,
                bool varIncludeCurrentStock,
                DateTime varFromDate,
                DateTime varToDateTime,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_ItemDetail
        )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();

            return BL_Reports.Reports.ClsSD_Reports.Item_Repricing(Session, page, myReportDocument,
                varCompanyID, varCompanyCode, varCompany, varItemID, varItemSelectionTypeID, varItemSelectionType,
                varItemTypeID, varItemTypeCode, varItemType, varItemGroupID, varItemGroupCode, varItemGroup, varItemCategoryID,
                varItemCategoryCode, varItemCategory, varWholeSalePriceListID, varWholeSalePriceListCode, varWholeSalePriceList,
                varRetailPriceListID, varRetailPriceListCode, varRetailPriceList,
                varIncludeCost, varIncludeCurrentStock, varFromDate, varToDateTime,
                varItemDataSetName, varItemTableName, XML_ItemDetail
                );
            //return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Commission_Register
        (
            System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                int varCompanyID,
                string varCompanyCode,
                string varCompany,
                int varItemID,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                int varItemTypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemGroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemCategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_ItemDetail
        )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();

            return BL_Reports.Reports.ClsSD_Reports.Item_Commission_Register(Session, page, myReportDocument, varSalesOrganizationID,
                varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode,
                varDistributionChannel, varCompanyID, varCompanyCode, varCompany, varItemID, varItemSelectionTypeID, varItemSelectionType,
                varItemTypeID, varItemTypeCode, varItemType, varItemGroupID, varItemGroupCode, varItemGroup, varItemCategoryID,
                varItemCategoryCode, varItemCategory, varItemDataSetName, varItemTableName, XML_ItemDetail
                );

            //return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Current_Stock
 (
                System.Web.SessionState.HttpSessionState Session,
                Page page,
                short varSoftwareSubComponentID,
                ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                string varScopeLevelSelectionType,
                int varItemID,
                int varItemtypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemgroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemcategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                byte varCompanySelectionTypeID,
                int varCompanyID,
                string varCompanyDataSetName,
                string varCompanyTableName,
                DataSet varCompanyxmlText,
                byte varOUSelectionTypeID,
                int varOrganizationUnitID,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText,
                byte varWHSelectionTypeID,
                int varWarehouseID,
                string varWHDataSetName,
                string varWHTableName,
                DataSet varWHxmlText,
                bool varIndividualPages,
                bool varIncludeZeroInformation,
                bool varConsiderActualClosingUnits,
                DateTime varFromDate,
                DateTime varToDate,
                DataTable Sql_MyDataTable_ScreenLabelInformation

 )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();

            return BL_Reports.Reports.ClsMM_Reports.CurrentStock(Session, page, varSoftwareSubComponentID, myReportDocument, varScopeLevelID, varScopeLevel, varScopeLevelSelectionType, varItemID, varItemtypeID, varItemTypeCode, varItemType, varItemgroupID, varItemGroupCode, varItemGroup, varItemcategoryID, varItemCategoryCode, varItemCategory, varItemSelectionTypeID, varItemSelectionType, varItemDataSetName, varItemTableName, varItemxmlText, varCompanySelectionTypeID,
                            varCompanyID, varCompanyDataSetName, varCompanyTableName, varCompanyxmlText, varOUSelectionTypeID, varOrganizationUnitID, varOUDataSetName, varOUTableName, varOUxmlText, varWHSelectionTypeID, varWarehouseID, varWHDataSetName, varWHTableName, varWHxmlText, varIndividualPages, varIncludeZeroInformation, varConsiderActualClosingUnits, varFromDate, varToDate, Sql_MyDataTable_ScreenLabelInformation);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Current_Stock_Weight
 (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                string varScopeLevelSelectionType,
                int varUOMID,
                string varUOMCode,
                string varUOM,
                int varItemID,
                int varItemtypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemgroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemcategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                byte varCompanySelectionTypeID,
                int varCompanyID,
                string varCompanyDataSetName,
                string varCompanyTableName,
                DataSet varCompanyxmlText,
                byte varOUSelectionTypeID,
                int varOrganizationUnitID,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText,
                byte varWHSelectionTypeID,
                int varWarehouseID,
                string varWHDataSetName,
                string varWHTableName,
                DataSet varWHxmlText,
                bool varIndividualPages,
                bool varIncludeZeroInformation,
                bool varConsiderActualStock,
                DateTime varFromDate,
                DateTime varToDate,
                DataTable Sql_MyDataTable_ScreenLabelInformation


 )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();

            return BL_Reports.Reports.ClsMM_Reports.CurrentStock_Weight(Session, page, myReportDocument, varScopeLevelID, varScopeLevel, varScopeLevelSelectionType, varUOMID, varUOMCode, varUOM, varItemID, varItemtypeID, varItemTypeCode, varItemType, varItemgroupID, varItemGroupCode, varItemGroup, varItemcategoryID, varItemCategoryCode, varItemCategory, varItemSelectionTypeID, varItemSelectionType, varItemDataSetName, varItemTableName, varItemxmlText, varCompanySelectionTypeID,
                            varCompanyID, varCompanyDataSetName, varCompanyTableName, varCompanyxmlText, varOUSelectionTypeID, varOrganizationUnitID, varOUDataSetName, varOUTableName, varOUxmlText, varWHSelectionTypeID, varWarehouseID, varWHDataSetName, varWHTableName, varWHxmlText, varIndividualPages, varIncludeZeroInformation, varConsiderActualStock, varFromDate, varToDate, Sql_MyDataTable_ScreenLabelInformation);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Cost
 (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                string varScopeLevelSelectionType,
                int varItemID,
                int varItemtypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemgroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemcategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                byte varCompanySelectionTypeID,
                int varCompanyID,
                string varCompanyDataSetName,
                string varCompanyTableName,
                DataSet varCompanyxmlText,
                byte varOUSelectionTypeID,
                int varOrganizationUnitID,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText,
                byte varWHSelectionTypeID,
                int varWarehouseID,
                string varWHDataSetName,
                string varWHTableName,
                DataSet varWHxmlText,
                bool varIndividualPages,
                bool varIncludeZeroInformation,
                bool varConsiderActualClosingUnits,
                DateTime varFromDate,
                DateTime varToDate


 )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();

            return BL_Reports.Reports.ClsMM_Reports.StockCost(Session, page, myReportDocument, varScopeLevelID, varScopeLevel, varScopeLevelSelectionType, varItemID, varItemtypeID, varItemTypeCode, varItemType, varItemgroupID, varItemGroupCode, varItemGroup, varItemcategoryID, varItemCategoryCode, varItemCategory, varItemSelectionTypeID, varItemSelectionType, varItemDataSetName, varItemTableName, varItemxmlText, varCompanySelectionTypeID,
                            varCompanyID, varCompanyDataSetName, varCompanyTableName, varCompanyxmlText, varOUSelectionTypeID, varOrganizationUnitID, varOUDataSetName, varOUTableName, varOUxmlText, varWHSelectionTypeID, varWarehouseID, varWHDataSetName, varWHTableName, varWHxmlText, varIndividualPages, varIncludeZeroInformation, varConsiderActualClosingUnits, varFromDate, varToDate);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Cost_Graph
 (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                string varScopeLevelSelectionType,
                int varItemID,
                int varItemtypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemgroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemcategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                byte varCompanySelectionTypeID,
                int varCompanyID,
                string varCompanyDataSetName,
                string varCompanyTableName,
                DataSet varCompanyxmlText,
                byte varOUSelectionTypeID,
                int varOrganizationUnitID,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText,
                byte varWHSelectionTypeID,
                int varWarehouseID,
                string varWHDataSetName,
                string varWHTableName,
                DataSet varWHxmlText,
                bool varIncludeZeroInformation,
                bool varConsiderActualStock,
                DateTime varFromDate,
                DateTime varToDate


 )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();

            return BL_Reports.Reports.ClsMM_Reports.StockCost_Graph(Session, page, myReportDocument, varScopeLevelID, varScopeLevel, varScopeLevelSelectionType, varItemID, varItemtypeID, varItemTypeCode, varItemType, varItemgroupID, varItemGroupCode, varItemGroup, varItemcategoryID, varItemCategoryCode, varItemCategory, varItemSelectionTypeID, varItemSelectionType, varItemDataSetName, varItemTableName, varItemxmlText, varCompanySelectionTypeID,
                            varCompanyID, varCompanyDataSetName, varCompanyTableName, varCompanyxmlText, varOUSelectionTypeID, varOrganizationUnitID, varOUDataSetName, varOUTableName, varOUxmlText, varWHSelectionTypeID, varWarehouseID, varWHDataSetName, varWHTableName, varWHxmlText, varIncludeZeroInformation, varConsiderActualStock, varFromDate, varToDate);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Cost_Comparative_Graph
        (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                string varScopeLevelSelectionType,
                int varItemID,
                int varItemtypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemgroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemcategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                byte varCompanySelectionTypeID,
                int varCompanyID,
                string varCompanyDataSetName,
                string varCompanyTableName,
                DataSet varCompanyxmlText,
                byte varOUSelectionTypeID,
                int varOrganizationUnitID,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText,
                byte varWHSelectionTypeID,
                int varWarehouseID,
                string varWHDataSetName,
                string varWHTableName,
                DataSet varWHxmlText,
                bool varIncludeZeroInformation,
                bool varConsiderActualStock,
                DateTime varFormerFromDate,
                DateTime varFormerToDate,
                DateTime varRecentFromDate,
                DateTime varRecentToDate

            )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();

            return BL_Reports.Reports.ClsMM_Reports.StockCost_Comparision_Graph(Session, page, myReportDocument, varScopeLevelID, varScopeLevel, varScopeLevelSelectionType, varItemID, varItemtypeID, varItemTypeCode, varItemType, varItemgroupID, varItemGroupCode, varItemGroup, varItemcategoryID, varItemCategoryCode, varItemCategory, varItemSelectionTypeID, varItemSelectionType, varItemDataSetName, varItemTableName, varItemxmlText, varCompanySelectionTypeID,
                            varCompanyID, varCompanyDataSetName, varCompanyTableName, varCompanyxmlText, varOUSelectionTypeID, varOrganizationUnitID, varOUDataSetName, varOUTableName, varOUxmlText, varWHSelectionTypeID, varWarehouseID, varWHDataSetName, varWHTableName, varWHxmlText, varIncludeZeroInformation, varConsiderActualStock, varFormerFromDate, varFormerToDate, varRecentFromDate, varRecentToDate);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Item
 (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varItemID,
                int varItemtypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemgroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemcategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                byte varCompanySelectionTypeID,
                string varSelectionTypeCompany,
                int varCompanyID,
                string varCompanyDataSetName,
                string varCompanyTableName,
                DataSet varCompanyxmlText,
                DateTime varFromDate,
                DateTime varToDate,
                bool varConsiderActualStock
 )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();

            return BL_Reports.Reports.ClsMM_Reports.StockItem(Session, page, myReportDocument, varItemID, varItemtypeID, varItemTypeCode, varItemType, varItemgroupID, varItemGroupCode, varItemGroup, varItemcategoryID, varItemCategoryCode, varItemCategory, varItemSelectionTypeID, varItemSelectionType, varItemDataSetName, varItemTableName, varItemxmlText, varCompanySelectionTypeID,
                            varSelectionTypeCompany, varCompanyID, varCompanyDataSetName, varCompanyTableName, varCompanyxmlText, varFromDate, varToDate, varConsiderActualStock);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_quantity
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            byte varOrganizationUnitSelectionTypeID,
            byte varModuleSelectionTypeID,
            short varModuleTypeID,
            int varItemID,
            string varItemCode,
            string varItemDesc,
            int varItemTypeID,
            string varItemTypeCode,
            string varItemTypeDesc,
            int varItemGroupID,
            string varItemGroupCode,
            string varItemGroupDesc,
            int varItemCategoryID,
            string varItemCategoryCode,
            string varItemCategoryDesc,
            int varOrganizationUnitID,
                string varSelectionTypeItem,
                string varSelectionTypeGroup,
                string varSelectionTypeCategory,
            DateTime varFromDate,
            DateTime varToDate,
            bool varIncludeZeroInformation,
            bool varIncludeNonMovingItem,
            bool varitem,
            bool varitemgroup,
            bool varitemcategory,
            string varModuleDataSetName,
            string varModuleTableName,
            DataSet varModulexmlText,
            string varOrganizationUnitDataSetName,
            string varOrganizationUnitTableName,
            DataSet varOrganizationUnitxmlText
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Stock_Quantity(Session, page, myReportDocument, varOrganizationUnitSelectionTypeID, varModuleSelectionTypeID, varModuleTypeID, varItemID, varItemCode, varItemDesc, varItemTypeID, varItemTypeCode, varItemTypeDesc, varItemGroupID, varItemGroupCode, varItemGroupDesc, varItemCategoryID, varItemCategoryCode, varItemCategoryDesc, varOrganizationUnitID, varSelectionTypeItem, varSelectionTypeGroup, varSelectionTypeCategory, varFromDate, varToDate, varIncludeZeroInformation, varIncludeNonMovingItem, varitem, varitemgroup, varitemcategory, varModuleDataSetName, varModuleTableName, varModulexmlText, varOrganizationUnitDataSetName, varOrganizationUnitTableName, varOrganizationUnitxmlText);
        }
        # endregion

        #region Material Management


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_rpt_Contract
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           int varOrganizationUnitID,
           int varContractID,
           int varReferenceID,
           byte varAmendmentNo
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Show_rpt_Contract(Session, page, myReportDocument, varOrganizationUnitID, varContractID, varReferenceID, varAmendmentNo);
        }
        [WebMethod]
        public string GetEmailPurchaseOrderInvoice(string SupplierId)
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            var strData = BL_Reports.Reports.ClsMM_Reports.GetEmailPurchaseOrderInvoice(SupplierId);
            return strData;
        }

        [WebMethod]
        public ReportDocument Purchase_Order_For_SendMail
            (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
                   int varOrganizationUnitID,
                    int varPurchasingOrganizationID,
                   int varPurchaseOrderID,
                   int varReferenceID,
                   int varCompanyID,
                   DataSet SQL_ReportDataSet_SubRpt1,
                   //-----------------------------------------------------------------
                   short varModuleSoftwaresubcomponentID,
                   int varModuleID,
                   int varModuleReferenceID,
                   int varGroupTCDID,
                   byte varReportTypeID,
                   byte varAmendmentNo,
                   DateTime varTransactionDate,
                   int varSupplierOfficeID,
                    int varBillToID,
                    int varShipTOID,
                    int varDurationID,
                    string varBillTo,
                    string varShipTO,
                    string varDuration,
                   DataTable Sql_MyDataTable_ScreenLabelInformation
            )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Purchase_Order_For_SendMail(Session, page, myReportDocument, (short)varSoftwareSubComponentID,
                varOrganizationUnitID, varPurchasingOrganizationID, varPurchaseOrderID, varReferenceID, varCompanyID, SQL_ReportDataSet_SubRpt1,
                varModuleSoftwaresubcomponentID, varModuleID, varModuleReferenceID, varGroupTCDID, varReportTypeID, varAmendmentNo,
                varTransactionDate, varSupplierOfficeID, varBillToID, varShipTOID, varDurationID, varBillTo, varShipTO, varDuration, Sql_MyDataTable_ScreenLabelInformation);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Purchase_Order
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
                   int varOrganizationUnitID,
                    int varPurchasingOrganizationID,
                   int varPurchaseOrderID,
                   int varReferenceID,
                   int varCompanyID,
                   DataSet SQL_ReportDataSet_SubRpt1,
                   //-----------------------------------------------------------------
                   short varModuleSoftwaresubcomponentID,
                   int varModuleID,
                   int varModuleReferenceID,
                   int varGroupTCDID,
                   byte varReportTypeID,
                   byte varAmendmentNo,
                   DateTime varTransactionDate,
                   int varSupplierOfficeID,
                    int varBillToID,
                    int varShipTOID,
                    int varDurationID,
                    string varBillTo,
                    string varShipTO,
                    string varDuration,
                   DataTable Sql_MyDataTable_ScreenLabelInformation
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Purchase_Order(Session, page, myReportDocument, (short)varSoftwareSubComponentID,
                varOrganizationUnitID, varPurchasingOrganizationID, varPurchaseOrderID, varReferenceID, varCompanyID, SQL_ReportDataSet_SubRpt1,
                varModuleSoftwaresubcomponentID, varModuleID, varModuleReferenceID, varGroupTCDID, varReportTypeID, varAmendmentNo,
                varTransactionDate, varSupplierOfficeID, varBillToID, varShipTOID, varDurationID, varBillTo, varShipTO, varDuration, Sql_MyDataTable_ScreenLabelInformation);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Export_Purchase_Order
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
                   int varOrganizationUnitID,
                    int varPurchasingOrganizationID,
                   int varPurchaseOrderID,
                   int varReferenceID,
                   int varCompanyID,
                   DataSet SQL_ReportDataSet_SubRpt1,
                   //-----------------------------------------------------------------
                   short varModuleSoftwaresubcomponentID,
                   int varModuleID,
                   int varModuleReferenceID,
                   int varGroupTCDID,
                   byte varReportTypeID,
                   byte varAmendmentNo,
                   DateTime varTransactionDate,
                   int varSupplierOfficeID,
                    int varBillToID,
                    int varShipTOID,
                    int varDurationID,
                    string varBillTo,
                    string varShipTO,
                    string varDuration,
                   DataTable Sql_MyDataTable_ScreenLabelInformation
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Export_Purchase_Order(Session, page, myReportDocument, (short)varSoftwareSubComponentID,
                varOrganizationUnitID, varPurchasingOrganizationID, varPurchaseOrderID, varReferenceID, varCompanyID, SQL_ReportDataSet_SubRpt1,
                varModuleSoftwaresubcomponentID, varModuleID, varModuleReferenceID, varGroupTCDID, varReportTypeID, varAmendmentNo,
                varTransactionDate, varSupplierOfficeID, varBillToID, varShipTOID, varDurationID, varBillTo, varShipTO, varDuration, Sql_MyDataTable_ScreenLabelInformation);
        }

        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Purchase_Order_Supplier
        //(
        //   System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        //   short varSoftwareSubComponentID,
        //           int varOrganizationUnitID,
        //            int varPurchasingOrganizationID,
        //           int varPurchaseOrderID,
        //           int varReferenceID,
        //           int varCompanyID,
        //           DataSet SQL_ReportDataSet_SubRpt1,
        //    //-----------------------------------------------------------------
        //           short varModuleSoftwaresubcomponentID,
        //           int varModuleID,
        //           int varModuleReferenceID,
        //           int varGroupTCDID,
        //           byte varReportTypeID,
        //           byte varAmendmentNo,
        //           DateTime varTransactionDate,
        //           DataTable Sql_MyDataTable_ScreenLabelInformation
        //)
        //{
        //    BL_Reports.Reports.Initialize_ClsMM_Reports();
        //    return BL_Reports.Reports.ClsMM_Reports.Purchase_Order(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationUnitID, varPurchasingOrganizationID, varPurchaseOrderID, varReferenceID, varCompanyID, SQL_ReportDataSet_SubRpt1, varModuleSoftwaresubcomponentID, varModuleID, varModuleReferenceID, varGroupTCDID, varReportTypeID, varAmendmentNo, varTransactionDate, 0,0,0,0,Sql_MyDataTable_ScreenLabelInformation);
        //}

        //   #region Administrator
        //   public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_ExploreVoucherType
        //(
        //   System.Web.SessionState.HttpSessionState Session,
        //   Page page, ReportDocument myReportDocument,
        //           int varBusinessProcessID,
        //           string varBusinessProcess,
        //           int varCompanyID,
        //           string varCompanyCode,
        //           string varCompany,
        //           int varWarehouseID,
        //           string varWarehouseCode,
        //           string varWarehouse,
        //           int varSalesOrgID,
        //           string varSalesOrgCode,
        //           string varSalesOrg,
        //           int varOrgUnitID,
        //           string varOrgUnitCode,
        //           string varOrgUnit,
        //           int varPurchasingOrgID,
        //           string varPurchasingOrgCode,
        //           string varPurchasingOrg,
        //           int varDistChannelID,
        //           string varDistChannelCode,
        //           string varDistChannel,
        //           string varFromNo,
        //           string varToNo,
        //           DateTime varFromDate,
        //           DateTime varToDate,
        //           byte varStatusID,
        //           string varStatus,
        //           DataSet varDetailDataset
        // )
        //   {
        //       BL_Reports.Reports.Initialize_ClsAdmin_Reports();
        //       return BL_Reports.Reports.ClsAdmin_Reports.Admin_ExploreVoucherType(Session, page, myReportDocument, varBusinessProcessID, varBusinessProcess, varCompanyID,
        //           varCompanyCode, varCompany, varWarehouseID, varWarehouseCode, varWarehouse, varSalesOrgID, varSalesOrgCode, varSalesOrg, varOrgUnitID, varOrgUnitCode,
        //           varOrgUnit, varPurchasingOrgID, varPurchasingOrgCode, varPurchasingOrg, varDistChannelID, varDistChannelCode, varDistChannel, varFromNo, varToNo, varFromDate,
        //           varToDate, varStatusID, varStatus, varDetailDataset);
        //   }

        //   #endregion

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Request_for_qutation
       (
          System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
          short varSoftwareSubComponentID,
          int varCompanyID,
          int varOrganizationUnitID,
          int varRequestForQuotationID,
          int varRFQSupplierDetailID,
          int varAmendmentNo,
          int varRFQID,
          int varReferenceID,
          DataTable Sql_MyDataTable_ScreenLabelInformation
       )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Request_for_qutation(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varRequestForQuotationID, varRFQSupplierDetailID, varAmendmentNo, varRFQID, varReferenceID, Sql_MyDataTable_ScreenLabelInformation);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Goods_Reciepts
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
           int varOrganizationUnitID,
           int varGoodsReceiptID,
           int varReferenceID,
           DataSet SQL_ReportDataSet_SubRpt1,
           //-----------------------------------------------------------------
           short varModuleSoftwaresubcomponentID,
           int varModuleID,
           int varModuleReferenceID,
           int varGroupTCDID,
           DateTime varTransactionDate,
           byte varSituationID
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Goods_Reciepts(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationUnitID, varGoodsReceiptID, varReferenceID, SQL_ReportDataSet_SubRpt1, varModuleSoftwaresubcomponentID, varModuleID, varModuleReferenceID, varGroupTCDID, varTransactionDate, varSituationID);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplier_Evaluation
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, int varSupplierID, int varMonthID, int varYearID, int varCompanyID)
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.MM_MSupplier_Evaluation(Session, page, myReportDocument, varSupplierID, varMonthID, varYearID, varCompanyID);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Goods_Reciepts_IR
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            string varGoodsReceiptNo
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Goods_Reciepts_IR(Session, page, myReportDocument, varGoodsReceiptNo);
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_rpt_GateEntry
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varGateEntryID,
                int varReferenceID,
                DateTime varTransactionDate,
                byte varSituationID
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Show_rpt_GateEntry(Session, page, myReportDocument, varSoftwareSubComponentID, varOrganizationUnitID, varGateEntryID, varReferenceID, varTransactionDate, varSituationID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Supplier_Advance_Payment
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varLoginRoleTypeID,
            int varLoginUserID,
            int varOrganizationUnitID,
            int varSupplierAdvanceID,
            int varReferenceID
        )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.PM_ACC_TSupplierAdvance(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varLoginRoleTypeID, varLoginUserID, varOrganizationUnitID, varSupplierAdvanceID, varReferenceID);
            //return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Scheduling_Agreement
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
         short varSoftwareSubComponentID,
                 int varOrganizationUnitID,
                 int varSchedulingAgreementID,
                 int varReferenceID,
                 int varCompanyID,
                 DataSet SQL_ReportDataSet_SubRpt1,
                 short varModuleSoftwaresubcomponentID,
                 int varModuleID,
                 int varModuleReferenceID,
                 int varGroupTCDID,
                 byte varAmendmentNo,
                 DateTime varTransactionDate
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Scheduling_Agreement(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationUnitID, varSchedulingAgreementID, varReferenceID, varCompanyID, SQL_ReportDataSet_SubRpt1, varModuleSoftwaresubcomponentID, varModuleID, varModuleReferenceID, varGroupTCDID, varAmendmentNo, varTransactionDate);
        }



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Release_Slip
        (
          System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varReleaseSlipID,
                int varReferenceID,
                int varCompanyID,
                DataSet SQL_ReportDataSet_SubRpt1,
                short varModuleSoftwaresubcomponentID,
                int varModuleID,
                int varModuleReferenceID,
                int varGroupTCDID,
                byte varAmendmentNo,
                DateTime varTransactionDate
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Release_Slip(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationUnitID, varReleaseSlipID, varReferenceID, varCompanyID, SQL_ReportDataSet_SubRpt1, varModuleSoftwaresubcomponentID, varModuleID, varModuleReferenceID, varGroupTCDID, varAmendmentNo, varTransactionDate);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_Pack_Slip
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            int varPriceListID,
            int varParentPriceListID,
            int varVersionNo
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Pack_Slip(Session, page, myReportDocument, varSoftwareSubComponentID, varPriceListID, varParentPriceListID, varVersionNo);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_Opening_Stock
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
          short varSoftwareSubComponentID,
            int varOpeningStockID,
            int varReferenceID,
            int varOrganizationUnitID,
            int varWarehouseID,
            DataTable Sql_MyDataTable_ScreenLabelInformation
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Opening_Stock(Session, page, myReportDocument, varSoftwareSubComponentID, varOpeningStockID, varReferenceID, varOrganizationUnitID, varWarehouseID, Sql_MyDataTable_ScreenLabelInformation);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Purchase_Request
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
          short varSoftwareSubComponentID,
          int varOrganizationUnitID,
          int varRequestID,
          int varReferenceID,
          DataTable Sql_MyDataTable_ScreenLabelInformation
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Purchase_Request(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationUnitID, varRequestID, varReferenceID, Sql_MyDataTable_ScreenLabelInformation);
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Purchase_qotation
        (
          System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
         short varSoftwareSubComponentID,
                 int varOrganizationUnitID,
                 int varPurchaseQuotationID,
                 int varReferenceID,
                 int varCompanyID,
                 DataSet SQL_ReportDataSet_SubRpt1,
                 short varModuleSoftwaresubcomponentID,
                 int varModuleID,
                 int varModuleReferenceID,
                 int varGroupTCDID,
                 byte varReportTypeID,
                 byte varAmendmentNo,
                 DateTime varTransactionDate
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Purchase_qotation(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationUnitID, varPurchaseQuotationID, varReferenceID, varCompanyID, SQL_ReportDataSet_SubRpt1, varModuleSoftwaresubcomponentID, varModuleID, varModuleReferenceID, varGroupTCDID, varReportTypeID, varAmendmentNo, varTransactionDate);
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Transfer_Note
      (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID,
          int varCompanyID,
          int varOrganizationUnitID,
          int varStockTransferNoteID,
          int varReferenceID
      )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Stock_Transfer_Note(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varStockTransferNoteID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Transfer_Order
        (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID,
          int varCompanyID,
          int varOrganizationUnitID,
          int varStockTransferOrderID,
          int varReferenceID
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Stock_Transfer_Order(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varStockTransferOrderID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Transfer_Receipt
        (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID,
          int varCompanyID,
          int varOrganizationUnitID,
          int varStockTransferReceiptID,
          int varReferenceID,
          short varStockTransferNoteSoftwareSubComponentID,
          int varStockTransferNoteID,
          int varStockTransferNoteReferenceID
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Stock_Transfer_Receipt(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varStockTransferReceiptID, varReferenceID, varStockTransferNoteSoftwareSubComponentID, varStockTransferNoteID, varStockTransferNoteReferenceID);
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Direct_Stock_Transfer
        (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID,
        int varCompanyID,
        int varOrganizationUnitID,
        int varDirectStockTransferID,
        int varReferenceID,
        byte varSituationID


        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Direct_Stock_Transfer(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varDirectStockTransferID, varReferenceID, varSituationID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Transfer_Request
        (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID,
        int varCompanyID,
        int varOrganizationUnitID,
        int varStockTransferRequestID,
        int varReferenceID
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Stock_Transfer_Request(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varStockTransferRequestID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Export_Stock_Transfer_Request
        (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID,
        int varCompanyID,
        int varOrganizationUnitID,
        int varStockTransferRequestID,
        int varReferenceID
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Export_Stock_Transfer_Request(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varStockTransferRequestID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Purchase_Return
       (
       System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
       short varSoftwareSubComponentID,
       int varCompanyID,
       int varOrganizationUnitID,
       int varPurchaseReturnID,
       int varReferenceID
       )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Purchase_Return(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varPurchaseReturnID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Purchase_Return_new
      (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID,
        int varCompanyID,
        int varOrganizationUnitID,
        int varPurchaseReturnID,
        int varReferenceID,
        int varSupplierID,
        int varCurrencyID,
        int varSupplierBranchID,
        string varOUName
      )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Purchase_Return_New(Session, page, myReportDocument,
                varSoftwareSubComponentID,
                varCompanyID, varOrganizationUnitID, varPurchaseReturnID, varReferenceID, varSupplierID, varCurrencyID,
                varSupplierBranchID, varOUName);
        }



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Movement_Register
     (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varScopeLevelID,
            string varScopeLevel,
            short varMovementTypeID,
            string varMovementType,
            string varSelectionTypeScopeLevel,
            int varItemID,
            int varItemtypeID,
            string varItemtypeCode,
            string varItemtype,
            int varItemgroupID,
            string varItemgroupCode,
            string varItemgroup,
            int varItemcategoryID,
            string varItemcategoryCode,
            string varItemcategory,
            byte varItemSelectionTypeID,
            string varItemSelectionType,
            string varItemDataSetName,
            string varItemTableName,
            DataSet varItemxmlText,
            byte varCompanySelectionTypeID,
            int varCompanyID,
            string varCompanyDataSetName,
            string varCompanyTableName,
            DataSet varCompanyxmlText,
            byte varOUSelectionTypeID,
            int varOrganizationUnitID,
            string varOUDataSetName,
            string varOUTableName,
            DataSet varOUxmlText,
            byte varWHSelectionTypeID,
            int varWarehouseID,
            string varWHDataSetName,
            string varWHTableName,
            DataSet varWHxmlText,
            int varSupplierID,
            string varSupplierCode,
            string varSupplier,
            int varCustomerID,
            string varCustomerCode,
            string varCustomer,
            string SSCDataSetName,
            string SSCTableName,
            DataSet SSCxmlText,
            DateTime varFromDate,
            DateTime varToDate,
            byte varGroupByID,
            string varGroupBy,
            bool varSSCSelectedItemAll,
            bool varConsiderActualStock
     )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Item_Movement_Register(Session, page, myReportDocument, varScopeLevelID, varScopeLevel, varMovementTypeID, varMovementType, varSelectionTypeScopeLevel, varItemID, varItemtypeID, varItemtypeCode, varItemtype, varItemgroupID, varItemgroupCode, varItemgroup, varItemcategoryID, varItemcategoryCode, varItemcategory,
                                varItemSelectionTypeID, varItemSelectionType, varItemDataSetName, varItemTableName, varItemxmlText, varCompanySelectionTypeID, varCompanyID, varCompanyDataSetName, varCompanyTableName, varCompanyxmlText, varOUSelectionTypeID, varOrganizationUnitID, varOUDataSetName, varOUTableName, varOUxmlText, varWHSelectionTypeID, varWarehouseID, varWHDataSetName, varWHTableName, varWHxmlText, varSupplierID, varSupplierCode, varSupplier, varCustomerID, varCustomerCode, varCustomer, SSCDataSetName, SSCTableName, SSCxmlText, varFromDate, varToDate, varGroupByID, varGroupBy, varSSCSelectedItemAll, varConsiderActualStock);
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Pending_Purchase_Order
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            int varItemID,
            byte varOrderselectiontypeID,
            byte varItemSelectionTypeID,
            byte varOUSelectionTypeID,
            int varItemtypeID,
            int varItemgroupID,
            int varItemcategoryID,
            int varPaytermID,
            int varSupplierID,
            DateTime varFromDate,
            DateTime varToDate,
            string varItemDataSetName,
            string varItemTableName,
            DataSet varItemxmlText,
            string varOUDataSetName,
            string varOUTableName,
            DataSet varOUxmlText,
            DateTime varAsOnDate,
            bool varConsiderRequiredDate,
            string varSupplierCode,
            string varSupplier,
            string varPaytermcode,
            string varPayterm,
            string varItemtypecode,
            string varItemtype,
            string varItemCategorycode,
            string varItemCategory,
            string varItemgroupcode,
            string varItemgroup,
            string varOrgselection,
            string varItemselection,
            string varOrderType,
            byte varGroupByID,
            bool varIndividualPages
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Pending_Purchase_Order(Session, page, myReportDocument, varOrganizationUnitID, varItemID, varOrderselectiontypeID, varItemSelectionTypeID, varOUSelectionTypeID, varItemtypeID,
                varItemgroupID, varItemcategoryID, varPaytermID, varSupplierID, varFromDate, varToDate, varItemDataSetName, varItemTableName, varItemxmlText, varOUDataSetName, varOUTableName, varOUxmlText, varAsOnDate, varConsiderRequiredDate, varSupplierCode,
                varSupplier, varPaytermcode, varPayterm, varItemtypecode, varItemtype, varItemCategorycode, varItemCategory, varItemgroupcode, varItemgroup, varOrgselection, varItemselection, varOrderType, varGroupByID, varIndividualPages);
        }



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Pending_Sale_Order
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varOrganizationID,
            int varSalesOrganizationID,
            string varSalesOrganizationCode,
            string varSalesOrganization,
            int varDistributionChannelID,
            string varDistributionChannelCode,
            string varDistributionChannel,
            byte varOrderselectiontype,
            int varSalesmanID,
            int varPaytermID,
            int varCustomerID,
            int varItemtypeID,
            int varItemgroupID,
            int varItemcategoryID,
            int varItemID,
            DateTime varFromDate,
            DateTime varToDate,
            byte varItemSelectionLevel,
            string varItemDataSetName,
            string varItemTableName,
            DataSet varItemxmlText,
            byte varOUSelectionLevel,
            string varOrgDataSetName,
            string varOrgTableName,
            DataSet varOrgxmlText,
            //----------------------
            string varCustomercode,
            string varCustomer,
            string varOrgunitcode,
            string varOrgunit,
            string varWarehousecode,
            string varWarehouse,
            string varSuppliercode,
            string varSupplier,
            string varPaytermcode,
            string varPayterm,
            string varItemtypecode,
            string varItemtype,
            string varItemCategorycode,
            string varItemCategory,
            string varItemcode,
            string varItem,
            string varItemgroupcode,
            string varItemgroup,
            string varOrgselection,
            string varItemselection,
            byte varGroupByID,
            bool varIndividualPages
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Pending_Sale_Order(Session, page, myReportDocument, varOrganizationID,
                varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel,
                varOrderselectiontype, varSalesmanID, varPaytermID, varCustomerID, varItemtypeID, varItemgroupID, varItemcategoryID, varItemID, varFromDate, varToDate, varItemSelectionLevel, varItemDataSetName, varItemTableName, varItemxmlText, varOUSelectionLevel, varOrgDataSetName, varOrgTableName, varOrgxmlText, varCustomercode, varCustomer, varOrgunitcode, varOrgunit, varWarehousecode, varWarehouse, varSuppliercode, varSupplier, varPaytermcode, varPayterm, varItemtypecode, varItemtype, varItemCategorycode, varItemCategory, varItemcode, varItem, varItemgroupcode, varItemgroup, varOrgselection, varItemselection, varGroupByID, varIndividualPages);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Adjustment
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
           int varCompanyID,
           int varOrganizationUnitID,
           int varStockAdjustmentID,
           int varWarehouseID,
           int varReferenceID,
            byte varAdjustmentTypeID
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Stock_Adjustment(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varStockAdjustmentID, varWarehouseID, varReferenceID, varAdjustmentTypeID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Status_Conversion
              (
                System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varStockStatusConversionID,
                int varWarehouseID,
                int varReferenceID
              )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Stock_Status_Conversion(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varStockStatusConversionID, varWarehouseID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Issue
             (
               System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
                 short varSoftwareSubComponentID,
                 int varCompanyID,
                 int varOrganizationUnitID,
                 int varStockIssueID,
                 int varWarehouseID,
                 int varReferenceID
             )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Stock_Issue(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varStockIssueID, varWarehouseID, varReferenceID);
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Loss_In_Transit
           (
             System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
               short varSoftwareSubComponentID,
            short varItemLossInTransitSSCID,
             int varCompanyID,
             int varOrganizationUnitID,
             int varItemLossInTransitID,
             int varWarehouseID,
             int varReferenceID
           )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Item_Loss_In_Transit(Session, page, myReportDocument, (short)varSoftwareSubComponentID, (short)varItemLossInTransitSSCID, varCompanyID, varOrganizationUnitID, varItemLossInTransitID, varWarehouseID, varReferenceID);
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Receipt
           (
             System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
               short varSoftwareSubComponentID,
             int varCompanyID,
             int varOrganizationUnitID,
             int varStockReceiptID,
             int varWarehouseID,
             int varReferenceID
           )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Stock_Receipt(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varStockReceiptID, varWarehouseID, varReferenceID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MUOM_Group
     (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID,
        int varUOMGroupID,
        int varParentUOMGroupID,
        byte varAmendmentNo,
        DataTable Sql_MyDataTable_ScreenLabelInformation
      )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.MM_MUOM_Group(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varUOMGroupID, varParentUOMGroupID, varAmendmentNo, Sql_MyDataTable_ScreenLabelInformation);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItem_Information
     (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID,
        byte varReportType,
        bool varConsiderLoginInfo,
        DataTable Sql_MyDataTable_ScreenLabelInformation
      )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.MM_MItem_Information(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varReportType, varConsiderLoginInfo, Sql_MyDataTable_ScreenLabelInformation);
        }

        #endregion

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplier_Details
     (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID,
        short varReportTypeID,
        bool varConsiderLoginInfo,
        DataTable Sql_MyDataTable_ScreenLabelInformation
      )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.MM_MSupplier_Details(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varReportTypeID, varConsiderLoginInfo, Sql_MyDataTable_ScreenLabelInformation);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplierRegistration_Form
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, int varSupplierID, int varSituationID)
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.MM_MSupplierRegistration_Form(Session, page, myReportDocument, varSupplierID, varSituationID);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_Approved_Supplier_List
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, int varSupplierID, int varSituationID)
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.MM_Approved_Supplier_List(Session, page, myReportDocument, varSupplierID, varSituationID);
        }

        //sudhir adding for Account
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Acc_Ledger_Initial_Balance
          (
             System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               short varSoftwareSubComponentID,
               int varChartOfAccountID,
               string varChartOfAccountCode,
               string varChartOfAccount,
               string varAccountGroup
           //int varAccountGroupID,
           //byte varSituationID
           )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Acc_Ledger_Initial_Balance(Session, page, myReportDocument, varSoftwareSubComponentID, varChartOfAccountID, varChartOfAccountCode, varChartOfAccount, varAccountGroup);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Contra
     (
      System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
       int varOrganizationUnitID,
       int varContraID,
       int varReferenceID
     )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Contra(Session, page, myReportDocument, varOrganizationUnitID, varContraID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Journal_Voucher
         (
          System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           int varOrganizationUnitID,
           int varJournalVoucherID,
           int varReferenceID
         )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Journal_Voucher(Session, page, myReportDocument, varOrganizationUnitID, varJournalVoucherID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Supplier_Order_Invoice
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            int varSupplierOrderInvoiceID,
            int varReferenceID,
            DataSet SQL_ReportDataSet_SubRpt1
        )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Supplier_Order_Invoice(Session, page, myReportDocument, varOrganizationUnitID, varSupplierOrderInvoiceID, varReferenceID, SQL_ReportDataSet_SubRpt1);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Debit_Credit_Note
       (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           int varOrganizationUnitID,
           int varCustomerDebitCreditNoteID,
           int varReferenceID
       )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Customer_Debit_Credit_Note(Session, page, myReportDocument, varOrganizationUnitID, varCustomerDebitCreditNoteID, varReferenceID);
        }



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Debit_Credit_Note_HSN
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            int varCustomerDebitCreditNoteID,
            int varReferenceID,
            int varCustomerCreditSoftwareSubComponentID,
            int varCustomerID,
            int varCurrencyID,
            int CustomerBranchID,
             string varOUName
        )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Customer_Debit_Credit_Note_HSN(Session, page, myReportDocument, varOrganizationUnitID, varCustomerDebitCreditNoteID, varReferenceID,
                  varCustomerCreditSoftwareSubComponentID, varCustomerID, varCurrencyID, CustomerBranchID, varOUName);
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Direct_Invoice
         (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            int varCustomerDirectInvoiceID,
            int varReferenceID,
            byte varReportTypeID,
            int varOfficeID, bool varForExport
         )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Customer_Direct_Invoice(Session, page, myReportDocument, varOrganizationUnitID, varCustomerDirectInvoiceID, varReferenceID, varReportTypeID, varOfficeID, varForExport);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sales_Invoice
         (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            int varCustomerDirectInvoiceID,
            int varReferenceID,
            DataSet SQL_ReportDataSet_SubRpt1 //query was not made so it is begin left blank by dhawal coding work was need to be compeletd
         )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Sales_Invoice(Session, page, myReportDocument, varOrganizationUnitID, varCustomerDirectInvoiceID, varReferenceID, SQL_ReportDataSet_SubRpt1);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Order_Invoice
         (
             System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
             int varOrganizationUnitID,
             int varCustomerOrderInvoiceID,
             int varReferenceID,
             byte varReportTypeID,
             DataSet SQL_ReportDataSet_SubRpt1
         )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Customer_Order_Invoice(Session, page, myReportDocument, varOrganizationUnitID, varCustomerOrderInvoiceID, varReferenceID, varReportTypeID, SQL_ReportDataSet_SubRpt1);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CustomerOrderInvoice_Sales_Invoice
       (
          System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
          int varOrganizationUnitID,
          int varCustomerOrderInvoiceID,
          int varReferenceID,
          DataSet SQL_ReportDataSet_SubRpt1
       )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.CustomerOrderInvoice_Sales_Invoice(Session, page, myReportDocument, varOrganizationUnitID, varCustomerOrderInvoiceID, varReferenceID, SQL_ReportDataSet_SubRpt1);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful DirectSales_Sales_Invoice
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           short varSoftwaresubComponentID,
           int varOrganizationUnitID,
           int varDirectSalesID,
           int varReferenceID,
           DataSet SQL_ReportDataSet_SubRpt1
        )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.DirectSales_Sales_Invoice(Session, page, myReportDocument, varSoftwaresubComponentID, varOrganizationUnitID, varDirectSalesID, varReferenceID, SQL_ReportDataSet_SubRpt1);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Acc_MAccount_Group
           (
              System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                int varChartOfAccountID,
                string varChartOfAccountCode,
                string varChartOfAccount
            )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Acc_Account_Group(Session, page, myReportDocument, varSoftwareSubComponentID, varChartOfAccountID, varChartOfAccountCode, varChartOfAccount);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Acc_MGeneral_Ledger_Account
           (
              System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                int varChartOfAccountID,
                string varChartOfAccountCode,
                string varChartOfAccount,
                bool varConsiderLoginInfo
            )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Acc_General_Ledger_Account(Session, page, myReportDocument, varSoftwareSubComponentID, varChartOfAccountID, varChartOfAccountCode, varChartOfAccount, varConsiderLoginInfo);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TDirectSale
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varDirectSaleID,
                int varReferenceID,
                DataSet SQL_ReportDataSet_SubRpt_TCD
            )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.RM_ACC_TDirectSale(Session, page, myReportDocument, varSoftwareSubComponentID, varOrganizationUnitID, varDirectSaleID, varReferenceID, SQL_ReportDataSet_SubRpt_TCD);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Direct_Sale_Return
      (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           int varOrganizationUnitID,
           int varDirectSaleReturnID,
           int varReferenceID,
           DataSet SQL_ReportDataSet1

      )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Direct_Sale_Return(Session, page, myReportDocument, varOrganizationUnitID, varDirectSaleReturnID, varReferenceID, SQL_ReportDataSet1);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Direct_Sale_Return_Invoice
               (
                    System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
                    int varOrganizationUnitID,
                    int varDirectSaleReturnID,
                    int varReferenceID,
                    DataSet SQL_ReportDataSet1

               )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.DirectSaleReturn_Sale_Return_Invoice(Session, page, myReportDocument, varOrganizationUnitID, varDirectSaleReturnID, varReferenceID, SQL_ReportDataSet1);
        }

        //sudhir Adding for Account
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Supplier_Debit_Credit_Note_Without_Invoice
    (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        int varOrganizationUnitID,
        int varSupplierDebitCreditNoteWOInvID,
        int varReferenceID
    )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Supplier_Debit_Credit_Note_Without_Invoice(Session, page, myReportDocument, varOrganizationUnitID, varSupplierDebitCreditNoteWOInvID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Supplier_purchase_Invoice
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
           int varOrganizationUnitID,
           int varSupplierDirectInvoiceID,
           int varReferenceID,
           DataSet SQL_ReportDataSet_SubRpt1,
           //-----------------------------------------------------------------
           short varModuleSoftwaresubcomponentID,
           int varModuleID,
           int varModuleReferenceID,
           int varGroupTCDID,
           DateTime varTransactionDate,
           byte varReportTypeID,
           byte varSituationID
        )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Supplier_purchase_Invoice(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationUnitID, varSupplierDirectInvoiceID, varReferenceID, SQL_ReportDataSet_SubRpt1, varModuleSoftwaresubcomponentID, varModuleID, varModuleReferenceID, varGroupTCDID, varTransactionDate, varReportTypeID, varSituationID);
        }
        //sudhir 
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Supplier_Debit_Credit_Note
    (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        int varOrganizationUnitID,
        int varSupplierDebitCreditNoteID,
        int varReferenceID
    )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Supplier_Debit_Credit_Note(Session, page, myReportDocument, varOrganizationUnitID, varSupplierDebitCreditNoteID, varReferenceID);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Balance_Bill_Transfer
      (
         System.Web.SessionState.HttpSessionState Session,
         Page page, ReportDocument myReportDocument,
         short varSoftwareSubComponentID,
         int varBalanceBillTransferID,
         int varReferenceID
       )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Balance_Bill_Transfer(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varBalanceBillTransferID, varReferenceID);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sales_Target
     (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID,
        int varSaleTargetID,
        int varReferenceID
      )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Sales_Target(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varSaleTargetID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Normal_Sale_Order
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            int varOrganizationUnitID,
            int varSaleOrderID,
            int varReferenceID,
            byte varAmendmentNo,
            DataSet SQL_ReportDataSet_SubRpt1,
            int varInvoiceType
        )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Normal_Sale_Order(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationUnitID, varSaleOrderID, varReferenceID, varAmendmentNo, SQL_ReportDataSet_SubRpt1, varInvoiceType);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Contract_Sale_Order
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            int varOrganizationUnitID,
            int varContractSaleOrderID,
            int varReferenceID,
            byte varAmendmentNo,
            DataSet SQL_ReportDataSet_SubRpt1
        )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Contract_Sale_Order(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationUnitID, varContractSaleOrderID, varReferenceID, varAmendmentNo, SQL_ReportDataSet_SubRpt1);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sale_Return
           (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            int varSaleReturnID,
            int varReferenceID,
            DataSet SQL_ReportDataSet_SubRpt1
       )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Sale_Return(Session, page, myReportDocument, varOrganizationUnitID, varSaleReturnID, varReferenceID, SQL_ReportDataSet_SubRpt1);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sales_Quotation
         (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            int varOrganizationUnitID,
            int varSaleQuotationID,
            int varReferenceID,
            byte varReportTypeID,
            byte varAmendmentNo,
            DataSet SQL_ReportDataSet_SubRpt1
         )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Sales_Quotation(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationUnitID, varSaleQuotationID, varReferenceID, varReportTypeID, varAmendmentNo, SQL_ReportDataSet_SubRpt1);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SaleReturn_Sale_Return_Invoice
           (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            int varSaleReturnID,
            int varReferenceID,
            DataSet SQL_ReportDataSet_SubRpt1
       )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.SaleReturn_Sale_Return_Invoice(Session, page, myReportDocument, varOrganizationUnitID, varSaleReturnID, varReferenceID, SQL_ReportDataSet_SubRpt1);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Adjustment_Voucher
       (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        int varOrganizationUnitID,
        int varSundryReceiptID,
        int varReferenceID
       )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Customer_Adjustment_Voucher(Session, page, myReportDocument, varOrganizationUnitID, varSundryReceiptID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Advance_Receipt
     (
         System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
         int varOrganizationUnitID,
         int varCustomerAdvanceReceiptID,
         int varReferenceID
     )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Customer_Advance_Receipt(Session, page, myReportDocument, varOrganizationUnitID, varCustomerAdvanceReceiptID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Debit_Credit_Note_Without_Invoice
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            int varCustomerDebitCreditNoteWOInvID,
            int varReferenceID
        )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Customer_Debit_Credit_Note_Without_Invoice(Session, page, myReportDocument, varOrganizationUnitID, varCustomerDebitCreditNoteWOInvID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sundry_Receipt
    (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        int varOrganizationUnitID,
        int varSundryReceiptID,
        int varReferenceID
    )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Sundry_Receipt(Session, page, myReportDocument, varOrganizationUnitID, varSundryReceiptID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Salesman_Collection
     (
      System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
       DateTime varTransactionDate,
           int varSalesPersonEmployeeID,
        string varSalesPersonEmployeeCode,
        string varSalesPersonEmployee,
        string varOrganizationUnit
     )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Salesman_Collection(Session, page, myReportDocument, varTransactionDate, varSalesPersonEmployeeID, varSalesPersonEmployeeCode, varSalesPersonEmployee, varOrganizationUnit);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Invoice_Receipt
     (
      System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
       int varOrganizationUnitID,
       int varInvoiceReceiptID,
       int varReferenceID
     )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Invoice_Receipt(Session, page, myReportDocument, varOrganizationUnitID, varInvoiceReceiptID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Invoice_Receipt_Bulk
   (
    System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
     int varOrganizationUnitID,
     int varInvoiceReceiptID,
     int varReferenceID
   )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Invoice_Receipt_Bulk(Session, page, myReportDocument, varOrganizationUnitID, varInvoiceReceiptID, varReferenceID);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Deduction
        (
         System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
          int varOrganizationUnitID,
          int varEmployeeDeductionID,
          int varReferenceID
        )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Employee_Deduction(Session, page, myReportDocument, varOrganizationUnitID, varEmployeeDeductionID, varReferenceID);
        }

        // public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_Pack_Slip
        //(
        //   System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        //    short varSoftwareSubComponentID,
        //    int varPriceListID,
        //    int varParentPriceListID,
        //    int varVersionNo
        //)
        // {
        //     BL_Reports.Reports.Initialize_ClsMM_Reports();
        //     return BL_Reports.Reports.ClsMM_Reports.Pack_Slip(Session, page, myReportDocument, varSoftwareSubComponentID, varPriceListID, varParentPriceListID, varVersionNo);
        // }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Dropship_Saleorder
       (
          System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
           int varOrganizationUnitID,
           int varDropshipReceiptID,
           int varReferenceID,
           DataSet SQL_ReportDataSet_SubRpt1
       )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Dropship_Saleorder(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationUnitID, varDropshipReceiptID, varReferenceID, SQL_ReportDataSet_SubRpt1);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Dropship_Receipt
         (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
             short varSoftwareSubComponentID,
             int varOrganizationUnitID,
             int varDropshipReceiptID,
             int varReferenceID
         )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Dropship_Receipt(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationUnitID, varDropshipReceiptID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Inquiry
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                 short varSoftwareSubComponentID,
            int varOrganizationUnitID,
            int varCustomerInquiryID,
            int varReferenceID
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Customer_Inquiry(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationUnitID, varCustomerInquiryID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Earning
        (
         System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
          int varOrganizationUnitID,
          int varEmployeeEarningID,
          int varReferenceID
        )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Employee_Earning(Session, page, myReportDocument, varOrganizationUnitID, varEmployeeEarningID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Complaints
         (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
               short varSoftwareSubComponentID,
               int varOrganizationUnitID,
               int varCustomerComplaintID,
               int varReferenceID
         )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Customer_Complaints(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationUnitID, varCustomerComplaintID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TProcessEmployeePaymentReceipt
      (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           int varOrganizationUnitID,
           int varProcessEmployeePaymentReceiptID,
           int varReferenceID
      )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.PM_ACC_TProcessEmployeePaymentReceipt(Session, page, myReportDocument, varOrganizationUnitID, varProcessEmployeePaymentReceiptID, varReferenceID);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Invoice_Payment
    (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        int varOrganizationUnitID,
        int varInvoicePaymentID,
        int varReferenceID
    )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Invoice_Payment(Session, page, myReportDocument, varOrganizationUnitID, varInvoicePaymentID, varReferenceID);
        }

        //sudhir
        #region For Grid Search

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_For_Bussiness_Process
        (
            System.Web.SessionState.HttpSessionState Session,
            int varSoftwareSubComponentUsageID,
            short varSoftwareSubComponentID,
            byte varSituationID,
            out DataSet returnDataSet)
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Search_For_Bussiness_Process(Session, varSoftwareSubComponentUsageID, varSoftwareSubComponentID, varSituationID, out returnDataSet);
        }

        #endregion


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Supplier_Opening_Balance_Document
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           short varRefDocSoftwareSubComponentID,
           string varRefDocSoftwareSubComponent,
           int varSupplierID,
           string varSupplierCode,
           string varSupplier,
           int varSupplierGroupID,
           string varSupplierGroupCode,
           string varSupplierGroup,
           int varSupplierCategoryID,
           string varSupplierCategoryCode,
           string varSupplierCategory,
           byte varSupplierSelectionTypeID,
           string varSupplierSelectionType,
           int varCompanyID,
           string varCompanyCode,
           string varCompany,
           byte varCurrencyID,
           string varCurrency,
           bool varIndividualPages,
           string varSupplierDataSetName,
           string varSupplierTableName,
           DataSet varSupplierxmlText
       )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Supplier_Opening_Balance_Document(Session, page, myReportDocument, varRefDocSoftwareSubComponentID, varRefDocSoftwareSubComponent, varSupplierID, varSupplierCode,
                    varSupplier, varSupplierGroupID, varSupplierGroupCode, varSupplierGroup, varSupplierCategoryID, varSupplierCategoryCode, varSupplierCategory, varSupplierSelectionTypeID,
                    varSupplierSelectionType, varCompanyID, varCompanyCode, varCompany,
                    varCurrencyID, varCurrency, varIndividualPages, varSupplierDataSetName, varSupplierTableName, varSupplierxmlText);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ItemWise_LastThree_Purchase
      (
          System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
          int varItemTypeID,
          int varItemGroupID,
          int varItemCategoryID,
          byte varItemSelectionTypeID,
          string varItemtypecode,
          string varItemtype,
          string varItemCategoryCode,
          string varItemCategory,
          string varItemGroupCode,
          string varItemGroup,
          string varSelectionType,
          int varItemID,
          DateTime varFromDate,
          DateTime varToDateTime,
          bool varShowOneTimeSupplier,
          bool varShowRegularSupplier,
          bool varShowAdhocItem,
          bool varShowRegularItem,
          bool varIncludeZeroInformation,
          string varItemDataSetName,
          string varItemTableName,
          DataSet XML_PP_MSearchScanDocumentDetail
     )
        {

            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.ItemWise_LastThree_Purchase(Session, page, myReportDocument, varItemTypeID, varItemGroupID, varItemCategoryID, varItemSelectionTypeID, varItemID, varItemtypecode, varItemtype, varItemCategoryCode, varItemCategory, varItemGroupCode, varItemGroup, varSelectionType, varFromDate, varToDateTime, varShowOneTimeSupplier, varShowRegularSupplier, varShowAdhocItem, varShowRegularItem, varIncludeZeroInformation, varItemDataSetName, varItemTableName, XML_PP_MSearchScanDocumentDetail);
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Request_Register
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            byte varDocumentStatusID,
            string varRequestTrackingNo,
            int varRequisitionerEmployeeID,
            int varItemtypeID,
            int varItemgroupID,
            int varItemcategoryID,
            byte varItemSelectionTypeID,
            int varItemID,
            byte varItemNatureID,
            string varItemName,
            DateTime varFromDate,
            DateTime varToDate,
            string varItemDataSetName,
            string varItemTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            string varDocumentStatus,
            string varItemTypeCode,
            string varItemType,
            string varItemCategoryCode,
            string varItemCategory,
            string varItemGroupCode,
            string varItemGroup,
            string varSelectionType,
            string varOrgunitCode,
            string varOrgunit,
            string varRequisitionerEmployeeCode,
            string varRequisitionerEmployee,
            string varRequesttrackingno
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Item_Request_Register(Session, page, myReportDocument, varOrganizationUnitID, varDocumentStatusID, varRequestTrackingNo, varRequisitionerEmployeeID,
                varItemtypeID, varItemgroupID, varItemcategoryID, varItemSelectionTypeID, varItemID, varItemNatureID, varItemName, varFromDate, varToDate, varItemDataSetName, varItemTableName,
                XML_PP_MSearchScanDocumentDetail, varDocumentStatus, varItemTypeCode, varItemType, varItemCategoryCode, varItemCategory, varItemGroupCode, varItemGroup, varSelectionType,
                varOrgunitCode, varOrgunit, varRequisitionerEmployeeCode, varRequisitionerEmployee, varRequesttrackingno);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Purchase_order_Register
      (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varCompanyID,
            int varOrganizationUnitID,
            int varPurchasingOrganizationID,
            short varOrderTypeID,
            int varItemtypeID,
            int varItemgroupID,
            int varItemcategoryID,
            int varItemID,
            byte varItemSelectionTypeID,
            byte varDocumentStatusID,
            byte varOnetimeRegularID,
            int varSupplierID,
            string varSuppliername,
            short varRefDocSoftwareSubComponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varReceivingWarehouseID,
            int varReceivingOUID,
            int varPaytermID,
            byte varCurrencyID,
            DateTime varFromDate,
            DateTime varToDate,
            string varItemDataSetName,
            string varItemTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            string varDocumentStatus,
            string varItemTypeCode,
            string varItemType,
            string varItemCategoryCode,
            string varItemCategory,
            string varItemGroupCode,
            string varItemGroup,
            string varSelectionType,
            string varPurchaseOrgCode,
            string varPurchaseOrg,
            string varPayTermCode,
                string varPayTerm,
                string varSupplierCode,
                string varSupplier,
                string varPurchasingOrgCode,
                string varPurchasingOrg,
                string varRefDocType,
                string varRefDocNo,
                string varRecOUCode,
                string varRecOU,
                string varRecWHCode,
                string varRecWH,
                string varCurrency,
                string varOrderType
      )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Purchase_order_Register(Session, page, myReportDocument, varCompanyID, varOrganizationUnitID, varPurchasingOrganizationID, varOrderTypeID, varItemtypeID,
                varItemgroupID, varItemcategoryID, varItemID, varItemSelectionTypeID, varDocumentStatusID, varOnetimeRegularID, varSupplierID, varSuppliername, varRefDocSoftwareSubComponentID, varRefDocID,
                varRefDocReferenceID, varReceivingWarehouseID, varReceivingOUID, varPaytermID, varCurrencyID, varFromDate, varToDate, varItemDataSetName, varItemTableName, XML_PP_MSearchScanDocumentDetail,
                varDocumentStatus, varItemTypeCode, varItemType, varItemCategoryCode, varItemCategory, varItemGroupCode, varItemGroup, varSelectionType, varPurchaseOrgCode, varPurchaseOrg, varPayTermCode,
                varPayTerm, varSupplierCode, varSupplier, varPurchasingOrgCode, varPurchasingOrg, varRefDocType, varRefDocNo, varRecOUCode, varRecOU, varRecWHCode, varRecWH, varCurrency, varOrderType);
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_ReleaseSlip
      (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varCompanyID,
            int varOrganizationUnitID,
            int varPurchasingOrganizationID,
            int varItemtypeID,
            int varItemgroupID,
            int varItemcategoryID,
            int varItemID,
            int varContractID,
            int varContractReferenceID,
            byte varItemSelectionTypeID,
            byte varDocumentStatusID,
            byte varOnetimeRegularID,
            int varSupplierID,
            string varSuppliername,
            int varReceivingWarehouseID,
            int varReceivingOUID,
            int varPaytermID,
            byte varCurrencyID,
            DateTime varFromDate,
            DateTime varToDate,
            string varItemDataSetName,
            string varItemTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            string varDocumentStatus,
                string varItemTypeCode,
                string varItemType,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varSelectionType,
                string varPurchaseOrgCode,
                string varPurchaseOrg,
                string varPayTermCode,
                string varPayTerm,
                string varSupplierCode,
                string varSupplier,
                string varPurchasingOrgCode,
                string varPurchasingOrg,
                string varRefDocType,
                string varRefDocNo,
                string varRecOUCode,
                string varRecOU,
                string varRecWHCode,
                string varRecWH,
                string varCurrency
      )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Show_ReleaseSlip(Session, page, myReportDocument, varCompanyID, varOrganizationUnitID, varPurchasingOrganizationID, varItemtypeID, varItemgroupID, varItemcategoryID, varItemID,
                        varContractID, varContractReferenceID, varItemSelectionTypeID, varDocumentStatusID, varOnetimeRegularID, varSupplierID, varSuppliername, varReceivingWarehouseID, varReceivingOUID, varPaytermID, varCurrencyID,
                        varFromDate, varToDate, varItemDataSetName, varItemTableName, XML_PP_MSearchScanDocumentDetail, varDocumentStatus, varItemTypeCode, varItemType, varItemCategoryCode, varItemCategory, varItemGroupCode, varItemGroup, varSelectionType, varPurchaseOrgCode, varPurchaseOrg, varPayTermCode,
                        varPayTerm, varSupplierCode, varSupplier, varPurchasingOrgCode, varPurchasingOrg, varRefDocType, varRefDocNo, varRecOUCode, varRecOU, varRecWHCode, varRecWH, varCurrency);
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_SchedulingAgreement
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varCompanyID,
                int varOrganizationUnitID,
                int varPurchasingOrganizationID,
                int varItemtypeID,
                int varItemgroupID,
                int varItemcategoryID,
                int varItemID,
                byte varItemSelectionTypeID,
                byte varDocumentStatusID,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSuppliername,
                int varReceivingWarehouseID,
                int varReceivingOUID,
                int varPaytermID,
                byte varCurrencyID,
                DateTime varFromDate,
                DateTime varToDate,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_PP_MSearchScanDocumentDetail,
                string varDocumentStatus,
                string varItemTypeCode,
                string varItemType,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varOrgunitCode,
                string varOrgunit,
                string varWarehouseCode,
                string varWarehouse,
                string varSelectionType,
                string varPurchaseOrgCode,
                string varPurchaseOrg,
                string varPayTermCode,
                string varPayTerm,
                string varSupplierCode,
                string varSupplier,
                string varPurchasingOrgCode,
                string varPurchasingOrg,
                string varRecOUCode,
                string varRecOU,
                string varRecWHCode,
                string varRecWH,
                string varCurrency
            )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Show_SchedulingAgreement(Session, page, myReportDocument, varCompanyID, varOrganizationUnitID, varPurchasingOrganizationID,
                        varItemtypeID, varItemgroupID, varItemcategoryID, varItemID, varItemSelectionTypeID, varDocumentStatusID, varOnetimeRegularID, varSupplierID, varSuppliername,
                        varReceivingWarehouseID, varReceivingOUID, varPaytermID, varCurrencyID, varFromDate, varToDate, varItemDataSetName, varItemTableName,
                        XML_PP_MSearchScanDocumentDetail, varDocumentStatus, varItemTypeCode, varItemType, varItemCategoryCode, varItemCategory, varItemGroupCode, varItemGroup,
                        varOrgunitCode, varOrgunit, varWarehouseCode, varWarehouse, varSelectionType, varPurchaseOrgCode, varPurchaseOrg, varPayTermCode, varPayTerm,
                        varSupplierCode, varSupplier, varPurchasingOrgCode, varPurchasingOrg, varRecOUCode, varRecOU, varRecWHCode, varRecWH, varCurrency);
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Purchase_Request_Register
     (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           int varOrganizationUnitID,
                byte varDocumentStatusID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varPrefferedSupplierID,
                int varItemtypeID,
                int varItemgroupID,
                int varItemcategoryID,
                byte varItemSelectionTypeID,
                int varItemID,
                byte varItemNatureID,
                string varItemName,
                DateTime varFromDate,
                DateTime varToDate,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_PP_MSearchScanDocumentDetail,
                string varDocumentStatus,
                string varItemTypeCode,
                string varItemType,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varSelectionType,
                string varOrgunitCode,
                string varOrgunit,
                string varPreferredSupplierCode,
                string varPreferredSupplier,
                string varRefDocType,
                string varRefDocNo

     )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Purchase_Request_Register(Session, page, myReportDocument, varOrganizationUnitID, varDocumentStatusID, varRefDocSoftwareSubComponentID,
                    varRefDocID, varRefDocReferenceID, varPrefferedSupplierID, varItemtypeID, varItemgroupID, varItemcategoryID, varItemSelectionTypeID, varItemID, varItemNatureID, varItemName,
                    varFromDate, varToDate, varItemDataSetName, varItemTableName, XML_PP_MSearchScanDocumentDetail, varDocumentStatus, varItemTypeCode, varItemType,
                    varItemCategoryCode, varItemCategory, varItemGroupCode, varItemGroup, varSelectionType, varOrgunitCode, varOrgunit, varPreferredSupplierCode, varPreferredSupplier, varRefDocType, varRefDocNo);
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Wise_OUWise_Purchase_NegativeStock
           (
                Page page, ReportDocument myReportDocument,
                short enumSoftwareSubComponent,
                int varItemTypeID,
                int varItemGroupID,
                int varItemCategoryID,
                byte varItemSelectionTypeID,
                byte varOUSelectionTypeID,
                int varItemID,
                int varOUID,
                byte varCurrencyID,
                string varCurrency,
                DateTime varFromDate,
                DateTime varToDateTime,
                bool varIncludeZeroInformation,
                string varOrgunitSelection,
                string varItemtypecode,
                string varItemtype,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_PP_MItemSearchScanDocumentDetail,
                string varOUDataSetName,
                string varOUTableName,
                DataSet XML_PP_MOuSearchScanDocumentDetail,
                bool varIndividualPages

            )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Item_Wise_OUWise_Purchase_NegativeStock(Session, page, myReportDocument, enumSoftwareSubComponent, varItemTypeID, varItemGroupID, varItemCategoryID, varItemSelectionTypeID, varOUSelectionTypeID, varItemID, varOUID, varCurrencyID, varCurrency, varFromDate, varToDateTime, varIncludeZeroInformation, varOrgunitSelection, varItemtypecode, varItemtype, varItemCategoryCode, varItemCategory, varItemGroupCode, varItemGroup, varSelectionType, varItemDataSetName, varItemTableName, XML_PP_MItemSearchScanDocumentDetail, varOUDataSetName, varOUTableName, XML_PP_MOuSearchScanDocumentDetail, varIndividualPages);
        }



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Wise_OUWise_PurchaseReturn
 (
      Page page, ReportDocument myReportDocument,
      short enumSoftwareSubComponent,
      int varItemTypeID,
      int varItemGroupID,
      int varItemCategoryID,
      byte varItemSelectionTypeID,
      byte varOUSelectionTypeID,
          int varItemID,
      int varOUID,
      byte varCurrencyID,
      string varCurrency,
      DateTime varFromDate,
      DateTime varToDateTime,
      bool varIncludeZeroInformation,
      string varOrgunitSelection,
      string varItemtypecode,
      string varItemtype,
      string varItemCategoryCode,
      string varItemCategory,
      string varItemGroupCode,
      string varItemGroup,
          string varSelectionType,
      string varItemDataSetName,
      string varItemTableName,
      DataSet XML_PP_MItemSearchScanDocumentDetail,
      string varOUDataSetName,
      string varOUTableName,
      DataSet XML_PP_MOuSearchScanDocumentDetail,
      bool varIndividualPages

  )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Item_Wise_OUWise_PurchaseReturn(Session, page, myReportDocument, enumSoftwareSubComponent, varItemTypeID, varItemGroupID, varItemCategoryID, varItemSelectionTypeID, varOUSelectionTypeID, varItemID, varOUID, varCurrencyID, varCurrency, varFromDate, varToDateTime, varIncludeZeroInformation, varOrgunitSelection, varItemtypecode, varItemtype, varItemCategoryCode, varItemCategory, varItemGroupCode, varItemGroup, varSelectionType, varItemDataSetName, varItemTableName, XML_PP_MItemSearchScanDocumentDetail, varOUDataSetName, varOUTableName, XML_PP_MOuSearchScanDocumentDetail, varIndividualPages);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Wise_OUWise_Purchase
         (
              Page page, ReportDocument myReportDocument,
              short enumSoftwareSubComponent,
              int varItemTypeID,
              int varItemGroupID,
              int varItemCategoryID,
              byte varItemSelectionTypeID,
              byte varOUSelectionTypeID,
              int varItemID,
              int varOUID,
              byte varCurrencyID,
              string varCurrency,
              DateTime varFromDate,
          DateTime varToDateTime,
              bool varIncludePurchaseReturn,
              bool varIncludeZeroInformation,
          string varOrgunitSelection,
              string varItemtypecode,
              string varItemtype,
              string varItemCategoryCode,
              string varItemCategory,
              string varItemGroupCode,
              string varItemGroup,
              string varSelectionType,
              string varItemDataSetName,
              string varItemTableName,
              DataSet XML_PP_MItemSearchScanDocumentDetail,
              string varOUDataSetName,
              string varOUTableName,
              DataSet XML_PP_MOuSearchScanDocumentDetail,
              bool varIndividualPages

          )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Item_Wise_OUWise_Purchase(Session, page, myReportDocument, enumSoftwareSubComponent, varItemTypeID, varItemGroupID, varItemCategoryID, varItemSelectionTypeID, varOUSelectionTypeID, varItemID, varOUID, varCurrencyID, varCurrency, varFromDate, varToDateTime, varIncludePurchaseReturn, varIncludeZeroInformation, varOrgunitSelection, varItemtypecode, varItemtype, varItemCategoryCode, varItemCategory, varItemGroupCode, varItemGroup, varSelectionType, varItemDataSetName, varItemTableName, XML_PP_MItemSearchScanDocumentDetail, varOUDataSetName, varOUTableName, XML_PP_MOuSearchScanDocumentDetail, varIndividualPages);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ItemWise_Purchase
         (
             System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
             int varItemTypeID,
             int varItemGroupID,
             int varItemCategoryID,
            byte varItemSelectionTypeID,
            string varItemTypeCode,
            string varItemType,
             string varItemCategoryCode,
             string varItemCategory,
             string varItemGroupCode,
             string varItemGroup,
             string varSelectionType,
             int varItemID,
             DateTime varFromDate,
             DateTime varToDateTime,
             bool varShowAdhocItem,
             bool varShowRegularItem,
             bool varIncludeZeroInformation,
             string varItemDataSetName,
             string varItemTableName,
             DataSet XML_PP_MSearchScanDocumentDetail
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.ItemWise_Purchase(Session, page, myReportDocument, varItemTypeID, varItemGroupID, varItemCategoryID, varItemSelectionTypeID, varItemTypeCode, varItemType, varItemCategoryCode, varItemCategory, varItemGroupCode, varItemGroup, varSelectionType, varItemID, varFromDate, varToDateTime, varShowAdhocItem, varShowRegularItem, varIncludeZeroInformation, varItemDataSetName, varItemTableName, XML_PP_MSearchScanDocumentDetail);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_SupplierStatement
         (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           byte varSelectionTypeID,
           int varSupplierID,
               int varSupplierGroupID,
               int varSupplierCategoryID,
           DateTime varFromDate,
           DateTime varToDateTime,
           bool varIncludeZeroBalanceInformation,
           string varDataSetName,
           string varTableName,
           DataSet XML_PP_MSearchScanDocumentDetail,
           short varSoftwareSubComponentID,
           int varModuleID
        )
        {

            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.MM_SupplierStatement(Session, page, myReportDocument, varSelectionTypeID, varSupplierID, varSupplierGroupID, varSupplierCategoryID, varFromDate, varToDateTime, varIncludeZeroBalanceInformation, varDataSetName, varTableName, XML_PP_MSearchScanDocumentDetail, varSoftwareSubComponentID, varModuleID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_Unbilled_Delivery
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varCurrencyID,
            string varCurrency,
            byte varModuleSelectionTypeId,
            string varModuleSelectionType,
            int varModuleId,
            string varModuleCode,
            string varModule,
            int varModuleGroupID,
            string varModuleGroupCode,
            string varModuleGroup,
            int varModuleCategoryID,
            string varModuleCategoryCode,
            string varModuleCategory,
            short varGroupByID,
            bool varIndividualPages,
            DateTime varFromDate,
            DateTime varToDate,
            DateTime varAsOnDate,
            string varModuleDataSetName,
            string varModuleTableName,
            DataSet varModulexmlText
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.MM_Unbilled_Delivery(Session, page, myReportDocument, varCurrencyID, varCurrency, varModuleSelectionTypeId, varModuleSelectionType, varModuleId, varModuleCode, varModule, varModuleGroupID, varModuleGroupCode, varModuleGroup, varModuleCategoryID, varModuleCategoryCode, varModuleCategory, varGroupByID, varIndividualPages, varFromDate, varToDate, varAsOnDate, varModuleDataSetName, varModuleTableName, varModulexmlText);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SupplierWise_OUWise_Purchase
          (
                System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
               short enumSoftwareSubComponent,
               string varSupplierGroupCode,
               string varSupplierGroup,
               int varSupplierGroupID,
               byte varCurrencyID,
               string varCurrency,
               string varSupplierCategoryCode,
               string varSupplierCategory,
               int varSupplierCategoryID,
               byte varSupplierSelectionTypeID,
               byte varOUSelectionTypeID,
               int varSupplierID,
               int varOUID,
               DateTime varFromDate,
               DateTime varToDateTime,
               string varOrgunitcode,
               string varOrgunit,
               string varSelectiontype_OU,
               string varSelectiontype_Supplier,
               bool varIncludeZeroInformation,
               bool varIncludeOneTimeSupplier,
               bool varIncludeRegularSupplier,
               bool varIndividualPages,
               string varSupplierDataSetName,
               string varSupplierTableName,
               DataSet XML_PP_MSuppSearchScanDocumentDetail,
               string varOUDataSetName,
               string varOUTableName,
           DataSet XML_PP_MOUSearchScanDocumentDetail
       )
        {

            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.SupplierWise_OUWise_Purchase(Session, page, myReportDocument, enumSoftwareSubComponent, varSupplierGroupCode, varSupplierGroup, varSupplierGroupID, varCurrencyID, varCurrency, varSupplierCategoryCode, varSupplierCategory, varSupplierCategoryID,
                varSupplierSelectionTypeID, varOUSelectionTypeID, varSupplierID, varOUID, varFromDate, varToDateTime, varOrgunitcode, varOrgunit, varSelectiontype_OU, varSelectiontype_Supplier, varIncludeZeroInformation, varIncludeOneTimeSupplier, varIncludeRegularSupplier, varIndividualPages,
                varSupplierDataSetName, varSupplierTableName, XML_PP_MSuppSearchScanDocumentDetail, varOUDataSetName, varOUTableName, XML_PP_MOUSearchScanDocumentDetail);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Supplier_Wise_Purchase_Return
         (
             System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
              int varSupplierGroupID,
              int varSupplierCategoryID,
              byte varSelectionTypeID,
              int varSupplierID,
              DateTime varFromDate,
              DateTime varToDateTime,
              bool varIncludeZeroInformation,
              bool varIncludeOneTimeSupplier,
              bool varIncludeRegularSupplier,
              bool varIndividualPages,
              string varSupplierGroupCode,
              string varSupplierGroup,
              string varSupplierCategoryCode,
              string varSupplierCategory,
              string varSelectionType,
              string varSupplierDataSetName,
              string varSupplierTableName,
              DataSet XML_PP_MSearchScanDocumentDetail,
              byte varCurrencyID,
              string varCurrency
        )
        {

            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Supplier_Wise_Purchase_Return(Session, page, myReportDocument, varSupplierGroupID, varSupplierCategoryID, varSelectionTypeID, varSupplierID, varFromDate, varToDateTime, varIncludeZeroInformation, varIncludeOneTimeSupplier, varIncludeRegularSupplier, varIndividualPages, varSupplierGroupCode, varSupplierGroup, varSupplierCategoryCode, varSupplierCategory, varSelectionType, varSupplierDataSetName, varSupplierTableName, XML_PP_MSearchScanDocumentDetail, varCurrencyID, varCurrency);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Reorder_Information
          (
               Page page, ReportDocument myReportDocument,
               short enumSoftwareSubComponent,
               int varItemTypeID,
               int varItemGroupID,
               int varItemCategoryID,
               byte varItemSelectionTypeID,
               byte varOUSelectionTypeID,
               int varItemID,
           int varOUID,
               int varWarehouseID,
               DateTime varAsOnDate,
               string varOrgunitSelection,
               string varItemtypecode,
               string varItemtype,
               string varItemCategoryCode,
               string varItemCategory,
               string varItemGroupCode,
               string varItemGroup,
               string varSelectionType,
               string varItemDataSetName,
               string varItemTableName,
               DataSet XML_PP_MItemSearchScanDocumentDetail,
               string varOUDataSetName,
               string varOUTableName,
               DataSet XML_PP_MOuSearchScanDocumentDetail
           )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Item_Reorder_Information(Session, page, myReportDocument, enumSoftwareSubComponent,
                varItemTypeID, varItemGroupID, varItemCategoryID, varItemSelectionTypeID, varOUSelectionTypeID, varItemID, varOUID, varWarehouseID,
                varAsOnDate, varOrgunitSelection, varItemtypecode, varItemtype, varItemCategoryCode, varItemCategory, varItemGroupCode, varItemGroup,
                varSelectionType, varItemDataSetName, varItemTableName, XML_PP_MItemSearchScanDocumentDetail, varOUDataSetName, varOUTableName, XML_PP_MOuSearchScanDocumentDetail);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_GenerateBarcodeForItem(
            System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
            int varSoftwareSubComponentID,
            int varRefDocSoftwareSubComponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            string varReceivingOU,
            string varGRNo,
            string varFromTransactionNumber,
            string varToTransactionNumber
            )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Show_RPT_PP_GenerateBarcodeForItem(Session, page, myReportDocument,
                varSoftwareSubComponentID,
                varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varReceivingOU, varGRNo, varFromTransactionNumber,
                varToTransactionNumber);


        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_GeneratePackingBarcodeForDirectSaleItem(
           System.Web.SessionState.HttpSessionState Session,
          Page page, ReportDocument myReportDocument,
           int varDirectSaleID,
           int varReferenceID

           )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Show_RPT_PP_GeneratePackingBarcodeForDirectSaleItem(Session, page, myReportDocument,
                varDirectSaleID,
                varReferenceID);


        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Request
    (
       System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID,
        int varOrganizationUnitID,
        int varItemRequestID,
        int varReferenceID,
        DataTable Sql_MyDataTable_ScreenLabelInformation
    )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Item_Request(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationUnitID, varItemRequestID, varReferenceID, Sql_MyDataTable_ScreenLabelInformation);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Generate_Item_Kit
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            int varDirectSaleID,
            int varReferenceID,
            int varCustomerBranchID
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Direct_Sale(Session, page, myReportDocument, (short)varSoftwareSubComponentID,
                varDirectSaleID, varReferenceID, varCustomerBranchID, false, 0, 0);
        }

        //Neha
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Direct_Sale
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            int varDirectSaleID,
            int varReferenceID,
            int varCustomerBranchID,
            bool varForExport,
            int InvoiceTypeID,
            int SituationID
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Direct_Sale(Session, page, myReportDocument, (short)varSoftwareSubComponentID,
                varDirectSaleID, varReferenceID, varCustomerBranchID, varForExport, InvoiceTypeID, SituationID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Direct_Sale_Certificates
        (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            int varDirectSaleID,
            int varReferenceID,
            int varCustomerBranchID,
            bool varForExport,
            int InvoiceTypeID,
            int SituationID
        )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Direct_Sale_Certificates(Session, page, myReportDocument, (short)varSoftwareSubComponentID,
                varDirectSaleID, varReferenceID, varCustomerBranchID, varForExport, InvoiceTypeID, SituationID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Direct_Sale_Invoice
       (
          System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
           int varDirectSaleID,
           int varReferenceID,
           int varCustomerBranchID
       )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Direct_Sale_Invoice(Session, page, myReportDocument, (short)varSoftwareSubComponentID,
                varDirectSaleID, varReferenceID, varCustomerBranchID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Pack_Slip
         (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
             short varSoftwareSubComponentID,
             int varOrganizationUnitID,
             int varPackSlipID,
             byte varReportTypeID,
             int varReferenceID
         )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Pack_Slip(Session, page, myReportDocument, (short)varSoftwareSubComponentID, varOrganizationUnitID, varPackSlipID, varReportTypeID, varReferenceID);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sundry_Payment
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            int varSundryPaymentID,
            int varReferenceID
        )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Sundry_Payment(Session, page, myReportDocument, varOrganizationUnitID, varSundryPaymentID, varReferenceID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Voucher
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            int varSundryPaymentID,
            int varReferenceID,
            int varVoucherTypeID
        )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Voucher(Session, page, myReportDocument, varOrganizationUnitID, varSundryPaymentID, varReferenceID, varVoucherTypeID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Supplier_Adjustment_Voucher
        (
          System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
          int varOrganizationUnitID,
          int varSupplierAdjustmentVoucherID,
          int varReferenceID,
          byte varSituationID
        )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Supplier_Adjustment_Voucher(Session, page, myReportDocument, varOrganizationUnitID, varSupplierAdjustmentVoucherID, varReferenceID, varSituationID);
        }
        //sudhir
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Commission_Statement
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               byte varSalesPersonEmployeeSelectionTypeID,
               byte varReportType,
               bool varIndividualPages,
               int varSalesPersonEmployeeID,
               DateTime varFromDate,
               DateTime varToDate,
               //int varSalesTypeID,
               bool varSummeryinformation,
               //bool varIncludeDirectCommission,
               //bool varIncludeCommissionAsSeniorEmployee,
               bool varIncludeZeroBalanceInformation,
               //string varSaleTypeCode,
               //string varSaleType,
               string varSalesmanCode,
               string varSalesman,
               string varSelectionTypeSalesman,
               string varSalesPersonEmployeeDataSetName,
               string varSalesPersonEmployeeTableName,
               DataSet varSalesPersonEmployeexmlText
             )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Commission_Statement(Session, page, myReportDocument,
             varReportType,
             varSalesPersonEmployeeSelectionTypeID,
             varIndividualPages,
             varSalesPersonEmployeeID,
             varFromDate,
             varToDate,
             varSummeryinformation,
             varIncludeZeroBalanceInformation,
             varSalesmanCode,
             varSalesman,
             varSelectionTypeSalesman,
             varSalesPersonEmployeeDataSetName,
             varSalesPersonEmployeeTableName,
             varSalesPersonEmployeexmlText);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Credit_sales_general
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                    int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                byte varSalesPersonSelectionTypeID,
                byte varCurrencyID,
                string varCurrency,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                string varSelectionType,
                int varSalePersonEmployeeID,
                DateTime varFromDate,
                DateTime varToDate,
                bool varShowOneTimeCustomer,
                bool varShowRegularCustomer,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet varSalesPersonxmlText,
                bool varIndividualPage,
            bool varSaleValueIsInclusiveOfOverHead,
            bool varForCredit
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Credit_sales_general(Session, page, myReportDocument,
                varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel,
                varSalesPersonSelectionTypeID, varCurrencyID, varCurrency, varSalesTypeID, varSalesTypeCode, varSalesType, varSelectionType, varSalePersonEmployeeID, varFromDate, varToDate, varShowOneTimeCustomer, varShowRegularCustomer, varIncludeDirectSale, varIncludeCreditSale, varSalesPersonDataSetName, varSalesPersonTableName, varSalesPersonxmlText, varIndividualPage, varSaleValueIsInclusiveOfOverHead, varForCredit);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Creditsalesanalysis
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varSalesPersonSelectionTypeID,
                int varSalePersonEmployeeID,
            int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                string varSelectionType,
                DateTime varFormerFromDate,
                DateTime varFormerToDate,
                DateTime varRecentFromDate,
                DateTime varRecentToDate,
                bool varIncludeZeroInformation,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet XML_PP_MSearchScanDocumentDetail
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Creditsalesanalysis(Session, page, myReportDocument, varSalesPersonSelectionTypeID, varSalePersonEmployeeID, varSalesTypeID, varSalesTypeCode, varSalesType, varSelectionType, varFormerFromDate, varFormerToDate, varRecentFromDate, varRecentToDate, varIncludeZeroInformation, varSalesPersonDataSetName, varSalesPersonTableName, XML_PP_MSearchScanDocumentDetail);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_Unbilled_Delivery
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           int varSalesOrganizationID,
           string varSalesOrganizationCode,
           string varSalesOrganization,
           int varDistributionChannelID,
           string varDistributionChannelCode,
           string varDistributionChannel,
           int varCurrencyID,
           string varCurrency,
           byte varModuleSelectionTypeId,
           string varModuleSelectionType,
           int varModuleId,
           string varModuleCode,
           string varModule,
           int varModuleGroupID,
           string varModuleGroupCode,
           string varModuleGroup,
           int varModuleCategoryID,
           string varModuleCategoryCode,
           string varModuleCategory,
           short varGroupByID,
           bool varIndividualPages,
           DateTime varFromDate,
           DateTime varToDate,
           DateTime varAsOnDate,
           string varModuleDataSetName,
           string varModuleTableName,
           DataSet varModulexmlText
       )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.SD_Unbilled_Delivery(Session, page, myReportDocument,
                varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel,
                varCurrencyID, varCurrency, varModuleSelectionTypeId, varModuleSelectionType, varModuleId, varModuleCode, varModule, varModuleGroupID, varModuleGroupCode, varModuleGroup, varModuleCategoryID, varModuleCategoryCode, varModuleCategory, varGroupByID, varIndividualPages, varFromDate, varToDate, varAsOnDate, varModuleDataSetName, varModuleTableName, varModulexmlText);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SalesmanWise_Sale_Performance_Graph
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varSalesPersonSelectionTypeID,
                byte varCurrencyID,
                string varCurrency,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                string varSelectionType,
                int varSalePersonEmployeeID,
                DateTime varFromDate,
                DateTime varToDate,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet varSalesPersonxmlText,
                bool varIndividualPage
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Salesmanwise_Sale_Performance_Graph(Session, page, myReportDocument, varSalesPersonSelectionTypeID, varCurrencyID, varCurrency, varSalesTypeID, varSalesTypeCode, varSalesType, varSelectionType, varSalePersonEmployeeID, varFromDate, varToDate, varIncludeDirectSale, varIncludeCreditSale, varSalesPersonDataSetName, varSalesPersonTableName, varSalesPersonxmlText, varIndividualPage);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Salesmanwise_Sale_Performance
         (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           byte varSalesPersonSelectionTypeID,
           string varSalesPersonSelectionType,
           int varSalePersonEmployeeID,
           int varSalesTypeID,
           string varSaleTypeCode,
           string varSaleType,
           byte varCurrencyID,
           string varCurrency,
           bool varIndividualPages,
           int varFromCalendarDetailID,
           string varFromCalenderDetailCode,
           string varFromCalenderDetail,
           int varToCalendarDetailID,
           string varToCalendetDetailCode,
           string varToCalenderDetail,
           DateTime varFromDate,
           DateTime varToDate,
           string varSalesPersonDataSetName,
           string varSalesPersonTableName,
           DataSet varSalesPersonxmlText
          )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Salesmanwise_Sale_Performance(Session, page, myReportDocument, varSalesPersonSelectionTypeID, varSalesPersonSelectionType, varSalePersonEmployeeID, varSalesTypeID, varSaleTypeCode, varSaleType, varCurrencyID, varCurrency, varIndividualPages, varFromCalendarDetailID, varFromCalenderDetailCode, varFromCalenderDetail, varToCalendarDetailID, varToCalendetDetailCode, varToCalenderDetail, varFromDate, varToDate, varSalesPersonDataSetName, varSalesPersonTableName, varSalesPersonxmlText);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SalesmanWise_Sale_Graph
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varSalesPersonSelectionTypeID,
                byte varCurrencyID,
                string varCurrency,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                string varSelectionType,
                int varSalePersonEmployeeID,
                DateTime varFromDate,
                DateTime varToDate,
                bool varShowOneTimeCustomer,
                bool varShowRegularCustomer,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet varSalesPersonxmlText,
                bool varIndividualPage
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Salesmanwise_Sale_Graph(Session, page, myReportDocument, varSalesPersonSelectionTypeID, varCurrencyID, varCurrency, varSalesTypeID, varSalesTypeCode, varSalesType, varSelectionType, varSalePersonEmployeeID, varFromDate, varToDate, varShowOneTimeCustomer, varShowRegularCustomer, varIncludeDirectSale, varIncludeCreditSale, varSalesPersonDataSetName, varSalesPersonTableName, varSalesPersonxmlText, varIndividualPage);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SalesmanWise_Sale_Comparision_Graph
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varSalesPersonSelectionTypeID,
                byte varCurrencyID,
                string varCurrency,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                string varSelectionType,
                int varSalePersonEmployeeID,
                DateTime varFormerFromDate,
                DateTime varFormerToDate,
                DateTime varRecentFromDate,
                DateTime varRecentToDate,
                bool varShowOneTimeCustomer,
                bool varShowRegularCustomer,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet varSalesPersonxmlText,
                bool varIndividualPage
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Salesmanwise_Sale_Comparision_Graph(Session, page, myReportDocument, varSalesPersonSelectionTypeID, varCurrencyID, varCurrency, varSalesTypeID, varSalesTypeCode, varSalesType, varSelectionType, varSalePersonEmployeeID, varFormerFromDate, varFormerToDate, varRecentFromDate, varRecentToDate, varShowOneTimeCustomer, varShowRegularCustomer, varIncludeDirectSale, varIncludeCreditSale, varSalesPersonDataSetName, varSalesPersonTableName, varSalesPersonxmlText, varIndividualPage);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Salesmanwise_Reciept
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                //byte varCustomerselectionID,
                byte varSalesPersonSelectionTypeID,
                int varSalePersonEmployeeID,
                string varSelectionType,
                DateTime varFromDate,
                DateTime varToDate,
                int varSalesTypeID,
                string varSaleTypeCode,
                string varSaleType,
                bool varIndividualPages,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet varxmlText
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Salesmanwise_Reciept(Session, page, myReportDocument, varSalesPersonSelectionTypeID, varSalePersonEmployeeID, varSelectionType, varFromDate, varToDate, varSalesTypeID, varSaleTypeCode, varSaleType, varIndividualPages, varSalesPersonDataSetName, varSalesPersonTableName, varxmlText);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SalesmanWise_Direct_Credit_Sale_Performance_Graph
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varSalesPersonSelectionTypeID,
                byte varCurrencyID,
                string varCurrency,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                string varSelectionType,
                int varSalePersonEmployeeID,
                DateTime varFormerFromDate,
                DateTime varFormerToDate,
                DateTime varRecentFromDate,
                DateTime varRecentToDate,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet varSalesPersonxmlText,
                bool varIndividualPage
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Salesmanwise_Direct_Credit_Sale_Performance_Graph(Session, page, myReportDocument, varSalesPersonSelectionTypeID, varCurrencyID, varCurrency, varSalesTypeID, varSalesTypeCode, varSalesType, varSelectionType, varSalePersonEmployeeID, varFormerFromDate, varFormerToDate, varRecentFromDate, varRecentToDate, varIncludeDirectSale, varIncludeCreditSale, varSalesPersonDataSetName, varSalesPersonTableName, varSalesPersonxmlText, varIndividualPage);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Creditsalesdetail
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                byte varSelectionTypeID,
                int varSalePersonEmployeeID,
                byte varReportTypeID,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                string varSelectionType,
                DateTime varFromDate,
                DateTime varToDateTime,
                byte varCurrencyID,
                string varCurrencyName,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                string varDataSetName,
                string varTableName,
                DataSet XML_PP_MSearchScanDocumentDetail,
                bool varIndividualPages

           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Creditsalesdetail(Session, page, myReportDocument,
                    varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel,
                    varSelectionTypeID, varSalePersonEmployeeID, varReportTypeID, varSalesTypeID,
                    varSalesTypeCode, varSalesType, varSelectionType, varFromDate, varToDateTime, varCurrencyID, varCurrencyName, varIncludeDirectSale, varIncludeCreditSale, varDataSetName, varTableName,
                    XML_PP_MSearchScanDocumentDetail, varIndividualPages);

        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Creditsalesreturndetail
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
            int varSalesOrganizationID,
            string varSalesOrganizationCode,
            string varSalesOrganization,
            int varDistributionChannelID,
            string varDistributionChannelCode,
            string varDistributionChannel,
            byte varSalesPersonSelectionTypeID,
            int varSalePersonEmployeeID,
            int varSalesTypeID,
            byte varCurrencyID,
            string varCurrencyName,
            string varsalestypecode,
            string varsalestype,
            string varSalesPersonSelectionType,
            DateTime varFromDate,
            DateTime varToDateTime,
            bool varIncludeDirectSale,
            bool varIncludeCreditSale,
            bool varIncludeZeroInformation,
            string varSalesPersonDataSetName,
            string varSalesPersonTableName,
            DataSet varSalesPersonxmlText
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Creditsalesreturndetail(Session, page, myReportDocument,
                varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel,
                varSalesPersonSelectionTypeID, varSalePersonEmployeeID, varSalesTypeID, varCurrencyID, varCurrencyName, varsalestypecode, varsalestype, varSalesPersonSelectionType, varFromDate, varToDateTime, varIncludeDirectSale, varIncludeCreditSale, varIncludeZeroInformation, varSalesPersonDataSetName, varSalesPersonTableName, varSalesPersonxmlText);

        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Creditsalesreturngeneral
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                byte varSalesPersonSelectionTypeID,
                int varSalePersonEmployeeID,
            int varSalesTypeID,
                string varSalestypecode,
                string varSalestype,
                string varSelectionType,
                DateTime varFromDate,
                DateTime varToDateTime,
                byte varCurrencyID,
                string varCurrencyName,
                bool varShowOneTimeCustomer,
                bool varShowRegularCustomer,
                bool varIncludeDirectSaleReturn,
                bool varIncludeCreditSaleReturn,
                bool varIncludeZeroInformation,
                bool varIndividualPages,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet varSalesPersonxmlText
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Creditsalesreturngeneral(Session, page, myReportDocument,
                                    varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel,
                                    varSalesPersonSelectionTypeID, varSalePersonEmployeeID, varSalesTypeID,
                                    varSalestypecode, varSalestypecode, varSelectionType, varFromDate, varToDateTime, varCurrencyID, varCurrencyName, varShowOneTimeCustomer, varShowRegularCustomer,
                                    varIncludeDirectSaleReturn, varIncludeCreditSaleReturn, varIncludeZeroInformation, varIndividualPages, varSalesPersonDataSetName, varSalesPersonTableName, varSalesPersonxmlText);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Creditsalessummary
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varSelectionTypeID,
                int varSalePersonEmployeeID,
                string varCurrency,
                byte varReportTypeID,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                string varSelectionType,
                DateTime varFromDate,
                DateTime varToDateTime,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                bool varIncludeZeroInformation,
                bool varSaleValueIsInclusiveOfOverHead,
                string varDataSetName,
                string varTableName,
                DataSet XML_PP_MSearchScanDocumentDetail,
                bool varForCredit
            )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Creditsalessummary(Session, page, myReportDocument, varSelectionTypeID, varCurrency, varSalePersonEmployeeID, varReportTypeID, varSalesTypeID, varSalesTypeCode, varSalesType, varSelectionType, varFromDate, varToDateTime, varIncludeDirectSale, varIncludeCreditSale, varIncludeZeroInformation, varSaleValueIsInclusiveOfOverHead, varDataSetName, varTableName, XML_PP_MSearchScanDocumentDetail, varForCredit);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Complaint_Register
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           int varOrganizationUnitID,
           string varOrganizationUnitCode,
           string varOrganizationUnit,
           int varSalesOrganizationID,
           string varSalesOrganizationCode,
           string varSalesOrganization,
           short varRefDocSoftwareSubComponentID,
           string varRefDocType,
           int varRefDocID,
           int varRefDocReferenceID,
           string varRefDocNo,
           int varItemTypeID,
           string varItemTypeCode,
           string varItemType,
           int varItemID,
           string varItemCode,
           string varItem,
           int varItemGroupID,
           string varItemGroupCode,
           string varItemGroup,
           int varItemCategoryID,
           string varItemCategoryCode,
           string varItemCategory,
           byte varItemSelectionTypeID,
           string varItemSelectionType,
           int varCustomerID,
           string varCustomerCode,
           string varCustomer,
           int varCustomerGroupID,
           string varCustomerGroupCode,
           string varCustomerGroup,
           int varCustomerCategoryID,
           string varCustomerCategoryCode,
           string varCustomerCategory,
           byte varCustomerSelectionTypeID,
           string varCustomerSelectionType,
           byte varStatusID,
           string varStatus,
           int varSalesmanEmployeeID,
           string varSalesmanEmployeeCode,
           string varSalesmanEmployee,
           byte varCriticalityID,
           string varCriticality,
           byte varGroupByID,
           string varGroupBy,
           bool varIndividualPages,
           DateTime varFromDate,
           DateTime varToDate,
           string varCustomerDataSetName,
           string varCustomerTableName,
           DataSet varCustomerxmlText,
           string varItemDataSetName,
           string varItemTableName,
           DataSet varItemxmlText
       )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Customer_Complaint_Register(Session, page, myReportDocument, varOrganizationUnitID, varOrganizationUnitCode, varOrganizationUnit, varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varRefDocSoftwareSubComponentID, varRefDocType, varRefDocID, varRefDocReferenceID, varRefDocNo, varItemTypeID, varItemTypeCode, varItemType, varItemID, varItemCode, varItem, varItemGroupID, varItemGroupCode, varItemGroup, varItemCategoryID, varItemCategoryCode, varItemCategory, varItemSelectionTypeID, varItemSelectionType, varCustomerID, varCustomerCode, varCustomer, varCustomerGroupID, varCustomerGroupCode, varCustomerGroup, varCustomerCategoryID, varCustomerCategoryCode, varCustomerCategory, varCustomerSelectionTypeID, varCustomerSelectionType, varStatusID, varStatus, varSalesmanEmployeeID, varSalesmanEmployeeCode, varSalesmanEmployee, varCriticalityID, varCriticality, varGroupByID, varGroupBy, varIndividualPages, varFromDate, varToDate, varCustomerDataSetName, varCustomerTableName, varCustomerxmlText, varItemDataSetName, varItemTableName, varItemxmlText);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Credit_Status
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varModuleSoftwaresubcomponentID,
            int varCustomerGroupID,
            int varCustomerCategoryID,
            int varParentSalesTerritoryID,
            string varParentSalesTerritoryCode,
            string varParentSalesTerritory,
            string varsalescode,
            string varsales,
            string varCustomerCategoryCode,
            string varCustomerGroup,
            string varCustomerGroupCode,
            string varCustomerCategory,
            string varSelectionType,
            byte varModuleSelectionTypeID,
            int varModuleID,
            byte varCurrencyID,
            string varCurrency,
            DateTime varFromDate,
            DateTime varToDateTime,
            bool varIndividualPages,
            string varModuleDataSetName,
            string varModuleTableName,
            DataSet varModulexmlText,
            bool varIncludeZeroInformation,
            bool varCombineReferenceDocumentWithSalesInvoice
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Customer_Credit_Status(Session, page, myReportDocument, varModuleSoftwaresubcomponentID, varCustomerGroupID,
                    varCustomerCategoryID, varParentSalesTerritoryID, varParentSalesTerritoryCode, varParentSalesTerritory, varsalescode, varsales, varCustomerCategoryCode, varCustomerGroup, varCustomerGroupCode, varCustomerCategory, varSelectionType,
                    varModuleSelectionTypeID, varModuleID, varCurrencyID, varCurrency, varFromDate, varToDateTime, varIndividualPages, varModuleDataSetName, varModuleTableName, varModulexmlText, varIncludeZeroInformation, varCombineReferenceDocumentWithSalesInvoice);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Opening_Balance_Document
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           short varRefDocSoftwareSubComponentID,
           string varRefDocSoftwareSubComponent,
           int varCustomerID,
           string varCustomerCode,
           string varCustomer,
           int varCustomerGroupID,
           string varCustomerGroupCode,
           string varCustomerGroup,
           int varCustomerCategoryID,
           string varCustomerCategoryCode,
           string varCustomerCategory,
           byte varCustomerSelectionTypeID,
           string varCustomerSelectionType,
           int varCompanyID,
           string varCompanyCode,
           string varCompany,
           int varSalesPersonEmployeeID,
           string varSalesPersonEmployeeCode,
           string varSalesPersonEmployee,
           byte varCurrencyID,
           string varCurrency,
           bool varIndividualPages,
           string varCustomerDataSetName,
           string varCustomerTableName,
           DataSet varCustomerxmlText
       )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Customer_Opening_Balance_Document(Session, page, myReportDocument, varRefDocSoftwareSubComponentID, varRefDocSoftwareSubComponent, varCustomerID, varCustomerCode,
                    varCustomer, varCustomerGroupID, varCustomerGroupCode, varCustomerGroup, varCustomerCategoryID, varCustomerCategoryCode, varCustomerCategory, varCustomerSelectionTypeID,
                    varCustomerSelectionType, varCompanyID, varCompanyCode, varCompany, varSalesPersonEmployeeID, varSalesPersonEmployeeCode, varSalesPersonEmployee,
                    varCurrencyID, varCurrency, varIndividualPages, varCustomerDataSetName, varCustomerTableName, varCustomerxmlText);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Reciept
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               byte varCustomerSelectionTypeID,
               byte varCurrencyID,
               string varCurrency,
               bool varHideCustomerAdvanceInfo,
               bool varIndividualPages,
               string varsalesmanselectiontype,
               string varcustomerselectiontype,
               int varCustomerID,
               DateTime varFromDate,
               DateTime varToDate,
               int varSalesTypeID,
               int varCustomerGroupID,
               string varcustomergroupcode,
               string varcustomergroup,
               int varCustomerCategoryID,
               string varcustomercategorycode,
               string varcustomercategory,
               string varCustomerDataSetName,
               string varCustomerTableName,
               DataSet varCustomerxmlText
             )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Customer_Reciept(Session, page, myReportDocument, varCustomerSelectionTypeID, varCurrencyID, varCurrency, varHideCustomerAdvanceInfo, varIndividualPages, varsalesmanselectiontype, varcustomerselectiontype, varCustomerID, varFromDate, varToDate, varSalesTypeID, varCustomerGroupID, varcustomergroupcode, varcustomergroup, varCustomerCategoryID, varcustomercategorycode, varcustomercategory, varCustomerDataSetName, varCustomerTableName, varCustomerxmlText);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Salesreturn
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                byte varCustomerSelectionTypeID,
                int varCustomerID,
                byte varCurrencyID,
                string varCurrency,
                DateTime varFromDate,
                DateTime varToDate,
                int varSalesTypeID,
                int varCustomerGroupID,
                int varCustomerCategoryID,
                string varSelectiontype,
                string varsalescode,
                string varsales,
                string varcustomergroupcode,
                string varcustomergroup,
                string varcustomercategorycode,
                string varcustomercategory,
                bool varIncludeZeroInformation,
                bool varIndividualPages,
                string varCustomerDataSetName,
                string varCustomerTableName,
                DataSet XML_PP_MSearchScanDocumentDetail
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Customer_Salesreturn(Session, page, myReportDocument,
                varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel,
                varCustomerSelectionTypeID, varCustomerID, varCurrencyID, varCurrency, varFromDate, varToDate, varSalesTypeID, varSelectiontype, varsalescode, varsales, varcustomergroupcode, varcustomergroup, varcustomercategorycode, varcustomercategory, varCustomerGroupID, varCustomerCategoryID, varIncludeZeroInformation, varIndividualPages, varCustomerDataSetName, varCustomerTableName, XML_PP_MSearchScanDocumentDetail);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CustomerWise_ItemSale_Summary
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                int varItemTypeID,
                int varItemGroupID,
                int varItemCategoryID,
                byte varItemSelectionTypeID,
                byte varCurrencyID,
                string varCurrency,
                int varCustomerGroupID,
                string varItemtypeCode,
                string varItemtype,
                string varCustomerSelectionType,
                string varsalescode,
                string varsales,
                string varCustomerGroupCode,
                string varCustomerGroup,
                int varCustomerCategoryID,
                string varCustomerCategoryCode,
                string varCustomerCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varItemCategoryCode,
                string varItemCategory,
                string varSelectionType,
                byte varCustomerSelectionTypeID,
                int varItemID,
                int varCustomerID,
                int varSalesTypeID,
                bool varIndividualPages,
                bool varIncludeAdhocItem,
                bool varIncludeRegularItem,
                bool varSaleValueIsInclusiveOfOverHead,
                DateTime varFromDate,
                DateTime varToDate,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                string varCustomerDataSetName,
                string varCustomerTableName,
                DataSet varCustomerxmlText


           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.CustomerWise_ItemSale_Summary(Session, page, myReportDocument,
                varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel,
                varCustomerSelectionTypeID, varItemSelectionTypeID, varCurrencyID, varCurrency, varCustomerGroupID, varCustomerGroupCode, varCustomerGroup,
            varCustomerCategoryID, varCustomerCategoryCode, varCustomerCategory, varItemTypeID, varItemGroupID, varItemtypeCode,
            varItemtype, varCustomerSelectionType, varsalescode, varsales, varItemGroupCode, varItemGroup, varItemCategoryID,
            varItemCategoryCode, varItemCategory, varSelectionType, varCustomerID, varItemID, varFromDate, varToDate, varSalesTypeID,
            varIncludeAdhocItem, varIncludeRegularItem, varIndividualPages, varSaleValueIsInclusiveOfOverHead, varItemDataSetName, varItemTableName, varItemxmlText, varCustomerDataSetName,
            varCustomerTableName, varCustomerxmlText);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CustomerWise_Sale_Comparision_Graph
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varCustomerSelectionTypeID,
                int varCustomerID,
                byte varCurrencyID,
                string varCurrency,
                DateTime varFormerFromDate,
                DateTime varFormerToDate,
                DateTime varRecentFromDate,
                DateTime varRecentToDate,
                int varSalesTypeID,
                int varCustomerGroupID,
                int varCustomerCategoryID,
                string varSelectiontype,
                string varsalescode,
                string varsales,
                string varcustomergroupcode,
                string varcustomergroup,
                string varcustomercategorycode,
                string varcustomercategory,
                bool varIncludeZeroInformation,
                bool varIndividualPages,
                string varCustomerDataSetName,
                string varCustomerTableName,
                DataSet XML_PP_MSearchScanDocumentDetail
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.CustomerWise_Sale_Comparision_Graph(Session, page, myReportDocument, varCustomerSelectionTypeID, varCustomerID, varCurrencyID, varCurrency, varFormerFromDate, varFormerToDate, varRecentFromDate, varRecentToDate, varSalesTypeID, varSelectiontype, varsalescode, varsales, varcustomergroupcode, varcustomergroup, varcustomercategorycode, varcustomercategory, varCustomerGroupID, varCustomerCategoryID, varIncludeZeroInformation, varIndividualPages, varCustomerDataSetName, varCustomerTableName, XML_PP_MSearchScanDocumentDetail);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CustomerWise_Sale_Graph
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varCustomerSelectionTypeID,
                int varCustomerID,
                byte varCurrencyID,
                string varCurrency,
                DateTime varFromDate,
                DateTime varToDate,
                int varSalesTypeID,
                int varCustomerGroupID,
                int varCustomerCategoryID,
                string varSelectiontype,
                string varsalescode,
                string varsales,
                string varcustomergroupcode,
                string varcustomergroup,
                string varcustomercategorycode,
                string varcustomercategory,
                bool varIncludeZeroInformation,
                bool varIndividualPages,
                string varCustomerDataSetName,
                string varCustomerTableName,
                DataSet XML_PP_MSearchScanDocumentDetail
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.CustomerWise_Sale_Graph(Session, page, myReportDocument, varCustomerSelectionTypeID, varCustomerID, varCurrencyID, varCurrency, varFromDate, varToDate, varSalesTypeID, varSelectiontype, varsalescode, varsales, varcustomergroupcode, varcustomergroup, varcustomercategorycode, varcustomercategory, varCustomerGroupID, varCustomerCategoryID, varIncludeZeroInformation, varIndividualPages, varCustomerDataSetName, varCustomerTableName, XML_PP_MSearchScanDocumentDetail);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Direct_Sales_Analysis
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varSelectionTypeID,
                int varSalePersonEmployeeID,
                byte varReportTypeID,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                string varSelectionType,
                DateTime varFormerFromDate,
                DateTime varFormerToDateTime,
                DateTime varRecentFromDate,
                DateTime varRecentToDateTime,
                bool varIncludeZeroInformation,
                bool varSaleValueIsInclusiveOfOverHead,
                string varDataSetName,
                string varTableName,
                DataSet XML_PP_MSearchScanDocumentDetail

           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Direct_Sales_Analysis(Session, page, myReportDocument, varSelectionTypeID, varSalePersonEmployeeID,
                varReportTypeID, varSalesTypeID, varSalesTypeCode, varSalesType, varSelectionType, varFormerFromDate, varFormerToDateTime, varRecentFromDate,
                varRecentToDateTime, varIncludeZeroInformation, varSaleValueIsInclusiveOfOverHead, varDataSetName, varTableName, XML_PP_MSearchScanDocumentDetail);

        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Sales
            (
                System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                byte varCustomerSelectionTypeID,
                byte varCurrencyID,
                int varCustomerID,
                DateTime varFromDate,
                DateTime varToDate,
                int varSalesTypeID,
                int varCustomerGroupID,
                int varCustomerCategoryID,
                string varCurrency,
                string varcustomergroupcode,
                string varcustomergroup,
                string varcustomercategorycode,
                string varcustomercategory,
                string varSelectiontype,
                string varsalescode,
                string varsales,
                bool varIndividualPages,
                string varCustomerDataSetName,
                string varCustomerTableName,
                DataSet XML_PP_MSearchScanDocumentDetail
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Customer_Sales(Session, page, myReportDocument,
                varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel,
                varCustomerSelectionTypeID, varCurrencyID, varCustomerID, varFromDate, varToDate, varSalesTypeID, varCustomerGroupID, varCustomerCategoryID, varCurrency, varcustomergroupcode, varcustomergroup, varcustomercategorycode, varcustomercategory, varSelectiontype, varsalescode, varsales, varIndividualPages, varCustomerDataSetName, varCustomerTableName, XML_PP_MSearchScanDocumentDetail);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SalesmanWise_Customer_Statement
            (
                System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              byte varCustomerSelectionTypeID,
              int varCustomerID,
              DateTime varFromDate,
              DateTime varToDate,
              int varSalesTypeID,
              int varSalesPersonEmployeeID,
              string varSalesmanCode,
              string varSalesman,
              int varCustomerGroupID,
              int varCustomerCategoryID,
              bool varIncludeZeroBalanceInformation,
              string varCustomerDataSetName,
              string varCustomerTableName,
              DataSet XML_PP_MSearchScanDocumentDetail,
              short varSoftwareSubComponentID,
              int varModuleID
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.SalesmanWise_Customer_Statement(Session, page, myReportDocument, varCustomerSelectionTypeID, varCustomerID, varFromDate, varToDate, varSalesTypeID, varSalesPersonEmployeeID, varSalesmanCode, varSalesman, varCustomerGroupID, varCustomerCategoryID, varIncludeZeroBalanceInformation, varCustomerDataSetName, varCustomerTableName, XML_PP_MSearchScanDocumentDetail, varSoftwareSubComponentID, varModuleID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sales_Penalty_Information_Summary
           (

               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               byte varSalesPersonSelectionTypeID,
               string varSelectionType,
               int varSalePersonEmployeeID,
               int varSalesOrganizationID,
               string varSalesOrganizationCode,
               string varSalesOrganization,
               int varDistributionChannelID,
               string varDistributionChannelCode,
               string varDistributionChannel,
               byte varPenaltyTypeID,
               string varPenaltyType,
               int varSalesTypeID,
               string varSalesTypeCode,
               string varSalesType,
               byte varCurrencyID,
               string varCurrencyName,
               decimal varPenaltyAmountFrom,
               decimal varPenaltyAmountTo,
               DateTime varFromDate,
               DateTime varToDate,
               string varSSCDatasetName,
               string varSSCTableName,
               DataSet varSSCxmlDataSet,
               string varSalesPersonDataSetName,
               string varSalesPersonTableName,
               DataSet XML_PP_MSearchScanDocumentDetail,
               bool varAll
          )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();

            return BL_Reports.Reports.ClsSD_Reports.Sales_Penalty_information_Summary(Session, page, myReportDocument, varSalesPersonSelectionTypeID, varSelectionType, varSalePersonEmployeeID, varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization,
                varDistributionChannelID, varDistributionChannelCode, varDistributionChannel, varPenaltyTypeID, varPenaltyType, varSalesTypeID, varSalesTypeCode, varSalesType, varCurrencyID, varCurrencyName, varPenaltyAmountFrom, varPenaltyAmountTo, varFromDate, varToDate,
                varSSCDatasetName, varSSCTableName, varSSCxmlDataSet,
                varSalesPersonDataSetName, varSalesPersonTableName, XML_PP_MSearchScanDocumentDetail, varAll);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sales_Penalty_Information_Detail
           (

               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               byte varSalesPersonSelectionTypeID,
               string varSelectionType,
               int varSalePersonEmployeeID,
               int varSalesOrganizationID,
               string varSalesOrganizationCode,
               string varSalesOrganization,
               int varDistributionChannelID,
               string varDistributionChannelCode,
               string varDistributionChannel,
               byte varPenaltyTypeID,
               string varPenaltyType,
               int varSalesTypeID,
               string varSalesTypeCode,
               string varSalesType,
               byte varCurrencyID,
               string varCurrencyName,
               decimal varPenaltyAmountFrom,
               decimal varPenaltyAmountTo,
               DateTime varFromDate,
               DateTime varToDate,
               string varSSCDatasetName,
               string varSSCTableName,
               DataSet varSSCxmlDataSet,
               string varSalesPersonDataSetName,
               string varSalesPersonTableName,
               DataSet XML_PP_MSearchScanDocumentDetail,
               bool varAll
          )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();

            return BL_Reports.Reports.ClsSD_Reports.Sales_Penalty_information_Detail(Session, page, myReportDocument, varSalesPersonSelectionTypeID, varSelectionType, varSalePersonEmployeeID, varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization,
                varDistributionChannelID, varDistributionChannelCode, varDistributionChannel, varPenaltyTypeID, varPenaltyType, varSalesTypeID, varSalesTypeCode, varSalesType, varCurrencyID, varCurrencyName, varPenaltyAmountFrom, varPenaltyAmountTo, varFromDate, varToDate,
                varSSCDatasetName, varSSCTableName, varSSCxmlDataSet,
                varSalesPersonDataSetName, varSalesPersonTableName, XML_PP_MSearchScanDocumentDetail, varAll);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sale_Territory_Wise_Sale_Graph
         (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             byte varSaleTerritorySelectionTypeID,
             byte varCurrencyID,
             int varParentSaleTerritoryID,
             int varSaleTerritoryID,
             DateTime varFromDate,
             DateTime varToDate,
             int varSalesTypeID,
             string varCurrency,
             string varSelectiontype,
             string varParentSalescode,
             string varParentSales,
             string varsalescode,
             string varsales,
             bool varIncludeZeroSaleInformation,
             string varSaleTerritoryDataSetName,
             string varSaleTerritoryTableName,
             DataSet var_XML_SaleTerritory

          )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Sale_Territory_Wise_Sale_Graph(Session, page, myReportDocument, varSaleTerritorySelectionTypeID, varCurrencyID, varParentSaleTerritoryID, varSaleTerritoryID, varFromDate, varToDate, varSalesTypeID, varCurrency, varSelectiontype, varParentSalescode, varParentSales, varsalescode, varsales, varIncludeZeroSaleInformation, varSaleTerritoryDataSetName, varSaleTerritoryTableName, var_XML_SaleTerritory);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sale_Territory_Wise_Sale_Comparision_Graph
         (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             byte varSaleTerritorySelectionTypeID,
             byte varCurrencyID,
             int varParentSaleTerritoryID,
             int varSaleTerritoryID,
             DateTime varFormerFromDate,
             DateTime varFormerToDate,
             DateTime varRecentFromDate,
             DateTime varRecentToDate,
             int varSalesTypeID,
             string varCurrency,
             string varSelectiontype,
             string varParentSalescode,
             string varParentSales,
             string varsalescode,
             string varsales,
             bool varIncludeCreditSale,
             bool varIncludeDirectSale,
             bool varIncludeZeroSaleInformation,
             string varSaleTerritoryDataSetName,
             string varSaleTerritoryTableName,
             DataSet var_XML_SaleTerritory

          )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Sale_Territory_Wise_Sale_Comparative_Graph(Session, page, myReportDocument, varSaleTerritorySelectionTypeID, varCurrencyID, varParentSaleTerritoryID, varSaleTerritoryID, varFormerFromDate, varFormerToDate, varRecentFromDate, varRecentToDate, varSalesTypeID, varCurrency, varSelectiontype, varParentSalescode, varParentSales, varsalescode, varsales, varIncludeCreditSale, varIncludeDirectSale, varIncludeZeroSaleInformation, varSaleTerritoryDataSetName, varSaleTerritoryTableName, var_XML_SaleTerritory);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Pending_Quotation
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            string varOrganizationUnitCode,
            string varOrganizationUnit,
            int varSalesOrganizationID,
            string varSalesOrganizationCode,
            string varSalesOrganization,
            int varDistributionChannelID,
            string varDistributionChannelCode,
            string varDistributionChannel,
            short varRefDocSoftwareSubComponentID,
            string varRefDocType,
            int varRefDocID,
            int varRefDocReferenceID,
            string varRefDocNo,
            int varCustomerID,
            string varCustomerCode,
            string varCustomer,
            int varCustomerGroupID,
            string varCustomerGroupCode,
            string varCustomerGroup,
            int varCustomerCategoryID,
            string varCustomerCategoryCode,
            string varCustomerCategory,
            byte varCustomerSelectionTypeID,
            string varCustomerSelectionType,
            int varPayTermID,
            string varPayTermCode,
            string varPayTerm,
            byte varCurrencyID,
            string varCurrency,
            byte varGroupByID,
            string varGroupBy,
            DateTime varFromDate,
            DateTime varToDate,
            string varCustomerDataSetName,
            string varCustomerTableName,
            DataSet varCustomerxmlText
        )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Pending_Quotation(Session, page, myReportDocument, varOrganizationUnitID,
             varOrganizationUnitCode, varOrganizationUnit, varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID,
             varDistributionChannelCode, varDistributionChannel, varRefDocSoftwareSubComponentID, varRefDocType, varRefDocID, varRefDocReferenceID, varRefDocNo,
             varCustomerID, varCustomerCode, varCustomer, varCustomerGroupID, varCustomerGroupCode, varCustomerGroup, varCustomerCategoryID, varCustomerCategoryCode,
             varCustomerCategory, varCustomerSelectionTypeID, varCustomerSelectionType, varPayTermID, varPayTermCode, varPayTerm, varCurrencyID, varCurrency, varGroupByID, varGroupBy, varFromDate,
             varToDate, varCustomerDataSetName, varCustomerTableName, varCustomerxmlText);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_Sale_Performance_Graph
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varOUSelectionTypeID,
                string varSelectionType,
                int varOrganizationunitID,
                DateTime varFromDate,
                DateTime varToDateTime,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                int varSalesTypeID,
                byte varCurrencyID,
                string varCurrency,
                string varSalesTypeCode,
                string varSalesType,
                string varDataSetName,
                string varTableName,
                DataSet varxmlText,
                bool varIncludeZeroInformation
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.OUwise_Sale_Performance_Graph(Session, page, myReportDocument, varOUSelectionTypeID, varSelectionType,
                                    varOrganizationunitID, varSalesTypeID, varCurrencyID, varCurrency, varSalesTypeCode, varSalesType, varFromDate,
                                    varToDateTime, varIncludeDirectSale, varIncludeCreditSale, varDataSetName, varTableName, varxmlText, varIncludeZeroInformation);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_Sale_Graph
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varOUSelectionTypeID,
                string varSelectionType,
                int varOrganizationunitID,
                DateTime varFromDate,
                DateTime varToDateTime,
                int varSalesTypeID,
                byte varCurrencyID,
                string varCurrency,
                string varSalesTypeCode,
                string varSalesType,
                string varDataSetName,
                string varTableName,
                DataSet varxmlText,
                bool varIncludeZeroInformation
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.OUWise_Sale_Graph(Session, page, myReportDocument, varOUSelectionTypeID, varSelectionType,
                                    varOrganizationunitID, varSalesTypeID, varCurrencyID, varCurrency, varSalesTypeCode, varSalesType, varFromDate,
                                    varToDateTime, varDataSetName, varTableName, varxmlText, varIncludeZeroInformation);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_Sale_Comparision_Graph
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varOUSelectionTypeID,
                string varSelectionType,
                int varOrganizationunitID,
                DateTime varFormerFromDate,
                DateTime varFormerToDateTime,
                DateTime varRecentFromDate,
                DateTime varRecentToDateTime,
                int varSalesTypeID,
                byte varCurrencyID,
                string varCurrency,
                string varSalesTypeCode,
                string varSalesType,
                string varDataSetName,
                string varTableName,
                DataSet varxmlText
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.OUWise_Sale_Comparision_Graph(Session, page, myReportDocument, varOUSelectionTypeID, varSelectionType,
                                    varOrganizationunitID, varSalesTypeID, varCurrencyID, varCurrency, varSalesTypeCode, varSalesType, varFormerFromDate,
                                    varFormerToDateTime, varRecentFromDate, varRecentToDateTime, varDataSetName, varTableName, varxmlText);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_Direct_Sales_general
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                 byte varOUSelectionTypeID,
                int varOrganizationUnitID,
                DateTime varFromDate,
                DateTime varToDate,
                int varSalesTypeID,
                byte varCurrencyID,
                string varCurrency,
                string varsalescode,
                 string varsales,
                 string varSelectionType,
                bool varSaleValueIsInclusiveOfOverHead,
                string varOUDataSetName,
                string varOUTableName,
               DataSet varOUxmlText
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.OUWise_Direct_Sales_general(Session, page, myReportDocument,
                            varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel, varOUSelectionTypeID,
                            varOrganizationUnitID, varFromDate, varToDate, varSalesTypeID, varCurrencyID, varCurrency, varsalescode,
                            varsales, varSelectionType, varSaleValueIsInclusiveOfOverHead, varOUDataSetName, varOUTableName, varOUxmlText);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_Direct_Sales_Analysis
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varOUSelectionTypeID,
                string varSelectionType,
                  string varsalescode,
                 string varsales,
                int varOrganizationUnitID,
                DateTime varFromDate,
                DateTime varToDate,
                int varSalesTypeID,
                bool varSaleValueIsInclusiveOfOverHead,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.OUWise_Direct_Sales_Analysis(Session, page, myReportDocument, varOUSelectionTypeID,
                 varSelectionType,
                 varsalescode,
                 varsales,
                 varOrganizationUnitID,
                 varFromDate,
                 varToDate,
                 varSalesTypeID,
                 varSaleValueIsInclusiveOfOverHead,
                 varOUDataSetName,
                 varOUTableName,
                 varOUxmlText);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_CreditSale_General
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                byte varOUSelectionTypeID,
                string varSelectionType,
                int varOrganizationunitID,
                DateTime varFromDate,
                DateTime varToDateTime,
                int varSalesTypeID,
                byte varCurrencyID,
                string varCurrency,
                string varSalesTypeCode,
                string varSalesType,
                bool varSaleValueIsInclusiveOfOverHead,
                string varDataSetName,
                string varTableName,
                DataSet varxmlText
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.OUWise_CreditSale_General(Session, page, myReportDocument,
                                    varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel,
                                    varOUSelectionTypeID, varSelectionType,
                                    varOrganizationunitID, varSalesTypeID, varCurrencyID, varCurrency, varSalesTypeCode, varSalesType, varFromDate,
                                    varToDateTime, varSaleValueIsInclusiveOfOverHead, varDataSetName, varTableName, varxmlText);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_Credit_Sales_Analysis
           (

               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               byte varSelectionTypeID,
               int varOUID,
               string varSelectionType,
               byte varReportTypeID,
               DateTime varFromDate,
               DateTime varToDateTime,
               int varSalesTypeID,
               string varSalesTypeCode,
               string varSalesType,
               bool varSaleValueIsInclusiveOfOverHead,
               string varOUDataSetName,
               string varOUTableName,
               DataSet varOUxmlText
          )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.OUWise_Credit_Sales_Analysis(Session, page, myReportDocument, varSelectionTypeID, varOUID, varSelectionType, varFromDate, varToDateTime, varSalesTypeID, varSalesTypeCode, varSalesType, varSaleValueIsInclusiveOfOverHead, varOUDataSetName, varOUTableName, varOUxmlText);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_Credit_Direct_Salereturn
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                byte varOUSelectionTypeID,
                string varOUSelectionType,
                int varOrganizationunitID,
                DateTime varFromDate,
                DateTime varToDate,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                bool varIncludeDirectSaleReturn,
                bool varIncludeCreditSaleReturn,
                byte varCurrencyID,
                string varCurrency,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.OUWise_Credit_Direct_SaleReturn(Session, page, myReportDocument,
                varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel,
                varOUSelectionTypeID, varOUSelectionType, varOrganizationunitID,
                                    varFromDate, varToDate, varSalesTypeID, varSalesTypeCode, varSalesType, varIncludeDirectSaleReturn, varIncludeCreditSaleReturn, varCurrencyID,
                                    varCurrency, varOUDataSetName, varOUTableName, varOUxmlText);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_Credit_Direct_Sale_Performance_Comparision_Graph
            (

                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varOUSelectionTypeID,
                string varSelectionType,
                int varOrganizationunitID,
                DateTime varFormerFromDate,
                DateTime varFormerToDateTime,
                DateTime varRecentFromDate,
                DateTime varRecentToDateTime,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                int varSalesTypeID,
                byte varCurrencyID,
                string varCurrency,
                string varSalesTypeCode,
                string varSalesType,
                string varDataSetName,
                string varTableName,
                DataSet varxmlText,
                bool varIncludeZeroInformation
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.OUwise_Direct_Credit_Sale_Performance_Comparision_Graph(Session, page, myReportDocument, varOUSelectionTypeID, varSelectionType,
                                    varOrganizationunitID, varSalesTypeID, varCurrencyID, varCurrency, varSalesTypeCode, varSalesType, varFormerFromDate, varFormerToDateTime, varRecentFromDate, varRecentToDateTime, varIncludeDirectSale, varIncludeCreditSale, varDataSetName, varTableName, varxmlText, varIncludeZeroInformation);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_CustomerStatement
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varCustomerSelectionTypeID,
                int varCustomerID,
                DateTime varFromDate,
                DateTime varToDate,
                int varSalesTypeID,
                int varCustomerGroupID,
                int varCustomerCategoryID,
                bool varIncludeZeroBalanceInformation,
                string varCustomerDataSetName,
                string varCustomerTableName,
                DataSet XML_PP_MSearchScanDocumentDetail,
                short varSoftwareSubComponentID,
                int varModuleID,
            bool varCombineReferenceDocumentWithSalesInvoice
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.MM_CustomerStatement(Session, page, myReportDocument, varCustomerSelectionTypeID, varCustomerID, varFromDate, varToDate, varSalesTypeID, varCustomerGroupID, varCustomerCategoryID, varIncludeZeroBalanceInformation, varCustomerDataSetName, varCustomerTableName, XML_PP_MSearchScanDocumentDetail, varSoftwareSubComponentID, varModuleID, varCombineReferenceDocumentWithSalesInvoice);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ItemWise_Sale_Summary
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               int varSalesOrganizationID,
               string varSalesOrganizationCode,
               string varSalesOrganization,
               int varDistributionChannelID,
               string varDistributionChannelCode,
               string varDistributionChannel,
               int varModuleTypeID,
               int varModuleGroupID,
               int varModuleCategoryID,
               short varModuleSoftwareSubComponentID,
               byte varModuleSelectionTypeID,
               string varModuleSelectionType,
               string varModuleCategoryCode,
               string varModuleCategory,
               string varModuleGroupCode,
               string varModuleGroup,
               string varModuleTypeCode,
               string varModuleType,
               int varModuleID,
               int varItemID,
               byte varItemSelectionTypeID,
               string varItemSelectionType,
               int varItemTypeID,
               string varItemTypeCode,
               string varItemType,
               int varItemGroupID,
               string varItemGroupCode,
               string varItemGroup,
               int varItemCategoryID,
               string varItemCategoryCode,
               string varItemCategory,
               DateTime varFromDate,
               DateTime varToDateTime,
               bool varShowAdhocItem,
               bool varShowRegularItem,
               bool varIncludeZeroInformation,
               bool varIndividualPages,
               bool varSaleValueIsInclusiveOfOverHead,
               string varModuleDataSetName,
               string varModuleTableName,
               DataSet XML_ModuleDetail,
               string varItemDataSetName,
               string varItemTableName,
               DataSet XML_ItemDetail
            )
        {
            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.ItemWise_Sale_Summary(Session, page, myReportDocument,
                varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel,
                varModuleTypeID, varModuleGroupID, varModuleCategoryID, varModuleSoftwareSubComponentID, varModuleSelectionTypeID, varModuleSelectionType, varModuleCategoryCode, varModuleCategory, varModuleGroupCode, varModuleGroup, varModuleTypeCode, varModuleType, varModuleID, varItemID, varItemSelectionTypeID, varItemSelectionType, varItemTypeID, varItemTypeCode, varItemType, varItemGroupID, varItemGroupCode, varItemGroup, varItemCategoryID, varItemCategoryCode, varItemCategory, varFromDate, varToDateTime, varShowAdhocItem, varShowRegularItem, varIncludeZeroInformation, varIndividualPages, varSaleValueIsInclusiveOfOverHead, varModuleDataSetName, varModuleTableName, XML_ModuleDetail, varItemDataSetName, varItemTableName, XML_ItemDetail);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ItemWise_Sale_Information
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           int varSalesOrganizationID,
           string varSalesOrganizationCode,
           string varSalesOrganization,
           int varDistributionChannelID,
           string varDistributionChannelCode,
           string varDistributionChannel,
           int varSaleTypeID,
           string varSaleTypeCode,
           string varSaleType,
           int varItemTypeID,
            int varItemGroupID,
            int varItemCategoryID,
            byte varItemSelectionTypeID,
            string varItemCategoryCode,
            string varItemCategory,
            string varItemGroupCode,
            string varItemGroup,
            string varSelectionType,
           string varItemTypeCode,
           string varItemType,
            int varItemID,
            DateTime varFromDate,
            DateTime varToDateTime,
            bool varShowAdhocItem,
            bool varShowRegularItem,
            bool varIncludeZeroInformation,
            bool varSaleValueIsInclusiveOfOverHead,
           string varItemDataSetName,
            string varItemTableName,
            DataSet XML_PP_MSearchScanDocumentDetail
       )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.ItemWise_Sale_Information(Session, page, myReportDocument,
                varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel,
                varItemTypeID, varSaleTypeCode, varSaleType, varItemTypeID, varItemGroupID, varItemCategoryID, varItemSelectionTypeID, varItemCategoryCode, varItemCategory, varItemGroupCode, varItemGroup, varSelectionType, varItemTypeCode, varItemType, varItemID, varFromDate, varToDateTime, varShowAdhocItem, varShowRegularItem, varIncludeZeroInformation, varSaleValueIsInclusiveOfOverHead, varItemDataSetName, varItemTableName, XML_PP_MSearchScanDocumentDetail);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ItemWise_Sale_Graph
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           int varSaleTypeID,
           string varSaleTypeCode,
           string varSaleType,
           int varItemTypeID,
            int varItemGroupID,
            int varItemCategoryID,
            byte varItemSelectionTypeID,
            string varItemCategoryCode,
            string varItemCategory,
            string varItemGroupCode,
            string varItemGroup,
            string varSelectionType,
           string varItemTypeCode,
           string varItemType,
            int varItemID,
            DateTime varFromDate,
            DateTime varToDateTime,
            bool varShowAdhocItem,
            bool varShowRegularItem,
            bool varIncludeZeroInformation,
               bool varSaleValueIsInclusiveOfOverHead,
            string varItemDataSetName,
            string varItemTableName,
            DataSet XML_PP_MSearchScanDocumentDetail
       )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.ItemWise_Sale_Graph(Session, page, myReportDocument, varItemTypeID, varSaleTypeCode, varSaleType, varItemTypeID, varItemGroupID, varItemCategoryID, varItemSelectionTypeID, varItemCategoryCode, varItemCategory, varItemGroupCode, varItemGroup, varSelectionType, varItemTypeCode, varItemType, varItemID, varFromDate, varToDateTime, varShowAdhocItem, varShowRegularItem, varIncludeZeroInformation, varSaleValueIsInclusiveOfOverHead, varItemDataSetName, varItemTableName, XML_PP_MSearchScanDocumentDetail);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ItemWise_Sale_Comparision_Graph
        (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           int varSaleTypeID,
           string varSaleTypeCode,
           string varSaleType,
           int varItemTypeID,
            int varItemGroupID,
            int varItemCategoryID,
            byte varItemSelectionTypeID,
            string varItemCategoryCode,
            string varItemCategory,
            string varItemGroupCode,
            string varItemGroup,
            string varSelectionType,
           string varItemTypeCode,
           string varItemType,
            int varItemID,
            DateTime varFormerFromDate,
            DateTime varFormerToDateTime,
           DateTime varRecentFromDate,
            DateTime varRecentToDateTime,
            bool varShowAdhocItem,
            bool varShowRegularItem,
            bool varIncludeZeroInformation,
            bool varSaleValueIsInclusiveOfOverHead,
            string varItemDataSetName,
            string varItemTableName,
            DataSet XML_PP_MSearchScanDocumentDetail
       )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.ItemWise_Sale_Comparision_Graph(Session, page, myReportDocument, varItemTypeID, varSaleTypeCode, varSaleType, varItemTypeID, varItemGroupID, varItemCategoryID, varItemSelectionTypeID, varItemCategoryCode, varItemCategory, varItemGroupCode, varItemGroup, varSelectionType, varItemTypeCode, varItemType, varItemID, varFormerFromDate, varFormerToDateTime, varRecentFromDate, varRecentToDateTime, varShowAdhocItem, varShowRegularItem, varIncludeZeroInformation, varSaleValueIsInclusiveOfOverHead, varItemDataSetName, varItemTableName, XML_PP_MSearchScanDocumentDetail);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Wise_Movement_Comparison
     (
         System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
             int varItemTypeID,
             string varItemTypeCode,
             string varItemType,
             int varItemGroupID,
             string varItemGroupCode,
             string varItemGroup,
             int varItemCategoryID,
             string varItemCategoryCode,
             string varItemCategory,
             byte varItemSelectionTypeID,
             string varSelectionType,
             int varItemID,
             DateTime varFormerFromDate,
             DateTime varFormerToDateTime,
             DateTime varRecentFromDate,
             DateTime varRecentToDateTime,
             bool varShowAdhocItem,
             bool varShowRegularItem,
             string varItemDataSetName,
             string varItemTableName,
             DataSet varItemxmlText,
             bool varIncludeInbuiltUnits
    )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.ItemWise_Movement_Comparison(Session, page, myReportDocument, varItemTypeID, varItemTypeCode, varItemType, varItemGroupID,
                            varItemGroupCode, varItemGroup, varItemCategoryID, varItemCategoryCode, varItemCategory, varItemSelectionTypeID, varSelectionType, varItemID,
                            varFormerFromDate, varFormerToDateTime, varRecentFromDate, varRecentToDateTime, varShowAdhocItem, varShowRegularItem, varItemDataSetName, varItemTableName, varItemxmlText, varIncludeInbuiltUnits);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_WiseSale_Summary
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varCustomerSelectionTypeID,
                int varCustomerID,
                string varCurrency,
                byte varCurrencyID,
                DateTime varFromDate,
                DateTime varToDate,
                int varSalesTypeID,
                int varCustomerGroupID,
                int varCustomerCategoryID,
                string varsalescode,
                string varsales,
                string varCustomerGroupCode,
                string varCustomerGroup,
                string varCustomerCategoryCode,
                string varCustomerCategory,
                string varSelectionType,
                string varCustomerDataSetName,
                string varCustomerTableName,
                DataSet varCustomerxmlText
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Customer_WiseSale_Summary(Session, page, myReportDocument, varCustomerSelectionTypeID, varCustomerID, varCurrency, varCurrencyID, varFromDate, varToDate, varSalesTypeID, varCustomerGroupID, varCustomerCategoryID, varsalescode, varsales, varCustomerGroupCode, varCustomerGroup, varCustomerCategoryCode, varCustomerCategory, varSelectionType, varCustomerDataSetName, varCustomerTableName, varCustomerxmlText);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Directsalesdetail
            (

            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varSalesOrganizationID,
            string varSalesOrganizationCode,
            string varSalesOrganization,
            int varDistributionChannelID,
            string varDistributionChannelCode,
            string varDistributionChannel,
            byte varSelectionTypeID,
            int varSalePersonEmployeeID,
            byte varCurrencyID,
            string varCurrency,
            byte varReportTypeID,
            int varSalesTypeID,
            string varSalesTypeCode,
            string varSalesType,
            string varSelectionType,
            DateTime varFromDate,
            DateTime varToDateTime,
            bool varIncludeDirectSale,
            bool varIncludeCreditSale,
            bool varSaleValueIsInclusiveOfOverHead,
            string varDataSetName,
            string varTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            bool varIndividualPages

           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Directsalesdetail(Session, page, myReportDocument,
                varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel,
                varSelectionTypeID, varSalePersonEmployeeID, varCurrencyID, varCurrency, varReportTypeID, varSalesTypeID, varSalesTypeCode, varSalesType, varSelectionType, varFromDate, varToDateTime, varIncludeDirectSale, varIncludeCreditSale, varSaleValueIsInclusiveOfOverHead, varDataSetName, varTableName, XML_PP_MSearchScanDocumentDetail, varIndividualPages);

        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Directsalesreturndetail
            (

            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varSalesOrganizationID,
            string varSalesOrganizationCode,
            string varSalesOrganization,
            int varDistributionChannelID,
            string varDistributionChannelCode,
            string varDistributionChannel,
            byte varSalesPersonSelectionTypeID,
            int varSalePersonEmployeeID,
            int varSalesTypeID,
            byte varCurrencyID,
            string varCurrencyName,
            string varsalestypecode,
            string varsalestype,
            string varSalesPersonSelectionType,
            DateTime varFromDate,
            DateTime varToDateTime,
            bool varIncludeDirectSale,
            bool varIncludeCreditSale,
            bool varIncludeZeroInformation,
            string varSalesPersonDataSetName,
            string varSalesPersonTableName,
            DataSet varSalesPersonxmlText
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Directsalesreturndetail(Session, page, myReportDocument,
                                    varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel,
                                    varSalesPersonSelectionTypeID, varSalePersonEmployeeID, varSalesTypeID,
                                    varCurrencyID, varCurrencyName, varsalestypecode, varsalestype, varSalesPersonSelectionType, varFromDate, varToDateTime, varIncludeDirectSale,
                                    varIncludeCreditSale, varIncludeZeroInformation, varSalesPersonDataSetName, varSalesPersonTableName, varSalesPersonxmlText);

        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Directsalesreturngeneral
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                byte varSalesPersonSelectionTypeID,
                string varCurrency,
                byte varCurrencyID,
                int varSalesTypeID,
                int varSalePersonEmployeeID,
                string varSelectionType,
                string varSalesTypeCode,
                string varSalesType,
                DateTime varFromDate,
                DateTime varToDateTime,
                bool varShowOneTimeCustomer,
                bool varShowRegularCustomer,
                bool varIncludeDirectSaleReturn,
                bool varIncludeCreditSaleReturn,
                bool varIncludeZeroInformation,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet XML_PP_MSearchScanDocumentDetail
           )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Directsalesreturngeneral(Session, page, myReportDocument,
                varSalesOrganizationID, varSalesOrganizationCode, varSalesOrganization, varDistributionChannelID, varDistributionChannelCode, varDistributionChannel,
                varSalesPersonSelectionTypeID, varCurrency, varCurrencyID, varSalePersonEmployeeID, varSalesTypeID, varSelectionType, varSalesTypeCode, varSalesType, varFromDate, varToDateTime, varShowOneTimeCustomer, varShowRegularCustomer, varIncludeDirectSaleReturn, varIncludeCreditSaleReturn, varIncludeZeroInformation, varSalesPersonDataSetName, varSalesPersonTableName, XML_PP_MSearchScanDocumentDetail);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Movement
      (
          System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
             int varItemTypeID,
              string varItemTypeCode,
              string varItemType,
              int varItemGroupID,
              string varItemGroupCode,
              string varItemGroup,
              int varItemCategoryID,
              string varItemCategoryCode,
              string varItemCategory,
              byte varItemSelectionTypeID,
              string varSelectionType,
              int varItemID,
              DateTime varFromDate,
              DateTime varToDateTime,
              bool varShowAdhocItem,
              bool varShowRegularItem,
              string varItemDataSetName,
              string varItemTableName,
              DataSet varItemxmlText,
              bool varIncludeInbuiltUnits
     )
        {

            BL_Reports.Reports.Initialize_ClsSD_Reports();
            return BL_Reports.Reports.ClsSD_Reports.Item_Movement(Session, page, myReportDocument, varItemTypeID, varItemTypeCode, varItemType, varItemGroupID, varItemGroupCode, varItemGroup, varItemCategoryID, varItemCategoryCode, varItemCategory, varItemSelectionTypeID, varSelectionType, varItemID, varFromDate, varToDateTime, varShowAdhocItem, varShowRegularItem, varItemDataSetName, varItemTableName, varItemxmlText, varIncludeInbuiltUnits);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Yearly_summary_activity
    (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            byte varNatureOfBussinessID,
              string varNatureOfBusiness,
              int varChartofaccountID,
              string varChartofaccountCode,
              string varChartofaccount,
              int varCompanyID,
              string varCompanyCode,
              string varCompany,
              int varAccountID,
              string varAccountCode,
              string varAccount,
              byte varCurrencyID,
              string varCurrency,
              bool varIsAccountGroup,
              bool varIsLedgerGroup
   )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Yearly_Summary_activity(Session, page, myReportDocument, varNatureOfBussinessID, varNatureOfBusiness, varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varAccountID, varAccountCode, varAccount, varCurrencyID, varCurrency, varIsAccountGroup, varIsLedgerGroup);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Account_blance_general
(
   System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           byte varNatureOfBussinessID,
           string varNatureOfBusiness,
           int varChartOfAccountID,
           string varChartofaccountCode,
           string varChartofaccount,
           int varCompanyID,
           string varCompanyCode,
           string varCompany,
           bool varIsLedgerGroup,
           bool varIsConsolidated,
           int varParentAccountGroupID,
           int varGeneralLedgerAccountGroupID,
           int varAccountGroupID,
           string varAccountCode,
           string varAccount,
           DateTime varFromDate,
           DateTime varToDate,
           bool varIncludeZeroBalance,
           byte varSelectionTypeID,
           string varSelection,
           string varAccountDataSetName,
           string varAccountTableName,
           DataSet varAccountxmlText

   )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Account_balance_general(Session, page, myReportDocument, varNatureOfBussinessID, varNatureOfBusiness, varChartOfAccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varIsLedgerGroup, varIsConsolidated, varParentAccountGroupID, varGeneralLedgerAccountGroupID, varAccountGroupID, varAccountCode, varAccount, varFromDate, varToDate, varIncludeZeroBalance, varSelectionTypeID, varSelection, varAccountDataSetName, varAccountTableName, varAccountxmlText);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Trial_Balance_Standard
    (
         System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        int varChartOfAccountID,
        int varCompanyID,
        byte varNatureOfBussinessID,
        byte varReportTypeID,
        byte varCurrencyID,
        string varCurrency,
        DateTime varFromDate,
        DateTime varToDate,
        bool varIncludeZeroInformation,
        bool varIndividualPages,
        bool varDisplayInformationInLocalCurrency,
        byte varSelectionlevel,
        byte varSituationID,
        byte varSelectionLevel,
        string varReprotType,
        string varNatureOfBusiness,
        string varChartOfAccountcode,
        string varChartOfAccount,
        string varCompanyCode,
        string varCompany
     )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Trial_blance_standerd(Session, page, myReportDocument, varChartOfAccountID, varCompanyID, varNatureOfBussinessID, varReportTypeID, varCurrencyID, varCurrency, varFromDate, varToDate, varIncludeZeroInformation, varIndividualPages, varDisplayInformationInLocalCurrency, varSelectionlevel, varSituationID, varSelectionLevel, varReprotType, varNatureOfBusiness, varChartOfAccountcode, varChartOfAccount, varCompanyCode, varCompany);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Trial_Balance_Comparative
     (
           System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varChartOfAccountID,
            int varCompanyID,
            byte varNatureOfBussinessID,
            byte varReportTypeID,
            byte varCurrencyID,
            string varCurrency,
            DateTime varFromDate,
            DateTime varToDate,
            bool varIncludeZeroInformation,
            bool varIndividualPages,
            bool varDisplayInformationInLocalCurrency,
            byte varSelectionlevel,
            byte varSituationID,
            byte varSelectionLevel,
            string varReprotType,
            string varNatureOfBusiness,
            string varChartOfAccountcode,
            string varChartOfAccount,
            string varCompanyCode,
            string varCompany
      )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Trial_blance_Comparative(Session, page, myReportDocument, varChartOfAccountID, varCompanyID, varNatureOfBussinessID, varReportTypeID, varCurrencyID, varCurrency, varFromDate, varToDate, varIncludeZeroInformation, varIndividualPages, varDisplayInformationInLocalCurrency, varSelectionlevel, varSituationID, varSelectionLevel, varReprotType, varNatureOfBusiness, varChartOfAccountcode, varChartOfAccount, varCompanyCode, varCompany);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Pending_Advance_Debit_Credit_Note
       (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           short varPartyTypeSoftwaresubcomponentID,
           short varDocumentTypeSoftwaresubcomponentID,
           int varPartyID,
           byte varPartySelectionTypeID,
           DateTime varFromDate,
           DateTime varToDate,
           int varPartyGroupID,
           int varPartyCategoryID,
           string varPartyDataSetName,
           string varPartyTableName,
           DataSet varPartyxmlText,
           string varCustomerSelectionType,
           string varSupplierSelectionType,
           short varSelectedPartytype,
           string varSupplierGroupCode,
           string varSupplierGroup,
           string varSupplierCategoryCode,
           string varSupplierCategory,
           string varCustomerGroupCode,
           string varCustomerGroup,
           string varCustomerCategoryCode,
           string varCustomerCategory,
           string varSelectedvalue
       )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Pending_Advance_Debit_Credit_Note(Session, page, myReportDocument, varPartyTypeSoftwaresubcomponentID, varDocumentTypeSoftwaresubcomponentID, varPartyID,
            varPartySelectionTypeID, varFromDate, varToDate, varPartyGroupID, varPartyCategoryID, varPartyDataSetName,
            varPartyTableName, varPartyxmlText, varCustomerSelectionType, varSupplierSelectionType, varSelectedPartytype,
            varSupplierGroupCode, varSupplierGroup, varSupplierCategoryCode, varSupplierCategory, varCustomerGroupCode, varCustomerGroup, varCustomerCategoryCode, varCustomerCategory, varSelectedvalue);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sales_KPI
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           int varCompanyID,
           string varCompanyCode,
           string varCompany,
           int varCompanyCalendarID,
           int varLevel
       )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Sales_KPI(Session, page, myReportDocument,
               varCompanyID, varCompanyCode, varCompany, varCompanyCalendarID, varLevel);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUStatement
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varOUSelectionTypeID,
                string varOUSelectionType,
                int varOrgUnitID,
                DateTime varFromDate,
                DateTime varToDate,
                bool varSummaryInformation,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText,
                byte varReportTypeID
            )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.OUStatement(Session, page, myReportDocument, varOUSelectionTypeID,
                varOUSelectionType, varOrgUnitID, varFromDate, varToDate, varSummaryInformation, varOUDataSetName, varOUTableName,
                varOUxmlText, varReportTypeID);
            //return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Non_Item_Based_Invoice_Register
           (
               System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             int varPurchaseCategoryID,
             string varPurchaseCategoryCode,
             string varPurchaseCategory,
             int varPurchaseTypeID,
             string varPurchaseTypeCode,
             string varPurchaseType,
             DateTime varFromDate,
             DateTime varToDate
            )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Non_Item_Based_Invoice_Register(Session, page, myReportDocument,
             varPurchaseCategoryID, varPurchaseCategoryCode, varPurchaseCategory, varPurchaseTypeID, varPurchaseTypeCode,
             varPurchaseType, varFromDate, varToDate);
            //return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Ledger_Statement_Detail_Account_Activity
    (
        System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               short varSoftwareSubComponent,
               short varReportTypeID,
               bool varShowPhaseWise,
               bool varIsConsolidated,
               bool varIsLedgerStatement,
               byte varNatureOfBusinessID,
               string varNatureOfBusiness,
               int varChartofaccountID,
               string varChartofaccountCode,
               string varChartofaccount,
               int varCompanyID,
               string varCompanyCode,
               string varCompany,
               byte varCurrencyID,
               int varGLAccountGroupID,
               string varGLAccountGroupCode,
               string varGLAccountGroup,
               int varGLAccountID,
               string varGLAccountCode,
               string varGLAccount,
               byte varSelectionType,
               string varSelection,
            DateTime varFromDate,
               DateTime varToDate,
               bool varIsAccountGroup,
               bool varIsLedgerGroup,
               bool varIncludeZeroBalance,
               bool varIndividualPages,
               bool varDisplayInformationInLocalCurrency,
               string varLedger_Stmt_Acct_ActyDataSetName,
               string varLedger_Stmt_Acct_ActyTableName,
               DataSet varLedger_Stmt_Acct_ActyxmlText,
              int  OrganizationUnitID
   )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Ledger_Statement_Detail_Account_Activity(Session, page, myReportDocument, varSoftwareSubComponent, varReportTypeID, varShowPhaseWise, varIsConsolidated, varIsLedgerStatement, varNatureOfBusinessID, varNatureOfBusiness, varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varCurrencyID, varGLAccountGroupID, varGLAccountGroupCode, varGLAccountGroup, varGLAccountID, varGLAccountCode, varGLAccount, varSelectionType, varSelection, varFromDate, varToDate, varIsAccountGroup, varIsLedgerGroup, varIncludeZeroBalance, varIndividualPages, varDisplayInformationInLocalCurrency, varLedger_Stmt_Acct_ActyDataSetName, varLedger_Stmt_Acct_ActyTableName, varLedger_Stmt_Acct_ActyxmlText,
                OrganizationUnitID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Ledger_Statement_Detail_Account_Activity_New
  (
      System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             short varSoftwareSubComponent,
             short varReportTypeID,
             bool varShowPhaseWise,
             bool varIsConsolidated,
             bool varIsLedgerStatement,
             byte varNatureOfBusinessID,
             string varNatureOfBusiness,
             int varChartofaccountID,
             string varChartofaccountCode,
             string varChartofaccount,
             int varCompanyID,
             string varCompanyCode,
             string varCompany,
             byte varCurrencyID,
             int varGLAccountGroupID,
             string varGLAccountGroupCode,
             string varGLAccountGroup,
             int varGLAccountID,
             string varGLAccountCode,
             string varGLAccount,
             byte varSelectionType,
             string varSelection,
          DateTime varFromDate,
             DateTime varToDate,
             bool varIsAccountGroup,
             bool varIsLedgerGroup,
             bool varIncludeZeroBalance,
             bool varIndividualPages,
             bool varDisplayInformationInLocalCurrency,
             string varLedger_Stmt_Acct_ActyDataSetName,
             string varLedger_Stmt_Acct_ActyTableName,
             DataSet varLedger_Stmt_Acct_ActyxmlText,
             int varOrderby,
             bool varShowRemarkParticular,
            int varOrganizationunitID
 )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Ledger_Statement_Detail_Account_Activity_New(Session, page, myReportDocument, varSoftwareSubComponent, varReportTypeID, varShowPhaseWise, varIsConsolidated, varIsLedgerStatement, varNatureOfBusinessID, varNatureOfBusiness, varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varCurrencyID, varGLAccountGroupID, varGLAccountGroupCode, varGLAccountGroup, varGLAccountID, varGLAccountCode, varGLAccount, varSelectionType, varSelection, varFromDate, varToDate, varIsAccountGroup, varIsLedgerGroup, varIncludeZeroBalance, varIndividualPages, varDisplayInformationInLocalCurrency, varLedger_Stmt_Acct_ActyDataSetName, varLedger_Stmt_Acct_ActyTableName, varLedger_Stmt_Acct_ActyxmlText, varOrderby, varShowRemarkParticular,
                    varOrganizationunitID);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Interim_Profitability
       (
           System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
           byte varNatureOfBussinessID,
           string varNatureOfBusiness,
           int varChartofaccountID,
           string varChartofaccountCode,
           string varChartofaccount,
           int varCompanyID,
           string varCompanyCode,
           string varCompany,
           bool varSummary
       )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Interim_Profitability(Session, page, myReportDocument, varNatureOfBussinessID,
                varNatureOfBusiness, varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varSummary);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Income_Expenditure_Standard_InTerim_Statement
          (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              byte varNatureOfBusinessID,
              string varNatureOfBusiness,
              int varChartofaccountID,
              string varChartofaccountCode,
              string varChartofaccount,
              int varCompanyID,
              string varCompanyCode,
              string varCompany,
              byte varReportTypeID,
              string varReportType,
              byte varSelectionLevel,
              byte varSituationID,
              DateTime varFromDate,
              DateTime varToDate,
              bool varIncludeZeroInformation,
              bool varIndividualPages
           )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Income_Expenditure_Standard_InTerim_Statement(Session, page, myReportDocument, varNatureOfBusinessID, varNatureOfBusiness, varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varReportTypeID, varReportType, varSelectionLevel, varSituationID, varFromDate, varToDate, varIncludeZeroInformation, varIndividualPages);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Income_Expenditure_Comparative
         (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             byte varNatureOfBusinessID,
             string varNatureOfBusiness,
             int varChartofaccountID,
             string varChartofaccountCode,
             string varChartofaccount,
             int varCompanyID,
             string varCompanyCode,
             string varCompany,
             byte varReportTypeID,
           string varReportType,
             byte varSelectionLevel,
             byte varSituationID,
             DateTime varFromDate,
             DateTime varToDate,
             bool varIncludeZeroInformation,
             bool varIndividualPages
          )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Income_Expenditure_Comparative(Session, page, myReportDocument, varNatureOfBusinessID, varNatureOfBusiness, varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varReportTypeID, varReportType, varSelectionLevel, varSituationID, varFromDate, varToDate, varIncludeZeroInformation, varIndividualPages);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_KPI
                (
                    System.Web.SessionState.HttpSessionState Session,
                    Page page, ReportDocument myReportDocument,
               int varCompanyID,
               string varCompanyCode,
               string varCompany,
               int varCompanyCalendarID,
               int varCompanyPayrollCalendarID,
               int varLevel
                )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.HR_KPI(Session, page, myReportDocument,
               varCompanyID, varCompanyCode, varCompany, varCompanyCalendarID, varCompanyPayrollCalendarID, varLevel);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Finance_KPI
               (
                   System.Web.SessionState.HttpSessionState Session,
                   Page page, ReportDocument myReportDocument,
              int varCompanyID,
              string varCompanyCode,
              string varCompany,
              int varCompanyCalendarID,
              int varCompanyChartOfAccountID,
              int varLevel
               )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Finance_KPI(Session, page, myReportDocument,
               varCompanyID, varCompanyCode, varCompany, varCompanyCalendarID, varCompanyChartOfAccountID, varLevel);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Debit_Credit_Note
       (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varChartOfAccountID,
            string varChartOfAccountcode,
            string varChartOfAccount,
            int varCompanyID,
            string varCompanyCode,
            string varCompany,
            byte varNatureOfBussinessID,
            int varGeneralLedgerAccountID,
            string varGeneralLedgerAccountcode,
            string varGeneralLedgerAccount,
            string varNatureOfBusiness,
            byte varCurrencyID,
            string varCurrency,
            DateTime varFromDate,
            DateTime varToDate,
            byte varSituationID
        )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Debit_Credit_Note(Session, page, myReportDocument, varChartOfAccountID, varChartOfAccountcode, varChartOfAccount, varCompanyID, varCompanyCode, varCompany, varNatureOfBussinessID, varGeneralLedgerAccountID, varGeneralLedgerAccountcode, varGeneralLedgerAccount, varNatureOfBusiness, varCurrencyID, varCurrency, varFromDate, varToDate, varSituationID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Cost_Center_Statement
    (
                System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               short varReportTypeID,
               byte varNatureOfBusinessID,
               string varNatureOfBusiness,
               int varChartofaccountID,
               string varChartofaccountCode,
               string varChartofaccount,
               int varCompanyID,
               string varCompanyCode,
               string varCompany,
               int varParentCostCenterID,
               string varParentCostCenterCode,
               string varParentCostCenter,
               int varCostCenterID,
               byte varCurrencyID,
               byte varSelectionType,
               string varSelection,
               DateTime varFromDate,
               DateTime varToDate,
               bool varIsAccountGroup,
               bool varIsLedgerGroup,
               int varAccountID,
               string varAccountCode,
               string varAccount,
               bool varIndivisual,
               bool varShowPhaseWise,
               bool varIncludezerobalance,
               bool varDisplayInformationInLocalCurrency,
               bool varIndividualPages,
               string varLedger_Stmt_Acct_ActyDataSetName,
               string varLedger_Stmt_Acct_ActyTableName,
               DataSet varLedger_Stmt_Acct_ActyxmlText
)
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Cost_Center_Statement(Session, page, myReportDocument, varReportTypeID, varNatureOfBusinessID, varNatureOfBusiness, varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varParentCostCenterID, varParentCostCenterCode, varParentCostCenter, varCostCenterID, varCurrencyID, varSelectionType, varSelection, varFromDate, varToDate, varIsAccountGroup, varIsLedgerGroup, varAccountID, varAccountCode, varAccount, varIndivisual, varShowPhaseWise, varIncludezerobalance, varDisplayInformationInLocalCurrency, varIndividualPages, varLedger_Stmt_Acct_ActyDataSetName, varLedger_Stmt_Acct_ActyTableName, varLedger_Stmt_Acct_ActyxmlText);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Cost_Center_Statement_New
  (
              System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             int varCompanyID,
             int varCostCenterID,
             string varCostCenter,
             DateTime varFromDate,
             DateTime varToDate,
             int varSituationID
)
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Cost_Center_Statement_New(Session, page, myReportDocument,
             varCompanyID, varCostCenterID, varCostCenter, varFromDate, varToDate, varSituationID);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Cash_Flow
       (
           System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               int varChartOfAccountID,
               string varChartofaccountCode,
               string varChartofaccount,
               int varCompanyID,
               string varCompanyCode,
               string varCompany,
               byte varNatureOfBussinessID,
               string varNatureOfBusiness,
               bool varIncludeZeroInformation,
               byte varSelectionTypeID,
               string varSelectionAccountType,
               DateTime varFromDate,
               DateTime varToDate,
               string varAccountDataSetName,
               string varAccountTableName,
               DataSet varAccountxmlText
       )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Cash_Flow(Session, page, myReportDocument, varChartOfAccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varNatureOfBussinessID, varNatureOfBusiness, varIncludeZeroInformation, varSelectionTypeID, varSelectionAccountType, varFromDate, varToDate, varAccountDataSetName, varAccountTableName, varAccountxmlText);

        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Asset_Information
      (
          System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varCompanyID,
            string varCompanyCode,
            string varCompany,
            int varAssetClassDefinationID,
            string varAssetClassCode,
            string varAssetClass,
            int varAssetLocationID,
            string varAssetLocationCode,
            string varAssetLocation,
            int varDepreciationCategoryID,
            string varDepreciationCategoryCode,
            string varDepreciationCategory,
            byte varCurrencyID,
            string varCurrency,
            byte varGroupByID,
            string varGroupBy,
            byte varAssetStatusID,
            string AssetStatus,
            DateTime varFromDate,
            DateTime varToDate,
            bool varHideHeader)
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Asset_Information(Session, page, myReportDocument, varCompanyID, varCompanyCode, varCompany, varAssetClassDefinationID, varAssetClassCode, varAssetClass, varAssetLocationID, varAssetLocationCode, varAssetLocation, varDepreciationCategoryID, varDepreciationCategoryCode, varDepreciationCategory, varCurrencyID, varCurrency, varGroupByID, varGroupBy, varAssetStatusID, AssetStatus, varFromDate, varToDate, varHideHeader);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Cash_Bank_Book_Bank_Reconcilation
     (
         System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
             byte varNatureOfBussinessID,
               short varSoftwareSubComponent,
               string varNatureOfBusiness,
               int varChartofaccountID,
               string varChartofaccountCode,
               string varChartofaccount,
               int varCompanyID,
               string varCompanyCode,
               string varCompany,
               int varAccountGroupID,
               string varAccountGroupCode,
               string varAccountGroup,
               int varAccountID,
               string varAccountCode,
               string varAccount,
               byte varChequeStatusID,
               string varChequeStatus,
               DateTime varFromDate,
               DateTime varToDate,
               string varAccountDataSetName,
               string varAccountTableName,
               DataSet varAccountxmlText
    )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.AccountWise_Cash_Bank_Book_Bank_Reconsilation(Session, page, myReportDocument, varSoftwareSubComponent, varNatureOfBussinessID, varNatureOfBusiness, varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varAccountGroupID, varAccountGroupCode, varAccountGroup, varAccountID, varAccountCode, varAccount, varChequeStatusID, varChequeStatus, varFromDate, varToDate, varAccountDataSetName, varAccountTableName, varAccountxmlText);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Balance_Sheet_Camparitive
     (
          System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
          int varChartOfAccountID,
          int varCompanyID,
          byte varNatureOfBusinessID,
          byte varReportTypeID,
          DateTime varFromDate,
          DateTime varToDate,
          bool varIncludeZeroInformation,
          bool varIndividualPages,
          byte varSelectionlevel,
          byte varSituationID,
          string varReprotType,
          string varNatureOfBusiness,
          string varChartOfAccountcode,
          string varChartOfAccount,
          string varCompanyCode,
          string varCompany
      )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Balance_Sheet_Camparitive(Session, page, myReportDocument, varChartOfAccountID, varCompanyID, varNatureOfBusinessID, varReportTypeID, varFromDate, varToDate, varIncludeZeroInformation, varIndividualPages, varSelectionlevel, varSituationID, varReprotType, varNatureOfBusiness, varChartOfAccountcode, varChartOfAccount, varCompanyCode, varCompany);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Balance_Sheet
       (
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varChartOfAccountID,
           int varCompanyID,
           byte varNatureOfBussinessID,
           byte varReportTypeID,
           DateTime varFromDate,
           DateTime varToDate,
           bool varIncludeZeroInformation,
           bool varIndividualPages,
           byte varSelectionlevel,
           byte varSituationID,
           string varReprotType,
           string varNatureOfBusiness,
           string varChartOfAccountcode,
           string varChartOfAccount,
           string varCompanyCode,
           string varCompany
        )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Balance_Sheet(Session, page, myReportDocument, varChartOfAccountID, varCompanyID, varNatureOfBussinessID, varReportTypeID, varFromDate, varToDate, varIncludeZeroInformation, varIndividualPages, varSelectionlevel, varSituationID, varReprotType, varNatureOfBusiness, varChartOfAccountcode, varChartOfAccount, varCompanyCode, varCompany);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Asset_Initial_Balance
      (
          System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varCompanyID,
            string varCompanyCode,
            string varCompany,
            int varAssetClassDefinationID,
            string varAssetClassCode,
            string varAssetClass,
            int varAssetLocationID,
            string varAssetLocationCode,
            string varAssetLocation,
            int varDepreciationCategoryID,
            string varDepreciationCategoryCode,
            string varDepreciationCategory,
            byte varCurrencyID,
            string varCurrency,
            byte varGroupByID,
            string varGroupBy,
            bool varHideHeader)
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Asset_Initial_Balance(Session, page, myReportDocument, varCompanyID, varCompanyCode, varCompany, varAssetClassDefinationID, varAssetClassCode, varAssetClass, varAssetLocationID, varAssetLocationCode, varAssetLocation, varDepreciationCategoryID, varDepreciationCategoryCode, varDepreciationCategory, varCurrencyID, varCurrency, varGroupByID, varGroupBy, varHideHeader);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Asset_Disposal
     (
         System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           int varCompanyID,
           string varCompanyCode,
           string varCompany,
           int varAssetClassDefinationID,
           string varAssetClassDefinationCode,
           string varAssetClassDefination,
           int varAssetLocationID,
           string varAssetLocationCode,
           string varAssetLocation,
           int varDepreciationCategoryID,
           string varDepreciationCategoryCode,
           string varDepreciationCategory,
           byte varCurrencyID,
           string varCurrency,
           byte varRetirementTypeID,
           string varRetirementType,
           DateTime varFromDate,
           DateTime varToDate,
           bool varHideHeader
           )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Asset_Disposal(Session, page, myReportDocument, varCompanyID, varCompanyCode, varCompany, varAssetClassDefinationID, varAssetClassDefinationCode,
            varAssetClassDefination, varAssetLocationID, varAssetLocationCode, varAssetLocation, varDepreciationCategoryID, varDepreciationCategoryCode, varDepreciationCategory, varCurrencyID,
            varCurrency, varRetirementTypeID, varRetirementType, varFromDate, varToDate, varHideHeader);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Asset_Assignment
      (
          System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varCompanyID,
            string varCompanyCode,
            string varCompany,
            int varAssetClassDefinationID,
            string varAssetClassDefinationCode,
            string varAssetClassDefination,
            int varAssetLocationID,
            string varAssetLocationCode,
            string varAssetLocation,
            int varDepreciationCategoryID,
            string varDepreciationCategoryCode,
            string varDepreciationCategory,
            byte varCurrencyID,
            string varCurrency,
            DateTime varAsOnDate,
            bool varHideHeader
            )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Asset_Assignment(Session, page, myReportDocument, varCompanyID, varCompanyCode, varCompany, varAssetClassDefinationID, varAssetClassDefinationCode,
            varAssetClassDefination, varAssetLocationID, varAssetLocationCode, varAssetLocation, varDepreciationCategoryID, varDepreciationCategoryCode, varDepreciationCategory, varCurrencyID,
            varCurrency, varAsOnDate, varHideHeader);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Advance_Payment_Register
          (
              System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varCompanyID,
                string varCompanyCode,
                string varCompany,
                int varPaymentTypeID,
                string varPaymentTypeCode,
                string varPaymentType,
                DateTime varFromDate,
                DateTime varToDate
           )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Advance_Payment_Register(Session, page, myReportDocument, varCompanyID,
                varCompanyCode, varCompany, varPaymentTypeID, varPaymentTypeCode, varPaymentType, varFromDate, varToDate);
            //return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Accountwise_Bank_Reconcilation
    (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            byte varNatureOfBussinessID,
                string varNatureOfBusiness,
                int varChartofaccountID,
                string varChartofaccountCode,
                string varChartofaccount,
                int varCompanyID,
                string varCompanyCode,
                string varCompany,
                int varAccountGroupID,
                string varAccountGroupCode,
                string varAccountGroup,
                int varAccountID,
                string varAccountCode,
                string varAccount,
                byte varChequeStatusID,
                string varChequeStatus,
                 DateTime varFromDate,
                 DateTime varToDate
   )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.AccountWise_Bank_Reconsilation(Session, page, myReportDocument, varNatureOfBussinessID, varNatureOfBusiness, varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varAccountGroupID, varAccountGroupCode, varAccountGroup, varAccountID, varAccountCode, varAccount, varChequeStatusID, varChequeStatus, varFromDate, varToDate);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Account_breakdown
       (
       System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            byte varNatureOfBusinessID,
            string varNatureOfBusiness,
            int varChartOfAccountID,
            string varChartofaccountCode,
            string varChartofaccount,
            int varCompanyID,
            string varCompanyCode,
            string varCompany,
            int varAccountGroupID,
            string varAccountGroupCode,
            string varAccountGroup,
            int varAccountID,
            string varAccountCode,
            string varAccount,
            bool varIsAccountGroup,
            bool varIsLedgerGroup,
            bool varIsConsoliDated,
            bool varIncludeZeroBalance,
            DateTime varFromDate,
            DateTime varToDate
        )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Account_breakdown(Session, page, myReportDocument, varNatureOfBusinessID, varNatureOfBusiness, varChartOfAccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varAccountGroupID, varAccountGroupCode, varAccountGroup, varAccountID, varAccountCode, varAccount, varIsAccountGroup, varIsLedgerGroup, varIsConsoliDated, varIncludeZeroBalance, varFromDate, varToDate);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Account_Balance_Comparative
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page,
           ReportDocument myReportDocument,
           byte varReportTypeID,
           string varReportType,
           byte varNatureOfBussinessID,
           string varNatureOfBusiness,
           int varChartofaccountID,
           string varChartofaccountCode,
           string varChartofaccount,
           int varCompanyID,
           string varCompanyCode,
           string varCompany,
           int varAccountGroupID,
           string varAccountGroupCode,
           string varAccountGroup,
           int varAccountSubGroupID,
           int varAccountID,
           string varAccountCode,
           string varAccount,
           byte varSelectionType,
           string varSelection,
           string varGroupingType,
           bool varIncludeZeroInformation,
           bool varIsAccountGroup,
           bool varIsLedgerGroup,
           bool varIsConsoliDated,
           int varParentAccountGroupID,
           int varGeneralLedgerAccountGroupID,
           string varAccount_Balance_ComparativeDataSetName,
           string varAccount_Balance_ComparativeTableName,
           DataSet varAccount_Balance_ComparativexmlText
       )
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Account_Balance_Comparative(Session, page, myReportDocument, varReportTypeID, varReportType, varNatureOfBussinessID, varNatureOfBusiness,
                                                    varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varAccountGroupID, varAccountGroupCode,
                                                    varAccountGroup, varAccountSubGroupID, varAccountID, varAccountCode, varAccount, varSelectionType, varSelection, varGroupingType, varIncludeZeroInformation,
                                                    varIsAccountGroup, varIsLedgerGroup, varIsConsoliDated, varParentAccountGroupID, varGeneralLedgerAccountGroupID, varAccount_Balance_ComparativeDataSetName,
                                                    varAccount_Balance_ComparativeTableName, varAccount_Balance_ComparativexmlText);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Account_Balance_Age
    (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            byte varReportTypeID,
                string varReportType,
               byte varNatureOfBussinessID,
               string varNatureOfBusiness,
               int varChartofaccountID,
               string varChartofaccountCode,
               string varChartofaccount,
               int varCompanyID,
               string varCompanyCode,
               string varCompany,
               int varAccountGroupID,
               string varAccountGroupCode,
               string varAccountGroup,
               int varAccountID,
               string varAccountCode,
               string varAccount,
               byte varSelectionType,
               string varSelection,
               string varGroupingType,
               bool varIsLegdgerGroup,
               bool varIsConsolidated,
               int varParentAccountGroupID,
               int varGeneralLedgerAccountGroupID,
               DateTime varFromDate,
               DateTime varToDate,
               bool varIncludeZeroInformation,
               string varLedger_Stmt_Acct_ActyDataSetName,
               string varLedger_Stmt_Acct_ActyTableName,
               DataSet varLedger_Stmt_Acct_ActyxmlText
   )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Account_Balance_Age(Session, page, myReportDocument, varReportTypeID, varReportType, varNatureOfBussinessID, varNatureOfBusiness, varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varAccountGroupID, varAccountGroupCode, varAccountGroup, varAccountID, varAccountCode, varAccount, varSelectionType, varSelection, varGroupingType, varIsLegdgerGroup, varIsConsolidated, varParentAccountGroupID, varGeneralLedgerAccountGroupID, varFromDate, varToDate, varIncludeZeroInformation, varLedger_Stmt_Acct_ActyDataSetName, varLedger_Stmt_Acct_ActyTableName, varLedger_Stmt_Acct_ActyxmlText);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_HR_Position_Register
           (
              System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varDocumentStatusID,
                int varDepartmentID,
                int varParentJobID,
                short varBondUnit,
                byte varBondDurationID,
                short varNoticePeriodUnit,
                byte varNoticePeriodDurationID,
                decimal varSecurityDepositFrom,
                decimal varSecurityDepositTo
            )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.RPT_HR_Position_Register(Session, page, myReportDocument, varDocumentStatusID, varDepartmentID, varParentJobID, varBondUnit, varBondDurationID, varNoticePeriodUnit, varNoticePeriodDurationID, varSecurityDepositFrom, varSecurityDepositTo);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Statement
   (
       System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               int varOrganizationUnitID,
               string varOrgunitcode,
               string varOrgunit,
               int varWarehouseID,
               string varWarehouseCode,
               string varWarehouse,
               int varDepartmentID,
               string varDepartmentcode,
               string varDepartment,
               int varGradeID,
               string varGradeCode,
               string varGrade,
               int varJObID,
               string varJobCode,
               string varJob,
               int varPositionID,
               string varPositionCode,
               string varPosition,
               byte varEmployeeSelectionTypeID,
               string varEmployeeSelectiontype,
               int varEmployeeID,
               int varGroupAccountID,
               string varGroupAccountCode,
               string varGroupAccount,
               DateTime varFromDate,
               DateTime varToDate,
               string varEmployeeDataSetName,
               string varEmployeeTableName,
               DataSet varEmployeexmlText,
               bool varIncludeZeroBalanceInformation,
               bool varIncludeSaleInformation,
               bool varViewConsolidated,
               bool varIncludeGroupCompany,
               bool varSummary,
               byte varReportType,
                string varSelectedMonth,
                string varSelectedYear

    )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Employee_Statement(Session, page, myReportDocument, varOrganizationUnitID, varOrgunitcode, varOrgunit, varWarehouseID,
                varWarehouseCode, varWarehouse, varDepartmentID, varDepartmentcode, varDepartment, varGradeID, varGradeCode, varGrade, varJObID, varJobCode, varJob, varPositionID,
                varPositionCode, varPosition, varEmployeeSelectionTypeID, varEmployeeSelectiontype, varEmployeeID, varGroupAccountID, varGroupAccountCode, varGroupAccount,
                varFromDate, varToDate, varEmployeeDataSetName, varEmployeeTableName,
                varEmployeexmlText, varIncludeZeroBalanceInformation, varIncludeSaleInformation, varViewConsolidated, varIncludeGroupCompany, varSummary, varReportType, varSelectedMonth, varSelectedYear);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_HR_PayScale_Register
           (
             System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               byte varDocumentStatusID,
               string varDocumentStatus,
               byte varCurrencyID,
               string varCurrency,
               DateTime varAsOnDate,
               bool varSuppressHeader
            )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.RPT_HR_PayScale_Register(Session, page, myReportDocument, varDocumentStatusID, varDocumentStatus, varCurrencyID, varCurrency, varAsOnDate, varSuppressHeader);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_HR_Job_Register
           (
              System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               byte varDocumentStatusID,
               string varDocumentStatus,
               int varJobLevelID,
               string varJobLevelCode,
               string varJobLevel,
               int varJobClassificationID,
               string varJobClassificationCode,
               string varJobClassification,
               DateTime varAsOnDate,
               bool varSuppressHeader
            )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.RPT_HR_Job_Register(Session, page, myReportDocument, varDocumentStatusID, varDocumentStatus, varJobLevelID, varJobLevelCode, varJobLevel, varJobClassificationID, varJobClassificationCode, varJobClassification, varAsOnDate, varSuppressHeader);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_HR_Grade_Register
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               byte varDocumentStatusID,
               string varDocumentStatus,
               byte varPayScaleSelectionTypeID,
               string varPayScaleSelectionType,
               int varPayScaleID,
               DateTime varAsOnDate,
               string varDatasetName,
               string varTableName,
               DataSet varXmlDataset,
               bool varSuppress
            )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.RPT_HR_Grade_Register(Session, page, myReportDocument, varDocumentStatusID, varDocumentStatus, varPayScaleSelectionTypeID, varPayScaleSelectionType, varPayScaleID, varAsOnDate, varDatasetName, varTableName, varXmlDataset, varSuppress);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Leave_Statement
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varOrganizationUnitID,
                string varOrganizationUnitCode,
                string varOrganizationUnit,
                int varWarehouseID,
                string varWarehouseCode,
                string varWarehouse,
                int varDepartmentID,
                string varDepartmentCode,
                string varDepartment,
                int varGradeID,
                string varGradeCode,
                string varGrade,
                int varJobID,
                string varJobCode,
                string varJob,
                int varPositionID,
                string varPositionCode,
                string varPosition,
                int varEmployeeID,
                string varEmployeeCode,
                string varEmployee,
                bool varEmployeeWalkOut,
                DateTime varLeaveDate,
            string varSelectedMonth,
               string varSelectedYear
             )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Leave_Statement(Session, page, myReportDocument, varOrganizationUnitID, varOrganizationUnitCode, varOrganizationUnit, varWarehouseID, varWarehouseCode, varWarehouse, varDepartmentID, varDepartmentCode, varDepartment, varGradeID, varGradeCode, varGrade, varJobID, varJobCode, varJob, varPositionID, varPositionCode, varPosition, varEmployeeID, varEmployeeCode, varEmployee, varEmployeeWalkOut, varLeaveDate, varSelectedMonth, varSelectedYear);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_Cost_Center_Statement
           (
               System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              short varReportTypeID,
              byte varNatureOfBusinessID,
              string varNatureOfBusiness,
              int varChartofaccountID,
              string varChartofaccountCode,
              string varChartofaccount,
              int varCompanyID,
              string varCompanyCode,
              string varCompany,
              int varCostCenterID,
              string varCostCenterCode,
              string varCostCenter,
              byte varCurrencyID,
              DateTime varFromDate,
              DateTime varToDate,
              bool varIndivisual,
              bool varShowPhaseWise,
              bool varIncludezerobalance,
              bool varIndividualPages,
            string varSelectedMonth,
               string varSelectedYear
           )
        {

            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Cost_Center_Statement(Session, page, myReportDocument, varReportTypeID, varNatureOfBusinessID, varNatureOfBusiness, varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varCostCenterID,
               varCostCenterCode, varCostCenter, varCurrencyID, varFromDate, varToDate, varIndivisual, varShowPhaseWise, varIncludezerobalance, varIndividualPages, varSelectedMonth, varSelectedYear);
        }


        [WebMethod]
        public DataSet RPT_PayRale_Report_Details(
            int varLoginCompanyID,
            int varLoginOrganizationUnitID,
            int varLoginReferenceID,
            byte varLoginRoleTypeID,
            DateTime varFromDate,
            DateTime varToDate,
            int varReportTypeID,
            int varDepartmentID,
            int varEmplyeeID,
            string varSelectedMonth,
            int varSelectedYear,
            Boolean varAbsentShow, int varOrganizationUnitID, int varMonth1, int varCategoryID, int varLoginUserID
            )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.RPT_PayRale_Report_Details(varLoginCompanyID,
             varLoginOrganizationUnitID, varLoginReferenceID, varLoginRoleTypeID, varFromDate,
             varToDate, varReportTypeID, varDepartmentID, varEmplyeeID, varSelectedMonth, varSelectedYear, varAbsentShow, varOrganizationUnitID, varMonth1, varCategoryID, varLoginUserID);
        }



        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_SalaryStatements_Report_Details(
            System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
            int varLoginCompanyID,
            int varLoginOrganizationUnitID,
            int varLoginReferenceID,
            byte varLoginRoleTypeID,
            int varDepartmentID,
            int varEmplyeeID,
            string varFromMonth,
            string varFromYear,
            string varToMonth,
            string varToYear,
            int varOrganizationUnitID,
            int varReportType,
            int varFinancialYear
    )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.RPT_SalaryStatements_Report_Details(
                Session, page, myReportDocument,
                varLoginCompanyID, varLoginOrganizationUnitID, varLoginReferenceID,
               varLoginRoleTypeID, varDepartmentID, varEmplyeeID, varFromMonth, varFromYear,
               varToMonth, varToYear, varOrganizationUnitID, varReportType, varFinancialYear);
        }



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful EmployeeEarning
      (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        int varOrganizationUnitID,
        int varWarehouseID,
        byte varEmployeeSelectionTypeID,
        byte varEmployeeAccountSelectionTypeID,
        int varEmployeeID,
        int varEmployeeAccountID,
        int varDepartmentID,
        int varGradeID,
        int varJObID,
        int varPositionID,
        DateTime varFromDate,
        DateTime varToDate,
        string varEmployeeDataSetName,
        string varEmployeeTableName,
        DataSet varEmployeexmlText,
        string varEmployeeAccountDataSetName,
        string varEmployeeAccountTableName,
        DataSet varEmployeeAccountxmlText,
        string varOrgunitcode,
        string varOrgunit,
        string varDepartmentcode,
        string varDepartment,
        string varJobCode,
        string varJob,
        string varWarehouseCode,
        string varWarehouse,
        string varGradeCode,
        string varGrade,
        string varPositionCode,
        string varPosition,
        string varEmployeeSelectiontype,
        string varEmployeeearningselectionType,
        bool varIndividualPages,
        string varSelectedMonth,
        string varSelectedYear
      )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.EmployeeEarning(Session, page, myReportDocument, varOrganizationUnitID, varWarehouseID, varEmployeeSelectionTypeID, varEmployeeAccountSelectionTypeID, varEmployeeID, varEmployeeAccountID,
                varDepartmentID, varGradeID, varJObID, varPositionID, varFromDate, varToDate, varEmployeeDataSetName, varEmployeeTableName, varEmployeexmlText, varEmployeeAccountDataSetName, varEmployeeAccountTableName, varEmployeeAccountxmlText, varOrgunitcode, varOrgunit,
                varDepartmentcode, varDepartment, varJobCode, varJob, varWarehouseCode, varWarehouse, varGradeCode, varGrade, varPositionCode, varPosition, varEmployeeSelectiontype, varEmployeeearningselectionType, varIndividualPages, varSelectedMonth, varSelectedYear);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful EmployeeDeduction
     (
       System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
       int varOrganizationUnitID,
       int varWarehouseID,
       byte varEmployeeSelectionTypeID,
       byte varEmployeeAccountSelectionTypeID,
       int varEmployeeID,
       int varEmployeeAccountID,
       int varDepartmentID,
       int varGradeID,
       int varJObID,
       int varPositionID,
       DateTime varFromDate,
       DateTime varToDate,
       string varEmployeeDataSetName,
       string varEmployeeTableName,
       DataSet varEmployeexmlText,
       string varEmployeeAccountDataSetName,
       string varEmployeeAccountTableName,
       DataSet varEmployeeAccountxmlText,
       string varOrgunitcode,
       string varOrgunit,
       string varDepartmentcode,
       string varDepartment,
       string varJobCode,
       string varJob,
       string varWarehouseCode,
       string varWarehouse,
       string varGradeCode,
       string varGrade,
       string varPositionCode,
       string varPosition,
       string varEmployeeSelectiontype,
       string varEmployeeearningselectionType,
       bool varIndividualPages,
       bool varIncludeZeroBalance,
       string varSelectedMonth,
       string varSelectedYear
     )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.EmployeeDeduction(Session, page, myReportDocument, varOrganizationUnitID, varWarehouseID, varEmployeeSelectionTypeID, varEmployeeAccountSelectionTypeID, varEmployeeID, varEmployeeAccountID, varDepartmentID, varGradeID, varJObID,
                varPositionID, varFromDate, varToDate, varEmployeeDataSetName, varEmployeeTableName, varEmployeexmlText, varEmployeeAccountDataSetName, varEmployeeAccountTableName, varEmployeeAccountxmlText, varOrgunitcode, varOrgunit, varDepartmentcode, varDepartment, varJobCode,
                varJob, varWarehouseCode, varWarehouse, varGradeCode, varGrade, varPositionCode, varPosition, varEmployeeSelectiontype, varEmployeeearningselectionType, varIndividualPages, varIncludeZeroBalance, varSelectedMonth, varSelectedYear);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Statement_EarningDeduction
    (
        System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varOrganizationUnitID,
                string varOrgunitcode,
                string varOrgunit,
                int varWarehouseID,
                string varWarehouseCode,
                string varWarehouse,
                int varDepartmentID,
                string varDepartmentcode,
                string varDepartment,
                int varGradeID,
                string varGradeCode,
                string varGrade,
                int varJObID,
                string varJobCode,
                string varJob,
                int varPositionID,
                string varPositionCode,
                string varPosition,
                byte varEmployeeSelectionTypeID,
                string varEmployeeSelectiontype,
                int varEmployeeID,
                DateTime varFromDate,
                DateTime varToDate,
            string varSelectedMonth,
            string varSelectedYear,
                string varEmployeeDataSetName,
                string varEmployeeTableName,
                DataSet varEmployeexmlText
     )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Employee_Statement_EarningDeduction(Session, page, myReportDocument, varOrganizationUnitID, varOrgunitcode, varOrgunit, varWarehouseID,
                varWarehouseCode, varWarehouse, varDepartmentID, varDepartmentcode, varDepartment, varGradeID, varGradeCode, varGrade, varJObID, varJobCode, varJob, varPositionID,
                varPositionCode, varPosition, varEmployeeSelectionTypeID, varEmployeeSelectiontype, varEmployeeID,
                varFromDate, varToDate, varSelectedMonth, varSelectedYear, varEmployeeDataSetName, varEmployeeTableName,
                varEmployeexmlText);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Salary_Structure
    (
        Page page, ReportDocument myReportDocument,
        int varOrganizationUnitID,
        string varOrgunitcode,
        string varOrgunit,
        int varWarehouseID,
        string varWarehouseCode,
        string varWarehouse,
        int varDepartmentID,
        string varDepartmentcode,
        string varDepartment,
        int varGradeID,
        string varGradeCode,
        string varGrade,
        int varJObID,
        string varJobCode,
        string varJob,
        int varPositionID,
        string varPositionCode,
        string varPosition,
        bool varDisplayAsPerSalaryStructure,
        byte varEmployeeSelectionTypeID,
        string varEmployeeSelectiontype,
        int varEmployeeID,
        //DateTime varFromDate,
        //DateTime varToDate,
        string varEmployeeDataSetName,
        string varEmployeeTableName,
        DataSet varEmployeexmlText,
        DateTime varAsOnDate,
        bool varHideHeaderInformation,
            decimal varFromSalary,
            decimal varToSalary,
            int varSalaryHeadID


     //bool varDisplayOnlyAsymmetrical
     )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Employee_Salary_Structure(Session, page, myReportDocument, varOrganizationUnitID, varOrgunitcode, varOrgunit, varWarehouseID, varWarehouseCode, varWarehouse, varDepartmentID, varDepartmentcode, varDepartment, varGradeID, varGradeCode, varGrade, varJObID, varJobCode, varJob, varPositionID, varPositionCode,
                varPosition, varDisplayAsPerSalaryStructure, varEmployeeSelectionTypeID, varEmployeeSelectiontype, varEmployeeID, //varFromDate, varToDate, 
                varEmployeeDataSetName, varEmployeeTableName, varEmployeexmlText, varAsOnDate, varHideHeaderInformation
                , varFromSalary, varToSalary, varSalaryHeadID//,varDisplayOnlyAsymmetrical
                );
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Profile
      (
          System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                byte varSelectionTypeID,
                string varSelectionType,
                int varEmployeeID,
                int varCompanyID,
                int varOrganizationUnitID,
                string varOrgunitcode,
                string varOrgunit,
                int varWarehouseID,
                string varWarehouseCode,
                string varWarehouse,
                int varDepartmentID,
                string varDepartmentCode,
                string varDepartment,
                int varParentGradeID,
                string varGradeCode,
                string varGrade,
                int varParentJobID,
                string varJobCode,
                string varJob,
                int varParentPositionID,
                string varPositionCode,
                string varPosition,
                int varParentPayScaleID,
                string varPayScaleCode,
                string varPayScale,
                int varSalaryHeadID,
                string varSalaryHeadCode,
                string varSalaryHead,
                int varParentTimeTableID,
                string varTimeTableCode,
                string varTimeTable,
                DateTime varAsOnDate,
                bool varDisplayExEmployeeInfo,
                byte varExEmployeeDuration,
                string varDataSetName,
                string varTableName,
                DataSet varxmlText,
                bool varSuppress,
                int varNationalityID,
                int varQualificationID,
                string varNationality,
                string varQualification,
                string varQualificationCode,
                bool varIncludeQualificationAndTraining,
                bool varIncludeSalaryStructureAndIncrement,
                bool varIncludeExperianceAndDocument,
                bool varIncludeEmployeeAssignmentAndFamilyInformation,
             string varSelectedMonth,
            string varSelectedYear
      )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Employee_Profile(Session, page, myReportDocument, varSoftwareSubComponentID, varSelectionTypeID,
                varSelectionType, varEmployeeID, varCompanyID, varOrganizationUnitID, varOrgunitcode, varOrgunit, varWarehouseID, varWarehouseCode, varWarehouse,
                varDepartmentID, varDepartmentCode, varDepartment, varParentGradeID, varGradeCode, varGrade, varParentJobID, varJobCode, varJob, varParentPositionID,
                varPositionCode, varPosition, varParentPayScaleID, varPayScaleCode, varPayScale, varSalaryHeadID, varSalaryHeadCode, varSalaryHead, varParentTimeTableID,
                varTimeTableCode, varTimeTable, varAsOnDate, varDisplayExEmployeeInfo, varExEmployeeDuration, varDataSetName, varTableName, varxmlText, varSuppress, varNationalityID, varQualificationID
                , varNationality, varQualification, varQualificationCode, varIncludeQualificationAndTraining, varIncludeSalaryStructureAndIncrement,
                varIncludeExperianceAndDocument, varIncludeEmployeeAssignmentAndFamilyInformation, varSelectedMonth, varSelectedYear);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_PaySlip
   (
       Page page, ReportDocument myReportDocument,
       int varOrganizationUnitID,
       string varOrgunitcode,
       string varOrgunit,
       int varWarehouseID,
       string varWarehouseCode,
       string varWarehouse,
       int varDepartmentID,
       string varDepartmentcode,
       string varDepartment,
       int varGradeID,
       string varGradeCode,
       string varGrade,
       int varJObID,
       string varJobCode,
       string varJob,
       int varPositionID,
       string varPositionCode,
       string varPosition,
       byte varEmployeeSelectionTypeID,
       string varEmployeeSelectiontype,
       int varEmployeeID,
       int varCalendarDetailID,
       string varEmployeeDataSetName,
       string varEmployeeTableName,
       DataSet varEmployeexmlText,
       bool varIncludeZeroBalanceInformation,
       bool varIncludePayslipdetail,
       string varSelectedMonth,
       string varSelectedYear
    )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Employee_Payslip(Session, page, myReportDocument, varOrganizationUnitID, varOrgunitcode, varOrgunit, varWarehouseID,
                varWarehouseCode, varWarehouse, varDepartmentID, varDepartmentcode, varDepartment, varGradeID, varGradeCode, varGrade, varJObID, varJobCode, varJob, varPositionID,
                varPositionCode, varPosition, varEmployeeSelectionTypeID, varEmployeeSelectiontype, varEmployeeID, varCalendarDetailID, varEmployeeDataSetName, varEmployeeTableName,
                varEmployeexmlText, varIncludeZeroBalanceInformation, varIncludePayslipdetail, varSelectedMonth, varSelectedYear);
        }

        //Sudhir
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_PaySlip_new
             (
             Page page, ReportDocument myReportDocument,
             int varDepartmentID,
             int varEmployeeID,
             bool varIncludePayslipdetail,
             string varSelectedMonth,
             string varSelectedYear,
             int varEmployeeCategoryID,
             string ApplicationPath
     )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Employee_Payslip_New(Session, page, myReportDocument, varDepartmentID, varEmployeeID, varIncludePayslipdetail, varSelectedMonth, varSelectedYear, varEmployeeCategoryID, ApplicationPath);
        }



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_SalaryStatements_Report_Details
     (
            Page page, ReportDocument myReportDocument,
            int varLoginCompanyID,
            int varLoginOrganizationUnitID,
            int varLoginReferenceID,
            byte varLoginRoleTypeID,
            int varDepartmentID,
            int varEmplyeeID,
            string varFromMonth,
            string varFromYear,
            string varToMonth,
            string varToYear,
            int varOrganizationUnitID,
            int varReportType,
            int varCalenderID
)
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.RPT_SalaryStatements_Report_Details(Session, page, myReportDocument, varLoginCompanyID, varLoginOrganizationUnitID, varLoginReferenceID,
                                varLoginRoleTypeID, varDepartmentID, varEmplyeeID, varFromMonth, varFromYear, varToMonth, varToYear, varOrganizationUnitID, varReportType, varCalenderID);
        }
        //sudhir

        public DataSet Get_SalaryStatements_Report_Details
   (
          int varLoginCompanyID,
          int varLoginOrganizationUnitID,
          int varLoginReferenceID,
          byte varLoginRoleTypeID,
          int varDepartmentID,
          int varEmplyeeID,
          string varFromMonth,
          string varFromYear,
          string varToMonth,
          string varToYear,
          int varOrganizationUnitID,
          int varReportType,
          int varProcessAttendanceID,
          int varReferenceID,
          int varCategoryID,
          int varLoginUserID
)
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Get_SalaryStatements_Report_Details(Session, varLoginCompanyID, varLoginOrganizationUnitID, varLoginReferenceID,
                                varLoginRoleTypeID, varDepartmentID, varEmplyeeID, varFromMonth, varFromYear, varToMonth, varToYear, varOrganizationUnitID, varReportType, varProcessAttendanceID, varReferenceID, varCategoryID, varLoginUserID);
        }




        public DataSet Get_AttendanceValidation_Report_Details
      (
      int varMonth,
     int varYear,
     int varOUID,
     int varLocationID,
     int varEmployeeID,
      int varLoginCompanyID,
     int varLoginUserID

               )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Get_AttendanceValidation_Report_Details(varMonth, varYear, varOUID, varLocationID, varEmployeeID,
                varLoginCompanyID, varLoginUserID);

        }


        [WebMethod]
        public ReportDocument Employee_PaySlip_new_new
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
             int varDepartmentID,
             int varEmployeeID,
             bool varIncludePayslipdetail,
             string varSelectedMonth,
             string varSelectedYear,
             int varEmployeeCategoryID,
            out bool varHasRecords
            )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Employee_Payslip_New_new(Session, page, myReportDocument, varDepartmentID, varEmployeeID, varIncludePayslipdetail, varSelectedMonth, varSelectedYear, varEmployeeCategoryID, out varHasRecords);
        }
        //Ensd sudhir

        //End 
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Information
      (
          System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                byte varSelectionTypeID,
                string varSelectionType,
                int varEmployeeID,
                int varCompanyID,
                int varOrganizationUnitID,
                string varOrgunitcode,
                string varOrgunit,
                int varWarehouseID,
                string varWarehouseCode,
                string varWarehouse,
                int varDepartmentID,
                string varDepartmentCode,
                string varDepartment,
                int varParentGradeID,
                string varGradeCode,
                string varGrade,
                int varParentJobID,
                string varJobCode,
                string varJob,
                int varParentPositionID,
                string varPositionCode,
                string varPosition,
                int varParentPayScaleID,
                string varPayScaleCode,
                string varPayScale,
                int varSalaryHeadID,
                string varSalaryHeadCode,
                string varSalaryHead,
                int varParentTimeTableID,
                string varTimeTableCode,
                string varTimeTable,
                DateTime varAsOnDate,
                bool varDisplayExEmployeeInfo,
                byte varExEmployeeDuration,
                string varDataSetName,
                string varTableName,
                DataSet varxmlText,
                bool varSuppress,
                int varNationalityID,
                int varQualificationID,
                string varNationality,
                string varQualification,
                string varQualificationCode
      )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Employee_Information(Session, page, myReportDocument, varSoftwareSubComponentID, varSelectionTypeID,
                varSelectionType, varEmployeeID, varCompanyID, varOrganizationUnitID, varOrgunitcode, varOrgunit, varWarehouseID, varWarehouseCode, varWarehouse,
                varDepartmentID, varDepartmentCode, varDepartment, varParentGradeID, varGradeCode, varGrade, varParentJobID, varJobCode, varJob, varParentPositionID,
                varPositionCode, varPosition, varParentPayScaleID, varPayScaleCode, varPayScale, varSalaryHeadID, varSalaryHeadCode, varSalaryHead, varParentTimeTableID,
                varTimeTableCode, varTimeTable, varAsOnDate, varDisplayExEmployeeInfo, varExEmployeeDuration, varDataSetName, varTableName, varxmlText, varSuppress, varNationalityID, varQualificationID
                , varNationality, varQualification, varQualificationCode);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Increment
   (
           System.Web.SessionState.HttpSessionState Session,
       Page page, ReportDocument myReportDocument,
       byte varSelectionTypeID,
       string varSelectionType,
       int varEmployeeID,
       int varOrganizationUnitID,
       string varOrganizationCode,
       string varOrganization,
       int varWarehouseID,
       string varWarehouseCode,
       string varWarehouse,
       int varDepartmentID,
       string varDepartmentCode,
       string varDepartment,
       int varParentGradeID,
       string varParentGradeCode,
       string varParentGrade,
       int varParentJobID,
       string varParentJobCode,
       string varParentJob,
       int varPositionID,
       string varPositionCode,
       string varPosition,
       DateTime varFromDate,
       DateTime varToDate,
       DateTime varAsOnDate,
       string varDataSetName,
       string varTableName,
       DataSet varxmlText,
       bool varHideHeaderFields
    )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Employee_Increment(Session, page, myReportDocument, varSelectionTypeID, varSelectionType, varEmployeeID,
        varOrganizationUnitID, varOrganizationCode, varOrganization, varWarehouseID, varWarehouseCode, varWarehouse, varDepartmentID, varDepartmentCode, varDepartment,
        varParentGradeID, varParentGradeCode, varParentGrade, varParentJobID, varParentJobCode, varParentJob, varPositionID, varPositionCode, varPosition, varFromDate, varToDate,
        varAsOnDate, varDataSetName, varTableName, varxmlText, varHideHeaderFields);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Document_Informantion
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varOrganizationUnitID,
                string varOrganizationUnitCode,
                string varOrganizationUnit,
                int varWarehouseID,
                string varWarehouseCode,
                string varWarehouse,
                int varDepartmentID,
                string varDepartmentCode,
                string varDepartment,
                int varGradeID,
                string varGradeCode,
                string varGrade,
                int varJobID,
                string varJobCode,
                string varJob,
                int varPositionID,
                string varPositionCode,
                string varPosition,
                byte varEmployeeSelectionTypeID,
                string varEmployeeSelectionType,
                int varEmployeeID,
                string varEmployeeCode,
                string varEmployee,
                byte varIdentificationSelectionTypeID,
                string varIdentificationSelectionType,
                int varIdentificationID,
                string varEmployeeDataSetName,
                string varEmployeeTableName,
                DataSet varEmployeexmlText,
                string varIdentificationDataSetName,
                string varIdentificationTableName,
                DataSet varIdentificationxmlText,
           string varSelectedMonth, string varSelectedYear
             )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Employee_Document_Informantion(Session, page, myReportDocument, varOrganizationUnitID, varOrganizationUnitCode, varOrganizationUnit, varWarehouseID, varWarehouseCode, varWarehouse, varDepartmentID, varDepartmentCode, varDepartment, varGradeID, varGradeCode, varGrade, varJobID, varJobCode, varJob, varPositionID, varPositionCode, varPosition, varEmployeeSelectionTypeID, varEmployeeSelectionType, varEmployeeID, varEmployeeCode, varEmployee, varIdentificationSelectionTypeID, varIdentificationSelectionType, varIdentificationID, varEmployeeDataSetName, varEmployeeTableName, varEmployeexmlText, varIdentificationDataSetName, varIdentificationTableName, varIdentificationxmlText
            , varSelectedMonth, varSelectedYear);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Attendance
    (
        Page page, ReportDocument myReportDocument,
        int varOrganizationUnitID,
        string varOrgunitcode,
        string varOrgunit,
        int varWarehouseID,
        string varWarehouseCode,
        string varWarehouse,
        int varDepartmentID,
        string varDepartmentcode,
        string varDepartment,
        int varGradeID,
        string varGradeCode,
        string varGrade,
        int varJObID,
        string varJobCode,
        string varJob,
        int varPositionID,
        string varPositionCode,
        string varPosition,
        byte varEmployeeSelectionTypeID,
        string varEmployeeSelectiontype,
        int varEmployeeID,
        DateTime varFromDate,
        DateTime varToDate,
        //DateTime varAsOnDate,
        string varEmployeeDataSetName,
        string varEmployeeTableName,
        DataSet varEmployeexmlText,
        bool varDisplayOnlyAsymmetrical,
        bool varHideHeaderField,
        byte varAttendanceTypeID,
        byte varTimeInTimeOutTypeID,
        string varAttendanceType,
        string varTimeInTimeOut
     )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Employee_Attendance(Session, page, myReportDocument, varOrganizationUnitID, varOrgunitcode, varOrgunit, varWarehouseID, varWarehouseCode, varWarehouse, varDepartmentID, varDepartmentcode, varDepartment, varGradeID, varGradeCode, varGrade, varJObID, varJobCode, varJob, varPositionID, varPositionCode, varPosition, varEmployeeSelectionTypeID, varEmployeeSelectiontype, varEmployeeID, varFromDate, varToDate, //varAsOnDate,
                varEmployeeDataSetName, varEmployeeTableName, varEmployeexmlText, varDisplayOnlyAsymmetrical, varHideHeaderField, varAttendanceTypeID, varTimeInTimeOutTypeID, varAttendanceType, varTimeInTimeOut);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Document_Expiry
     (
         System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
         bool varConsiderSystemConfig,
         DateTime varFromDate,
         DateTime varToDate,
         byte varLanguageID,
         string varLanguage,
         int varDocumentTypeUserDefineTypeID,
         byte varDocumentTypeSelectionTypeID,
         string varDocumentTypeSelectionType,
         string varDocumentTypeDataSetName,
         string varDocumentTypeTableName,
         DataSet varDocumentTypexmlText
     )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Document_Expiry(Session, page, myReportDocument, varConsiderSystemConfig, varFromDate, varToDate, varLanguageID, varLanguage, varDocumentTypeUserDefineTypeID, varDocumentTypeSelectionTypeID, varDocumentTypeSelectionType, varDocumentTypeDataSetName, varDocumentTypeTableName, varDocumentTypexmlText);
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Print_PaySlip
             (
             Page page, ReportDocument myReportDocument,
             int varDepartmentID,
             int varEmployeeID,
             string varSelectedMonth,
             string varSelectedYear
     )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Print_PaySlip(Session, page, myReportDocument, varDepartmentID, varEmployeeID, varSelectedMonth, varSelectedYear);
        }

        #region HR  // added by gokul
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_HR_Department_Register
           (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             int varDepartmentID
            )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.RPT_HR_Department_Register(Session, page, myReportDocument, varDepartmentID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MJobResponsibility
     (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID
      )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.HR_MJobResponsibility(Session, page, myReportDocument, (short)varSoftwareSubComponentID);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Assignment
              (
                  System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
                        int varEmployeeID
              )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Employee_Assignment(Session, page, myReportDocument, varEmployeeID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Vacation_Setup
    (
        System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,
        int varVacationID,
        int varReferenceID,
        int varOrganizationUnitID
    )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.Vacation_Setup(Session, page, myReportDocument, varVacationID, varReferenceID, varOrganizationUnitID);
        }
        #endregion


        [WebMethod]
        public DataSet RPT_PerformanceBonus_Report_Details(
           int varReportTypeID,
           DateTime varFromDate,
           DateTime varToDate,
           int varSituationID,
           int varDepartmentID,
           int varEmplyeeID,
          int varOrganizationUnitID
           )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.RPT_PerformanceBonus_Report_Details(varReportTypeID,
            varFromDate, varToDate, varSituationID, varDepartmentID, varEmplyeeID, varOrganizationUnitID);

        }
        [WebMethod]
        public DataSet HR_PayRoll_Masters(
             int varTypeID, int varEmployeeID, int varCategoryID,
                        int varSubCategoryID, int varGenderID, int varMaritalStatusID,
                        int varShiftID, int varDepartmentID, int varProcessID,
                        int varOrganizationUnitID, int varDesignationID, byte varShowWorkingEmp, int varSubCategory1ID,
                        DateTime FromDate, DateTime ToDate, string varMonthYear,int LoginCompanyID, int LoignUserID
            )
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.pg_HR_PayRoll_Masters(varTypeID, varEmployeeID, varCategoryID, varSubCategoryID, varGenderID,
             varMaritalStatusID, varShiftID, varDepartmentID, varProcessID, varOrganizationUnitID, varDesignationID, varShowWorkingEmp, varSubCategory1ID,
             FromDate, ToDate, varMonthYear, LoginCompanyID, LoignUserID);
        }

        [WebMethod]
        public DataSet HR_Bonus_and_LeaveSalary(int varTypeID, int varEmployeeID, int varCalenderID)
        {
            BL_Reports.Reports.Initialize_ClsHR_Reports();
            return BL_Reports.Reports.ClsHR_Reports.HR_Bonus_and_LeaveSalary(varTypeID, varEmployeeID, varCalenderID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TCommon_BacodePrint
       (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            int varRefdocID,
            int varRefdocReferenceID,
            byte varSituationID
       )
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.MM_TCommon_BacodePrint(Session, page, myReportDocument,
                (short)varSoftwareSubComponentID, varRefdocID, varRefdocReferenceID, varSituationID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Picklist(System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument, string TransactionNo)
        {
            BL_Reports.Reports.Initialize_ClsMM_Reports();
            return BL_Reports.Reports.ClsMM_Reports.Stock_Picklist(Session,page, myReportDocument,TransactionNo);
        }

        [WebMethod]
        public ReportDocument Ledger_Statement_Detail_Account_Activity_New_Export
        (
            System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             short varSoftwareSubComponent,
             short varReportTypeID,
             bool varShowPhaseWise,
             bool varIsConsolidated,
             bool varIsLedgerStatement,
             byte varNatureOfBusinessID,
             string varNatureOfBusiness,
             int varChartofaccountID,
             string varChartofaccountCode,
             string varChartofaccount,
             int varCompanyID,
             string varCompanyCode,
             string varCompany,
             byte varCurrencyID,
             int varGLAccountGroupID,
             string varGLAccountGroupCode,
             string varGLAccountGroup,
             int varGLAccountID,
             string varGLAccountCode,
             string varGLAccount,
             byte varSelectionType,
             string varSelection,
             DateTime varFromDate,
             DateTime varToDate,
             bool varIsAccountGroup,
             bool varIsLedgerGroup,
             bool varIncludeZeroBalance,
             bool varIndividualPages,
             bool varDisplayInformationInLocalCurrency,
             string varLedger_Stmt_Acct_ActyDataSetName,
             string varLedger_Stmt_Acct_ActyTableName,
             DataSet varLedger_Stmt_Acct_ActyxmlText,
             int varOrderby,
             bool varShowRemarkParticular,
            int varOrganizationunitID
 )
        {

            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            return BL_Reports.Reports.ClsAccounts_Reports.Ledger_Statement_Detail_Account_Activity_New_Export(Session, page, myReportDocument, varSoftwareSubComponent, varReportTypeID, varShowPhaseWise, varIsConsolidated, varIsLedgerStatement, varNatureOfBusinessID, varNatureOfBusiness, varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varCurrencyID, varGLAccountGroupID, varGLAccountGroupCode, varGLAccountGroup, varGLAccountID, varGLAccountCode, varGLAccount, varSelectionType, varSelection, varFromDate, varToDate, varIsAccountGroup, varIsLedgerGroup, varIncludeZeroBalance, varIndividualPages, varDisplayInformationInLocalCurrency, varLedger_Stmt_Acct_ActyDataSetName, varLedger_Stmt_Acct_ActyTableName, varLedger_Stmt_Acct_ActyxmlText, varOrderby, varShowRemarkParticular,
                    varOrganizationunitID);
        }
        [WebMethod]
        public DataSet GetLedgerDetails()
        {
            BL_Reports.Reports.Initialize_ClsAccounts_Reports();
            //return BL_Reports.Reports.ClsHR_Reports.pg_HR_PayRoll_Masters(varTypeID, varEmployeeID, varCategoryID, varSubCategoryID, varGenderID,
            // varMaritalStatusID, varShiftID, varDepartmentID, varProcessID, varOrganizationUnitID, varDesignationID, varShowWorkingEmp, varSubCategory1ID,
            // FromDate, ToDate, varMonthYear, LoginCompanyID, LoignUserID);
            return BL_Reports.Reports.ClsAccounts_Reports.GetLedgerDetails();
        }
    }
}
