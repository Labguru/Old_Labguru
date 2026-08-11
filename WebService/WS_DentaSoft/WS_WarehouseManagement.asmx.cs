//Checked 23/07/2010
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace WS_MetaCube
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class WS_WarehouseManagement : System.Web.Services.WebService
    {
        #region Get_Screen_Initial_Information

        [WebMethod]
        public DataSet Get_Screen_Initial_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID, byte varLoginLanguageID, int varLoginUserID, byte varRoleTypeID)
        {
            DataSet Sql_MyDataSet;
            BL_Common.Common clsCommon = new BL_Common.Common();

            Sql_MyDataSet = clsCommon.Get_Screen_Initial_Information(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varLoginUserID, varRoleTypeID);

            return Sql_MyDataSet;
        }

        #endregion

        //#region WM_MAssignWarehouseToCompany

        ////Grid New Code
        //[WebMethod]
        //public DataSet WM_MAssignWarehouseToCompany_Search_Detail_Information
        //(
        //    int varWarehouseID
        //)
        //{
        //    DataSet Sql_MyDataSet;           
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MAssignWarehouseToCompany();
        //    Sql_MyDataSet = BL_WarehouseManagement.WarehouseManagement.ClsWM_MAssignWarehouseToCompany.Search_Detail_Information_Company(Session, varWarehouseID);
        //    return Sql_MyDataSet;
        //}

        //[WebMethod]
        //public DataSet WM_MAssignWarehouseToCompany_Search_Detail_Information_OU
        //(
        //    int varWarehouseID,
        //    int varCompanyID
        //)
        //{
        //    DataSet Sql_MyDataSet;
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MAssignWarehouseToCompany();
        //    Sql_MyDataSet = BL_WarehouseManagement.WarehouseManagement.ClsWM_MAssignWarehouseToCompany.Search_Detail_Information_OU(Session, varWarehouseID, varCompanyID);
        //    return Sql_MyDataSet;
        //}

        //[WebMethod]
        //public DataSet WM_MAssignWarehouseToCompany_Search_Detail_Information_SourceWarehouse
        //(
        //    int varSourceWarehouseID,
        //    int varWarehouseID
        //)
        //{
        //    DataSet Sql_MyDataSet;
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MAssignWarehouseToCompany();
        //    Sql_MyDataSet = BL_WarehouseManagement.WarehouseManagement.ClsWM_MAssignWarehouseToCompany.Search_Detail_Information_SourceWarehouse(Session, varSourceWarehouseID, varWarehouseID);
        //    return Sql_MyDataSet;
        //}

        //[WebMethod]
        //public int WM_MAssignWarehouseToCompany_Save_Detail_Information
        //(
        //    int varWarehouseID,
        //    DataSet SQL_MyDataSet_Detail_Information
        //)
        //{
        //    int returnVal;
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MAssignWarehouseToCompany();
        //    returnVal = BL_WarehouseManagement.WarehouseManagement.ClsWM_MAssignWarehouseToCompany.Save_Detail_Information_Company(Session, varWarehouseID, SQL_MyDataSet_Detail_Information);
        //    return returnVal;
        //}

        //[WebMethod]
        //public int WM_MAssignWarehouseToCompany_DELETE
        //(
        //    int varWarehouseID,
        //    int varCompanyID
        //)
        //{
        //    int returnVal;
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MAssignWarehouseToCompany();
        //    returnVal = BL_WarehouseManagement.WarehouseManagement.ClsWM_MAssignWarehouseToCompany.Delete(varWarehouseID, varCompanyID);
        //    return returnVal;
        //}


        //[WebMethod]
        //public int WM_MAssignWarehouseToCompany_Save_Detail_Information_SourceWarehouse
        //(
        //   int varSourceWarehouseID,
        //   DataSet SQL_MyDataSet_SourceWarehouse_Detail_Information
        //)
        //{
        //    int returnVal;
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MAssignWarehouseToCompany();
        //    returnVal = BL_WarehouseManagement.WarehouseManagement.ClsWM_MAssignWarehouseToCompany.Save_Detail_Information_SourceWarehouse(Session, varSourceWarehouseID, SQL_MyDataSet_SourceWarehouse_Detail_Information);
        //    return returnVal;
        //}

        //#endregion

        //CHANGED BY HEMANT
        //#region WM_MStorageType

        //[WebMethod]
        //public int WM_MStorageType_Insert
        //    (
        //        int varWarehouseID,
        //        byte varPutawayStrategyID,
        //        byte varMixedStorageID,
        //        byte varCapacityCheckMethodID,
        //        byte varStockRemovalStrategyID,
        //        short varMailConfigurationID,
        //        string varCode,
        //        string varDescription,
        //        bool varStockConfirmation,
        //        bool varDestinationStorageBinChangedDuringConfirmation,
        //        bool varActiveCapacityCheck,
        //        bool varStockRemovalConfirmation,
        //        bool varAllowNegativeStock,
        //        bool varAutomaticNumberingSystem,
        //        out string varStorageTypeCode,
        //     DataSet SQL_MyDataSet_LanguageSetting_Information)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageType();
        //    return WS_WarehouseManagement.WarehouseManagement.ClsWM_MStorageType.Insert(Session, varWarehouseID, varPutawayStrategyID, varMixedStorageID, varCapacityCheckMethodID, varStockRemovalStrategyID, varMailConfigurationID, varCode, varDescription, varStockConfirmation, varDestinationStorageBinChangedDuringConfirmation, varActiveCapacityCheck, varStockRemovalConfirmation, varAllowNegativeStock, varAutomaticNumberingSystem, out varStorageTypeCode, SQL_MyDataSet_LanguageSetting_Information);
        //}

        //[WebMethod]
        //public int WM_MStorageType_Update
        //    (
        //        int varStorageTypeID,
        //        int varWarehouseID,
        //        byte varPutawayStrategyID,
        //        byte varMixedStorageID,
        //        byte varCapacityCheckMethodID,
        //        byte varStockRemovalStrategyID,
        //        short varMailConfigurationID,
        //        string varCode,
        //        string varDescription,
        //        bool varStockConfirmation,
        //        bool varDestinationStorageBinChangedDuringConfirmation,
        //        bool varActiveCapacityCheck,
        //        bool varStockRemovalConfirmation,
        //        bool varAllowNegativeStock,
        //        bool varAutomaticNumberingSystem,
        //    DataSet SQL_MyDataSet_LanguageSetting_Information)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageType();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageType.Update(Session, varStorageTypeID, varWarehouseID, varPutawayStrategyID, varMixedStorageID, varCapacityCheckMethodID, varStockRemovalStrategyID, varMailConfigurationID, varCode, varDescription, varStockConfirmation, varDestinationStorageBinChangedDuringConfirmation, varActiveCapacityCheck, varStockRemovalConfirmation, varAllowNegativeStock, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        //}

        //[WebMethod]
        //public int WM_MStorageType_Delete
        //    (int varStorageTypeID)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageType();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageType.Delete(varStorageTypeID);
        //}

        //[WebMethod]
        //public DataSet WM_MStorageType_Search
        //    (
        //        int varWarehouseID,
        //        byte varPutawayStrategyID,
        //        byte varMixedStorageID,
        //        byte varCapacityCheckMethodID,
        //        byte varStockRemovalStrategyID,
        //        short varMailConfigurationID,
        //        string varCode,
        //        string varDescription,
        //        bool varStockConfirmation,
        //        bool varDestinationStorageBinChangedDuringConfirmation,
        //        bool varActiveCapacityCheck,
        //        bool varStockRemovalConfirmation,
        //        bool varAllowNegativeStock,
        //        out SqlDataAdapter returnDataAdapter)
        //{
        //    DataSet Sql_MyDataSet;
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageType();
        //    Sql_MyDataSet = BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageType.Search(Session, varWarehouseID, varPutawayStrategyID, varMixedStorageID, varCapacityCheckMethodID, varStockRemovalStrategyID, varMailConfigurationID, varCode, varDescription, varStockConfirmation, varDestinationStorageBinChangedDuringConfirmation, varActiveCapacityCheck, varStockRemovalConfirmation, varAllowNegativeStock, out returnDataAdapter);
        //    return Sql_MyDataSet;
        //}

        //#endregion
        //CHANGED BY HEMANT

        //CHANGED BY HEMANT
        #region WM_MStorageSection

        [WebMethod]
        public int WM_MStorageSection_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                
                string varCode,
                string varDescription,
                bool varDeactivate,
               int varOrganizationUnitID,
               int varStorageLocationID,
                bool varAutomaticNumberingSystem,int varNumberingSystemID,
                out string varStorageSectionCode
              )
        {
            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageSection();
            return BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageSection.Insert(Session,  varCode, varDescription, varDeactivate, varOrganizationUnitID, varStorageLocationID, varAutomaticNumberingSystem, varNumberingSystemID,out varStorageSectionCode);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful WM_MStorageSection_QuickSearch
           (
            string varCode,
                    string varDescription,
                     Byte varSituationID, int LoginOrganizationUnitID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter)
        {
            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageSection();
            return BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageSection.QuickSearch_new(varCode, varDescription, varSituationID, LoginOrganizationUnitID, out returnDataSet, out returnDataAdapter);
        }
        [WebMethod]
        public int WM_MStorageSection_Update
            (
                int varStorageSectionID,
                string varCode,
                string varDescription,
                int varWarehouseID,
                bool varDeactivate,int varOrganizationUnitID, int varStorageLocationID,
                bool varAutomaticNumberingSystem
            )
        {
            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageSection();
            return BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageSection.Update(Session, varStorageSectionID, varCode, varDescription, varWarehouseID, varDeactivate, varOrganizationUnitID, varStorageLocationID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int WM_MStorageSection_Delete
            (int varStorageSectionID)
        {
            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageSection();
            return BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageSection.Delete(varStorageSectionID);
        }

         


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful WM_MStorageSection_Search
            (
                
                string varCode,
                string varDescription,
                bool varDeactivate, int varsituationID,int varouID,
                out DataSet returnDataset,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageSection();
            return BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageSection.Search(Session,  varCode, varDescription, varDeactivate, varsituationID, varouID, out returnDataset, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful WM_MStorageSection_QuickSearch
            (
                int varStorageSectionID,
                string varCodeDescription,
                int varWarehouseID,
                bool varStockIsManagedInStorageBin,
                bool varShowAllStockIsManagedInStorageBin,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageSection();
            return BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageSection.QuickSearch(Session, varStorageSectionID, varCodeDescription, varWarehouseID, varStockIsManagedInStorageBin, varShowAllStockIsManagedInStorageBin, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_StorageSection_Exit
            (
               int varStorageSectionID,
               Int16 varSituationID
            )
        {
            bool retValue;
            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageSection();
            retValue = BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageSection.Check_StorageSection_Exists(varStorageSectionID, varSituationID);
            return retValue;
        }

        [WebMethod]
        public bool WM_MStorageSection_Check_StorageSection_StorageBin_Exists
            (int varModuleID)
        {
            bool returnvalue;
            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageSection();
            returnvalue = BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageSection.Check_StorageSection_StorageBin_Exists(varModuleID);
            return returnvalue;
        }

        [WebMethod]
        public bool Check_WM_MStorageSection_Deactivate
            (
               int varStorageSectionID
            )
        {
            bool retValue;
            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageSection();
            retValue = BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageSection.Check_WM_MStorageSection_Deactivate(varStorageSectionID);
            return retValue;
        }

        [WebMethod]
        public bool Check_WM_mstoragesection_stockismanagedinstoragebin
            (
               int varStorageSectionID
            )
        {
            bool retValue;
            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageSection();
            retValue = BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageSection.Check_WM_mstoragesection_stockismanagedinstoragebin(varStorageSectionID);
            return retValue;
        }


        #endregion
        //CHANGED BY HEMANT

        //CHANGED BY HEMANT
        //#region WM_MStorageBin

        //[WebMethod]
        //public int WM_MStorageBin_Insert
        //    (
        //        int varNumberingSystemID,
        //        string varCode,
        //        string varDescription,
        //        bool varDeactivate,
        //        int varStorageSectionID,
        //        decimal varMaximumWeight,
        //        int varMaximumWeightUOMID,
        //        decimal varTotalCapacity,
        //        int varTotalCapacityUOMID,
        //        bool varAutomaticNumberingSystem,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information,
        //        out string varStorageBinCode
        //    )
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageBin();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageBin.Insert(Session, varNumberingSystemID, varCode, varDescription, varDeactivate,
        //    varStorageSectionID, varMaximumWeight, varMaximumWeightUOMID, varTotalCapacity, varTotalCapacityUOMID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varStorageBinCode);
        //}

        //[WebMethod]
        //public int WM_MStorageBin_Update
        //      (
        //        int varStorageBinId,
        //        string varCode,
        //        string varDescription,
        //        bool varDeactivate,
        //        int varStorageSectionID,
        //        decimal varMaximumWeight,
        //        int varMaximumWeightUOMID,
        //        decimal varTotalCapacity,
        //        int varTotalCapacityUOMID,
        //        bool varAutomaticNumberingSystem,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information
        //      )
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageBin();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageBin.Update(Session, varStorageBinId, varCode, varDescription, varDeactivate,
        //    varStorageSectionID, varMaximumWeight, varMaximumWeightUOMID, varTotalCapacity, varTotalCapacityUOMID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        //}

        //[WebMethod]
        //public int WM_MStorageBin_Delete
        //    (int varStorageBinID)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageBin();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageBin.Delete(varStorageBinID);
        //}

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful WM_MStorageBin_Search
        //    (
        //        string varCode,
        //        string varDescription,
        //        int varStorageSectionID,
        //        int varWarehouseID,
        //        bool varDeactivate,
        //        bool varShowAll,
        //        out DataSet returnDataSet,
        //        out SqlDataAdapter returnDataAdapter)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageBin();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageBin.Search(Session, varCode, varDescription, varStorageSectionID, varWarehouseID, varDeactivate, varShowAll, out returnDataSet, out returnDataAdapter);
        //}

        //[WebMethod]
        //public bool WM_MStorageBin_Check_MStorageBin_IsMapped
        //    (int varStorageBinID)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageBin();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageBin.Check_MStorageBin_IsMapped(varStorageBinID);
        //}

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful WM_MStorageBin_QuickSearch
        //    (
        //        int varStorageBinID,
        //        string varCodeDescription,
        //        int varStorageSectionID,
        //        bool varDeactivate,
        //        bool varShowAll,
        //        byte varSituationID,
        //        out SqlDataAdapter returnDataAdapter,
        //        out DataSet returnDataSet)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageBin();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageBin.QuickSearch(Session, varStorageBinID, varCodeDescription, varStorageSectionID, varDeactivate, varShowAll, varSituationID, out returnDataAdapter, out returnDataSet);
        //}

        //[WebMethod]
        //public bool Check_WM_MStorageBin_Deactivate
        //    (
        //       int varStorageBinID
        //    )
        //{
        //    bool retValue;
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageBin();
        //    retValue = BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageBin.Check_WM_MStorageBin_Deactivate(varStorageBinID);
        //    return retValue;
        //}

        //#endregion
        //CHANGED BY HEMANT

        //#region WM_TStockReceipt

        //[WebMethod]
        //public int WM_TStockReceipt_Insert
        //    (
        //         byte varTransactionTypeID,
        //        byte varStatusID,
        //        int varNumberingsystemID,
        //        string varTransactionNumber,
        //        DateTime varTransactionDate,
        //        string varReferenceEntryNo,
        //        DateTime varReferenceEntryDate,
        //        string varReversalTransactionnumber,
        //        DateTime varReversalTransactiondate,
        //        int varCompanyID,
        //        int varOrganizationUnitID,
        //        int varWarehouseID,
        //        short varRefDocSoftwareSubComponentID,
        //        int varRefDocID,
        //        int varRefDocReferenceID,
        //        string varParticulars,
        //        string varReversalRemark,
        //        bool varAutomaticNumberingSystem,
        //        bool varIsAuthorize,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information,
        //        out string varStockReceiptTransactionNumber
        //    )
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockReceipt();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockReceipt.Insert(Session, varTransactionTypeID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNo,
        //    varReferenceEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varCompanyID, varOrganizationUnitID, varWarehouseID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varParticulars, varReversalRemark, varAutomaticNumberingSystem, varIsAuthorize,
        //    SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varStockReceiptTransactionNumber);
        //}

        //[WebMethod]
        //public int WM_TStockReceipt_Update
        //    (int varStockReceiptID,
        //        int varReferenceID,
        //        byte varTransactionTypeID,
        //        string varStockReceiptTransactionNumber,
        //        DateTime varTransactionDate,
        //        string varReferenceEntryNo,
        //        DateTime varReferenceEntryDate,
        //        short varRefDocSoftwareSubComponentID,
        //        int varRefDocID,
        //        int varRefDocReferenceID,
        //        string varParticulars,
        //        bool varAutomaticNumberingSystem,
        //        bool varUpdateReferenceData,
        //        bool varIsAuthorize,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockReceipt();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockReceipt.Update(Session, varStockReceiptID, varReferenceID,
        //    varTransactionTypeID, varStockReceiptTransactionNumber, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate,
        //    varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varParticulars,
        //    varAutomaticNumberingSystem, varUpdateReferenceData, varIsAuthorize,
        //    SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        //}

        //[WebMethod]
        //public int WM_TStockReceipt_Delete
        //(
        //    int varSoftwareSubComponentID,
        //    int varStockReceiptID,
        //    int varReferenceID)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockReceipt();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockReceipt.Delete(varSoftwareSubComponentID, varStockReceiptID, varReferenceID);
        //}

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful WM_TStockReceipt_Search
        //    (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
        //    int varStockReceiptID,
        //    byte varTransactionTypeID,
        //    byte varStatusID,
        //    int varNumberingsystemID,
        //    string varStockReceiptTransactionNumber,
        //    DateTime varTransactionDate,
        //    string varReferenceEntryNo,
        //    DateTime varReferenceEntryDate,
        //    string varReversalTransactionnumber,
        //    DateTime varReversalTransactiondate,
        //    int varCompanyID,
        //    int varOrganizationUnitID,
        //    int varWarehouseID,
        //    short varRefDocSoftwareSubComponentID,
        //    int varRefDocID,
        //    int varRefDocReferenceID,
        //    string varParticulars,
        //    string varReversalRemark,
        //    out DataSet returnDataSet,
        //    out SqlDataAdapter returnDataAdapter)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockReceipt();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockReceipt.Search(Session, (short)varSoftwareSubComponentID, varStockReceiptID,
        //        varTransactionTypeID, varStatusID, varNumberingsystemID, varStockReceiptTransactionNumber, varTransactionDate, varReferenceEntryNo,
        //        varReferenceEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varCompanyID, varOrganizationUnitID, varWarehouseID, varRefDocSoftwareSubComponentID,
        //        varRefDocID, varRefDocReferenceID, varParticulars, varReversalRemark, out returnDataSet, out returnDataAdapter);
        //}

        //[WebMethod]
        //public DataSet WM_TStockReceipt_Search_Detail_Information
        //    (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
        //        int varStockReceiptDetailID,
        //        int varReferenceID,
        //        int varStockReceiptID,
        //        byte varTransactionTypeID,
        //        int varCompanyID,
        //        int varOrganizationUnitID,
        //        int varWarehouseID,
        //        bool varGetDetail,
        //        short varRefDocSoftwareSubComponentID,
        //        int varRefDocID,
        //        int varRefDocReferenceID,
        //        byte varSituationID)
        //{
        //    DataSet Sql_MyDataSet;
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockReceipt();
        //    Sql_MyDataSet = BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockReceipt.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varStockReceiptDetailID, varStockReceiptID, varReferenceID, varTransactionTypeID, varCompanyID, varOrganizationUnitID, varWarehouseID,
        //    varGetDetail, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varSituationID);
        //    return Sql_MyDataSet;
        //}

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful WM_TStockReceipt_QuickSearch
        //    (
        //        BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
        //        int varCompanyID,
        //        int varOrganizationUnitID,
        //        int varWarehouseID,
        //        int varStockReceiptID,
        //        int varTransactionTypeID,
        //        byte varStatusID,
        //        string varTransactionnumber,
        //        byte varSituationID,
        //        out SqlDataAdapter returnDataAdapter,
        //        out DataSet returnDataSet
        //        )
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockReceipt();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockReceipt.QuickSearch(Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varStockReceiptID, varTransactionTypeID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out returnDataSet);
        //}

        //[WebMethod]
        //public byte WM_TStockReceipt_SavingValidations
        //    (
        //       int varCompanyID,
        //       int varWarehouseID,
        //       int varOrganizationUnitID,
        //       int varReferenceID,
        //       short varRefDocTypeID,
        //       int varRefDocID,
        //       int varRefDocReferenceID,
        //       DateTime varRefDocDate,
        //       DateTime varTransactionDate,
        //       int varLoginFinancialYearID,
        //       byte varCurrencyID
        //    )
        //{
        //    BL_Finance.Finance.Initialize_ClsFI_MCompany();
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
        //    BL_Logistic.Logistic.Initialize_ClsLO_MOrganizationUnit();
        //    BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();

        //    if (varCompanyID != 0)
        //    {
        //        if (BL_Finance.Finance.ClsFI_MCompany.Check_FI_MCompany_Deactivate(varCompanyID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
        //        }
        //    }

        //    if (varOrganizationUnitID != 0)
        //    {
        //        if (BL_Logistic.Logistic.ClsLO_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
        //        }
        //    }
        //    if (varWarehouseID != 0)
        //    {
        //        if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse;
        //        }
        //        if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_mwarehouse_company_mapped_And_Unlocked(varWarehouseID, varCompanyID) == false)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked;
        //        }
        //    }

        //    if (varRefDocTypeID != 0 && varRefDocID != 0)
        //    {
        //        // reference not valid...
        //        if (BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockReceipt.Check_For_TStockReceipt(0, 0, varRefDocTypeID, varRefDocID, varRefDocReferenceID, 0, 0, 0, "", 0, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == false)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
        //        }

        //        // reference doc date must not be greater than transaction date............
        //        if (varRefDocDate.Date > varTransactionDate.Date)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
        //        }
        //    }

        //    if (varRefDocTypeID == 0)
        //    {
        //        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination, Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Unplanned_Receipt), varReferenceID, varLoginFinancialYearID, varCompanyID, varWarehouseID, varOrganizationUnitID, varCurrencyID, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
        //        }
        //    }

        //    if ((varRefDocTypeID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)) || (varRefDocTypeID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice)))
        //    {
        //        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination, Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Purchase_Suspense), varReferenceID, varLoginFinancialYearID, varCompanyID, varWarehouseID, varOrganizationUnitID, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive;
        //        }
        //    }

        //    return 0;
        //}

        //[WebMethod]
        //public byte MM_TSTOCKRECEIPT_REVERSAL_VALIDATION
        //    (
        //       int varStockReceiptID,
        //       int varStockReceiptReferenceID,
        //       short varRefDocSOftwaresubcomponentid,
        //       decimal varReceiptUnits,
        //       int varCompanyID,
        //       int varOrganizationUnitID,
        //       int varWarehouseID,
        //       int varItemID,
        //       int varStorageLocationID,
        //       int varStorageSectionID,
        //       int varStorageBinID,
        //       int varUOMID,
        //       byte varStockTypeID,
        //       byte varStockSubTypeID,
        //       byte varStockStatusID,
        //       DateTime varInvoiceDate,
        //       int varReferenceID
        //    )
        //{

        //    //For Allow Negative Stock
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();

        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    if (varItemID != 0)
        //    {
        //        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
        //        decimal varTotalStock = 0;
        //        decimal varCostPerItem = 0;

        //        SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, varStorageLocationID, varStorageSectionID, varStorageBinID, varItemID, varUOMID, varStockTypeID, varStockSubTypeID, varStockStatusID, out varTotalStock, out varCostPerItem);

        //        if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            if (Convert.ToDecimal(varReceiptUnits) > varTotalStock)
        //            {
        //                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
        //                {
        //                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
        //                }
        //            }

        //        }

        //    }

        //    if (BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockReceipt.Check_For_TStockReceipt(varStockReceiptID, varStockReceiptReferenceID, varRefDocSOftwaresubcomponentid, 0, 0, 0, 0, 0, "", 0, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) != false)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
        //    }



        //    return 0;
        //}

        //[WebMethod]
        //public byte WM_TStockReceipt_SavingValidations_Detail
        //    (
        //       DateTime varTransactionDate,
        //       int varCompanyID,
        //       int varItemID,
        //       int varUOMID,
        //       int varStoargeLocationID,
        //       int varStorageSectionID,
        //       int varStorageBinID,
        //       byte varStockSubTypeID,
        //       byte varStockStatusID,
        //       int varWarehouseID,
        //       int varOrganizationUnitID,
        //       short varRefDocTypeID,
        //       int varRefDocID,
        //       int varRefDocReferenceID,
        //       int varRefDocDetailID,
        //       byte varItemNatureID,
        //       string varItem,
        //       byte varStockTypeID,
        //       decimal varUnits
        //    )
        //{
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageSection();
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageBin();


        //    if (varItemID != 0)
        //    {
        //        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item;
        //        }

        //        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item;
        //        }

        //        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked;
        //        }
        //    }
        //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure;
        //    }
        //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible;
        //    }
        //    if (varWarehouseID == 0)
        //    {
        //        if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varStoargeLocationID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location;
        //        }
        //    }
        //    else
        //    {
        //        if (varStorageSectionID == 0)
        //        {
        //            if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_mwarehouse_stockismanagedinsubdivison(varWarehouseID) == true)
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_StorageSection;
        //            }
        //        }
        //        else
        //        {
        //            if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageSection.Check_WM_MStorageSection_Deactivate(varStorageSectionID) == true)
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section;
        //            }
        //        }
        //        if (varStorageBinID == 0)
        //        {
        //            if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageSection.Check_WM_mstoragesection_stockismanagedinstoragebin(varStorageSectionID) == true)
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_StorageBin;
        //            }
        //        }
        //        else
        //        {
        //            if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageBin.Check_WM_MStorageBin_Deactivate(varStorageBinID) == true)
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Bin;
        //            }
        //        }
        //    }

        //    if (varRefDocTypeID != 0 && varRefDocID != 0)
        //    {
        //        if (BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockReceipt.Check_For_TStockReceipt(0, 0, varRefDocTypeID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varItemNatureID, varItemID, varItem, varUOMID, varStockTypeID, varStockSubTypeID, varStockStatusID, varUnits, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three)) == false)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
        //        }
        //        if (BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockReceipt.Check_For_TStockReceipt(0, 0, varRefDocTypeID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varItemNatureID, varItemID, varItem, varUOMID, varStockTypeID, varStockSubTypeID, varStockStatusID, varUnits, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
        //        }
                
        //    }

        //    return 0;
        //}


        //#endregion

        //CHANGED BY HEMANT
        #region WM_MWarehouse

        [WebMethod]
        public int WM_MWarehouse_Insert
            (
                string varCode,
                string varDescription,
               
              
                
                bool varDeactivate,
                bool varAutomaticNumberingSystem,
               
                out string varWarehouseCode
                )
        {
            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            return BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Insert(Session,
            varCode, varDescription,varDeactivate,
            varAutomaticNumberingSystem,  out varWarehouseCode);
        }

        [WebMethod]
        public int WM_MWarehouse_Update
            (
                int varWarehouseID,
                string varCode,
                string varDescription,
                
               
                bool varDeactivate,
                bool varAutomaticNumberingSystem
                
                )
        {
            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            return BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Update(Session, varWarehouseID, varCode,
            varDescription,   varDeactivate, varAutomaticNumberingSystem   );
        }

        [WebMethod]
        public int WM_MWarehouse_Delete
            (int varWarehouseID)
        {
            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            return BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Delete(varWarehouseID);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Warehouse_QuickSearch
           (
            string varCode,
                    string varDescription,
                     Byte varSituationID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter)
        {
            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            return BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.QuickSearch(varCode, varDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful WM_MWarehouse_Search
            (
                int varWarehouseID,
                string varCode,
                string varDescription,               
                bool varDeactivate, int varsituationID ,
                out DataSet returnDataset,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            return BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Search(Session, varWarehouseID, varCode, varDescription,   varDeactivate, varsituationID,out returnDataset, out returnDataAdapter);

        }

         

        [WebMethod]
        public bool Check_warehouse_Exit
            (
               int varWarehouseID,
               Int16 varSituationID
            )
        {
            bool retValue;
            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            retValue = BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_Warehouse_Exists(varWarehouseID, varSituationID);
            return retValue;
        }
        [WebMethod]
        public bool Check_WM_mwarehouse_stockismanagedinsubdivison
            (
               int varWarehouseID
            )
        {
            bool retValue;
            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            retValue = BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_mwarehouse_stockismanagedinsubdivison(varWarehouseID);
            return retValue;
        }

        [WebMethod]
        public bool Check_WM_MWarehouse_Deactivate
            (
               int varWarehouseID
            )
        {
            bool retValue;
            BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            retValue = BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID);
            return retValue;
        }

        #endregion
        //CHANGED BY HEMANT

        //Checked 23/07/2010
        //CHANGED BY HEMANT
        //#region WM_TStockissue

        //[WebMethod]
        //public int WM_TStockissue_Insert
        //    (byte varTransactionTypeID,
        //        byte varStatusID,
        //        int varNumberingsystemID,
        //        string varTransactionNumber,
        //        DateTime varTransactionDate,
        //        string varReferenceEntryNo,
        //        DateTime varReferenceEntryDate,
        //        int varCompanyID,
        //        int varOrganizationUnitID,
        //        int varWarehouseID,
        //        int varRefDocSoftwareSubComponentID,
        //        int varRefDocID,
        //        int varRefDocReferenceID,
        //        string varReversalTransactionNumber,
        //        DateTime varReversalTransactionDate,
        //        string varRemark,
        //        string varReversalRemark,
        //        bool varAutomaticNumberingSystem,
        //        bool varIsAuthorize,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information,
        //        out string varStockIssueTransactionNumber
        //    )
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockIssue();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockIssue.Insert(Session, varTransactionTypeID, varStatusID, varNumberingsystemID,
        //                                                varTransactionNumber, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varCompanyID,
        //                                                varOrganizationUnitID, varWarehouseID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID,
        //                                                varReversalTransactionNumber, varReversalTransactionDate,
        //                                                varRemark, varReversalRemark, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information,
        //                                                SQL_MyDataSet_LanguageSetting_Information, out varStockIssueTransactionNumber);
        //}

        //[WebMethod]
        //public int WM_TStockissue_Update
        //    (int varStockIssueID,
        //        int varReferenceID,
        //        byte varTransactionTypeID,
        //        string varStockIssueTransactionNumber,
        //        DateTime varTransactionDate,
        //        string varReferenceEntryNo,
        //        DateTime varReferenceEntryDate,
        //        short varRefDocSoftwareSubComponentID,
        //        int varRefDocID,
        //        int varRefDocReferenceID,
        //        string varRemark,
        //        bool varAutomaticNumberingSystem,
        //        bool varUpdateReferenceData,
        //        bool varIsAuthorize,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockIssue();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockIssue.Update(Session, varStockIssueID, varReferenceID, varTransactionTypeID,
        //                                                varStockIssueTransactionNumber, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate,
        //                                                varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRemark, varAutomaticNumberingSystem,
        //                                                varUpdateReferenceData, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        //}

        //[WebMethod]
        //public int WM_TStockissue_Delete
        //(
        //    int varStockIssueID,
        //    int varReferenceID
        //)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockIssue();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockIssue.Delete(varStockIssueID, varReferenceID);
        //}

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful WM_TStockissue_Search
        //    (   
        //        short varSoftwareSubComponentID,
        //        int varStockIssueID,
        //        byte varTransactionTypeID,
        //        byte varStatusID,
        //        int varNumberingsystemID,
        //        string varStockIssueTransactionNumber,
        //        DateTime varTransactionDate,
        //        string varReferenceEntryNo,
        //        string varReversalTransactionNumber,
        //        DateTime varReversalTransactionDate,
        //        DateTime varReferenceEntryDate,
        //        int varCompanyID,
        //        int varOrganizationUnitID,
        //        int varWarehouseID,
        //        short varRefDocSoftwareSubComponentID,
        //        int varRefDocID,
        //        int varRefDocReferenceID,
        //        string varRemark,
        //        string varReversalRemark,
        //        out DataSet returnDataSet,
        //        out SqlDataAdapter returnDataAdapter)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockIssue();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockIssue.Search(Session, varSoftwareSubComponentID, varStockIssueID, varTransactionTypeID, varStatusID,
        //                                                            varNumberingsystemID, varStockIssueTransactionNumber, varTransactionDate, varReferenceEntryNo,
        //                                                            varReversalTransactionNumber, varReversalTransactionDate,
        //                                                            varReferenceEntryDate, varCompanyID, varOrganizationUnitID, varWarehouseID, varRefDocSoftwareSubComponentID,
        //                                                            varRefDocID, varRefDocReferenceID, varRemark, varReversalRemark, out  returnDataSet, out returnDataAdapter);
        //}

        //[WebMethod]
        //public DataSet WM_TStockissue_Search_Detail_Information
        //    (short varSoftwaresubComponentID,
        //        int varStockIssueDetailID,
        //        int varStockIssueID,
        //        int varReferenceID,
        //        byte varTransactionTypeID,
        //        int varCompanyID,
        //        int varOrganizationUnitID,
        //        int varWarehouseID,
        //        bool varGetDetail,
        //        short varRefDocSoftwareSubComponentID,
        //        int varRefDocID,
        //        int varRefDocReferenceID,
        //         byte varSituationID)
        //{
        //    DataSet Sql_MyDataSet;
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockIssue();
        //    Sql_MyDataSet = BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockIssue.Search_Detail_Information(Session, varSoftwaresubComponentID, varStockIssueDetailID, varStockIssueID, varReferenceID, varTransactionTypeID, varCompanyID,
        //                                                                    varOrganizationUnitID, varWarehouseID, varGetDetail, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varSituationID);
        //    return Sql_MyDataSet;
        //}

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful WM_TStockIssue_QuickSearch
        //    (
        //        short varSoftwareSubComponentID,
        //        int varCompanyID,
        //        int varWarehouseID,
        //        int varStockIssueID,
        //        byte varStatusID,
        //        byte varTransactionTypeID,
        //        string varTransactionnumber,
        //        byte varSituationID,
        //        out SqlDataAdapter returnDataAdapter,
        //        out DataSet returnDataSet)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockIssue();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockIssue.QuickSearch(Session, varSoftwareSubComponentID, varCompanyID, varWarehouseID, varStockIssueID,
        //                                                            varStatusID, varTransactionTypeID, varTransactionnumber, varSituationID, out returnDataAdapter, out returnDataSet);
        //}

        //[WebMethod]
        //public byte WM_TStockIssue_ReversalValidations
        //    (
        //        int varStockIssueID,
        //        int varStockIssueReferenceID,
        //        short varRefDocSoftwaresubcomponentid
        //    )
        //{
        //    if (BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockIssue.Check_For_TStockIssue(varStockIssueID, varStockIssueReferenceID, varRefDocSoftwaresubcomponentid, 0, 0, 0, 0, 0, "", 0, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour;
        //    }

        //    return 0;

        //}
        //[WebMethod]
        //public byte WM_TStockIssue_SavingValidations
        //    (
        //        int varLoginFinancialYearID,
        //        int varCompanyID,
        //        int varWarehouseID,
        //        int varOrganizationUnitID,
        //        DateTime varTransactionDate,
        //        byte varCurrencyID,
        //        int varReferenceID,
        //        short varRefDocTypeID,
        //        int varRefDocID,
        //        int varRefDocReferenceID,
        //        DateTime varRefDocDate,
        //        bool varForOnlyAuthorize
        //    )
        //{
        //    BL_Finance.Finance.Initialize_ClsFI_MCompany();
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
        //    BL_Logistic.Logistic.Initialize_ClsLO_MOrganizationUnit();
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
        //    BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockIssue();

        //    if (varForOnlyAuthorize == true)
        //    {
        //        if (varCompanyID != 0)
        //        {
        //            if (BL_Finance.Finance.ClsFI_MCompany.Check_FI_MCompany_Deactivate(varCompanyID) == true)
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
        //            }
        //        }
        //    }

        //    if (varOrganizationUnitID != 0)
        //    {
        //        if (BL_Logistic.Logistic.ClsLO_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
        //        }
        //    }

        //    if (varWarehouseID != 0)
        //    {
        //        if (varForOnlyAuthorize == true)
        //        {
        //            if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse;
        //            }
        //        }

        //        if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_mwarehouse_company_mapped_And_Unlocked(varWarehouseID, varCompanyID) == false)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked;
        //        }
        //    }

        //    if (varForOnlyAuthorize == true)
        //    {
        //        if (varRefDocTypeID == 0)
        //        {
        //            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination, Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Unplanned_Issue), varReferenceID, varLoginFinancialYearID, varCompanyID, varWarehouseID, varOrganizationUnitID, varCurrencyID, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
        //            }
        //        }

        //        if (varRefDocTypeID != 0)
        //        {
        //            if (BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockIssue.Check_For_TStockIssue(0, 0, varRefDocTypeID, varRefDocID, varRefDocReferenceID, 0, 0, 0, "", 0, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == false)
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
        //            }

        //            if (varRefDocDate.Date > varTransactionDate.Date)
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
        //            }
        //        }
        //    }

        //    return 0;
        //}
        //public byte WM_TStockIssue_SavingValidations_Detail
        //    (
        //       int varItemID,
        //       int varUOMID,
        //       byte varStockTypeID,
        //       byte varStockSubTypeID,
        //       byte varStockStatusID,
        //       short varRefDocTypeID,
        //       int varRefDocID,
        //       int varRefDocReferenceID,
        //       int varRefDocDetailID,
        //       byte varItemNatureID,
        //       string varItem,
        //       decimal varUnits
        //    )
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockIssue();
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            
        //    if (varRefDocTypeID != 0 && varRefDocID != 0)
        //    {
        //        if (BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockIssue.Check_For_TStockIssue(0, 0, Convert.ToInt16(varRefDocTypeID), varRefDocID,varRefDocReferenceID, varRefDocDetailID, varItemNatureID, varItemID, varItem, varUOMID,varStockTypeID, varStockSubTypeID,varStockStatusID,varUnits, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three)) == false)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree;
        //        }
        //        if (BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockIssue.Check_For_TStockIssue(0, 0, Convert.ToInt16(varRefDocTypeID), varRefDocID, varRefDocReferenceID, varRefDocDetailID, varItemNatureID, varItemID, varItem, varUOMID, varStockTypeID, varStockSubTypeID, varStockStatusID, varUnits, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight;
        //        }
        //    }

        //    return 0;
        //}


        //#endregion
        //CHANGED BY HEMANT

        //#region WM_TStockReturn


        //[WebMethod]
        //public int WM_TStockReturn_Insert
        //    (
        //        BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
        //        byte varStatusID,
        //        int varNumberingsystemID,
        //        string varTransactionnumber,
        //        DateTime varTransactiondate,
        //        string varReferenceEntryNumber,
        //        DateTime varEntryDate,
        //        int varCompanyID,
        //        int varWarehouseID,
        //        short varRefDocSoftwareSubComponentID,
        //        int varRefDocID,
        //        int varRefDocReferenceID,
        //        string varRemark,
        //        bool varAutomaticNumberingSystem,
        //        out string varStockReturnTransactionNumber,
        //        out int varStockReturnID,
        //        out int varStockReturnReferenceID,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_ItemAttribute_Information,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information,
        //        bool varAuthorize
        //    )
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockReturn();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockReturn.Insert(Session, (short)varSoftwareSubComponentID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varCompanyID, varWarehouseID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRemark, varAutomaticNumberingSystem, out varStockReturnTransactionNumber, out varStockReturnID, out varStockReturnReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ItemAttribute_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        //}

        //[WebMethod]
        //public int WM_TStockReturn_Update
        //    (
        //        BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
        //        int varStockReturnID,
        //        int varReferenceID,
        //        string varTransactionnumber,
        //        DateTime varTransactiondate,
        //        string varReferenceEntryNumber,
        //        DateTime varEntryDate,
        //        string varRemark,
        //        bool varAutomaticNumberingSystem,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_ItemAttribute_Information,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information,
        //        bool varAuthorize
        //    )
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockReturn();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockReturn.Update(Session, (short)varSoftwareSubComponentID, varStockReturnID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ItemAttribute_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        //}
        //[WebMethod]
        //public int WM_TStockReturn_Delete
        //    (int varStockReturnID,
        //        int varReferenceID)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockReturn();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockReturn.Delete(varStockReturnID, varReferenceID);
        //}

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful WM_TStockReturn_Search
        //    (
        //        BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
        //        int varStockReturnID,
        //        byte varStatusID,
        //        int varNumberingsystemID,
        //        string varTransactionnumber,
        //        DateTime varTransactiondate,
        //        string varReferenceEntryNumber,
        //        DateTime varEntryDate,
        //        int varCompanyID,
        //        int varWarehouseID,
        //        short varRefDocSoftwareSubComponentID,
        //        int varRefDocID,
        //        int varRefDocReferenceID,
        //        string varRemark,
        //        out DataSet returnDataSet,
        //        out SqlDataAdapter returnDataAdapter
        //    )
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockReturn();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockReturn.Search(Session, (short)varSoftwareSubComponentID, varStockReturnID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varCompanyID, varWarehouseID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRemark, out returnDataSet, out returnDataAdapter);
        //}

        //[WebMethod]
        //public DataSet WM_TStockReturn_Search_Detail_Information
        //    (
        //        BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
        //        int varStockReturnDetailID,
        //        int varReferenceID,
        //        int varStockReturnID,
        //        int varCompanyID,
        //        int varWarehouseID,
        //        bool varGetDetail,
        //        short varRefDocSoftwareSubComponentID,
        //        int varRefDocID,
        //        int varRefDocReferenceID
        //    )
        //{
        //    DataSet Sql_MyDataSet;
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockReturn();
        //    Sql_MyDataSet = BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockReturn.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varStockReturnDetailID, varReferenceID, varStockReturnID, varCompanyID, varWarehouseID, varGetDetail, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID);
        //    return Sql_MyDataSet;
        //}

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful WM_TStockReturn_QuickSearch
        //    (
        //        BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
        //        int varCompanyID,
        //        int varWarehouseID,
        //        int varStockReturnID,
        //        byte varStatusID,
        //        string varTransactionnumber,
        //        short varRefDocSoftwaresubcomponentID,
        //        byte varSituationID,
        //        out SqlDataAdapter returnDataAdapter,
        //        out DataSet Sql_MyDataSet
        //)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_TStockReturn();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_TStockReturn.QuickSearch(Session, (short)varSoftwareSubComponentID, varCompanyID, varWarehouseID, varStockReturnID, varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID,
        //         varSituationID, out returnDataAdapter, out Sql_MyDataSet);
        //}

        //#endregion

        //CHANGED BY HEMANT
        //#region WM_MWarehousePlanning

        //[WebMethod]
        //public int WM_MWarehousePlanning_Save_Detail_Information
        //(
        //    int varWarehouseID,
        //    DataSet SQL_MyDataSet_Detail_Information)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehousePlanning();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehousePlanning.Save_Detail_Information(Session, varWarehouseID, SQL_MyDataSet_Detail_Information);
        //}


        //[WebMethod]
        //public DataSet WM_MWarehousePlanning_Search_Detail_Information
        //    (int varWarehouseID)
        //{
        //    DataSet Sql_MyDataSet;
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehousePlanning();
        //    Sql_MyDataSet = BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehousePlanning.Search_Detail_Information(varWarehouseID);
        //    return Sql_MyDataSet;
        //}

        //[WebMethod]
        //public int WM_MWarehousePlanning_Save_Storage_Detail_Information
        //(
        //    int varCompanyID,
        //    int varWarehouseID,
        //    DataSet SQL_MyDataSet_Detail_Information)
        //{
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehousePlanning();
        //    return BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehousePlanning.Save_Storage_Detail_Information(Session, varCompanyID, varWarehouseID, SQL_MyDataSet_Detail_Information);
        //}

        //[WebMethod]
        //public DataSet WM_MWarehousePlanning_Search_Storage_Detail_Information
        //    (
        //         int varStorageSectionBinID,
        //         int varWarehouseID,
        //         int varCompanyID
        //    )
        //{
        //    DataSet Sql_MyDataSet;
        //    BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehousePlanning();
        //    Sql_MyDataSet = BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehousePlanning.Search_Storage_Detail_Information(Session, varStorageSectionBinID, varWarehouseID, varCompanyID);
        //    return Sql_MyDataSet;
        //}

        //#endregion
        //CHANGED BY HEMANT

    }
}
