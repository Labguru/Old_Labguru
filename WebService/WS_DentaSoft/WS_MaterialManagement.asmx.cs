using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using BL_Common;

namespace WS_DentaSoft
{
    public class WS_MaterialManagement : System.Web.Services.WebService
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

        //public DataTable Get_Common_I18N_Information
        //    (short varSoftwareSubComponentID)
        //{
        //    DataTable Sql_MyDataTable;
        //    BL_Common.Common clsCommon = new BL_Common.Common();

        //    Sql_MyDataTable = clsCommon.Get_Common_I18N_Information(Session, varSoftwareSubComponentID);

        //    return Sql_MyDataTable;
        //}


        #endregion

        ////Checked 24/07/2010

        #region MM_MPointScoring

        [WebMethod]
        public int MM_MPointScoring_Insert
            (
                string varCode,
                string varDescription,
                int varPurchasingOrganizationID,
                bool varAutomaticNumberingSystem,
                out string varPointScoringCode)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPointScoring();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPointScoring.Insert(Session, varCode, varDescription, varPurchasingOrganizationID, varAutomaticNumberingSystem, out varPointScoringCode);
        }

        [WebMethod]
        public int MM_MPointScoring_Update
            (
                int varPointScoringID,
                string varCode,
                string varDescription,
                int varPurchasingOrganizationID,
                bool varAutomaticNumberingSystem)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPointScoring();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPointScoring.Update(Session, varPointScoringID, varCode, varDescription, varPurchasingOrganizationID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int MM_MPointScoring_Delete
            (int varPointScoringID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPointScoring();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPointScoring.Delete(varPointScoringID);
        }

        [WebMethod]
        public DataSet MM_MPointScoring_Search
            (
                string varCode,
                string varDescription,
                int varPurchasingOrganizationID,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPointScoring();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MPointScoring.Search(Session, varCode, varDescription, varPurchasingOrganizationID, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        #endregion

        #region MM_MProcedure

        [WebMethod]
        public int MM_MProcedure_Insert
            (
                byte varBatchApplicationTypeID,
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                out string varProcedureCode)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MProcedure();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MProcedure.Insert(Session, varBatchApplicationTypeID, varCode, varDescription, varAutomaticNumberingSystem, out varProcedureCode);
        }

        [WebMethod]
        public int MM_MProcedure_Update
            (
                int varProcedureID,
                byte varBatchApplicationTypeID,
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MProcedure();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MProcedure.Update(Session, varProcedureID, varBatchApplicationTypeID, varCode, varDescription, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int MM_MProcedure_Delete
            (int varProcedureID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MProcedure();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MProcedure.Delete(varProcedureID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MProcedure_Search
            (
                byte varBatchApplicationTypeID,
                string varCode,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MProcedure();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MProcedure.Search(Session, varBatchApplicationTypeID, varCode, varDescription, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region MM_MItem_Configuration

        [WebMethod]
        public DataSet MM_MItem_Configuration_OU_Search
            (
                int varItemID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_Configuration();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_Configuration.Search_Detail_Information_OU(Session, varItemID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public DataSet MM_MItem_Configuration_WH_Search
            (
                int varItemID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_Configuration();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_Configuration.Search_Detail_Information_WH(Session, varItemID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public int MM_MItem_Configuration_OU_Save
            (
                int varItemID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_Information_warehouse
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_Configuration();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_Configuration.SaveDetailInformation_OU(Session, varItemID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_Information_warehouse);
        }

        [WebMethod]
        public int MM_MItem_Configuration_Delete
            (int varItemID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_Configuration();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_Configuration.Delete
                (varItemID);

        }


        #endregion

        #region MM_MItem_ReorderConfiguration

        [WebMethod]
        public DataSet MM_MItem_ReorderConfiguration_OU_Search
            (
                int varItemID,
                int varSituationID,
                int varLevelID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_ReorderConfiguration();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_ReorderConfiguration.Search_Detail_Information_OU(Session, varItemID, varSituationID, varLevelID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public DataSet MM_MItem_ReorderConfiguration_WH_Search
            (
                int varItemID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_ReorderConfiguration();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_ReorderConfiguration.Search_Detail_Information_WH(Session, varItemID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public int MM_MItem_ReorderConfiguration_OU_Save
            (
                int varItemID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_Information_warehouse
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_ReorderConfiguration();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_ReorderConfiguration.SaveDetailInformation_OU(Session, varItemID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_Information_warehouse);
        }

        [WebMethod]
        public int MM_MItem_ReorderConfiguration_Delete
            (int varItemID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_ReorderConfiguration();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_ReorderConfiguration.Delete
                (varItemID);

        }


        #endregion

        #region MM_MSupplier

        [WebMethod]
        public int MM_MSupplier_Insert
            (
                int varSupplierAccountGroupID,
                int varSupplierAccountDefinationNumberingSystemID,
                string varLegacyCode,
                string varCode,
                string varDescription,
                byte varNatureofBusinessID,
                int varCustomerID,
                int varParentSupplierID,
                int varSupplierGroupID,
                int varSupplierCategoryID,
                byte varCurrencyID,
                byte varSupplierLanguageID,
                bool varIsGroupSupplier,
                int varCompanyID,
                int varAssetLocationID,
                int varCostCenterID,
                string varParticulars,
                bool varAutomaticNumberingSystem,
                bool varDeactivate,
                string varReason, int varStateID,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                int varTypeofBusinessID, bool varIsISOCertified, string varCertificationNo,
                DateTime varEstablishedYear,
                out string varSupplierCode,
                out int varSupplierID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Insert(Session, varSupplierAccountGroupID,
            varSupplierAccountDefinationNumberingSystemID, varLegacyCode, varCode, varDescription, varNatureofBusinessID,
            varCustomerID, varParentSupplierID, varSupplierGroupID, varSupplierCategoryID, varCurrencyID, varSupplierLanguageID,
            varIsGroupSupplier, varCompanyID, varAssetLocationID, varCostCenterID, varParticulars, varAutomaticNumberingSystem,
            varDeactivate, varReason, varStateID,
            SQL_MyDataSet_LanguageSetting_Information, varTypeofBusinessID, varIsISOCertified, varCertificationNo, varEstablishedYear, out varSupplierCode, out varSupplierID);
        }

        [WebMethod]
        public int MM_MSupplier_Update
            (
                int varSupplierID,
                int varSupplierAccountGroupID,
                string varLegacyCode,
                string varCode,
                string varDescription,
                byte varNatureofBusinessID,
                int varCustomerID,
                int varParentSupplierID,
                int varSupplierGroupID,
                int varSupplierCategoryID,
                byte varCurrencyID,
                byte varSupplierLanguageID,
                bool varIsGroupSupplier,
                int varCompanyID,
                int varAssetLocationID,
                int varCostCenterID,
                string varParticulars,
                bool varAutomaticNumberingSystem,
                bool varDeactivate,
                string varReason, int varStateID,
               DataSet SQL_MyDataSet_LanguageSetting_Information, int varTypeofBusinessID,
                bool varIsISOCertified, string varCertificationNo, DateTime varEstablishedYear
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Update(Session, varSupplierID, varSupplierAccountGroupID,
                  varLegacyCode, varCode, varDescription, varNatureofBusinessID, varCustomerID,
                  varParentSupplierID, varSupplierGroupID, varSupplierCategoryID, varCurrencyID,
                  varSupplierLanguageID, varIsGroupSupplier, varCompanyID, varAssetLocationID, varCostCenterID, varParticulars,
                  varAutomaticNumberingSystem, varDeactivate, varReason, varStateID,
                  SQL_MyDataSet_LanguageSetting_Information, varTypeofBusinessID, varIsISOCertified, varCertificationNo, varEstablishedYear);

        }

        [WebMethod]
        public int MM_MSupplier_Delete
            (int varSupplierID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Delete(varSupplierID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplier_Search
            (
            int varSupplierID,
            int varSupplierAccountGroupID,
            string varLegacyCode,
            string varCode,
            string varDescription,
            byte varNatureofBusinessID,
            int varCustomerID,
            int varParentSupplierID,
            int varSupplierGroupID,
            int varSupplierCategoryID,
            byte varCurrencyID,
            byte varSupplierLanguageID,
            bool varIsGroupSupplier,
            bool varShowAll,
            int varCompanyID,
            int varAssetLocationID,
            int varCostCenterID,
            string varParticulars,
            bool varDeactivate,
            string varReason,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Search(Session, varSupplierID, varSupplierAccountGroupID, varLegacyCode, varCode, varDescription,
                  varNatureofBusinessID, varCustomerID, varParentSupplierID, varSupplierGroupID,
                  varSupplierCategoryID, varCurrencyID, varSupplierLanguageID, varIsGroupSupplier, varShowAll, varCompanyID,
                  varAssetLocationID, varCostCenterID, varParticulars,
                  varDeactivate, varReason,
                  out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Supplier_QuickSearch
        (
                int varLoginCompanyID,
                int varLoginOrganizationUnitID,
                string varCodeDescription,
                //bool varIsGroupSupplier,
                bool varDeactivate,
                bool varShowAll,
                int varParentSupplierID,
                int varExcludeSupplierID,
                int varSupplierCategoryID,
                int varSupplierGroupID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.QuickSearch(Session, varLoginCompanyID, varLoginOrganizationUnitID,
            varCodeDescription, varDeactivate, varShowAll, varParentSupplierID, varExcludeSupplierID, varSupplierCategoryID, varSupplierGroupID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_MM_MSupplier_Deactivated
         (int varCompanyID, int varSupplierID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(varCompanyID, varSupplierID);
        }

        [WebMethod]
        public bool Check_Supplier_IsMapped
         (int varSupplierID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_Supplier_IsMapped(varSupplierID);
        }


        [WebMethod]
        public bool Check_Supplier_Group_Company_Valid
            (int varSupplierID,
             int varCompanyID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_Supplier_Group_Company_Valid(varSupplierID, varCompanyID);
        }

        [WebMethod]
        public bool Check_GroupSupplier_Exists_ForCompany
            (int varCompanyID,
              int varExcludeModuleID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_GroupSupplier_Exists_ForCompany(varCompanyID, varExcludeModuleID);
        }

        [WebMethod]
        public bool Check_MM_MSupplier_Deactivate(int varSupplierID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivate(varSupplierID);
        }

        [WebMethod]
        public byte MM_MSupplier_SavingValidations
            (short SoftwareSubComponentID,
              int varCompanyID,
              int varSupplierID,
              bool ScreenMode
            )
        {

            WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            if (objWS_MaterialManagement.Check_GroupSupplier_Exists_ForCompany(varCompanyID, varSupplierID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve;
            }

            if (ScreenMode == true)
            {
                if (Convert.ToBoolean(objWS_MaterialManagement.Check_Supplier_Group_Company_Valid(varSupplierID, varCompanyID)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven;
                }
            }
            return 0;
        }


        //[WebMethod]
        //public bool Check_MM_MSupplier_Deactivate
        //    (
        //       int varSupplierID,
        //       int varCompanyID
        //    )
        //{
        //    bool retValue;
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
        //    retValue = BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivate(varSupplierID, varCompanyID);
        //    return retValue;
        //}

        #endregion

        [WebMethod]
        public byte MM_MItem_WarehouseSalesInfo_SavingValidations_Detail
            (
               bool varScreenInEditMode,
               int varWarehouseID,
               int varWarehouseID_OLD,
               int varParentPricelistID,
               int varParentPricelistID_OLD
            )
        {
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();

            if (varScreenInEditMode == true)
            {
                if (varWarehouseID != varWarehouseID_OLD)
                {

                }
                if (varParentPricelistID != varParentPricelistID_OLD)
                {
                    if (BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_mpricelist_parent_Deactivated(varParentPricelistID, 0) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
                    }
                }
            }
            else
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_mpricelist_parent_Deactivated(varParentPricelistID, 0) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
                }
            }
            return 0;
        }

        #region MM_MSupplierGroup

        [WebMethod]
        public int MM_MSupplierGroup_Insert
            (
                string varCode,
                string varDescription,
                int varParentSupplierGroupID,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
                out string varSupplierGroupCode,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierGroup.Insert(Session, varCode, varDescription, varParentSupplierGroupID, varIsPrimary, varAutomaticNumberingSystem, out varSupplierGroupCode, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_MSupplierGroup_Update
            (
                int varSupplierGroupID,
                string varCode,
                string varDescription,
                int varParentSupplierGroupID,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierGroup.Update(Session, varSupplierGroupID, varCode, varDescription, varParentSupplierGroupID, varIsPrimary, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_MSupplierGroup_Delete
            (int varSupplierGroupID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierGroup.Delete(varSupplierGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplierGroup_Search
            (
                string varCode,
                string varDescription,
                int varParentSupplierGroupID,
                bool varIsPrimary,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierGroup.Search(Session, varCode, varDescription, varParentSupplierGroupID, varIsPrimary, varShowAll, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplierGroup_QuickSearch
            (
                 string varCodeDescription,
                 int varSupplierGroupID,
                 byte varSituationID,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierGroup.MM_MSupplierGroup_QuickSearch(Session, varCodeDescription, varSupplierGroupID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_MM_MSupplierGroup_IsMapped
            (
               int varSupplierGroupID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierGroup.Check_SupplierGroup_IsMapped(varSupplierGroupID);
        }

        #endregion


        #region MM_MSupplierCategory

        [WebMethod]
        public int MM_MSupplierCategory_Insert
            (
                string varCode,
                string varDescription,
                int varParentSupplierCategoryID,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
                out string varSupplierCategoryCode,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierCategory.Insert(Session, varCode, varDescription, varParentSupplierCategoryID, varIsPrimary, varAutomaticNumberingSystem, out varSupplierCategoryCode, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_MSupplierCategory_Update
            (
                int varSupplierCategoryID,
                string varCode,
                string varDescription,
                int varParentSupplierCategoryID,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierCategory.Update(Session, varSupplierCategoryID, varCode, varDescription, varParentSupplierCategoryID, varIsPrimary, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_MSupplierCategory_Delete
            (int varSupplierCategoryID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierCategory.Delete(varSupplierCategoryID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplierCategory_Search
            (
                string varCode,
                string varDescription,
                int varParentSupplierCategoryID,
                bool varIsPrimary,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierCategory.Search(Session, varCode, varDescription, varParentSupplierCategoryID, varIsPrimary, varShowAll, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplierCategory_QuickSearch
            (
                 string varCodeDescription,
                 int varSupplierCategoryID,
                 byte varSituationID,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierCategory.MM_MSupplierCategory_QuickSearch(Session, varCodeDescription, varSupplierCategoryID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_MM_MSupplierCategory_IsMapped
            (
               int varSupplierCategoryID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierCategory.Check_SupplierCategory_IsMapped(varSupplierCategoryID);
        }

        #endregion

        #region MM_MItem_Purchase_Info

        [WebMethod]
        public int MM_MItem_Purchase_Info_Insert
            (int varItemID,
                string varOrderUOMCode,
                string varPurchasingGroupCode,
                bool varAutomaticPurchaseOrder,
                bool varBatchManagement,
                byte varBatchLevelID,
                string varPurchasingValueKeyCode,
                out short varRequiredFieldError)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_Purchase_Info();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_Purchase_Info.Insert(Session, varItemID, varOrderUOMCode, varPurchasingGroupCode, varAutomaticPurchaseOrder, varBatchManagement, varBatchLevelID, varPurchasingValueKeyCode, out varRequiredFieldError);
        }

        [WebMethod]
        public int MM_MItem_Purchase_Info_Update
            (int varItemID,
                string varOrderUOMCode,
                string varPurchasingGroupCode,
                bool varAutomaticPurchaseOrder,
                bool varBatchManagement,
                byte varBatchLevelID,
                string varPurchasingValueKeyCode,
                out short varRequiredFieldError)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_Purchase_Info();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_Purchase_Info.Update(Session, varItemID, varOrderUOMCode, varPurchasingGroupCode, varAutomaticPurchaseOrder, varBatchManagement, varBatchLevelID, varPurchasingValueKeyCode, out varRequiredFieldError);
        }

        [WebMethod]
        public int MM_MItem_Purchase_Info_Delete
            (int varItemID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_Purchase_Info();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_Purchase_Info.Delete(varItemID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItem_Purchase_Info_Search
        (
            int varItemID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_Purchase_Info();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_Purchase_Info.Search(Session, varItemID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region MM_MPurchasingValueKeys

        [WebMethod]
        public int MM_MPurchasingValueKeys_Insert
        (
                string varCode,
                string varDescription,
                decimal varReminder1,
                decimal varReminder2,
                decimal varReminder3,
                bool varAcknowledgementRequired,
                decimal varUnderDeliveryTolerance,
                decimal varOverDeliveryTolerance,
                bool varUnlimitedOverdeliveryAllowed,
                string varShippingInstruction,
                decimal varMinDeliveryQuantity,
                decimal varStandardDeliveryTime,
                bool varAutomaticNumberingSystem,
                out string varPurchasingValueKeyCode,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingValueKeys();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingValueKeys.Insert(Session, varCode, varDescription, varReminder1, varReminder2, varReminder3, varAcknowledgementRequired, varUnderDeliveryTolerance, varOverDeliveryTolerance, varUnlimitedOverdeliveryAllowed, varShippingInstruction, varMinDeliveryQuantity, varStandardDeliveryTime, varAutomaticNumberingSystem, out varPurchasingValueKeyCode, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_MPurchasingValueKeys_Update
            (
                int varPurchasingValueKeyID,
                string varCode,
                string varDescription,
                decimal varReminder1,
                decimal varReminder2,
                decimal varReminder3,
                bool varAcknowledgementRequired,
                decimal varUnderDeliveryTolerance,
                decimal varOverDeliveryTolerance,
                bool varUnlimitedOverdeliveryAllowed,
                string varShippingInstruction,
                decimal varMinDeliveryQuantity,
                decimal varStandardDeliveryTime,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingValueKeys();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingValueKeys.Update(Session, varPurchasingValueKeyID, varCode, varDescription, varReminder1, varReminder2, varReminder3, varAcknowledgementRequired, varUnderDeliveryTolerance, varOverDeliveryTolerance, varUnlimitedOverdeliveryAllowed, varShippingInstruction, varMinDeliveryQuantity, varStandardDeliveryTime, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_MPurchasingValueKeys_Delete
            (int varPurchasingValueKeyID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingValueKeys();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingValueKeys.Delete(varPurchasingValueKeyID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MPurchasingValueKeys_Search
            (

                int varPurchasingValueKeyID,
                string varCode,
                string varDescription,
                string VarShippingInstruction,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingValueKeys();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingValueKeys.Search(Session, varPurchasingValueKeyID, varCode, varDescription, VarShippingInstruction, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MPurchasingValueKeys_QuickSearch
            (

                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingValueKeys();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingValueKeys.QuickSearch(Session, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region MM_MItem_SalesInformation

        [WebMethod]
        public int MM_MItem_SalesInformation_Insert
        (
            int varItemID,
            int varSaleOrganizationID,
            int varDistributionChannelID,
            int varDivisionID,
            int varSalesUOMID,
            int varDeliveryOrganizationUnitID,
            bool varCashDiscount,
            decimal varMinimumOrderQuantity,
            decimal varMinimumDeliveryQuantity,
            int varDeliveryUOMID,
            int varVoulumeRebateGroupUserDefineTypeID,
            //int varCommissionGroupUserDefineTypeID,
            bool varIsCommissionOnPercentage,
            decimal varFlatCommissionAmount,
            decimal varCommissionPercentage,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_Detail_WareInformation
        )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_SalesInformation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_SalesInformation.Insert(Session, varItemID, varSaleOrganizationID, varDistributionChannelID, varDivisionID, varSalesUOMID, varDeliveryOrganizationUnitID, varCashDiscount, varMinimumOrderQuantity, varMinimumDeliveryQuantity, varDeliveryUOMID, varVoulumeRebateGroupUserDefineTypeID, varIsCommissionOnPercentage, varFlatCommissionAmount, varCommissionPercentage, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_WareInformation);
        }

        [WebMethod]
        public int MM_MItem_SalesInformation_Update
            (int varItemID,
                    int varSaleOrganizationID,
                    int varDistributionChannelID,
                    int varDivisionID,
                    int varSalesUOMID,
                    int varDeliveryOrganizationUnitID,
                    bool varCashDiscount,
                    decimal varMinimumOrderQuantity,
                    decimal varMinimumDeliveryQuantity,
                    int varDeliveryUOMID,
                    int varVoulumeRebateGroupUserDefineTypeID,
                    //int varCommissionGroupUserDefineTypeID,
                    bool varIsCommissionOnPercentage,
                    decimal varFlatCommissionAmount,
                    decimal varCommissionPercentage,
                    DataSet SQL_MyDataSet_Detail_Information,
                    DataSet SQL_MyDataSet_Detail_WarehouseInformation
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_SalesInformation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_SalesInformation.Update(Session, varItemID, varSaleOrganizationID, varDistributionChannelID, varDivisionID, varSalesUOMID, varDeliveryOrganizationUnitID, varCashDiscount, varMinimumOrderQuantity, varMinimumDeliveryQuantity, varDeliveryUOMID, varVoulumeRebateGroupUserDefineTypeID, varIsCommissionOnPercentage, varFlatCommissionAmount, varCommissionPercentage, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_WarehouseInformation);
        }

        [WebMethod]
        public int MM_MItem_SalesInformation_Delete
            (int varItemID,
                    int varSaleOrganizationID,
                    int varDistributionChannelID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_SalesInformation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_SalesInformation.Delete(varItemID, varSaleOrganizationID, varDistributionChannelID);
        }

        [WebMethod]
        public DataSet MM_MItem_SalesInformation_Search
            (
            int varItemID,
            int varSalesOrganizationID,
            int varDistributionChannelID,
            out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_SalesInformation();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_SalesInformation.Search(Session, varItemID, varSalesOrganizationID, varDistributionChannelID, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet MM_MItem_SalesInformation_Search_Detail_Information
            (int varItemID,
                int varSalesOrganizationID,
                int varDistributionChannelID)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_SalesInformation();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_SalesInformation.Search_Detail_Information(Session, varItemID, varSalesOrganizationID, varDistributionChannelID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet MM_MItem_SalesInformation_Search_WarehouseDetail_Information
            (int varItemID,
                int varSalesOrganizationID,
                int varDistributionChannelID)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_SalesInformation();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_SalesInformation.Search_Detail_WarehouseInformation(Session, varItemID, varSalesOrganizationID, varDistributionChannelID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public byte MM_MItem_SalesInfo_SavingValidations
            (
               bool varScreenInEditMode,
               int varCompanyID,
               int varItemID,
               int varItemID_OLD,
               int varSalesOrganizationID,
               int varSalesOrganizationID_OLD,
               int varSalesUOMID,
               int varSalesUOMID_OLD,
               int varMinDelUOMID,
               int varMinDelUOMID_OLD,
               int varCommissionGroupID,
               int varParentCommissionGroupID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_CompanyConfiguration();
            //BL_MaterialManagement.MaterialManagement.Initialize_SD_MSalesOrganization();
            //BL_MaterialManagement.MaterialManagement.Initialize_ClsSD_MCommissionGroup();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();

            if (varScreenInEditMode == true)
            {
                if (varItemID != varItemID_OLD)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem_CompanyConfiguration.Check_For_MM_MITEM_CompanyConfiguration_Deactivate(varItemID, varCompanyID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine;
                    }
                }

                //if (varSalesOrganizationID != varSalesOrganizationID_OLD)
                //{
                //    if (BL_MaterialManagement.MaterialManagement.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
                //    {
                //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten;
                //    }
                //}
                if (varSalesUOMID != varSalesUOMID_OLD)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varSalesUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve;
                    }
                }
                if (varMinDelUOMID != varMinDelUOMID_OLD)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varMinDelUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen;
                    }
                }
                //if (varCommissionGroupID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) && varCommissionGroupID != varCommissionGroupID_OLD)
                //{
                //    if (BL_MaterialManagement.MaterialManagement.ClsSD_MCommissionGroup.Check_SD_MCommissionGroup_parent_Deactivated(varParentCommissionGroupID, varCommissionGroupID) == true)
                //    {
                //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen;
                //    }
                //}

            }
            if (varScreenInEditMode == false)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem_CompanyConfiguration.Check_For_MM_MITEM_CompanyConfiguration_Deactivate(varItemID, varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine;
                }
                //if (BL_MaterialManagement.MaterialManagement.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
                //{
                //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten;
                //}
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varSalesUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve;
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varMinDelUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen;
                }
                //if (varCommissionGroupID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                //{
                //    if (BL_MaterialManagement.MaterialManagement.ClsSD_MCommissionGroup.Check_SD_MCommissionGroup_parent_Deactivated(varParentCommissionGroupID, varCommissionGroupID) == true)
                //    {
                //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen;
                //    }
                //}
            }

            return 0;

        }

        [WebMethod]
        public byte MM_MItem_SalesInfo_SavingValidations_Detail
            (
               bool varScreenInEditMode,
               int varOrganizationUnitID,
               int varOrganizationUnitID_OLD,
               int varParentPricelistID,
               int varParentPricelistID_OLD
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            // BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();

            if (varScreenInEditMode == true)
            {
                if (varOrganizationUnitID != varOrganizationUnitID_OLD)
                {
                    if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
                    }
                }
                //if (varParentPricelistID != varParentPricelistID_OLD)
                //{
                //    if (BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Check_SD_mpricelist_parent_Deactivated(varParentPricelistID, 0) == true)
                //    {
                //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
                //    }
                //}
            }
            else
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
                }

                //if (BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Check_SD_mpricelist_parent_Deactivated(varParentPricelistID, 0) == true)
                //{
                //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
                //}
            }
            return 0;
        }
        //[WebMethod]
        //public byte MM_MItem_WarehouseSalesInfo_SavingValidations_Detail
        //    (
        //       bool varScreenInEditMode,
        //       int varWarehouseID,
        //       int varWarehouseID_OLD,
        //       int varParentPricelistID,
        //       int varParentPricelistID_OLD
        //    )
        //{
        //    // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();
        //    BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();

        //    if (varScreenInEditMode == true)
        //    {
        //        if (varWarehouseID != varWarehouseID_OLD)
        //        {
        //            if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
        //            }
        //        }
        //        if (varParentPricelistID != varParentPricelistID_OLD)
        //        {
        //            if (BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Check_SD_mpricelist_parent_Deactivated(varParentPricelistID, 0) == true)
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
        //            }
        //        }
        //    }
        //    else
        //    {
        //        if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
        //        }

        //        if (BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Check_SD_mpricelist_parent_Deactivated(varParentPricelistID, 0) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
        //        }
        //    }
        //    return 0;
        //}
        #endregion

        //#region MM_TStockAdjustment

        //[WebMethod]
        //public int MM_TStockAdjustment_Insert
        //    (
        //        int varOrganizationUnitID,
        //        byte varStatusID,
        //        int varNumberingsystemID,
        //        string varTransactionnumber,
        //        DateTime varTransactiondate,
        //        string varReferenceEntryNumber,
        //        DateTime varEntryDate,
        //        byte varAdjustmentTypeID,
        //        string varRemark,
        //        bool varAutomaticNumberingSystem,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information,
        //        bool varAuthorize,
        //        out string varTransactionCode,
        //        out int varStockAdjustmentID,
        //        out int varStockAdjustmentReferenceID
        //    )
        //{
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockAdjustment();
        //    return BL_MaterialManagement.MaterialManagement.ClsMM_TStockAdjustment.Insert(Session,
        //        varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionnumber,
        //        varTransactiondate, varReferenceEntryNumber, varEntryDate, varAdjustmentTypeID, varRemark,
        //        varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information,
        //        SQL_MyDataSet_LanguageSetting_Information, varAuthorize, out varTransactionCode,
        //        out varStockAdjustmentID, out varStockAdjustmentReferenceID);
        //}

        //[WebMethod]
        //public int MM_TStockAdjustment_Update
        //    (
        //        int varStockAdjustmentID,
        //        int varReferenceID,
        //        string varTransactionnumber,
        //        DateTime varTransactiondate,
        //        string varReferenceEntryNo,
        //        DateTime varEntryDate,
        //        string varRemark,
        //        bool varAutomaticNumberingSystem,
        //        bool varAuthorize,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information
        //    )
        //{
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockAdjustment();
        //    return BL_MaterialManagement.MaterialManagement.ClsMM_TStockAdjustment.Update(Session,
        //        varStockAdjustmentID, varReferenceID, varTransactionnumber, varTransactiondate,
        //        varReferenceEntryNo, varEntryDate, varRemark, varAutomaticNumberingSystem, varAuthorize,
        //        SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        //}

        //[WebMethod]
        //public int MM_TStockAdjustment_Delete
        //    (int varStockAdjustmentID,
        //        int varReferenceID)
        //{
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockAdjustment();
        //    return BL_MaterialManagement.MaterialManagement.ClsMM_TStockAdjustment.Delete(varStockAdjustmentID, varReferenceID);
        //}

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TStockAdjustment_Search
        //    (
        //        int varOrganizationUnitID,
        //        int varStockAdjustmentID,
        //        int varReferenceID,
        //        byte varStatusID,
        //        int varNumberingSystemID,
        //        string varTransactionnumber,
        //        DateTime varTransactiondate,
        //        string varReferenceEntryNo,
        //        DateTime varEntryDate,
        //        byte varAdjustmentTypeID,
        //        string varRemark,
        //        out DataSet returnDataSet,
        //        out SqlDataAdapter returnDataAdapter)
        //{
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockAdjustment();
        //    return BL_MaterialManagement.MaterialManagement.ClsMM_TStockAdjustment.Search(Session,
        //        varOrganizationUnitID, varStockAdjustmentID,
        //        varReferenceID, varStatusID, varNumberingSystemID, varTransactionnumber,
        //        varTransactiondate, varReferenceEntryNo, varEntryDate, varAdjustmentTypeID, varRemark, out returnDataSet,
        //        out returnDataAdapter);
        //}
        //[WebMethod]
        //public DataSet MM_TStockAdjustment_Search_Detail_Information
        //    (
        //        int varStockAdjustmentDetailID,
        //        int varStockAdjustmentID,
        //        int varReferenceID)
        //{
        //    DataSet Sql_MyDataSet;
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockAdjustment();
        //    Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TStockAdjustment.Search_Detail_Information
        //        (Session, varStockAdjustmentDetailID, varStockAdjustmentID, varReferenceID);
        //    return Sql_MyDataSet;
        //}

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TStockAdjustment_QuickSearch
        //(
        //        int varCompanyID,
        //        int varOrganizationUnitID,
        //        int varStockAdjustmentID,
        //        int varReferenceID,
        //        byte varStatusID,
        //        string varTransactionnumber,
        //        byte varSituationID,
        //        out SqlDataAdapter returnDataAdapter,
        //        out DataSet returnDataSet)
        //{
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockAdjustment();
        //    return BL_MaterialManagement.MaterialManagement.ClsMM_TStockAdjustment.QuickSearch(Session,
        //        varCompanyID, varOrganizationUnitID, varStockAdjustmentID, varReferenceID, varStatusID,
        //        varTransactionnumber, varSituationID, out returnDataAdapter, out returnDataSet);
        //}

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TStockAdjustment_ItemInformationAsPerSystem
        //    (
        //        int varCompanyID,
        //        int varOrganizationUnitID,
        //        int varWarehouseID,
        //        int varStorageLocationID,
        //        int varStorageSectionID,
        //        int varStorageBinID,
        //        int varItemID,
        //        int varUomID,
        //        byte varStockTypeID,
        //        byte varStockSubTypeID,
        //        byte varStockStatusID,
        //        DateTime varTransactionDate,
        //        out decimal varTotalStock,
        //        out  decimal varTotalCost,
        //        out decimal varCostPerItem
        //    )
        //{
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockAdjustment();
        //    return BL_MaterialManagement.MaterialManagement.ClsMM_TStockAdjustment.getItemInformationAsPerSystem
        //     (varCompanyID, varOrganizationUnitID, varWarehouseID, varStorageLocationID, varStorageSectionID,
        //        varStorageBinID, varItemID, varUomID, varStockTypeID, varStockSubTypeID, varStockStatusID,
        //        varTransactionDate, out varTotalStock, out varTotalCost, out varCostPerItem);
        //}


        //[WebMethod]
        //public byte MM_TStockAdjustment_SavingValidation
        //    (
        //       int varItemID,
        //       int varUOMID,
        //       int varCompanyID,
        //       int varStorageLocationID
        //    )
        //{
        //    BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
        //    // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();
        //    BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
        //    BL_MaterialManagement.MaterialManagement.Initialize_SD_MSalesOrganization();
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();

        //    if (varItemID != 0)
        //    {
        //        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_Item_IsDeactivated(varItemID, varCompanyID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
        //        }
        //    }
        //    if (varUOMID != 0)
        //    {
        //        if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM_Deactivate(varUOMID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
        //        }
        //    }
        //    if (varStorageLocationID != 0)
        //    {
        //        if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varStorageLocationID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
        //        }
        //    }
        //    return 0;
        //}
        //#endregion        

        #region MM_TStockAdjustment

        [WebMethod]
        public int MM_TStockAdjustment_Insert
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varWareHouseID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varAdjustmentTypeID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize,
                out string varTransactionCode,
                out int varStockAdjustmentID,
                out int varStockAdjustmentReferenceID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockAdjustment();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockAdjustment.Insert(Session,
                varCompanyID, varOrganizationUnitID, varWareHouseID, varStatusID, varNumberingsystemID, varTransactionnumber,
                varTransactiondate, varReferenceEntryNumber, varEntryDate, varAdjustmentTypeID, varRemark,
                varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information,
                SQL_MyDataSet_LanguageSetting_Information, varAuthorize, out varTransactionCode,
                out varStockAdjustmentID, out varStockAdjustmentReferenceID);
        }

        [WebMethod]
        public int MM_TStockAdjustment_Update
            (
                int varStockAdjustmentID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                string varRemark,
                byte varAdjustmentTypeID,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockAdjustment();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockAdjustment.Update(Session,
                varStockAdjustmentID, varReferenceID, varTransactionnumber, varTransactiondate,
                varReferenceEntryNo, varEntryDate, varRemark, varAdjustmentTypeID, varAutomaticNumberingSystem, varAuthorize,
                SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_TStockAdjustment_Delete
            (int varStockAdjustmentID,
                int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockAdjustment();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockAdjustment.Delete(varStockAdjustmentID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TStockAdjustment_Search
            (
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWareHouseID,
                int varStockAdjustmentID,
                int varReferenceID,
                byte varStatusID,
                int varNumberingSystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                byte varAdjustmentTypeID,
                string varRemark,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockAdjustment();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockAdjustment.Search(Session,
                varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWareHouseID, varStockAdjustmentID,
                varReferenceID, varStatusID, varNumberingSystemID, varTransactionnumber,
                varTransactiondate, varReferenceEntryNo, varEntryDate, varAdjustmentTypeID, varRemark,
                 varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, out returnDataSet,
                out returnDataAdapter);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TStockAdjustment_Search_Detail_Information
            (
                short varSoftwareSubComponentID,
                int varStockAdjustmentDetailID,
                int varStockAdjustmentID,
                int varReferenceID,
                 int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varItemCategoryID,
                int varItemGroupID,
                bool varGetDetail,
                DataSet varDataSet,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockAdjustment();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockAdjustment.Search_Detail_Information(Session, varSoftwareSubComponentID, varStockAdjustmentDetailID, varStockAdjustmentID, varReferenceID,
                varCompanyID, varOrganizationUnitID, varWarehouseID, varItemCategoryID, varItemGroupID, varGetDetail, varDataSet, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TStockAdjustment_QuickSearch
        (
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varStockAdjustmentID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockAdjustment();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockAdjustment.QuickSearch(Session,
                varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varStockAdjustmentID, varReferenceID, varStatusID,
                varTransactionnumber, varSituationID, out returnDataAdapter, out returnDataSet);
        }




        [WebMethod]
        public byte MM_TStockAdjustment_SavingValidation
            (
                int varOrganizationUnitID,
                int varWharehouseID,
                int varCompanyID,
                int varReferenceID,
                int varLoginFinancialYearID,
                byte varCurrencyID,
                DateTime varTransactionDate,
                DataSet SqlDataSet,
                out int Rowindex,
                int varPageOrganizationUnitID

            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Rowindex = 0;
            if (Convert.ToInt32(varOrganizationUnitID) != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            //if (Convert.ToInt32(varWharehouseID) != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWharehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse;
            //    }
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_mwarehouse_company_mapped_And_Unlocked(varWharehouseID, varCompanyID) == false)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked;
            //    }

            //}

            if (Convert.ToInt32(varCompanyID) != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }

            for (int i = 0; i < SqlDataSet.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SqlDataSet.Tables[0].Rows[i]["Delete"]) == false)
                {
                    int varItemID = Convert.ToInt32(SqlDataSet.Tables[0].Rows[i]["ItemID"]);

                    Rowindex = i;
                    if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, varLoginFinancialYearID, varCompanyID, 0, 0, varCurrencyID, (byte)BL_Common.Common.Enum_Auto_mm_Itemtype.Regular, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                       varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item;
                    }
                    if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, varLoginFinancialYearID, varCompanyID, 0, 0, varCurrencyID, (byte)BL_Common.Common.Enum_Auto_mm_Itemtype.Regular, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Adjustment_Account), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                        varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
                    }

                }


            }

            return 0;
        }
        [WebMethod]
        public byte MM_TStockAdjustment_SavingValidation_For_Systemstockcost
            (
                int varReferenceID,
               DateTime varTransactionDate,
               int varCompanyID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varItemID,
               int varUOMID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
            }
            return 0;
        }


        [WebMethod]
        public byte MM_TStockAdjustment_SavingValidation_For_PlanClosing
            (
               DateTime varTransactionDate,
               int varCompanyID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varStorageLocationID,
               int varStorageSectionID,
               byte varSituationID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MStorageSection();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockAdjustment();

            if (BL_MaterialManagement.MaterialManagement.ClsMM_TStockAdjustment.Check_MM_tstockadjustment(varTransactionDate, varCompanyID, varOrganizationUnitID, varStorageLocationID, varWarehouseID, varStorageSectionID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty;
            }

            return 0;
        }

        [WebMethod]
        public bool MM_TStockAdjustment_Check_ForUserRight
           (
                int varCompanyID,
                byte varAdjustmentTypeID,
                decimal varAdjustmentUnits,
                decimal varAdjustmentAmount
           )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockAdjustment();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockAdjustment.Check_MM_tstockadjustment_UserRights(Session, varCompanyID, varAdjustmentTypeID, varAdjustmentUnits, varAdjustmentAmount);
        }

        #endregion

        #region MM_MItem_OrganizationLevel

        [WebMethod]
        public int MM_MItem_OrganizationLevel_SaveDetailInformation_OrganizationUnit
            (int varItemID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_OrganizationLevel();
            returnVal = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_OrganizationLevel.SaveDetailInformation_OrganizationUnit(Session, varItemID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        //Grid New Code
        [WebMethod]
        public DataSet MM_MItem_OrganizationLevel_Search_Detail_Information_OrganizationUnit
            (
                int varItemID)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_OrganizationLevel();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_OrganizationLevel.Search_Detail_Information_OrganizationUnit(Session, varItemID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int MM_MItem_OrganizationLevel_SaveDetailInformation_SalesOrganization
            (int varItemID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_OrganizationLevel();
            returnVal = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_OrganizationLevel.SaveDetailInformation_SalesOrganization(Session, varItemID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        //Grid New Code
        [WebMethod]
        public DataSet MM_MItem_OrganizationLevel_Search_Detail_Information_SalesOrganization
            (
                int varItemID)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_OrganizationLevel();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_OrganizationLevel.Search_Detail_Information_SalesOrganization(Session, varItemID);
            return Sql_MyDataSet;
        }
        //Grid New Code

        #endregion

        #region MM_TTransferRequest

        [WebMethod]
        public int MM_TTransferRequest_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varCompanyID,
                int varRequestingOrganizationUnitID,
                int varRequestingWarehouseID,
                int varShippingOrganizationUnitID,
                int varShippingWarehouseID,
                string varRemark,
                int varShortCloseReasonUserDefineTypeID,
                bool varAutomaticNumberingSystem,
                out string varStockTransferRequestTransactionNumber,
                out int varStockTransferRequestID,
                out int varStockTransferRequestReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_ItemAttribute_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TTransferRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TTransferRequest.Insert(Session, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varCompanyID, varRequestingOrganizationUnitID, varRequestingWarehouseID, varShippingOrganizationUnitID, varShippingWarehouseID, varRemark, varShortCloseReasonUserDefineTypeID, varAutomaticNumberingSystem, out varStockTransferRequestTransactionNumber, out varStockTransferRequestID, out varStockTransferRequestReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ItemAttribute_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        }

        [WebMethod]
        public int MM_TTransferRequest_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varStockTransferRequestID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varShippingOrganizationUnitID,
                int varShippingWarehouseID,
                string varParticulars,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_ItemAttribute_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize
                )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TTransferRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TTransferRequest.Update(Session, (short)varSoftwareSubComponentID, varStockTransferRequestID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varShippingOrganizationUnitID, varShippingWarehouseID, varParticulars, varAutomaticNumberingSystem, varUpdateReferenceData, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ItemAttribute_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        }


        [WebMethod]
        public int MM_TTransferRequest_Delete
            (int varTransferRequestID, int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TTransferRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TTransferRequest.Delete(varTransferRequestID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TTransferRequest_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varStockTransferRequestID,
                int varReferenceID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varCompanyID,
                int varRequestingOrganizationUnitID,
                int varRequestingWarehouseID,
                int varShippingOrganizationUnitID,
                int varShippingWarehouseID,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TTransferRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TTransferRequest.Search(Session, (short)varSoftwareSubComponentID, varStockTransferRequestID, varReferenceID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varCompanyID, varRequestingOrganizationUnitID, varRequestingWarehouseID, varShippingOrganizationUnitID, varShippingWarehouseID, varShortCloseReasonUserDefineTypeID, varRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TTransferRequest_QuickSearch
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varStockTransferRequestID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TTransferRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TTransferRequest.QuickSearch(Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varStockTransferRequestID, varReferenceID, varStatusID, varTransactionnumber, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public DataSet MM_TTransferRequest_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varStockTransferRequestDetailID,
                int varStockTransferRequestID,
                int varReferenceID,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varSituationID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TTransferRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TTransferRequest.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varOrganizationUnitID, varStockTransferRequestDetailID, varStockTransferRequestID, varReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varSituationID);
        }

        [WebMethod]
        public byte MM_TTransferRequest_SavingValidations
            (
               int varCompanyID,
               DateTime varTransactionDate,
               int varRefDocID,
               int varRefDocReferenceID,
               DateTime varRefDocDate,
               int varRequestingOUID,
               int varRequestingWHID,
               int varShippingOUID,
               int varShippingWHID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemRequest();

            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }

            if (varRefDocID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_TItemRequest.Check_For_MM_TItemRequest(varRefDocID, varRefDocReferenceID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
                }

                if (varTransactionDate.Date < varRefDocDate.Date)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
                }
            }

            if (varRequestingOUID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varRequestingOUID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_OrganizationUnit;
                }
            }

            if (varShippingOUID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varShippingOUID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_OrganizationUnit;
                }
            }

            //if (varRequestingWHID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varRequestingWHID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_Warehouse;
            //    }
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_mwarehouse_company_mapped_And_Unlocked(varRequestingWHID, varCompanyID) == false)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked;
            //    }

            //}

            //if (varShippingWHID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varShippingWHID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Warehouse;
            //    }

            //}

            return 0;
        }

        [WebMethod]
        public byte MM_TTransferRequest_SavingValidations_Detail
            (
               byte varItemNatureID,
               DateTime varTransactionDate,
               int varCompanyID,
               int varItemID,
               int varUOMID,
               int OUID,
               int WHID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();

            if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight;
                }
                if (OUID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, objLogin_Information.LoginReferenceID, varCompanyID, OUID, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine;
                    }
                }
                else
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, objLogin_Information.LoginReferenceID, varCompanyID, 0, WHID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Six)) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty;
                    }
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) != true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne;
                }
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo;
            }
            return 0;
        }

        //Start...Srinivas
        public DataSet MM_TTransferRequest_Import_Information
           (
               string varFileType,
               string varFilePath,

                int varCompanyID,
                //int varWarehouseID,
                int varOrganizationUnitID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                //byte varStockStatusID,
                int varItemID,
                string varCodeDescription,
                //bool varDeactivate,
                //bool varShowAll,
                //int varItemCategoryID,
                //int varItemGroupID,
                int varItemTypeID,
                byte varSituationID
           )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TTransferRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TTransferRequest.Import_Information(varFileType, varFilePath,
                Session, varCompanyID, varOrganizationUnitID, varSalesOrganizationID, varDistributionChannelID, varItemID,
                varCodeDescription, varItemTypeID, varSituationID);
        }
        //End...Srinivas
        #endregion

        #region MM_TStockTransferOrder

        [WebMethod]
        public int MM_TTransferOrder_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varCompanyID,
                int varOrderingOrganizationUnitID,
                int varOrderingWarehouseID,
                int varReceivingOrganizationUnitID,
                int varReceivingWarehouseID,
                string varRemark,
                int varShortCloseReasonUserDefineTypeID,
                bool varAutomaticNumberingSystem,
                out string varStockTransferOrderTransactionNumber,
                out int varStockTransferOrderID,
                out int varStockTransferOrderReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_ItemAttribute_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStocktTransferOrder();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockTransferOrder.Insert(Session, (short)varSoftwareSubComponentID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varCompanyID, varOrderingOrganizationUnitID, varOrderingWarehouseID, varReceivingOrganizationUnitID, varReceivingWarehouseID, varRemark, varShortCloseReasonUserDefineTypeID, varAutomaticNumberingSystem, out varStockTransferOrderTransactionNumber, out varStockTransferOrderID, out varStockTransferOrderReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ItemAttribute_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        }

        [WebMethod]
        public int MM_TTransferOrder_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varStockTransferOrderID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varReceivingOrganizationUnitID,
                int varReceivingWarehouseID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_ItemAttribute_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStocktTransferOrder();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockTransferOrder.Update(Session, (short)varSoftwareSubComponentID, varStockTransferOrderID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varReceivingOrganizationUnitID, varReceivingWarehouseID, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ItemAttribute_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        }
        [WebMethod]
        public int MM_TTransferOrder_Delete
            (int varStockTransferOrderID,
             int varReferenceID,
             int varSoftwareSubComponentID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStocktTransferOrder();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockTransferOrder.Delete(varStockTransferOrderID, varReferenceID, varSoftwareSubComponentID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TTransferOrder_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varStockTransferOrderID,
                int varReferenceID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varCompanyID,
               int varOrderingOrganizationUnitID,
               int varOrderingWarehouseID,
               int varReceivingOrganizationUnitID,
               int varReceivingWarehouseID,
               int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStocktTransferOrder();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockTransferOrder.Search(Session, (short)varSoftwareSubComponentID, varStockTransferOrderID, varReferenceID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varCompanyID, varOrderingOrganizationUnitID, varOrderingWarehouseID, varReceivingOrganizationUnitID, varReceivingWarehouseID, varShortCloseReasonUserDefineTypeID, varRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_TTransferOrder_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varStockTransferOrderDetailID,
                int varStockTransferOrderID,
                int varReferenceID,
                bool varGetDetail,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varSituationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStocktTransferOrder();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TStockTransferOrder.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varOrganizationUnitID, varStockTransferOrderDetailID, varStockTransferOrderID, varReferenceID, varGetDetail, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TTransferOrder_QuickSearch
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varStockTransferOrderID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStocktTransferOrder();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockTransferOrder.QuickSearch(Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varStockTransferOrderID, varReferenceID, varStatusID, varTransactionnumber, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public byte MM_TTransferOrder_SavingValidations
            (
               int varOrderingCompanyID,
               DateTime varTransactionDate,
               int varRefDocID,
               int varRefDocReferenceID,
               DateTime varRefDocDate,
               int varOrderingOUID,
               int varOrderingWHID,
               int varShippingOUID,
               int varShippingWHID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TTransferRequest();

            if (varOrderingCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varOrderingCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }

            if (varRefDocID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_TTransferRequest.Check_For_MM_TStockTransferRequest(varRefDocID, varRefDocReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour;
                }

                if (varTransactionDate.Date < varRefDocDate.Date)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six;
                }
            }


            if (varShippingOUID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varShippingOUID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_OrganizationUnit;
                }
            }
            if (varOrderingOUID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrderingOUID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_OrganizationUnit;
                }
            }

            //if (varShippingWHID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varShippingWHID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Warehouse;
            //    }
            //}
            //if (varOrderingWHID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varOrderingWHID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_Warehouse;
            //    }

            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_mwarehouse_company_mapped_And_Unlocked(varOrderingWHID, varOrderingCompanyID) == false)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked;
            //    }

            //}

            return 0;
        }

        [WebMethod]
        public byte MM_TTransferOrder_SavingValidations_Detail
            (
               byte varItemNatureID,
             DateTime varTransactionDate,
               int varCompanyID,
               int varItemID,
               int varUOMID,
               int OUID,
               int WHID

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();

            if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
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
                else
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, objLogin_Information.LoginReferenceID, varCompanyID, 0, WHID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Six)) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty;
                    }
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) != true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour;
                }
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine;
            }
            return 0;
        }

        #endregion

        #region MM_TStockTransferNote

        [WebMethod]
        public int MM_TStockTransferNote_Insert
            (
                byte varStatusID,
            int varCompanyID,
            int varReceivingOrganizationUnitID,
            int varReceivingWarehouseID,
            int varShippingOrganizationUnitID,
            int varShippingWarehouseID,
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
            int varGroupTCDID,
            string varRemark,
            string varReversalRemark,
            bool varAutomaticNumberingSystem,
            bool varAuthorize,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            DataSet SQL_MyDataSet_StorageLocation_Information,
            DataSet SQL_MyDataSet_Detail_Information,
            out string varStockTransferNoteTransactionNumber,
            out int varStockTransferNoteID,
            out int varStockTransferNoteReferenceID

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStocktTransferNote();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockTransferNote.Insert(Session, varStatusID, varCompanyID, varReceivingOrganizationUnitID, varReceivingWarehouseID, varShippingOrganizationUnitID, varShippingWarehouseID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varGroupTCDID, varRemark, varReversalRemark, varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_StorageLocation_Information, SQL_MyDataSet_Detail_Information, out varStockTransferNoteTransactionNumber, out varStockTransferNoteID, out varStockTransferNoteReferenceID);
        }
        [WebMethod]
        public int MM_TStockTransferNote_Update
            (
                byte varStatusID,
                int varStockTransferNoteID,
                int varReferenceID,
                int varReceivingOrganizationUnitID,
                int varReceivingWarehouseID,
                int varShippingOrganizationUnitID,
                int varShippingWarehouseID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varGroupTCDID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_StorageLocation_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStocktTransferNote();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockTransferNote.Update(Session, varStatusID, varStockTransferNoteID, varReferenceID, varReceivingOrganizationUnitID, varReceivingWarehouseID, varShippingOrganizationUnitID, varShippingWarehouseID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varGroupTCDID, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_StorageLocation_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        }

        [WebMethod]
        public int MM_TStockTransferNote_Delete
            (
                int varStockTransferNoteID,
                int varReferenceID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStocktTransferNote();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockTransferNote.Delete(varStockTransferNoteID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TStockTransferNote_Search
            (
                short varSoftwareSubcomponentID,
                int varStockTransferNoteID,
                int varReferenceID,
                byte varStatusID,
                int varCompanyID,
                int varReceivingOrganizationUnitID,
                int varReceivingWarehouseID,
                int varShippingOrganizationUnitID,
                int varShippingWarehouseID,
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
                int varGroupTCDID,
                string varRemark,
                string varReversalRemark,
                DateTime varReversedDate,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStocktTransferNote();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockTransferNote.Search(Session, varSoftwareSubcomponentID, varStockTransferNoteID, varReferenceID, varStatusID, varCompanyID, varReceivingOrganizationUnitID, varReceivingWarehouseID, varShippingOrganizationUnitID, varShippingWarehouseID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varGroupTCDID, varRemark, varReversalRemark, varReversedDate, out returnDataAdapter, out returnDataSet);
        }
        [WebMethod]
        public DataSet MM_TStockTransferNote_Search_Detail_Information
            (short varSoftwareSubComponentID,
                int varcompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varStockTransferNoteDetailID,
                int varReferenceID,
                int varStockTransferNoteID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varSituationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStocktTransferNote();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TStockTransferNote.Search_Detail_Information(Session, varSoftwareSubComponentID, varcompanyID, varOrganizationUnitID, varWarehouseID, varStockTransferNoteDetailID, varReferenceID, varStockTransferNoteID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TStockTransferNote_QuickSearch
            (
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varStockTransferNoteID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStocktTransferNote();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockTransferNote.QuickSearch(Session, varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varStockTransferNoteID, varReferenceID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out returnDataSet);
        }



        [WebMethod]
        public byte MM_TStockTransfereNote_SavingValidations
            (
               int varStockTransfereNoteID,
               int varReferenceID,
               int varLoginFinancialYearID,
               int varShippingOrganizationUnitID,
               int varCompanyID,
               int varShippingWarehouseID,
               short varRefDocSoftwaresubcomponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate,
               byte varStatusID,
              int varGroupTCDID,
                int varReceivingOrganizationUnitID,
                int varReceivingWarehouseID,
                int varPageOrganizationUnitID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStocktTransferNote();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            //// BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }

            if (varGroupTCDID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD;
                }
            }

            if (varReceivingOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varReceivingOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_OrganizationUnit;
                }
            }
            if (varShippingOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varShippingOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_OrganizationUnit;
                }
            }

            //if (varReceivingWarehouseID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varReceivingWarehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_Warehouse;
            //    }
            //}
            //if (varShippingWarehouseID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varShippingWarehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Warehouse;
            //    }
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_mwarehouse_company_mapped_And_Unlocked(varShippingWarehouseID, varCompanyID) == false)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked;
            //    }

            //}

            if (varRefDocSoftwaresubcomponentID != 0 && varRefDocID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_TStockTransferNote.Check_For_MM_TStockTransferNote(varStockTransfereNoteID, varReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, 0, varRefDocReferenceID, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
                }
            }
            if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination), Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Stock_Transfer_Stock_In_Transit), varReferenceID, varLoginFinancialYearID, varCompanyID, varShippingWarehouseID, varShippingOrganizationUnitID, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AutoPostingAccountType_StockInTransit;
            }
            if (varStatusID == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            {

                if (BL_MaterialManagement.MaterialManagement.ClsMM_TStockTransferNote.Check_For_MM_TStockTransferNote(varStockTransfereNoteID, varReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, 0, varRefDocReferenceID, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
                }
            }

            return 0;
        }


        [WebMethod]
        public byte MM_TStockTransferNoteDetail_SavingValidations_Detail
            (
               int varReferenceID,
               int varLoginFinancialYearID,
               int varCompanyID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varItemID,
               int varUOMID,
               int varStorageLocationID,
               int varStorageSectionID,
               int varStorageBinID,
               short varRefDocSoftwaresubcomponentID,
               byte varCurrencyID,
               byte varItemNatureID,
               DateTime varTransactionDate,
               byte varAccountDefinationUsageTypeID,
               byte varCreditDebitID,
               decimal varReceivedUnits,
               int varRefDocDetailID,
               int varRefDocReferenceID,
               int varPageOrganizationUnitID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStocktTransferNote();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            //BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MStorageSection();
            // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MStorageBin();
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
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
                if (varWarehouseID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Six)) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse;
                    }
                }
                if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, varLoginFinancialYearID, varCompanyID, varWarehouseID, varOrganizationUnitID, varCurrencyID, varItemNatureID, varTransactionDate, varAccountDefinationUsageTypeID, varCreditDebitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item;
                }
                if (varRefDocSoftwaresubcomponentID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_TStockTransferNote.Check_For_MM_TStockTransferNote(0, varReferenceID, varRefDocSoftwaresubcomponentID, 0, varRefDocDetailID, varRefDocReferenceID, varItemID, varUOMID, varReceivedUnits, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight;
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
            //if (varStorageLocationID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varStorageLocationID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location;
            //    }
            //}

            //if (varStorageSectionID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MStorageSection.Check_WM_MStorageSection_Deactivate(varStorageSectionID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section;
            //    }
            //}
            //if (varStorageBinID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MStorageBin.Check_WM_MStorageBin_Deactivate(varStorageBinID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Bin;
            //    }
            //}
            return 0;
        }

        #endregion


        #region MM_TDirectStockTransfer

        [WebMethod]
        public int MM_TDirectStockTransfer_Insert
            (
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                DateTime varEntryDate,
                int varCompanyID,
                int varReceivingOrganizationUnitID,
                int varReceivingWarehouseID,
                int varShippingOrganizationUnitID,
                int varShippingWarehouseID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varTCDID,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize,
                out string varDirectStockTransferTransactionNumber,
                out int varDirectStockTransferID,
                out int varDirectStockTransferReferenceID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectStockTransfer();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectStockTransfer.Insert(Session, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNo, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varCompanyID, varReceivingOrganizationUnitID, varReceivingWarehouseID, varShippingOrganizationUnitID, varShippingWarehouseID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varTCDID, varRemark, varReversalRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize, out varDirectStockTransferTransactionNumber, out varDirectStockTransferID, out varDirectStockTransferReferenceID);
        }

        [WebMethod]
        public int MM_TDirectStockTransfer_Update
            (
                int varDirectStockTransferID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varTCDID,
                int varReceivingOrganizationUnitID,
                int varShippingOrganizationUnitID,
                int varReceivingWarehouseID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectStockTransfer();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectStockTransfer.Update(Session, varDirectStockTransferID, varReferenceID, varTransactionNumber, varTransactionDate, varReferenceEntryNo, varEntryDate, varTCDID, varRefDocSoftwareSubComponentID, varRefDocID,
            varRefDocReferenceID, varReceivingOrganizationUnitID, varShippingOrganizationUnitID, varReceivingWarehouseID, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        }

        #region Stockrequirement 
        [WebMethod]
        public DataSet GetTransactionNoData(string TransactionNo)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectStockTransfer();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectStockTransfer.GetTransactionNoData(TransactionNo);
        }

        #endregion

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TDirectStockTransfer_Search
          (
                short varSoftwareSubComponentID,
                int varDirectStockTransferID,
                int varReferenceID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                int varCompanyID,
                int varReceivingOrganizationUnitID,
                int varReceivingWarehouseID,
                int varShippingOrganizationUnitID,
                int varShippingWarehouseID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varTCDID,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectStockTransfer();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectStockTransfer.Search(Session, varSoftwareSubComponentID, varDirectStockTransferID, varReferenceID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNo, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varCompanyID, varReceivingOrganizationUnitID, varReceivingWarehouseID, varShippingOrganizationUnitID, varShippingWarehouseID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varTCDID, varRemark, varReversalRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_TDirectStockTransfer_Search_Detail_Information
            (
                short varSoftwareSubComponentID,
                int varDirectStockTransferDetailID,
                int varReferenceID,
                int varDirectStockTransferID,
                int varReceivingCompanyID,
                int varReceivingOrganizationUnitID,
                int varReceivingWarehouseID,
                int varShippingCompanyID,
                int varShippingOrganizationUnitID,
                int varShippingWarehouseID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varSituationID)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectStockTransfer();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TDirectStockTransfer.Search_Detail_Information(Session, varSoftwareSubComponentID, varDirectStockTransferDetailID, varReferenceID, varDirectStockTransferID, varReceivingCompanyID, varReceivingOrganizationUnitID, varReceivingWarehouseID, varShippingCompanyID, varShippingOrganizationUnitID, varShippingWarehouseID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TDirectStockTransfer_QuickSearch
          (
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varDirectStockTransferID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectStockTransfer();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectStockTransfer.QuickSearch(Session, varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varDirectStockTransferID, varReferenceID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public byte MM_TDirectStockTransfer_SavingValidations
            (
               int varCompanyID,
               int varShippingOrganizationUnitID,
               int varReceivingOrganizationUnitID,
               int varShippingWarehouseID,
               int varReceivingWarehouseID,
               int varRefDocID,
               int varRefDocReferenceID,
               DateTime varRefDocDate,
               DateTime varTransactionDate,
               int varGroupTCDID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TTransferRequest();

            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }
            if (varShippingOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varShippingOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_OrganizationUnit;
                }
            }
            if (varReceivingOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varReceivingOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_OrganizationUnit;
                }
            }
            //if (varShippingWarehouseID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varShippingWarehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Warehouse;
            //    }
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_mwarehouse_company_mapped_And_Unlocked(varShippingWarehouseID, varCompanyID) == false)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked;
            //    }

            //}
            //if (varReceivingWarehouseID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varReceivingWarehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_Warehouse;
            //    }
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_mwarehouse_company_mapped_And_Unlocked(varReceivingWarehouseID, varCompanyID) == false)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked;
            //    }

            //}

            if (varRefDocID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_TTransferRequest.Check_For_MM_TStockTransferRequest(varRefDocID, varRefDocReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
                }

                if (varRefDocDate.Date > varTransactionDate.Date)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
                }
            }

            if (varGroupTCDID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD;
                }
            }

            return 0;
        }

        //Start...Srinivas
        public DataSet MM_TDirectStockTransfer_Import_Information
           (
               string varFileType,
               string varFilePath,

                int varCompanyID,
                //int varWarehouseID,
                int varOrganizationUnitID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                //byte varStockStatusID,
                int varItemID,
                string varCodeDescription,
                //bool varDeactivate,
                //bool varShowAll,
                //int varItemCategoryID,
                //int varItemGroupID,
                int varItemTypeID,
                byte varSituationID,
                int varReceivingOrganizationUnitID
           )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectStockTransfer();

            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectStockTransfer.Import_Information(varFileType, varFilePath,
                Session, varCompanyID, varOrganizationUnitID, varSalesOrganizationID, varDistributionChannelID, varItemID,
                varCodeDescription, varItemTypeID, varSituationID, varReceivingOrganizationUnitID);
        }
        //End...Srinivas

        #endregion

        [WebMethod]
        public byte MM_TDirectStockTransfer_SavingValidations1
            (
              int varRefDocID,
              int varRefDocReferenceID,
              int varBarCodeID,
              int varBarCodeDetailCodeID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TTransferRequest();

            if (varRefDocID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_TTransferRequest.Check_For_MM_TStockTransfer(varRefDocID, varRefDocReferenceID, varBarCodeID, varBarCodeDetailCodeID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return 1;
                }
            }
            return 0;
        }

        #region MM_TStockReturn

        [WebMethod]
        public int MM_TStockReturn_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                 int varReferenceID,
                byte varLanguageID,
                byte varTransactionID,
                int varNumberingTypeID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                string varRefDocNo,
                int varWarehouseID,
                int varReceivedFromOrganizationUnitID,
                string varParticulars,
                short varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varTransactionCode,
                out int varStockReturnID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockReturn.Insert((short)varSoftwareSubComponentID, varReferenceID, varLanguageID, varTransactionID, varNumberingTypeID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varEntryDate, varRefDocSoftwareSubComponentID, varRefDocNo, varWarehouseID, varReceivedFromOrganizationUnitID, varParticulars, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varTransactionCode, out varStockReturnID);
        }

        [WebMethod]
        public int MM_TStockReturn_Update
            (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varStockReturnID,
            int varReferenceID,
             byte varLanguageID,
            byte varTransactionID,
            string varTransactionNo,
            DateTime varTransactionDate,
            string varReferenceEntryNo,
            DateTime varEntryDate,
            short varRefDocSoftwareSubComponentID,
            string varRefDocNo,
            int varWarehouseID,
            int varReceivedFromOrganizationUnitID,
            string varParticulars,
            short varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockReturn.Update((short)varSoftwareSubComponentID, varStockReturnID, varReferenceID, varLanguageID, varTransactionID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varEntryDate, varWarehouseID, varReceivedFromOrganizationUnitID, varParticulars, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int MM_TStockReturn_Delete
            (int varStockReturnID, int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockReturn.Delete(varStockReturnID, varReferenceID);
        }

        [WebMethod]
        public DataSet MM_TStockReturn_Search
            (int varReferenceID,
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLanguageID,
            byte varTransactionID,
            int varNumberingTypeID,
            string varTransactionNo,
            DateTime varTransactionDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            Int16 varRefDocType,
            string varParticulars,
            out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockReturn();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TStockReturn.Search(varReferenceID, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLanguageID, varTransactionID, varNumberingTypeID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varRefDocType, varParticulars, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet MM_TStockReturn_Search_Detail_Information
            (
             byte varOrganizationLanguageID,
            byte varLanguageID,
            int varStockReturnID,
            int varReferenceID)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockReturn();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TStockReturn.Search_Detail_Information(varOrganizationLanguageID, varLanguageID, varStockReturnID, varReferenceID);
            return Sql_MyDataSet;
        }

        #endregion

        #region MM_MNote

        [WebMethod]
        public int MM_MNote_Insert
            (
                string varCode,
                string varDescription,
                string varInstructions,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varnoteCode
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MNote();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MNote.Insert(Session, varCode, varDescription, varInstructions, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varnoteCode);
        }

        [WebMethod]
        public int MM_MNote_Update
            (
                int varnoteID,
                string varCode,
                string varDescription,
                string varInstructions,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MNote();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MNote.Update(Session, varnoteID, varCode, varDescription, varInstructions, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int MM_MNote_Delete
            (int varnoteID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MNote();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MNote.Delete(varnoteID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MNote_Search
            (
                string varCode,
                string varDescription,
                string varInstructions,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MNote();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MNote.Search(Session, varCode, varDescription, varInstructions, out returnDataSet, out returnDataAdapter);
        }

        //Grid New Code
        [WebMethod]
        public DataSet MM_MNote_Search_Detail_Information
            (
                int varNoteID,
                short varNoteTypeSSCUsageID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MNote();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MNote.Search_Detail_Information(Session, varNoteID, varNoteTypeSSCUsageID);
            return Sql_MyDataSet;
        }
        //Grid New Code

        #endregion

        #region MM_TStockIssue

        [WebMethod]
        public int MM_TStockIssue_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varReferenceID,
                byte varLoginLanguageID,
                short varTransactiontypeID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                string varRefDocNo,
                int varOrganizationUnitID,
                string varStorageLocationCode,
                string varSupplierCode,
                string varParticulars,
                int varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varTransactionnumberout
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockIssue();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockIssue.Insert((short)varSoftwareSubComponentID, varReferenceID, varLoginLanguageID, varTransactiontypeID, varNumberingsystemID,
                                                                                            varTransactionnumber, varTransactiondate, varReferenceNumber, varEntryDate, varRefDocSoftwareSubComponentID, varRefDocNo,
                                                                                            varOrganizationUnitID, varStorageLocationCode, varSupplierCode, varParticulars, varCreatedbyID,
                                                                                            varModifyByID, varAutomaticNumberingSystem, out varTransactionnumberout);
        }

        [WebMethod]
        public int MM_TStockIssue_Update
            (int varStockIssueID,
                int varReferenceID,
                short varTransactiontypeID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                string varRefDocNo,
                int varOrganizationUnitID,
                string varStorageLocationCode,
                string varSupplierCode,
                string varParticulars,
                int varModifyByID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockIssue();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockIssue.Update(varStockIssueID, varReferenceID, varTransactiontypeID, varTransactionnumber, varTransactiondate, varReferenceNumber, varEntryDate, varRefDocSoftwareSubComponentID, varRefDocNo,
                                                                                            varOrganizationUnitID, varStorageLocationCode, varSupplierCode, varParticulars, varModifyByID);
        }

        [WebMethod]
        public int MM_TStockIssue_Delete
            (int varStockIssueID, int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockIssue();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockIssue.Delete(varStockIssueID, varReferenceID);
        }

        [WebMethod]
        public DataSet MM_TStockIssue_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varReferenceID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                short varTransactiontypeID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                string varRefDocNo,
                int varOrganizationUnitID,
                string varStorageLocationCode,
                string varSupplierCode,
                string varParticulars,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockIssue();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TStockIssue.Search((short)varSoftwareSubComponentID, varReferenceID, varOrganizationLanguageID, varLoginLanguageID, varTransactiontypeID, varNumberingsystemID,
                                                                                            varTransactionnumber, varTransactiondate, varReferenceNumber, varEntryDate, varRefDocSoftwareSubComponentID,
                                                                                            varRefDocNo, varOrganizationUnitID, varStorageLocationCode, varSupplierCode, varParticulars, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        #endregion

        #region MM_MItem_SalesGeneralOrganizationUnit

        [WebMethod]
        public int MM_MItem_SalesGeneralOrganizationUnit_Insert
            (
            byte varItemID,
            string varOrganizationUnitCode,
            byte varAvailabilityCheckID,
            bool varNegativeStock,
            int varTransportationGroupID,
            int varLoadingGroupID,
            decimal varSetupTime,
            decimal varProcessingTimeBaseQty,
            decimal varBaseQuantity,
            string varContainerRequirment,
            out short varRequiredFieldError
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_SalesGeneralOrganizationUnit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_SalesGeneralOrganizationUnit.Insert(Session, varItemID, varOrganizationUnitCode, varAvailabilityCheckID, varNegativeStock, varTransportationGroupID, varLoadingGroupID, varSetupTime, varProcessingTimeBaseQty, varBaseQuantity, varContainerRequirment, out varRequiredFieldError);
        }
        [WebMethod]
        public int MM_MItem_SalesGeneralOrganizationUnit_Update
            (int varItemID,
            string varOrganizationUnitCode,
            byte varAvailabilityCheckID,
            bool varNegativeStock,
            int varTransportationGroupID,
            int varLoadingGroupID,
            decimal varSetupTime,
            decimal varProcessingTimeBaseQty,
            decimal varBaseQuantity,
            string varContainerRequirment,
            out short varRequiredFieldError)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_SalesGeneralOrganizationUnit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_SalesGeneralOrganizationUnit.Update(Session, varItemID, varOrganizationUnitCode, varAvailabilityCheckID, varNegativeStock, varTransportationGroupID, varLoadingGroupID, varSetupTime, varProcessingTimeBaseQty, varBaseQuantity, varContainerRequirment, out varRequiredFieldError);
        }
        [WebMethod]
        public int MM_MItem_SalesGeneralOrganizationUnit_Delete
            (int varItemID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_SalesGeneralOrganizationUnit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_SalesGeneralOrganizationUnit.Delete(varItemID);
        }

        [WebMethod]
        public DataSet MM_MItem_SalesGeneralOrganizationUnit_Search
        (
            int varItemID,
            out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_SalesGeneralOrganizationUnit();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_SalesGeneralOrganizationUnit.Search(Session, varItemID, out returnDataAdapter);

            return Sql_MyDataSet;
        }

        #endregion

        #region MM_msupplier_correspondence_account_info

        [WebMethod]
        public int MM_msupplier_correspondence_account_info_Insert
            (int varSupplierID,
               int varReferenceID,
               string varDunningProcedureCode,
               short varFrequency,
               byte varDurationID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_CorrespondenceAccounting();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_CorrespondenceAccounting.Insert(Session, varSupplierID, varReferenceID, varDunningProcedureCode, varFrequency, varDurationID);

        }
        [WebMethod]
        public int MM_msupplier_correspondence_account_info_Update
            (int varSupplierID,
            int varReferenceID,
            string varDunningProcedureCode,
            short varFrequency,
            byte varDurationID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_CorrespondenceAccounting();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_CorrespondenceAccounting.Update(Session, varSupplierID, varReferenceID, varDunningProcedureCode, varFrequency, varDurationID);

        }

        [WebMethod]
        public int MM_msupplier_correspondence_account_info_Delete
            (int varSupplierID,
                int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_CorrespondenceAccounting();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_CorrespondenceAccounting.Delete(varSupplierID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_msupplier_correspondence_account_info_Search
        (
            int varSupplierID,
            int varReferenceID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_CorrespondenceAccounting();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_CorrespondenceAccounting.Search(Session, varSupplierID, varReferenceID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        //Checked 24/07/2010
        ///------------- new added 17 nov
        #region MM_MSupplier_AccountingInformation

        [WebMethod]
        public int MM_MSupplier_AccountingInformation_Insert
            (
                int varSupplierID,
                int varCompanyID,
                bool varDeactivate,
                int varGeneralLedgerAccountID,
                int varAuthorizationGroupID,
                int varCashManagementGroupID,
                int varReleaseGroupID,
                int varDunningProcedureID,
                short varStatementFrequency,
                byte varStatementFrequencyDurationID,
                int varPaymentToleranceGroupID,
                bool varIndividualPayment,
                bool varBlockPayment,
                int varBlockReasonUserDefinedTypeID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_AccountingInformation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_AccountingInformation.Insert(Session,
            varSupplierID, varCompanyID, varDeactivate, varGeneralLedgerAccountID, varAuthorizationGroupID, varCashManagementGroupID,
            varReleaseGroupID, varDunningProcedureID, varStatementFrequency, varStatementFrequencyDurationID,
            varPaymentToleranceGroupID, varIndividualPayment, varBlockPayment, varBlockReasonUserDefinedTypeID);
        }

        [WebMethod]
        public int MM_MSupplier_AccountingInformation_Update
             (int varSupplierID,
            int varCompanyID,
            bool varDeactivate,
            int varGeneralLedgerAccountID,
            int varAuthorizationGroupID,
            int varCashManagementGroupID,
            int varReleaseGroupID,
            int varDunningProcedureID,
            short varStatementFrequency,
            byte varStatementFrequencyDurationID,
            int varPaymentToleranceGroupID,
            bool varIndividualPayment,
            bool varBlockPayment,
            int varBlockReasonUserDefinedTypeID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_AccountingInformation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_AccountingInformation.Update(Session, varSupplierID,
            varCompanyID, varDeactivate, varGeneralLedgerAccountID, varAuthorizationGroupID, varCashManagementGroupID, varReleaseGroupID,
            varDunningProcedureID, varStatementFrequency, varStatementFrequencyDurationID, varPaymentToleranceGroupID, varIndividualPayment,
            varBlockPayment, varBlockReasonUserDefinedTypeID);

        }

        [WebMethod]
        public int MM_MSupplier_AccountingInformation_Delete
            (int varSupplierID, int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_AccountingInformation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_AccountingInformation.Delete(varSupplierID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplier_AccountingInformation_Search
            (
                int varSupplierID,
                int varCompanyID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_AccountingInformation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_AccountingInformation.Search(Session, varSupplierID, varCompanyID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        //-----------
        #region MM_MSupplier_Branch_Info

        [WebMethod]
        public int MM_MSupplier_Branch_Info_Insert
            (
                    int varSupplierID,
                    string varCode,
                    string varDescription,
                    string varContactPerson,
                    bool varIsHeadOffice,
                    string varParticulars,
                    out string varBranchCode,
                    DataSet SQL_MyDataSet_Detail_Information,
                    DataSet SQL_MyDataSet_Address_Information,
                    DataSet SQL_MyDataSet_ClassManagementLanguage_Information,
                    DataSet SQL_MyDataSet_LanguageSetting_Information,
                    DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_Branch_Info();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_Branch_Info.Insert(Session, varSupplierID, varCode, varDescription, varContactPerson, varIsHeadOffice, varParticulars, out varBranchCode, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Address_Information, SQL_MyDataSet_ClassManagementLanguage_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_Detail);
        }

        [WebMethod]
        public int MM_MSupplier_Branch_Info_Update
            (
                int varsupplierID,
                int varsupplierBranchID,
                string varCode,
                string varDescription,
                string varContactPerson,
                bool varIsHeadOffice,
                string varParticulars,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Address_Information,
                DataSet SQL_MyDataSet_ClassManagementLanguage_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_Branch_Info();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_Branch_Info.Update(Session, varsupplierID, varsupplierBranchID, varCode, varDescription, varContactPerson, varIsHeadOffice, varParticulars, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Address_Information, SQL_MyDataSet_ClassManagementLanguage_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_Detail);
        }

        [WebMethod]
        public int MM_MSupplier_Branch_Info_Delete
            (int varSupplierID,
             byte varBranchID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_Branch_Info();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_Branch_Info.Delete(varSupplierID, varBranchID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplier_Branch_Info_Search
            (
                int varSupplierID,
                byte varBranchID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                bool varIsHeadOffice,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_Branch_Info();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_Branch_Info.Search(Session,
           varSupplierID, varBranchID, varCode, varDescription, varIsHeadOffice, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_MSupplier_Branch_Info_Search_Detail_Information
            (
                int varSupplierBranchQualityTypeID,
                int varSupplierBranchID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_Branch_Info();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_Branch_Info.Search_Detail_Information(Session,
            varSupplierBranchQualityTypeID, varSupplierBranchID);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool Check_SupplierBranch_IsMapped
            (
               int varSupplierBranchID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_Branch_Info();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_Branch_Info.Check_SupplierBranch_IsMapped(varSupplierBranchID);
        }

        [WebMethod]
        public bool MM_MSupplier_Branch_Info_Check_For_HeadOffice_Exists
            (int varSupplierID, int varBranchID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_Branch_Info();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_Branch_Info.Check_For_HeadOffice_Exists(varSupplierID, varBranchID);
        }


        [WebMethod]
        public byte MM_MSupplierBranch_SavingValidations
            (
               int varSupplierBranchID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_Branch_Info();

            if (varSupplierBranchID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_Branch_Info.Check_SupplierBranch_IsMapped(varSupplierBranchID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six;
                }
            }
            return 0;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplier_Branch_Info_QuickSearch
        (
                int varSupplierID,
                int varSupplierBranchID,
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_Branch_Info();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_Branch_Info.QuickSearch(Session,
                 varSupplierID, varSupplierBranchID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        #endregion

        #region MM_MSupplier_Purchasing_Info

        [WebMethod]
        public int MM_MSupplier_Purchasing_Info_Insert
            (
                    int varSupplierID,
                    int varPurchasingOrganizationID,
                    byte varCurrencyID,
                    int varPayTermID,
                    byte varIncotermsID,
                    decimal varMinimumOrderValue,
                    string varShippingConditions,
                    bool varGRBasedInvoiceVerification,
                    decimal varReminder1,
                    decimal varReminder2,
                    decimal varReminder3,
                    bool varAcknowledgementRequired,
                    short varPlannedDeliveryTimeDays,
                    int varGroupTCDID,
                    int varPriceListID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_Purchasing_Info();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_Purchasing_Info.Insert(Session, varSupplierID,
                    varPurchasingOrganizationID,
                    varCurrencyID,
                    varPayTermID,
                    varIncotermsID,
                    varMinimumOrderValue,
                    varShippingConditions,
                    varGRBasedInvoiceVerification,
                    varReminder1,
                    varReminder2,
                    varReminder3,
                    varAcknowledgementRequired,
                    varPlannedDeliveryTimeDays,
                    varGroupTCDID,
                    varPriceListID);
        }

        [WebMethod]
        public int MM_MSupplier_Purchasing_Info_Update
            (
                int varSupplierID,
                int varPurchasingOrganizationID,
                byte varCurrencyID,
                int varPayTermID,
                byte varIncotermsID,
                decimal varMinimumOrderValue,
                string varShippingConditions,
                bool varGRBasedInvoiceVerification,
               decimal varReminder1,
                decimal varReminder2,
                decimal varReminder3,
                bool varAcknowledgementRequired,
                short varPlannedDeliveryTimeDays,
                int varGroupTCDID,
                int varPriceListID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_Purchasing_Info();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_Purchasing_Info.Update(Session, varSupplierID, varPurchasingOrganizationID, varCurrencyID, varPayTermID, varIncotermsID, varMinimumOrderValue, varShippingConditions, varGRBasedInvoiceVerification, varReminder1, varReminder2, varReminder3, varAcknowledgementRequired, varPlannedDeliveryTimeDays, varGroupTCDID, varPriceListID);
        }

        [WebMethod]
        public int MM_MSupplier_Purchasing_Info_Delete
            (int varSupplierID,
             int varPurchasingOrganizationID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_Purchasing_Info();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_Purchasing_Info.Delete(varSupplierID, varPurchasingOrganizationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplier_Purchasing_Info_Search
        (
            int varSupplierID,
            int varPurchasingOrganizationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
        )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_Purchasing_Info();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_Purchasing_Info.Search(Session, varSupplierID, varPurchasingOrganizationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplier_Purchasing_Info_QuickSearch
        (
                    int varSupplierID,
                    int varBusinessUnitID,
                    DateTime varTransactionDate,
                    byte varSituationID,
                   out DataSet returnDataSet,
                   out SqlDataAdapter returnDataAdapter
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_Purchasing_Info();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_Purchasing_Info.QuickSearch(Session, varSupplierID, varBusinessUnitID, varTransactionDate, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public byte MM_MSupplier_Purchasing_Info_SavingValidations

         (
               int varPurchasingOrganizationID,
               int varParentPayTermID,
               int varPayTermID,
               int varGroupTCDID,
               int varSupplierID,
               int varCompanyID,
              int varParentPriceList,
              int varPriceList

            )
        {
            //  BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            //  BL_Finance.Finance.Initialize_ClsFI_ACC_MExchangeRate();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPayTerm();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();

            if (varSupplierID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(varCompanyID, varSupplierID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight;
                }
            }

            if (varPurchasingOrganizationID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingOrganization.Check_MM_MPurchasingorganization_deactivate(varPurchasingOrganizationID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine;
                }
            }
            if (varPayTermID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MPayTerm.Check_Acc_mpayterm_Deactivated(varParentPayTermID, varPayTermID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten;
                }
            }
            if (varGroupTCDID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven;
                }
            }
            //if (varParentPriceList != 0)
            //{
            //    if (BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Check_SD_mpricelist_parent_Deactivated(varParentPriceList, varPriceList) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve;
            //    }
            //}
            return 0;
        }





        #endregion

        #region MM_MSupplier_PortalInformation

        [WebMethod]
        public int MM_MSupplier_PortalInformation_Insert
            (
               int varSupplierID,
               DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_PortalInformation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_PortalInformation.Save_Detail_Information(Session, varSupplierID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet MM_MSupplier_PortalInformation_Search
            (
                int varSupplierPortalID,
                int varSupplierID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_PortalInformation();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_PortalInformation.Search_Detail_Information(Session, varSupplierPortalID, varSupplierID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public int MM_MSupplier_PortalInformation_Delete
            (int varSupplierID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_PortalInformation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_PortalInformation.Delete(varSupplierID);
        }

        #endregion

        #region MM_MSupplier_PaymentControl

        [WebMethod]
        public int MM_MSupplier_PaymentControl_Insert
            (int varSupplierID,
                int varReferenceID,
                string varPaymentTermCode,
                string varPaymentToleranceGroupCode,
                bool varIndividualPayment,
                bool varBlockPayment,
                int varUserDefinedPaymentBlockRegionID,
                decimal varBillOfExchangeLimit,
                string varInvoiceVerificationToleranceGroupCode)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_PaymentControl();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_PaymentControl.Insert(Session, varSupplierID, varReferenceID, varPaymentTermCode, varPaymentToleranceGroupCode, varIndividualPayment, varBlockPayment, varUserDefinedPaymentBlockRegionID, varBillOfExchangeLimit, varInvoiceVerificationToleranceGroupCode);
        }

        [WebMethod]
        public int MM_MSupplier_PaymentControl_Update
            (int varSupplierID,
                int varReferenceID,
                string varPaymentTermCode,
                string varPaymentToleranceGroupCode,
                bool varIndividualPayment,
                bool varBlockPayment,
                int varUserDefinedPaymentBlockRegionID,
                decimal varBillOfExchangeLimit,
                string varInvoiceVerificationToleranceGroupCode)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_PaymentControl();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_PaymentControl.Update(Session, varSupplierID, varReferenceID, varPaymentTermCode, varPaymentToleranceGroupCode, varIndividualPayment, varBlockPayment, varUserDefinedPaymentBlockRegionID, varBillOfExchangeLimit, varInvoiceVerificationToleranceGroupCode);
        }

        [WebMethod]
        public int MM_MSupplier_PaymentControl_Delete
            (int varSupplierID,
                int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_PaymentControl();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_PaymentControl.Delete(varSupplierID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplier_PaymentControl_Search
        (
            int varSupplierID,
            int varReferenceID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_PaymentControl();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_PaymentControl.Search(Session, varSupplierID, varReferenceID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region MM_MAssignWarehouseToCompany

        //Grid New Code
        [WebMethod]
        public DataSet MM_MAssignWarehouseToCompany_Search_Detail_Information
        (
            int varWarehouseID
        )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MAssignWarehouseToCompany();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MAssignWarehouseToCompany.Search_Detail_Information(Session, varWarehouseID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int MM_MAssignWarehouseToCompany_Save_Detail_Information
        (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varWarehouseID,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MAssignWarehouseToCompany();
            returnVal = BL_MaterialManagement.MaterialManagement.ClsMM_MAssignWarehouseToCompany.Save_Detail_Information(Session, (short)varSoftwareSubComponentID, varWarehouseID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }


        #endregion

        #region MM_MSupplier_BankDetail

        [WebMethod]
        public int MM_MSupplier_BankDetail_Save_Detail_Information
            (
                int varSupplierID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
            )
        {
            int returnVal;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_BankDetail();
            returnVal = BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_BankDetail.Save_Detail_Information(Session, varSupplierID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail);
            return returnVal;
        }

        [WebMethod]
        public DataSet MM_MSupplier_BankDetail_Search_Detail_Information
        (
            int varSupplierID
        )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_BankDetail();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_BankDetail.Search_Detail_Information(Session, varSupplierID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public int MM_MSupplier_BankDetail_Delete
        (
             int varSupplierID,
             int varSupplierDetailID

        )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_BankDetail();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_BankDetail.Delete(varSupplierID, varSupplierDetailID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_Bank_Detail_Exist
           (
                int varExcludeSupplierBankDetailID,
                string varBankAccount,
                string varIFSCCode,
                string varSWIFTCode,
                string varMICRCode,
                string varIBAN,
                out bool varBankAccount_Exists,
                out bool varIFSCCode_Exists,
                out bool varSWIFTCode_Exists,
                out bool varMICRCode_Exists,
                out bool varIBAN_Exists
           )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier_BankDetail();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier_BankDetail.Check_Bank_Detail_Code(varExcludeSupplierBankDetailID, varBankAccount, varIFSCCode, varSWIFTCode, varMICRCode, varIBAN, out varBankAccount_Exists, out varIFSCCode_Exists, out varSWIFTCode_Exists, out varMICRCode_Exists, out varIBAN_Exists);

        }


        #endregion

        #region MM_TOpeningBalanceDocument

        [WebMethod]
        public int MM_TOpeningBalanceDocument_Save_Detail_Information
            (
                short varSoftwareSubComponentID,
                int varReferenceID,
                short varModuleSoftwareSubcomponentID,
                int varModuleID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TOpeningBalanceDocument();
            returnVal = BL_MaterialManagement.MaterialManagement.ClsMM_TOpeningBalanceDocument.Save_Detail_Information(Session, varModuleSoftwareSubcomponentID, varReferenceID, varModuleID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        [WebMethod]
        public DataSet MM_TOpeningBalanceDocument_Search_Detail_Information
        (
            int varOpeningBalanceDocumentID,
            BL_Common.Common.Enum_SoftwareSubComponent varModuleSoftwaresubcomponentID,
            int varModuleID
        )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TOpeningBalanceDocument();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TOpeningBalanceDocument.Search_Detail_Information(Session, varOpeningBalanceDocumentID, (short)varModuleSoftwaresubcomponentID, varModuleID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public byte MM_TOpeningBalanceDocument_SavingValidations_Detail
            (
               int varOpeningBlanceDocumentID,
               int varOpeningBlanceDocumentReferenceID,
               short varRefDocSoftwaresubcomponentID,
               decimal varRefDocBalanceAmount,
               decimal varRefDocBalanceAmount_Old,
               bool varFromDelete,
               bool varFromUpdate,
               bool varFromInsert

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TOpeningBalanceDocument();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            byte varOutPutSituationID = 0;

            if (varOpeningBlanceDocumentID != 0)
            {
                if (varFromUpdate == true)
                {
                    varOutPutSituationID = BL_MaterialManagement.MaterialManagement.ClsMM_TOpeningBalanceDocument.Check_For_MM_topeningbalancedocument(Session, varOpeningBlanceDocumentID, varOpeningBlanceDocumentReferenceID, varRefDocSoftwaresubcomponentID, varRefDocBalanceAmount, varRefDocBalanceAmount_Old, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
                    }
                }
                else if (varFromDelete == true)
                {
                    varOutPutSituationID = BL_MaterialManagement.MaterialManagement.ClsMM_TOpeningBalanceDocument.Check_For_MM_topeningbalancedocument(Session, varOpeningBlanceDocumentID, varOpeningBlanceDocumentReferenceID, varRefDocSoftwaresubcomponentID, varRefDocBalanceAmount, varRefDocBalanceAmount_Old, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
                    }
                }
            }
            else
            {
                if (varFromInsert == true)
                {
                    varOutPutSituationID = BL_MaterialManagement.MaterialManagement.ClsMM_TOpeningBalanceDocument.Check_For_MM_topeningbalancedocument(Session, varOpeningBlanceDocumentID, varOpeningBlanceDocumentReferenceID, varRefDocSoftwaresubcomponentID, varRefDocBalanceAmount, varRefDocBalanceAmount_Old, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
                    }
                }
            }

            return 0;
        }


        #endregion

        #region MM_MSupplierItemInformation

        [WebMethod]
        public int MM_MSupplierItemInformation_Save_Detail_Information
            (
                int varSupplierID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
            )
        {
            int returnVal;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierItemInformation();
            returnVal = BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierItemInformation.Save_Detail_Information(Session, varSupplierID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail);
            return returnVal;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplierItemInformation_Search_Detail_Information
        (
            int varSupplierID,
            string varvarSupplierItemNumber,
            int varItemCategoryID,
            int varItemGroupID,
            int varItemTypeID,
            byte varMapUnmapID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
        )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierItemInformation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierItemInformation.Search_Detail_Information(Session, varSupplierID, varvarSupplierItemNumber, varItemCategoryID, varItemGroupID, varItemTypeID, varMapUnmapID, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public int MM_MSupplierItemInformation_Save_Item_Detail_Information
            (int varSupplierID,
                int varItemID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnVal;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierItemInformation();
            returnVal = BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierItemInformation.Save_Item_Detail_Information(Session, varSupplierID, varItemID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        [WebMethod]
        public DataSet MM_MSupplierItemInformation_Search_Item_Detail_Information
        (
            int varSupplierID,
            int varItemID)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierItemInformation();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierItemInformation.Search_Item_Detail_Information(Session, varSupplierID, varItemID);
            return Sql_MyDataSet;
        }



        [WebMethod]
        public byte MM_MSupplierItemInformation_SavingValidations
            (
               int varSupplierID,
               int varCompanyID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(0, 0) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
            }
            return 0;
        }

        #endregion

        #region MM_MSupplierEvaluationWeighting

        [WebMethod]
        public int MM_MSupplierEvaluationWeighting_Save_Detail_Information
            (
                int varPurchasingOrganizationID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierEvaluationWeighting();
            returnVal = BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierEvaluationWeighting.SaveDetailInformation(Session, varPurchasingOrganizationID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        [WebMethod]
        public DataSet MM_MSupplierEvaluationWeighting_Search_Detail_Information
        (int varPurchasingOrganizationID)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplierEvaluationWeighting();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MSupplierEvaluationWeighting.Search_Detail_Information(Session, varPurchasingOrganizationID);
            return Sql_MyDataSet;
        }

        #endregion

        #region MM_MItem

        [WebMethod]
        public int MM_MItem_Insert
        (
                int varItemTypeID,
                int varNumberingSystemID,
                string varCode,
                string varLegacyCode,
                string varDescription,
                string varInvoiceDescription,
                int varItemGroupID,
                int varItemCategoryID,
                int varBaseUOMID,
                decimal varWeight,
                int varWeightUOMID,
                decimal varVolume,
                int varVolumeUOMID,
                int varUOMGroupID,
                int varItemClassID,
                string varPartNo,
                string varPacking,
                string varBrand,
                string varRemark,
                bool varHasAttributeDetail,
                int varItemAccountDefinationID,
                short varCostingLevelSSCID,
                decimal varCompanyStandardCost,
                short varBatchLevelSSCID,
                byte varLotSerialControlID,
                int varLotNumberingSystemID,
                int varSerialNumberingSystemID,
                int varItemMappingID,
                int varArttribute,
                bool varAutomaticNumberingSystem,
                bool varIsAsset,
                bool varAllowMultipleBarcode,
                string varHSN,
                 bool varReorderLevelApplicable,
                 decimal varMRPPrice,
                byte[] varItemImage,
                int varItemSubGroupID,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varItemCode,
                out int varItemID, decimal varSafetyStockandinDays,
                bool varFIFOSystemApplicable,
                 string VarPurchaseType,
             int VarSupplierID,
             string VarItemSubCategory,
             string VarOwnName,
             bool varShowConsumptionTrend, string varItemStatus, int varMaterialTypeID
)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Insert(Session, varItemTypeID, varNumberingSystemID, varCode, varLegacyCode, varDescription, varInvoiceDescription, varItemGroupID, varItemCategoryID, varBaseUOMID, varWeight, varWeightUOMID, varVolume, varVolumeUOMID, varUOMGroupID, varItemClassID, varPartNo, varPacking, varBrand, varRemark, varHasAttributeDetail, varItemAccountDefinationID, varCostingLevelSSCID, varCompanyStandardCost, varBatchLevelSSCID, varLotSerialControlID, varLotNumberingSystemID, varSerialNumberingSystemID, varItemMappingID, varArttribute, varAutomaticNumberingSystem, varIsAsset, varAllowMultipleBarcode, varHSN, varReorderLevelApplicable, varMRPPrice, varItemImage, varItemSubGroupID, SQL_MyDataSet_LanguageSetting_Information, out varItemCode, out varItemID, varSafetyStockandinDays, varFIFOSystemApplicable, VarPurchaseType, VarSupplierID, VarItemSubCategory, VarOwnName, varShowConsumptionTrend, varItemStatus, varMaterialTypeID);//varDivisionID, 
        }

        [WebMethod]
        public int MM_MItem_Update
            (
            int varItemID,
            int varItemCategoryID,
            string varCode,
            string varLegacyCode,
            string varDescription,
            string varInvoiceDescription,
            int varItemGroupID,
            int varBaseUOMID,
            decimal varWeight,
            int varWeightUOMID,
            decimal varVolume,
            int varVolumeUOMID,
            int varUOMGroupID,
            int varItemClassID,
            string varPartNo,
            string varPacking,
            string varBrand,
            string varRemark,
            bool varHasAttributeDetail,
            int varItemAccountDefinationID,
            short varCostingLevelSSCID,
            decimal varCompanyStandardCost,
            short varBatchLevelSSCID,
            byte varLotSerialControlID,
            int varLotNumberingSystemID,
            int varSerialNumberingSystemID,
            int varItemMappingID,
            int varArttribute,
            bool varAutomaticNumberingSystem,
             bool varIsAsset,
             bool varAllowMultipleBarcode,
            string varHSN,
            bool varReorderLevelApplicable,
            decimal varMRPPrice,
              byte[] varItemImage, decimal varSaftyStockandinDays,
             int varItemSubGroupID,
             bool varFIFOSystemApplicable,
             string VarPurchaseType,
             int VarSupplierID,
             string VarItemSubCategory,
             string VarOwnName,
             bool varShowConsumptionTrend,
             string varFolderPath, string varVirtualPath,
             bool varDeactive, int varItemTypeID,
            DataSet SQL_MyDataSet_LanguageSetting_Information, string varItemStatus, int varMaterialTypeID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Update(Session, varItemID, varItemCategoryID, varCode, varLegacyCode, varDescription, varInvoiceDescription, varItemGroupID, varBaseUOMID, varWeight, varWeightUOMID, varVolume, varVolumeUOMID, varUOMGroupID, varItemClassID, varPartNo, varPacking, varBrand, varRemark, varHasAttributeDetail, varItemAccountDefinationID, varCostingLevelSSCID, varCompanyStandardCost, varBatchLevelSSCID, varLotSerialControlID, varLotNumberingSystemID, varSerialNumberingSystemID, varItemMappingID, varArttribute, varAutomaticNumberingSystem, varIsAsset, varAllowMultipleBarcode, varHSN, varReorderLevelApplicable, varMRPPrice, varItemImage, varSaftyStockandinDays, varItemSubGroupID, varFIFOSystemApplicable, VarPurchaseType, VarSupplierID, VarItemSubCategory, VarOwnName, varShowConsumptionTrend,
               varFolderPath, varVirtualPath, varDeactive, varItemTypeID, SQL_MyDataSet_LanguageSetting_Information, varItemStatus, varMaterialTypeID);// varDivisionID, 
        }

        [WebMethod]
        public int MM_MItem_Delete
            (int varItemID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Delete(varItemID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItem_Search
            (
            int varItemTypeID,
            string varCode,
            string varLegacyCode,
            string varDescription,
            int varItemCategoryID,
            string varInvoiceDescription,
            int varItemGroupID,
            int varBaseUOMID,
            int varWeightUOMID,
            int varVolumeUOMID,
            int varUOMGroupID,
            int varClassManagementID,
            string varPartNo,
            string varPacking,
            string varBrand,
            string varRemark,
            int varItemAccountDefinationID,
            short varCostingLevelSSCID,
            short varBatchLevelSSCID,
            byte varLotSerialControlID,
            int varLotNumberingSystemID,
            int varSerialNumberingSystemID,
            // bool varFIFOSystemApplicableID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Search(Session, varItemTypeID, varCode, varLegacyCode, varDescription, varInvoiceDescription, varItemGroupID, varItemCategoryID, varBaseUOMID, varWeightUOMID, varVolumeUOMID, varUOMGroupID, varClassManagementID, varPartNo, varPacking, varBrand, varRemark, varItemAccountDefinationID, varCostingLevelSSCID, varBatchLevelSSCID, varLotSerialControlID, varLotNumberingSystemID, varSerialNumberingSystemID, out returnDataSet, out returnDataAdapter);
        }


        //Start...Srinivas
        public DataSet MM_MItemMaster_Import_Information
           (
               string varFileType,
               string varFilePath,
                int varSSCID,
                out string varMessage
           )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();

            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Import_Information(varFileType, varFilePath,
                varSSCID, Session, out varMessage);
        }
        //End...Srinivas

        //20 March rupesh
        [WebMethod]
        public DataSet MM_GoodReceipt_UpdateLotNumberFromExcelFile
         (string varFileType,
               string varFilePath,
                DataSet ds_result,
                out string varMessage)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.MM_GoodReceipt_UpdateLotNumberFromExcelFile(varFileType, varFilePath,
                ds_result, Session, out varMessage);
        }

        //20 March rupesh

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItem_QuickSearch
            (
            int varCompanyID,
            int varWarehouseID,
            int varOrganizationUnitID,
            int varSalesOrganizationID,
            int varDistributionChannelID,
            byte varStockStatusID,
            int varItemID,
            string varCodeDescription,
            bool varDeactivate,
            bool varShowAll,
            int varItemCategoryID,
            int varItemGroupID,
            int varItemTypeID,
            byte varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.QuickSearch(Session, varCompanyID, varWarehouseID, varOrganizationUnitID, varSalesOrganizationID, varDistributionChannelID, varStockStatusID, varItemID, varCodeDescription, varDeactivate, varShowAll, varItemCategoryID, varItemGroupID, varItemTypeID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItem_Barcode
            (
            int varCompanyID,
            int varOrganizationUnitID,
            string varCodeDescription,
            byte varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.MM_MItem_Barcode(Session, varCompanyID, varOrganizationUnitID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItem_Configuration_QuickSearch
            (
            short varSoftwareSubComponentID,
                int varCompanyID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                short varBusinessProcessSoftwaresubcomponentID,
                int varOrganizationUnitID,
                int varWarehouseID,
                byte varStockStatusID,
                int varItemID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Item_Configuration_QuickSearch(Session, varSoftwareSubComponentID, varCompanyID, varSalesOrganizationID, varDistributionChannelID, varBusinessProcessSoftwaresubcomponentID, varOrganizationUnitID, varWarehouseID, varStockStatusID, varItemID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_MItem_ItemList_Inherit
            (
             int varLoginCompanyID,
             int varLoginOrganizationUnitID,
             byte varItemTypeID,
             byte varSourceID,
             byte varItemUsageID,
             string varFromItemCode,
             string varToItemCode,
             out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.ItemList_Inherit(Session, varLoginCompanyID, varLoginOrganizationUnitID, varItemTypeID, varSourceID, varItemUsageID, varFromItemCode, varToItemCode, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool Check_Item_ISDeactivated
            (
               int varItemID,
               int varCompanyID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_Item_IsDeactivated(varItemID, varCompanyID);
        }

        [WebMethod]
        public bool Check_Item_IsMapped
            (
               int varItemID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_Item_IsMapped(varItemID);
        }

        //rupesh
        [WebMethod]
        public int MM_MItem_Get_ClosingStock_ThirdParty
                   (
                        string varCode,
                        int varItemID,
                        int varSituationID,
                        out int varStock
                   )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_MM_TItem_ClosingStock_ThirdParty
             (varCode, varItemID, varSituationID, out varStock);

        }

        public bool Check_Item_Description_Uniquekey
            (
               string varDescription
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_Item_Description_Uniquekey(varDescription);
        }

        [WebMethod]
        public byte MM_MItem_SavingValidations
            (
               int varItemTypeID,
               string varWeight,
               string varWeightUOMID,
               string varVolume,
               string varVolumeUOMID,
               bool varScreenInEditMode,
               int varUOMGroupID,
               int varUOMGroupID_OLD,
               int varBaseUOMID,
               int varBaseUOMID_OLD,
               int varWeightUOMID_OLD,
               int varVolumeUOMID_OLD,
               int varNumberingSystemID,
               int varItemCategoryID,
               int varItemCategoryID_OLD,
               int varItemGroupID,
               int varItemGroupID_OLD
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemType();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemCategory();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemGroup();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOMGroup();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();

            if (varNumberingSystemID == Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen;
            }
            if (BL_MaterialManagement.MaterialManagement.ClsMM_MItemType.Check_For_ItemType_WeightVolumeRelevant(varItemTypeID) == true)
            {
                if (varWeight == "" && varWeightUOMID == "" && varVolume == "" && varVolumeUOMID == "")
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
                }
                else if (varWeight != "" && varWeight != BL_Common.Common.Const_Zero_Value_In_String_DataType && (varWeightUOMID == "" || varWeightUOMID == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve;
                }
                else if (varVolume != "" && varVolume != BL_Common.Common.Const_Zero_Value_In_String_DataType && (varVolumeUOMID == "" || varVolumeUOMID == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen;
                }
            }
            if (varScreenInEditMode == true)
            {
                if (varItemCategoryID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) && varItemCategoryID != varItemCategoryID_OLD)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItemCategory.Check_For_MM_mitemcategory_IsLastNode(varItemCategoryID) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
                    }
                }
                if (varItemGroupID != varItemGroupID_OLD)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItemGroup.Check_For_MM_MITEMGroup_IsLastNode(varItemGroupID) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
                    }
                }
                if (varUOMGroupID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) && varUOMGroupID != varUOMGroupID_OLD)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOMGroup.Check_For_MM_MUOMGroup(varUOMGroupID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
                    }
                }
                if (varBaseUOMID != varBaseUOMID_OLD)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varBaseUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
                    }
                }
                if (varWeightUOMID != "" && varWeightUOMID != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToInt32(varWeightUOMID) != varWeightUOMID_OLD)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(Convert.ToInt32(varWeightUOMID), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
                    }
                }
                if (varVolumeUOMID != "" && varVolumeUOMID != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToInt32(varVolumeUOMID) != varVolumeUOMID_OLD)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(Convert.ToInt32(varVolumeUOMID), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
                    }
                }

            }
            if (varScreenInEditMode == false)
            {
                if (varItemCategoryID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItemCategory.Check_For_MM_mitemcategory_IsLastNode(varItemCategoryID) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
                    }
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItemGroup.Check_For_MM_MITEMGroup_IsLastNode(varItemGroupID) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
                }
                if (varUOMGroupID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOMGroup.Check_For_MM_MUOMGroup(varUOMGroupID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
                    }
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varBaseUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
                }
                if (varWeightUOMID != "" && varWeightUOMID != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(Convert.ToInt32(varWeightUOMID == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varWeightUOMID), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
                    }
                }
                if (varVolumeUOMID != "" && varVolumeUOMID != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(Convert.ToInt32(varVolumeUOMID == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varVolumeUOMID), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
                    }
                }

            }

            return 0;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItem_ItemInformationAsPerSystem
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varStorageLocationID,
                int varStorageSectionID,
                int varStorageBinID,
                int varItemID,
                int varUomID,
                byte varStockTypeID,
                byte varStockSubTypeID,
                byte varStockStatusID,
                out decimal varTotalStock,
                out decimal varCostPerItem
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem
             (Session, varCompanyID, varOrganizationUnitID, varWarehouseID, varStorageLocationID, varStorageSectionID,
                varStorageBinID, varItemID, varUomID, varStockTypeID, varStockSubTypeID, varStockStatusID,
                out varTotalStock, out varCostPerItem);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItem_Get_ItemCost
            (
                 int varReferenceID,
                 int varCompanyID,
                 int varItemID,
                 decimal varUnits,
                 decimal varNetUnitprice,
                 decimal varOldUnits,
                 decimal varOldNetUnitprice,
                 byte varSituationID,
                 out decimal varItemCost,
                 out int varCostingReferenceID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_MM_TItem_Cost
             (Session, varReferenceID, varCompanyID, varItemID, varUnits, varNetUnitprice, varOldUnits, varOldNetUnitprice, varSituationID, out varItemCost, out varCostingReferenceID);

        }
        [WebMethod]
        public decimal Get_BaseUOMUnits
            (
                 int varItemID,
                 int VarUOMID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Get_BaseUOMUnits
             (varItemID, VarUOMID);

        }

        [WebMethod]
        public bool Check_MM_MItem
            (
            int varItemID,
            int varReferenceID,
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            DateTime varTransactionDate,
            byte varItemTypeSituationID,
            byte varSituationID

            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, varItemTypeSituationID, varSituationID);

        }

        #endregion


        // #region MM_MItemAttributeDetail

        // //Grid New Code
        // [WebMethod]
        // public DataSet MM_MItemAttributeDetail_Search_Detail_Information
        // (
        //     int varItemID
        // )
        // {
        //     DataSet Sql_MyDataSet;
        //     BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemAttributeDetail();
        //     Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItemAttributeDetail.Search_Detail_Information(Session, varItemID);
        //     return Sql_MyDataSet;
        // }

        // [WebMethod]
        // public int MM_MItemAttributeDetail_Save_Detail_Information
        //(int varItemID,
        //     DataSet SQL_MyDataSet_Detail_Information
        // )
        // {
        //     int returnVal;
        //     BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemAttributeDetail();
        //     returnVal = BL_MaterialManagement.MaterialManagement.ClsMM_MItemAttributeDetail.Save_Detail_Information(varItemID, SQL_MyDataSet_Detail_Information);
        //     return returnVal;
        // }


        // #endregion

        #region MM_MItem_OUConfiguration

        [WebMethod]
        public int MM_MItem_OUConfiguration_Bulk_Insert
        (DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_OUConfiguration();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_OUConfiguration.Bulk_Insert(Session, SQL_MyDataSet_Detail_Information);
        }



        [WebMethod]
        public int MM_MItem_OUConfiguration_Insert
        (int varItemID,
            int varOrganizationUnitID,
            int varStockUOMID,
            int varCostingMethodID,
            decimal varStandardCost,
            byte varSourceID,
            int varPurchasingOrganizationID,
            int varPurchasingGroupID,
            byte varItemUsageID,
            byte varAllocationMethodID,
            byte varLotSerialControlID,
            int varLotNumberingSystemID,
            int varSerialNumberingSystemID,
            byte varTrackingID,
            decimal varSelfLife,
            byte varDurationID,
            byte varPlanningTypeID,
            short varReorderActivityBySSCID,
            decimal varReorderLevel,
            decimal varReorderQuantity,
            decimal varMinimumQuatity,
            decimal varMaximumQuantity,
            bool varStorageAllocationMandatory,
            decimal varStandardUnitPurchasePrice,
            int varPurchaseUOMID,
            int varStandardSupplierID,
            decimal varMinimumRemainingSelfLife,
            byte varMinimumRemainingSelfLifeDurationID,
            decimal varStorageCondition,
            decimal varTemperatureCondition,
            bool varAllowNegativeStock,
            bool varIsStockAvailable,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_OUConfiguration();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_OUConfiguration.Insert(Session, varItemID, varOrganizationUnitID, varStockUOMID, varCostingMethodID, varStandardCost, varSourceID, varPurchasingOrganizationID, varPurchasingGroupID, varItemUsageID, varAllocationMethodID, varLotSerialControlID, varLotNumberingSystemID, varSerialNumberingSystemID, varTrackingID, varSelfLife, varDurationID, varPlanningTypeID, varReorderActivityBySSCID, varReorderLevel, varReorderQuantity, varMinimumQuatity, varMaximumQuantity, varStorageAllocationMandatory, varStandardUnitPurchasePrice, varPurchaseUOMID, varStandardSupplierID, varMinimumRemainingSelfLife, varMinimumRemainingSelfLifeDurationID, varStorageCondition, varTemperatureCondition, varAllowNegativeStock, varIsStockAvailable, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int MM_MItem_OUConfiguration_Update
            (int varItemID,
            int varOrganizationUnitID,
            int varStockUOMID,
            int varCostingMethodID,
            decimal varStandardCost,
            byte varSourceID,
            int varPurchasingOrganizationID,
            int varPurchasingGroupID,
            byte varItemUsageID,
            byte varAllocationMethodID,
            byte varLotSerialControlID,
            int varLotNumberingSystemID,
            int varSerialNumberingSystemID,
            byte varTrackingID,
            decimal varSelfLife,
            byte varDurationID,
            byte varPlanningTypeID,
            short varReorderActivityBySSCID,
            decimal varReorderLevel,
            decimal varReorderQuantity,
            decimal varMinimumQuatity,
            decimal varMaximumQuantity,
            bool varStorageAllocationMandatory,
            decimal varStandardUnitPurchasePrice,
            int varPurchaseUOMID,
            int varStandardSupplierID,
            decimal varMinimumRemainingSelfLife,
            byte varMinimumRemainingSelfLifeDurationID,
            decimal varStorageCondition,
            decimal varTemperatureCondition,
            bool varAllowNegativeStock,
            bool varIsStockAvailable,
             DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_OUConfiguration();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_OUConfiguration.Update(Session, varItemID, varOrganizationUnitID, varStockUOMID, varCostingMethodID, varStandardCost, varSourceID, varPurchasingOrganizationID, varPurchasingGroupID, varItemUsageID, varAllocationMethodID, varLotSerialControlID, varLotNumberingSystemID, varSerialNumberingSystemID, varTrackingID, varSelfLife, varDurationID, varPlanningTypeID, varReorderActivityBySSCID, varReorderLevel, varReorderQuantity, varMinimumQuatity, varMaximumQuantity, varStorageAllocationMandatory, varStandardUnitPurchasePrice, varPurchaseUOMID, varStandardSupplierID, varMinimumRemainingSelfLife, varMinimumRemainingSelfLifeDurationID, varStorageCondition, varTemperatureCondition, varAllowNegativeStock, varIsStockAvailable, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int MM_MItem_OUConfiguration_Delete
            (int varItemID, int varOrganizationUnitID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_OUConfiguration();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_OUConfiguration.Delete(varItemID, varOrganizationUnitID);
        }

        [WebMethod]
        public DataSet MM_MItem_OUConfiguration_Search
            (
            int varItemID, int varOrganizationUnitID,
            out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_OUConfiguration();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_OUConfiguration.Search(Session, varItemID, varOrganizationUnitID, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet MM_MItem_Search_OUConfiguratio_storage_location
        (
            short varSoftwareSubComponentID,
            int varItemID,
            int varOrganizationUnitID
         )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_OUConfiguration();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_OUConfiguration.Search_OUConfiguratio_storage_location(Session, (short)varSoftwareSubComponentID, varItemID, varOrganizationUnitID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public byte MM_MItem_OUConfiguration_SavingValidations
            (
               bool varScreenInEditMode,
               int varCompanyID,
               int varItemID,
               int varItemID_OLD,
               int varOrganizationUnitID,
               int varOrganizationUnitID_OLD,
               int varStockUOMID,
               int varStockUOMID_OLD,
               int varPurchaseUOMID,
               int varPurchaseUOMID_OLD,
               int varSupplierID,
               int varSupplierID_OLD,
               decimal varMinQuantity,
               decimal varMaxQuantity

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_CompanyConfiguration();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (varScreenInEditMode == true)
            {
                if (varItemID != varItemID_OLD)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem_CompanyConfiguration.Check_For_MM_MITEM_CompanyConfiguration_Deactivate(varItemID, varCompanyID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight;
                    }
                }
                if (varOrganizationUnitID != varOrganizationUnitID_OLD)
                {
                    if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine;
                    }
                }
                if (varStockUOMID != varStockUOMID_OLD)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varStockUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten;
                    }
                }
                if (varPurchaseUOMID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) && varPurchaseUOMID != varPurchaseUOMID_OLD)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varPurchaseUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven;
                    }
                }
                if (varSupplierID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) && varSupplierID != varSupplierID_OLD)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(varCompanyID, varSupplierID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve;
                    }
                }

            }
            if (varScreenInEditMode == false)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem_CompanyConfiguration.Check_For_MM_MITEM_CompanyConfiguration_Deactivate(varItemID, varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight;
                }
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine;
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varStockUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten;
                }
                if (varPurchaseUOMID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varPurchaseUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven;
                    }
                }
                if (varSupplierID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(varCompanyID, varSupplierID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve;
                    }
                }

            }
            if (varMinQuantity > varMaxQuantity)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven;
            }

            return 0;
        }


        #endregion

        #region MM_MItem_CompanyConfiguration

        [WebMethod]
        public int MM_MItem_CompanyConfiguration_Insert
            (int varItemID,
            int varCompanyID,
            bool varDeactivate,
            int varAuthorizationGroupID,
            int varPurchasingValueKeyID,
            decimal varStandardCost,
            decimal varCompanyWiseAverageCost,
            int varPurchaseUOMID,
            bool varAllowNegativeStock,
            byte varLotSerialControlID,
            int varLotNumberingSystemID,
            int varSerialNumberingSystemID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_CompanyConfiguration();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_CompanyConfiguration.Insert(varItemID, varCompanyID, varDeactivate, varAuthorizationGroupID, varPurchasingValueKeyID, varStandardCost, varCompanyWiseAverageCost, varPurchaseUOMID, varAllowNegativeStock, varLotSerialControlID, varLotNumberingSystemID, varSerialNumberingSystemID);
        }
        [WebMethod]
        public int MM_MItem_CompanyConfiguration_Update
            (int varItemID,
            int varCompanyID,
            bool varDeactivate,
            int varAuthorizationGroupID,
            int varPurchasingValueKeyID,
            decimal varStandardCost,
            decimal varCompanyWiseAverageCost,
            int varPurchaseUOMID,
            bool varAllowNegativeStock,
            byte varLotSerialControlID,
            int varLotNumberingSystemID,
            int varSerialNumberingSystemID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_CompanyConfiguration();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_CompanyConfiguration.Update(varItemID, varCompanyID, varDeactivate, varAuthorizationGroupID, varPurchasingValueKeyID, varStandardCost, varCompanyWiseAverageCost, varPurchaseUOMID, varAllowNegativeStock, varLotSerialControlID, varLotNumberingSystemID, varSerialNumberingSystemID);
        }

        [WebMethod]
        public int MM_MItem_CompanyConfiguration_Delete
            (int varItemID,
            int varCompanyID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_CompanyConfiguration();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_CompanyConfiguration.Delete(varItemID, varCompanyID);
        }

        [WebMethod]
        public DataSet MM_MItem_CompanyConfiguration_Search
            (
            int varItemID,
            int varCompanyID,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_CompanyConfiguration();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_CompanyConfiguration.Search(Session, varItemID, varCompanyID, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool Check_MM_MITEM_CompanyConfiguration_Deactivate
            (
               int varItemID,
               int varCompanyID

            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_CompanyConfiguration();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_CompanyConfiguration.Check_For_MM_MITEM_CompanyConfiguration_Deactivate(varItemID, varCompanyID);

        }


        #endregion

        #region MM_MItem_Inherit

        [WebMethod]
        public DataSet MM_MItem_Inherit_GetItemInheritDetail
            (
            int varFromOrganizationUnitID,
            byte varItemTypeID,
            byte varSourceID,
            byte varItemUsageID,
            DataSet SQL_MyDataSet_OUDetail_Information,
            DataSet SQL_MyDataSet_ItemDetail_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_Inherit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem_Inherit.Search_GetItemInheritDetail(Session, varFromOrganizationUnitID, varItemTypeID, varSourceID, varItemUsageID, SQL_MyDataSet_OUDetail_Information, SQL_MyDataSet_ItemDetail_Information);
        }


        [WebMethod]
        public DataSet MM_MItem_Inherit_SearchOrganizationUnit
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
            int varLoginCompanyID,
            int varLoginOrganizationUnitID,
            string varCodeDescription,
            out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_Inherit();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_Inherit.SearchOrganizationUnit(Session, (short)varSoftwareSubcomponentID, varLoginCompanyID, varLoginOrganizationUnitID, varCodeDescription, out returnDataAdapter);
            return Sql_MyDataSet;
        }


        #endregion

        #region MM_TVisitorpass

        [WebMethod]
        public int MM_TVisitorpass_Insert1
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varReferenceID,
                DataRow MyDataRow
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TVisitorpass();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TVisitorpass.Insert1(Session, (short)varSoftwareSubComponentID, varReferenceID, MyDataRow);
        }

        [WebMethod]
        public int MM_TVisitorpass_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCompanyID,
                int varWarehouseID,
                int varOrganizationUnitID,
                string varGateNumber,
                DateTime varEntryDate,
                DateTime varEntryTime,
                bool varIsExit,
                DateTime varExitDate,
                DateTime varExitTime,
                string varVisitorName,
                string varVisitorName1,
                string varContactNumber,
                string varVisitorPassNo,
                string varCompanyName,
                string varCompanyName1,
                byte varPurposeOfVisitID,
                bool varPriorAppointment,
                string varMeetingWith,
                string varMeetingWith1,
                int varEmployeeID,
                string varRemark,
                string varRemark1,
                out int varVisitorPassID,
                out int varVisitorPassReferenceID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TVisitorpass();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TVisitorpass.Insert(Session,
                (short)varSoftwareSubComponentID, varCompanyID, varWarehouseID, varOrganizationUnitID,
                varGateNumber, varEntryDate, varEntryTime, varIsExit, varExitDate, varExitTime, varVisitorName, varVisitorName1,
                varContactNumber, varVisitorPassNo, varCompanyName, varCompanyName1, varPurposeOfVisitID,
                varPriorAppointment, varMeetingWith, varMeetingWith1, varEmployeeID, varRemark,
                varRemark1, out varVisitorPassID, out varVisitorPassReferenceID);
        }
        [WebMethod]
        public int MM_TVisitorpass_Update1
            (int varReferenceID,
                DataRow MyDataRow
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TVisitorpass();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TVisitorpass.Update1(Session, varReferenceID, MyDataRow);
        }

        [WebMethod]
        public int MM_TVisitorpass_Update
            (
                int varVisitorPassID,
                int varReferenceID,
                string varGateNumber,
                DateTime varEntryDate,
                DateTime varEntryTime,
                bool varIsExit,
                DateTime varExitDate,
                DateTime varExitTime,
                string varVisitorName,
                string varVisitorName1,
                string varContactNumber,
                string varVisitorPassNo,
                string varCompanyName,
                string varCompanyName1,
                byte varPurposeOfVisitID,
                bool varPriorAppointment,
                string varMeetingWith,
                string varMeetingWith1,
                int varEmployeeID,
                string varRemark,
                string varRemark1)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TVisitorpass();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TVisitorpass.Update(Session,
                 varVisitorPassID, varReferenceID, varGateNumber, varEntryDate, varEntryTime, varIsExit, varExitDate,
                 varExitTime, varVisitorName, varVisitorName1, varContactNumber, varVisitorPassNo, varCompanyName,
                 varCompanyName1, varPurposeOfVisitID, varPriorAppointment, varMeetingWith, varMeetingWith1,
                 varEmployeeID, varRemark, varRemark1);
        }

        [WebMethod]
        public int MM_TVisitorpass_Delete
            (int varVisitorPassID,
            int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TVisitorpass();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TVisitorpass.Delete(varVisitorPassID, varReferenceID);

        }

        [WebMethod]
        public DataSet MM_TVisitorpass_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCompanyID,
                int varWarehouseID,
                int varOrganizationUnitID,
                int varVisitorPassID,
                string varGateNumber,
                DateTime varEntryDate,
                string varVisitorName,
                string varContactNumber,
                string varVisitorPassNo,
                bool varVisitorNotLeft,
                bool varShowAll,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TVisitorpass();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TVisitorpass.Search(Session,
                (short)varSoftwareSubComponentID, varCompanyID, varWarehouseID, varOrganizationUnitID,
                varVisitorPassID, varGateNumber, varEntryDate, varVisitorName, varContactNumber,
                varVisitorPassNo, varVisitorNotLeft, varShowAll, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public byte MM_TVisitorpass_SavingValidations
            (
               int varCompanyID,
               int varOrganizationUnitID,
               int varWarehouseID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();

            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_OrganizationUnit;
                }
            }
            //if (varWarehouseID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Warehouse;
            //    }
            //}

            return 0;
        }

        #endregion


        #region MM_TGateEntry

        [WebMethod]
        public int MM_TGateEntry_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                DateTime varTransactionTime,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferanceID,
                string varContactPerson,
                byte varTransportationmodeID,
                string varTransportCompany,
                string varTransportersNoteNo,
                string varDeliveryChallanNo,
                DateTime varDeliveryDocumentDate,
                Decimal varNoofItemPackages,
                int varItemUOMID,
                Decimal varTotalWeight,
                string varDriverDetail,
                string varVehicalNo,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize,
                out string varGateEntryTransactionNumber,
                out int varGateEntryID,
                out int varGateEntryReferenceID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGateEntry();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGateEntry.Insert(Session, (short)varSoftwareSubComponentID, varOrganizationUnitID, varStatusID, varNumberingsystemID,
            varTransactionnumber, varTransactiondate, varTransactionTime, varReferenceEntryNumber, varEntryDate, varRefDocSoftwareSubComponentID,
            varRefDocID, varRefDocReferanceID, varContactPerson, varTransportationmodeID, varTransportCompany, varTransportersNoteNo, varDeliveryChallanNo, varDeliveryDocumentDate, varNoofItemPackages, varItemUOMID,
            varTotalWeight, varDriverDetail, varVehicalNo, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize, out varGateEntryTransactionNumber, out varGateEntryID, out varGateEntryReferenceID);
        }

        [WebMethod]
        public int MM_TGateEntry_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varGateEntryID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                DateTime varTransactionTime,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varContactPerson,
                byte varTransportationmodeID,
                string varTransportCompany,
                string varTransportersNoteNo,
                string varDeliveryChallanNo,
                DateTime varDeliveryDocumentDate,
                Decimal varNoofItemPackages,
                int varItemUOMID,
                Decimal varTotalWeight,
                string varDriverDetail,
                string varVehicalNo,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGateEntry();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGateEntry.Update(Session, (short)varSoftwareSubComponentID, varGateEntryID, varReferenceID,
            varTransactionnumber, varTransactiondate, varTransactionTime, varReferenceEntryNumber, varEntryDate, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varContactPerson,
             varTransportationmodeID, varTransportCompany, varTransportersNoteNo, varDeliveryChallanNo, varDeliveryDocumentDate, varNoofItemPackages, varItemUOMID,
            varTotalWeight, varDriverDetail, varVehicalNo, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TGateEntry_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varGateEntryID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                DateTime varTransactiontime,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varContactPerson,
                byte varTransportationmodeID,
                string varTransportCompany,
                string varTransportersNoteNo,
                string varDeliveryChallanNo,
                DateTime varDeliveryDocumentDate,
                int varItemUOMID,
                string varDriverDetail,
                string varVehicalNo,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGateEntry();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGateEntry.Search(Session, (short)varSoftwareSubComponentID, varOrganizationUnitID, varGateEntryID, varStatusID, varNumberingsystemID,
            varTransactionnumber, varTransactiondate, varTransactiontime, varReferenceEntryNumber, varEntryDate, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varContactPerson, varTransportationmodeID, varTransportCompany, varTransportersNoteNo, varDeliveryChallanNo, varDeliveryDocumentDate,
            varItemUOMID, varDriverDetail, varVehicalNo, varRemark, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet MM_TGateEntry_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varGateEntryDetailID,
                int varGateEntryID,
                int varReferenceID,
                int varOrganizationUnitID,
                byte varSituationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGateEntry();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TGateEntry.Search_Detail_Information(Session, (short)varSoftwareSubComponentID,
                     varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varGateEntryDetailID, varGateEntryID, varReferenceID, varOrganizationUnitID, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TGateEntry_QuickSearch
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varGateEntryID,
                byte varStatusID,
                string varTransactionnumber,
                short varRefDocSoftwaresubcomponentID,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet Sql_MyDataSet)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGateEntry();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGateEntry.QuickSearch(Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varGateEntryID, varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID, varSituationID, out returnDataAdapter, out Sql_MyDataSet);
        }
        [WebMethod]
        public byte MM_TGateEntry_SavingValidations
            (
               int varCompanyID,
               int varOrganizationUnitID,
                short varRefDocSoftwaresubcomponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               int varUOMID



            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGateEntry();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();

            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            if (varUOMID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure;
                }
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_TGateEntry.Check_MM_TGateentry(varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, 0, 0, 0, 0, (byte)BL_Common.Common.Enum_SituationID.One) != (byte)BL_Common.Common.Enum_SituationID.None)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
            }

            return 0;
        }

        #endregion

        #region MM_TGateExit

        [WebMethod]
        public int MM_TGateExit_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varStatusID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                DateTime varTransactionTime,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varTransportationmodeID,
                string varTransportCompany,
                string varTransportersNoteNo,
                string varDeliveryChallanNo,
                DateTime varDeliveryDocumentDate,
                Decimal varNoofItemPackages,
                int varItemUOMID,
                Decimal varTotalWeight,
                string varDriverDetail,
                string varVehicalNo,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferanceID,
                string varContactPerson,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize,
                out string varGateExitTransactionNumber,
                out int varGateExitID,
                out int varGateExitReferenceID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGateExit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGateExit.Insert(Session, (short)varSoftwareSubComponentID, varStatusID, varCompanyID, varOrganizationUnitID, varWarehouseID, varNumberingsystemID,
            varTransactionnumber, varTransactiondate, varTransactionTime, varReferenceEntryNumber, varEntryDate, varTransportationmodeID, varTransportCompany, varTransportersNoteNo, varDeliveryChallanNo, varDeliveryDocumentDate, varNoofItemPackages, varItemUOMID,
            varTotalWeight, varDriverDetail, varVehicalNo, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferanceID, varContactPerson, varRemark,
            varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize, out varGateExitTransactionNumber, out varGateExitID, out varGateExitReferenceID);
        }

        [WebMethod]
        public int MM_TGateExit_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varGateExitID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                DateTime varTransactionTime,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varTransportationmodeID,
                string varTransportCompany,
                string varTransportersNoteNo,
                string varDeliveryChallanNo,
                DateTime varDeliveryDocumentDate,
                Decimal varNoofItemPackages,
                int varItemUOMID,
                Decimal varTotalWeight,
                string varDriverDetail,
                string varVehicalNo,
                string varContactPerson,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGateExit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGateExit.Update(Session, (short)varSoftwareSubComponentID, varGateExitID, varReferenceID,
            varTransactionnumber, varTransactiondate, varTransactionTime, varReferenceEntryNumber, varEntryDate, varTransportationmodeID, varTransportCompany, varTransportersNoteNo, varDeliveryChallanNo, varDeliveryDocumentDate, varNoofItemPackages, varItemUOMID,
            varTotalWeight, varDriverDetail, varVehicalNo, varContactPerson, varRemark, varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);

        }

        //[WebMethod]
        //public int MM_TGateExit_Delete
        //    (int varGateExitID,
        //    int varReferenceID)
        //{
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGateExit();
        //    return BL_MaterialManagement.MaterialManagement.ClsMM_TGateExit.Delete(varGateExitID, varReferenceID);
        //}

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TGateExit_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varGateExitID,
                byte varStatusID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                DateTime varTransactiontime,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varTransportationmodeID,
                string varTransportCompany,
                string varTransportersNoteNo,
                string varDeliveryChallanNo,
                DateTime varDeliveryDocumentDate,
                int varItemUOMID,
                string varDriverDetail,
                string varVehicalNo,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varContactPerson,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
                )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGateExit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGateExit.Search(Session, (short)varSoftwareSubComponentID, varGateExitID, varStatusID, varCompanyID, varOrganizationUnitID, varWarehouseID, varNumberingsystemID,
            varTransactionnumber, varTransactiondate, varTransactiontime, varReferenceEntryNumber, varEntryDate, varTransportationmodeID, varTransportCompany, varTransportersNoteNo, varDeliveryChallanNo, varDeliveryDocumentDate,
            varItemUOMID, varDriverDetail, varVehicalNo, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varContactPerson, varRemark, out returnDataSet, out returnDataAdapter);


        }

        [WebMethod]
        public DataSet MM_TGateExit_Search_Detail_Information
            (
                short varSoftwareSubComponentID,
                int varGateExitDetailID,
                int varGateExitID,
                int varReferenceID,
                bool varGetDetail,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID

            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGateExit();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TGateExit.Search_Detail_Information(Session, varSoftwareSubComponentID, varGateExitDetailID, varGateExitID, varReferenceID, varGetDetail, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TGateExit_QuickSearch
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varGateExitID,
                byte varStatusID,
                string varTransactionnumber,
                short varRefDocSoftwaresubcomponentID,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet Sql_MyDataSet)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGateExit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGateExit.QuickSearch(Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varGateExitID, varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID, varSituationID, out returnDataAdapter, out Sql_MyDataSet);
        }


        #endregion

        #region MM_TContract

        [WebMethod]
        public int MM_TContract_Insert
            (int varCompanyID,
                int varOrganizationUnitID,
                byte varContracttypeID,
                int varNumberingsystemID,
                byte varStatusID,
                string varTransactionnumber,
                byte varAmendmentNo,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                int varPurchasingOrganizationID,
                int varSupplierID,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varPayTermID,
                int varGroupTCDID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_ItemAttribute_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet Common_TCD_Detail_DataSet,
                bool varAmend,
                bool varAuthorize,
                out string varTransactionCode,
                out int varContractID,
                out int varContractReferenceID

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TContract();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TContract.Insert(Session, varCompanyID, varOrganizationUnitID, varContracttypeID,
                varNumberingsystemID, varStatusID, varTransactionnumber, varAmendmentNo, varTransactiondate, varReferenceEntryNo, varEntryDate,
                varEffectiveFrom, varEffectiveTo, varPurchasingOrganizationID, varSupplierID, varCurrencyID, varExchangeRate, varPayTermID,
                varGroupTCDID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information,
                SQL_MyDataSet_ItemAttribute_Information, SQL_MyDataSet_LanguageSetting_Information, Common_TCD_Detail_DataSet, varAmend, varAuthorize, out varTransactionCode, out varContractID, out varContractReferenceID);
        }

        [WebMethod]
        public int MM_TContract_Update
            (
                    int varContractID,
                    int varReferenceID,
                    byte varContracttypeID,
                    string varTransactionnumber,
                    DateTime varTransactiondate,
                    string varReferenceEntryNo,
                    DateTime varEntryDate,
                    byte varAmendmentNo,
                    DateTime varEffectiveFrom,
                    DateTime varEffectiveTo,
                    int varPurchasingOrganizationID,
                    int varSupplierID,
                    byte varCurrencyID,
                    decimal varExchangeRate,
                    int varPayTermID,
                    int varGroupTCDID,
                    string varRemark,
                    bool varAutomaticNumberingSystem,
                    bool varUpdateRefDocData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_ItemAttribute_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet Common_TCD_Detail_DataSet,
                bool varAuthorize
               )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TContract();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TContract.Update(Session, varContractID, varReferenceID, varContracttypeID, varTransactionnumber,
                varTransactiondate, varReferenceEntryNo, varEntryDate, varAmendmentNo, varEffectiveFrom, varEffectiveTo, varPurchasingOrganizationID,
                varSupplierID, varCurrencyID, varExchangeRate, varPayTermID, varGroupTCDID, varRemark, varAutomaticNumberingSystem, varUpdateRefDocData,
                SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ItemAttribute_Information, SQL_MyDataSet_LanguageSetting_Information, Common_TCD_Detail_DataSet, varAuthorize);

        }

        [WebMethod]
        public int MM_TContract_Delete
            (int varContractID, int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TContract();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TContract.Delete(varContractID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TContract_Search
            (
                int varCompanyID,
                int varOrganizationUnitID,
                byte varStatusID,
                int varContractID,
                int varNumberingsystemID,
                string varTransactionnumber,
                byte varAmendmentNo,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSupplierID,
                byte varContracttypeID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                int varPurchasingOrganizationID,
                int varPayTermID,
                int varGroupTCDID,
                byte varCurrencyID,
                int varReasonTypeID,
                string varRemark,
                bool varAmendmentNoWise,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TContract();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TContract.Search(Session, varCompanyID, varOrganizationUnitID, varStatusID, varContractID, varNumberingsystemID, varTransactionnumber, varAmendmentNo, varTransactiondate, varReferenceEntryNumber, varEntryDate, varSupplierID, varContracttypeID, varEffectiveFrom, varEffectiveTo, varPurchasingOrganizationID, varPayTermID, varGroupTCDID, varCurrencyID, varReasonTypeID, varRemark, varAmendmentNoWise, out returnDataSet, out returnDataAdapter);


        }

        [WebMethod]
        public DataSet MM_TContract_Search_Detail_Information
            (
            int varContractDetailID,
            int varContractID,
            int varReferenceID,
            bool varCalculateBalanceQuantity)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TContract();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TContract.Search_Detail_Information(Session, varContractDetailID, varContractID, varReferenceID, varCalculateBalanceQuantity);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TContract_QuickSearch
            (
            int varCompanyID,
            int varOrganizationUnitID,
            int varPurchaseOrganizationID,
            int varContractID,
            int varSupplierID,
            int varReferenceID,
            byte varStatusID,
            string varTransactionnumber,
             byte varSituationID,
           out DataSet returnDataSet,
           out SqlDataAdapter returnDataAdapter)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TContract();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TContract.Contract_QuickSearch(Session, varCompanyID, varOrganizationUnitID,
                 varPurchaseOrganizationID, varContractID, varSupplierID, varReferenceID, varStatusID, varTransactionnumber, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public byte MM_TContract_SavingValidations
            (
               short varSoftwareSubComponentID,
               int varPurchasingOrganizationID,
               int varParentPayTermID,
               int varPayTermID,
               int varGroupTCDID,
               int varOrganizationUnitID,
               int varSupplierID,
               int varCompanyID,
               int varReasonTypeID,
               DateTime varContractDate,
               byte varCurrencyID,
               decimal varExchangeRate
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MExchangeRate();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPayTerm();

            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();


            if (varPurchasingOrganizationID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingOrganization.Check_MM_MPurchasingorganization_deactivate(varPurchasingOrganizationID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Purchasing_Organization;
                }
            }

            if (varPayTermID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MPayTerm.Check_Acc_mpayterm_Deactivated(varParentPayTermID, varPayTermID) == true)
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
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }

            if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(varSoftwareSubComponentID, varReasonTypeID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Short_Close_Reason;
            }

            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            varError_Number = BL_Finance.Finance.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varContractDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
                    }
                }
            }

            return 0;
        }

        //[WebMethod]
        //public bool MM_TContract_DeleteValidations_Grid
        //    (
        //       int varItemID,
        //       int varContractID,
        //       int varContractReferenceID,
        //       decimal varReleaseslipUnits,
        //       string varTransactionNumber
        //    )
        //{
        //    // this is validation in which we are not allowing user to delete recrd if units are released.. of this record..
        //    if (BL_MaterialManagement.MaterialManagement.ClsMM_TReleaseSlip.Check_MM_TReleaseSlip_TotalReleaseSlipQuantity(varContractID, varContractReferenceID, varTransactionNumber, varItemID, varReleaseslipUnits, 0, (byte)BL_Common.Common.Enum_SituationID.Three) == true)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}

        [WebMethod]
        public byte MM_TContract_SavingValidations_Grid
            (
               int varItemID,
               int varUOMID,
               int varContractID,
               int varContractReferenceID,
               decimal varContractQuantity,
               string varTransactionNumber,
               byte varSituationID

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TContract();

            if (varItemID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_TContract.Check_MM_tcontract(varContractID, varContractReferenceID, varTransactionNumber, varItemID, varUOMID, varContractQuantity, varSituationID) == false)
                {
                    if (varSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
                    }
                    if (varSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six;
                    }
                }
            }


            return 0;
        }


        #endregion

        #region MM_TReleaseSlip

        [WebMethod]
        public int MM_TReleaseSlip_Insert
            (int varCompanyID,
                int varOrganizationUnitID,
                byte varStatusID,
                int varPurchasingOrganizationID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                byte varAmendmentNo,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varContractID,
                int varContractReferenceID,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varPayTermID,
                int varGroupTCDID,
                 decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize,
                bool varAmend,
                out string varReleaseSlipTransactionNumber,
                out int varReleaseSlipID,
                out int varReleaseSlipReferenceID

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TReleaseSlip();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TReleaseSlip.Insert(Session, varCompanyID, varOrganizationUnitID, varStatusID, varPurchasingOrganizationID, varNumberingsystemID, varTransactionnumber,
                varTransactiondate, varAmendmentNo, varReferenceEntryNo, varEntryDate, varContractID, varContractReferenceID, varCurrencyID, varExchangeRate, varPayTermID, varGroupTCDID, varAmount, varTCDAmount, varItemTCDDiscountAmount, varTCDDiscountAmount,
                varItemTCDDiscountAmount, varAdjustmentAmount, varSuspenseAmount, varShortCloseReasonUserDefineTypeID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information,
                varAuthorize, varAmend, out varReleaseSlipTransactionNumber, out varReleaseSlipID, out varReleaseSlipReferenceID);
        }

        [WebMethod]
        public int MM_TReleaseSlip_Update
            (int varReleaseSlipID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                byte varAmendmentNo,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varContractID,
                int varContractReferenceID,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varPayTermID,
                int varGroupTCDID,
                 decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TReleaseSlip();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TReleaseSlip.Update(Session, varReleaseSlipID, varReferenceID, varTransactionnumber, varTransactiondate, varAmendmentNo, varReferenceEntryNo, varEntryDate,
            varContractID, varContractReferenceID, varCurrencyID, varExchangeRate, varPayTermID, varGroupTCDID, varAmount, varTCDAmount, varItemTCDAmount, varTCDDiscountAmount, varItemTCDDiscountAmount, varAdjustmentAmount,
            varSuspenseAmount, varShortCloseReasonUserDefineTypeID, varRemark, varAutomaticNumberingSystem, varAuthorize, varUpdateReferenceData, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        //[WebMethod]
        //public int MM_TReleaseSlip_Delete
        //    (int varReleaseSlipID, int varReferenceID)
        //{
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TReleaseSlip();
        //    return BL_MaterialManagement.MaterialManagement.ClsMM_TReleaseSlip.Delete(varReleaseSlipID, varReferenceID);
        //}

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TReleaseSlip_Search
            (
                int varOrganizationUnitID,
                int varReleaseSlipID,
                int varPurchasingOrganizationID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                byte varAmendmentNo,
                bool varAmendmentWise,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varContractID,
                int varContractReferenceID,
                byte VarCurrencyID,
                int varPayTermID,
                int varGroupTCDID,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TReleaseSlip();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TReleaseSlip.Search(Session, varOrganizationUnitID, varReleaseSlipID, varPurchasingOrganizationID, varStatusID, varNumberingsystemID,
                varTransactionnumber, varTransactiondate, varAmendmentNo, varAmendmentWise, varReferenceEntryNo, varEntryDate, varContractID, varContractReferenceID, VarCurrencyID, varPayTermID,
                varGroupTCDID, varShortCloseReasonUserDefineTypeID, varRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_TReleaseSlip_Search_Detail_Information
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varReleaseSlipDetailID,
                int varReleaseSlipID,
                int varReferenceID,
                int varContractID,
                int varContractReferenceID,
                bool varCalculateBalanceQuantity,
                bool varConsiderOnlyAuthorized,
                byte varSituationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TReleaseSlip();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TReleaseSlip.Search_Detail_Information(Session, varCompanyID, varOrganizationUnitID, varReleaseSlipDetailID, varReleaseSlipID, varReferenceID, varContractID, varContractReferenceID, varCalculateBalanceQuantity, varConsiderOnlyAuthorized, varSituationID);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TReleaseSlip_QuickSearch
          (int varCompanyID,
             int varBusinessUnitID,
             int varReleaseSlipID,
             int varReferenceID,
             byte varStatusID,
             string varTransactionnumber,
             int varSupplierID,
             byte varSituationID,
             out SqlDataAdapter returnDataAdapter,
             out DataSet returnDataSet

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TReleaseSlip();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TReleaseSlip.QuickSearch(Session,
              varCompanyID, varBusinessUnitID, varReleaseSlipID, varReferenceID, varStatusID,
              varTransactionnumber, varSupplierID, varSituationID, out returnDataAdapter, out returnDataSet);
        }


        [WebMethod]
        public byte MM_TReleaseSlip_SavingValidations
            (
               int varPurchasingOrganizationID,
               int varOrganizationUnitID,
               int varSupplierID,
               int varCompanyID,
               int varPaytermID,
               int varParentPayTermID,
               int varGroupTCDID,
               int varContractID,
               int varContractReferenceID,
               DateTime varReleaseSlipDate,
               DateTime varContractDate
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPayTerm();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TReleaseSlip();

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
                }
            }

            if (varPurchasingOrganizationID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingOrganization.Check_MM_MPurchasingorganization_deactivate(varPurchasingOrganizationID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
                }
            }
            if (varPaytermID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MPayTerm.Check_Acc_mpayterm_Deactivated(varParentPayTermID, varPaytermID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
                }
            }
            if (varGroupTCDID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
                }
            }

            if (varContractID != 0 && varContractReferenceID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_TReleaseSlip.Check_MM_tcontract_authorize(varContractID, varContractReferenceID) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                }
            }
            if (varReleaseSlipDate.Date < varContractDate.Date)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
            }

            return 0;
        }

        [WebMethod]
        public byte MM_TReleaseSlip_SavingValidations_Item
            (
               System.Web.SessionState.HttpSessionState Session,
               int varReferenceID,
               int varCompanyID,
               int varItemID,
               int varUOMID,
               int varContractID,
               int varContractReferenceID,
               DateTime varItemNeedDate,
               int varOrganizationUnitID,
               int varWarehouseID,
               decimal varReleaseSlipQuantity,
               decimal varReleaseSlipQuantity_Old,
               string varTransactionNumber,
               DateTime varTransactionDate,
               int varParentPriceList,
               int varPriceList,
               byte varSituationID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_CompanyConfiguration();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TReleaseSlip();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem_CompanyConfiguration.Check_For_MM_MITEM_CompanyConfiguration_Deactivate(varItemID, varCompanyID) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
            //}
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
            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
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
            if (varItemNeedDate.ToString() != objLogin_Information.NullDate.ToString() && varItemNeedDate.Date < varTransactionDate.Date)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty;
            }
            if (BL_MaterialManagement.MaterialManagement.ClsMM_TReleaseSlip.Check_For_MM_TReleaseSlip_NonContractedItem(varContractID, varContractReferenceID, varItemID) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine;
            }
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
                }
            }
            //if (varWarehouseID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
            //    }
            //}
            //if (varReleaseSlipQuantity != varReleaseSlipQuantity_Old)
            //{
            if (BL_MaterialManagement.MaterialManagement.ClsMM_TReleaseSlip.Check_MM_TReleaseSlip_TotalReleaseSlipQuantity(varContractID, varContractReferenceID, varTransactionNumber, varItemID, varUOMID, varReleaseSlipQuantity, varReleaseSlipQuantity_Old, varSituationID) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
            }
            // }
            //if (varPriceList != 0)
            //{
            //    if (BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Check_SD_mpricelist_parent_Deactivated(varParentPriceList, varPriceList) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
            //    }
            //}
            return 0;
        }


        //public byte MM_TReleaseSlip_SavingValidations_Item
        //    (
        //       int varCompanyID,
        //       int varItemID,
        //       int varUOMID,
        //       int varPriceListID,
        //       int varParentPriceListID,
        //       int varContractID,
        //       int varContractReferenceID,
        //       DateTime varItemNeedDate,
        //       int varOrganizationUnitID,
        //       int varWarehouseID,
        //       double varTotalReleasedQty
        //    )
        //{
        //    byte varValidationType;
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TReleaseSlip();
        //    varValidationType = BL_MaterialManagement.MaterialManagement.ClsMM_TReleaseSlip.SavingValidation(varCompanyID, varItemID, varUOMID, varPriceListID, varParentPriceListID, varContractID, varContractReferenceID, varItemNeedDate, varOrganizationUnitID, varWarehouseID, varTotalReleasedQty);

        //    if (varValidationType == Convert.ToByte(BL_Common.Common.Enum_ValidationType.One))
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
        //    }
        //    if (varValidationType == Convert.ToByte(BL_Common.Common.Enum_ValidationType.One))
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen;
        //    }
        //    if (varValidationType == Convert.ToByte(BL_Common.Common.Enum_ValidationType.One))
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty;
        //    }
        //    if (varValidationType == Convert.ToByte(BL_Common.Common.Enum_ValidationType.One))
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine;
        //    }
        //    if (varValidationType == Convert.ToByte(BL_Common.Common.Enum_ValidationType.One))
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
        //    }
        //    if (varValidationType == Convert.ToByte(BL_Common.Common.Enum_ValidationType.One))
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
        //    }
        //    if (varValidationType == Convert.ToByte(BL_Common.Common.Enum_ValidationType.One))
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
        //    }
        //    if (varBalanceQty != 0 && varReleasedQty != 0)
        //    {
        //        if (varReleasedQty > varBalanceQty == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
        //        }
        //    }

        //    return 0;
        //}


        #endregion

        #region MM_TGoodsReceipt

        [WebMethod]
        public int MM_TGoodsReceipt_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                    int varCompanyID,
                    int varOrganizationUnitID,
                    byte varStatusID,
                    int varNumberingsystemID,
                    string varTransactionnumber,
                    DateTime varTransactiondate,
                    string varSupplierDocumentNumber,
                    DateTime varSupplierDocumentDate,
                    string varBillOfEntryNumber,
                    string varReferenceEntryNumber,
                    DateTime varEntryDate,
                    byte varOnetimeRegularID,
                    int varSupplierID,
                    int varSupplierBranchID,
                    string varSuppliername,
                    string varReversalTransactionnumber,
                    DateTime varReversalTransactiondate,
                    byte varCurrencyID,
                    decimal varExchangeRate,
                    int varGroupTCDID,
                    int varOtherGroupTCDID,
                    decimal varAmount,
                    decimal varTCDAmount,
                    decimal varItemTCDAmount,
                    decimal varTCDDiscountAmount,
                    decimal varItemTCDDiscountAmount,
                    decimal varAdjustmentAmount,
                    decimal varSuspenseAmount,
                    decimal varOtherTCDAmount,
                    short varRefDocSoftwareSubComponentID,
                    int varRefDocID,
                    int varRefDocReferenceID,
                    string varRemark,
                    string varReversalRemark,
                    bool varAutomaticNumberingSystem,
                    bool varIsAuthorize,
                    DataSet SQL_MyDataSet_Detail_Information,
                    DataSet SQL_MyDataSet_LotNumbr_Detail_Information,
                    DataSet SQL_MyDataSet_StorageLocation_Information,
                    DataSet SQL_MyDataSet_LanguageSetting_Information,
                    DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                    DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                    bool varSupplierOrderInvoice,
                    int varNumberingSystemsoiID,
                    string varSupplierinvno,
                    byte varFormID,
                    DataSet SQL_MyDataSet_CostCenterDetail_Information,
                    out string varTransactionCode,
                    out int varGoodsReceiptID,
                    out int varGoodsReceiptReferenceID,
                    decimal varStockTaxAmt,
                    bool varIsRCMinvoice,
                    decimal varGSTAmount
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGoodsReceipt();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt.Insert(Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID,
               varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate,
                 varSupplierDocumentNumber, varSupplierDocumentDate, varBillOfEntryNumber, varReferenceEntryNumber,
                 varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varOnetimeRegularID, varSupplierID, varSupplierBranchID, varSuppliername,
                   varCurrencyID, varExchangeRate, varGroupTCDID, varOtherGroupTCDID, varAmount, varTCDAmount, varItemTCDAmount, varTCDDiscountAmount, varItemTCDDiscountAmount,
                 varAdjustmentAmount, varSuspenseAmount, varOtherTCDAmount, varRefDocSoftwareSubComponentID, varRefDocID,
                 varRefDocReferenceID, varRemark, varReversalRemark, varAutomaticNumberingSystem, varIsAuthorize,
                 SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LotNumbr_Detail_Information,
                 SQL_MyDataSet_StorageLocation_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                 varSupplierOrderInvoice, varNumberingSystemsoiID, varSupplierinvno, varFormID, SQL_MyDataSet_CostCenterDetail_Information, out varTransactionCode, out varGoodsReceiptID, out varGoodsReceiptReferenceID, varStockTaxAmt, varIsRCMinvoice, varGSTAmount);
        }

        [WebMethod]
        public int MM_TGoodsReceipt_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varOrganizationUnitID,
                byte varStatusID,
                int varGoodsReceiptID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varSupplierDocumentNumber,
                DateTime varSupplierDocumentDate,
                string varBillOfEntryNumber,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varOnetimeRegularID,
                int varSupplierID,
                int varSupplierBranchID,
                string varSuppliername,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                bool varGenerateSupplierOrderInvoice,
                string varSupplierinvno,
                int varNumberingSystemsoi,
                int varSupplierOrderInvoiceID,
                int varSoiReferenceID,
                bool varAutomaticNumberingSystem,
                bool varUpdateRefDocData,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LotNumbr_Detail_Information,
                DataSet SQL_MyDataSet_StorageLocation_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                byte varFormID,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                decimal varStockTaxAmt,
                bool varIsRCMinvoice,
                decimal varGSTAmount
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGoodsReceipt();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt.Update(
                Session, (short)varSoftwareSubComponentID, varOrganizationUnitID, varStatusID, varGoodsReceiptID,
                varReferenceID, varTransactionnumber, varTransactiondate, varSupplierDocumentNumber,
                varSupplierDocumentDate, varBillOfEntryNumber, varReferenceEntryNumber,
                varEntryDate, varOnetimeRegularID, varSupplierID, varSupplierBranchID, varSuppliername,
                varCurrencyID, varExchangeRate, varGroupTCDID, varOtherGroupTCDID, varAmount, varTCDAmount, varItemTCDAmount, varTCDDiscountAmount, varItemTCDDiscountAmount,
                varAdjustmentAmount, varSuspenseAmount, varOtherTCDAmount, varRefDocSoftwareSubComponentID,
                varRefDocID, varRefDocReferenceID, varRemark, varGenerateSupplierOrderInvoice, varSupplierinvno, varNumberingSystemsoi, varSupplierOrderInvoiceID, varSoiReferenceID, varAutomaticNumberingSystem, varUpdateRefDocData, varIsAuthorize,
                SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LotNumbr_Detail_Information,
                SQL_MyDataSet_StorageLocation_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                varFormID, SQL_MyDataSet_CostCenterDetail_Information, varStockTaxAmt, varIsRCMinvoice, varGSTAmount);
        }

        [WebMethod]
        public int MM_TGoodsReceipt_Delete
            (int varGoodsReceiptID,
            int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGoodsReceipt();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt.Delete(varGoodsReceiptID, varReferenceID);
        }


        [WebMethod]
        public DataSet MM_TCommonValidation
            (
            short SoftwareSubComponentID,
            int varGoodsReceiptID,
            int varReferenceID,
            int varSituationID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGoodsReceipt();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt.MM_TCommonValidation_Search(SoftwareSubComponentID, varGoodsReceiptID, varReferenceID, varSituationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TGoodsReceipt_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varGoodsReceiptID,
                int varReferenceID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varSupplierDocumentNumber,
                DateTime varSupplierDocumentDate,
                string varBillOfEntryNumber,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSupplier,
                string varRefDocReferenceEntryNumber,
                string varRemark,
                string varReversalRemark,
                byte varFormID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGoodsReceipt();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt.Search(
                Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID,
                varGoodsReceiptID, varReferenceID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate,
                varSupplierDocumentNumber, varSupplierDocumentDate, varBillOfEntryNumber, varReferenceEntryNumber,
                varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varGroupTCDID, varOtherGroupTCDID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID,
                varOnetimeRegularID, varSupplierID, varSupplier, varRefDocReferenceEntryNumber, varRemark, varReversalRemark,
                 varFormID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public DataSet MM_TGoodsReceipt_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varOrganizationUnitID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varGoodsReceiptDetailID,
                int varGoodsReceiptID,
                int varReferenceID,
                byte varSituationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGoodsReceipt();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt.Search_Detail_Information(
                Session, (short)varSoftwareSubComponentID, varOrganizationUnitID,
                varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varGoodsReceiptDetailID,
                varGoodsReceiptID, varReferenceID, varSituationID);

            return Sql_MyDataSet;
        }

        //        [WebMethod]
        //        public DataSet MM_TGoodsReceipt_Search_LotNumberDetail_Information
        //            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
        //             byte varOrganizationLanguageID,
        //             byte varLanguageID,
        //             short varLoginUserID,
        //             int varItemID,
        //             BL_Common.Common.Enum_SoftwareSubComponent varModuleSoftwareSubComponentID,
        //             int varModuleID,
        //             int varModuleDetailID,
        //             int varModuleReferenceID
        //)
        //        {
        //            DataSet Sql_MyDataSet;
        //            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGoodsReceipt();
        //            Sql_MyDataSet = Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt.Search_LotNumberDetail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLanguageID, varLoginUserID, varItemID, (short)varModuleSoftwareSubComponentID, varModuleID, varModuleDetailID, varModuleReferenceID);
        //            return Sql_MyDataSet;
        //        }

        //        [WebMethod]
        //        public DataSet MM_TGoodsReceipt_Search_LotNumber_Information
        //            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
        //           int varReferenceID,
        //           byte varStatusID,
        //           string varLotNumber,
        //           int varExcludeLotNumberID,
        //           int varExcludeLotNumberReferenceID,
        //           string varExcludeLotNumber
        //)
        //        {
        //            DataSet Sql_MyDataSet;
        //            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGoodsReceipt();
        //            Sql_MyDataSet = Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt.Search_LotNumber_Information((short)varSoftwareSubComponentID,varReferenceID,varStatusID,varLotNumber,varExcludeLotNumberID,varExcludeLotNumberReferenceID,varExcludeLotNumber);
        //            return Sql_MyDataSet;
        //        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TGoodsReceipt_QuickSearch
        (int varCompanyID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varGoodsReceiptID,
               byte varStatusID,
               string varTransactionnumber,
               byte varGetInformationForID,
               byte varSituationID,
               int varSupplierID,
               int varPOID,
               int varPORefID,
               out SqlDataAdapter returnDataAdapter,
               out DataSet Sql_MyDataSet)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGoodsReceipt();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, varGoodsReceiptID, varStatusID, varTransactionnumber, varGetInformationForID, varSituationID, varSupplierID, varPOID, varPORefID, out returnDataAdapter, out Sql_MyDataSet);
        }

        [WebMethod]
        public byte MM_TGoodsReceipt_SavingValidations
            (
               int varGoodsReceiptID,
               int varCompanyID,
               int varOrganizationUnitID,
               int varGroupTCDID,
               int varOtherGroupTCDID,
               int varReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate,
               DateTime varRefDocDate,
               short varRefDocSoftwaresubcomponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               DataSet SQL_MyDataSet_OtherTCDDetail_Information,
               int varPageOrganizationUnitID


            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            BL_General.General.Initialize_ClsCommon_TCD_Detail();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGoodsReceipt();

            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            if (varGroupTCDID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD;
                }
            }
            //Commented on 29/3/2017 as per new finance posting effect..
            //if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination), Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Supplier_Suspense), varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty;
            //}
            //if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination), Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Stock_Suspense), varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne;
            //}
            if (varTransactionDate.Date < varRefDocDate.Date)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix;
            }
            if (varOtherGroupTCDID != 0)
            {
                bool varValueProvided = false;
                if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varOtherGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty;
                }

                if (SQL_MyDataSet_OtherTCDDetail_Information == null && varGoodsReceiptID == 0)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine;
                }
                else if (SQL_MyDataSet_OtherTCDDetail_Information == null && varGoodsReceiptID != 0)
                {
                    SQL_MyDataSet_OtherTCDDetail_Information = BL_General.General.ClsCommon_TCD_Detail.Search(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt), varGoodsReceiptID, varReferenceID, varOtherGroupTCDID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    for (int i = 0; i < SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"]) != 0 || Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"]) != 0)
                        {
                            varValueProvided = true;
                        }
                        if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["TCDID"]), varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_For_UnAvailable_OtherTCDAccount;

                        }
                    }
                }
                else
                {
                    for (int i = 0; i < SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"]) != 0 || Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"]) != 0)
                        {
                            varValueProvided = true;
                        }
                        if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["TCDID"]), varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_For_UnAvailable_OtherTCDAccount;

                        }
                    }
                }
                if (varValueProvided == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine;
                }


            }
            if (BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt.Check_MM_TGoodsReceipt(0, 0, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, 0, 0, 0, 0, (byte)BL_Common.Common.Enum_SituationID.One) != (byte)BL_Common.Common.Enum_SituationID.None)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne;
            }


            return 0;
        }

        [WebMethod]
        public byte MM_TGOODSRECEIPT_REVERSAL_VALIDATION
            (
               int varGoodsReceiptID,
               int varGoodsReceiptReferenceID,
               decimal varReceiptUnits,
               int varCompanyID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varItemID,
               int varStorageLocationID,
               int varStorageSectionID,
               int varStorageBinID,
               int varUOMID,
               byte varStockTypeID,
               byte varStockSubTypeID,
               byte varStockStatusID,
               DateTime varInvoiceDate,
               int varReferenceID
            )
        {

            //For Allow Negative Stock
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGoodsReceipt();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (varItemID != 0)
            //{
            //    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            //    decimal varTotalStock = 0;
            //    decimal varCostPerItem = 0;

            //    SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, varStorageLocationID, varStorageSectionID, varStorageBinID, varItemID, varUOMID, varStockTypeID, varStockSubTypeID, varStockStatusID, out varTotalStock, out varCostPerItem);

            //    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //    {
            //        if (Convert.ToDecimal(varReceiptUnits) > varTotalStock)
            //        {
            //            if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
            //            {
            //                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
            //            }
            //        }

            //    }

            //}

            //if (BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt.Check_MM_TGoodsReceipt(varGoodsReceiptID, varGoodsReceiptReferenceID, 0, 0, 0, 0, 0, 0, 0, (byte)BL_Common.Common.Enum_SituationID.Three) != (byte)BL_Common.Common.Enum_SituationID.None)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFour;
            //}

            if (BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt.Check_MM_TGoodsReceipt(varGoodsReceiptID, varGoodsReceiptReferenceID, 0, 0, 0, 0, 0, 0, 0, (byte)BL_Common.Common.Enum_SituationID.Four) != (byte)BL_Common.Common.Enum_SituationID.None)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFour;
            }
            return 0;
        }

        [WebMethod]
        public byte MM_TGoodsReceipt_SavingValidations_Detail
            (
               int varCompanyID,
               int varOrganizationUnitID,
               int varItemID,
               int varUOMID,
               int varAcceptingStorageLocationID,
               int varRejectingStorageLocationID,
               short varUDTSoftwareSubComponentID,
               int varRejectionReasonUserDefineTypeID,
               int varEmployeeID,
               int varGridOrganizationUnitID,
               int varWarehouseID,
               int varReferenceID,
               short varRefDocSoftwaresubcomponentID,
               byte varCurrencyID,
               byte varItemNatureID,
               DateTime varTransactionDate,
               byte varAccountDefinationUsageTypeID,
               byte varCreditDebitID,
               DateTime varMenufecturingDate,
               DateTime varExpiryDate,
               short varReferenceDocSoftwaresubcomponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               int varRefDocDetailID,
               decimal varGoodsreceivedUnits,
               int varPageOrganizationUnitID

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGoodsReceipt();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
                //if (varWarehouseID != 0)
                //{
                //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Six)) == true)
                //    {
                //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse;
                //    }
                //}

                //Commented on 29/3/2017 as per new finance posting effect..
                //if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, varRefDocSoftwaresubcomponentID, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, varAccountDefinationUsageTypeID, varCreditDebitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                //{
                //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item;
                //}
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible;
                }
                if (varOrganizationUnitID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit;
                    }
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure;
                }
            }
            if (varOrganizationUnitID != 0)
            {
                if (varAcceptingStorageLocationID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varAcceptingStorageLocationID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive;
                    }
                }
                if (varRejectingStorageLocationID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varRejectingStorageLocationID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
                    }
                }
            }
            //Commented on 29/3/2017 as per new finance posting effect..
            //if (varOrganizationUnitID == varGridOrganizationUnitID)
            //{
            //    if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, varRefDocSoftwaresubcomponentID, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, varAccountDefinationUsageTypeID, varCreditDebitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item;
            //    }
            //}
            //else
            //{
            //    if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination), Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Purchase_Suspense), varReferenceID, 0, 0, 0, 0, Convert.ToByte(Convert.ToByte(objLogin_Information.LocalCurrencyID)), varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_For_Purchase_Suspense_Account;
            //    }
            //}

            if (varGridOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            //if (varWarehouseID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse;
            //    }
            //}
            if (varEmployeeID != 0)
            {
                //if (BL_HR.Production_Planning.ClsHR_MEmployee.
            }
            if (varRejectionReasonUserDefineTypeID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(varUDTSoftwareSubComponentID, varRejectionReasonUserDefineTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine;
                }
            }
            if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, varRefDocSoftwaresubcomponentID, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, varAccountDefinationUsageTypeID, varCreditDebitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
            }

            if (varMenufecturingDate.ToString() != objLogin_Information.NullDate.ToString() && varExpiryDate.ToString() != objLogin_Information.NullDate.ToString())
            {
                if (varMenufecturingDate.Date > varExpiryDate.Date)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive;
                }
            }
            if (varMenufecturingDate.ToString() != objLogin_Information.NullDate.ToString())
            {
                if (varMenufecturingDate.Date > varTransactionDate.Date)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven;
                }
            }
            if (varExpiryDate.ToString() != objLogin_Information.NullDate.ToString())
            {
                if (varExpiryDate.Date < varTransactionDate.Date)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight;
                }
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt.Check_MM_TGoodsReceipt(0, 0, varReferenceDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varItemID, varUOMID, varGoodsreceivedUnits, (byte)BL_Common.Common.Enum_SituationID.Two) != (byte)BL_Common.Common.Enum_SituationID.None)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyTwo;
            }


            return 0;
        }


        #endregion

        #region MM_TRequest

        [WebMethod]
        public int MM_TRequest_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varOrganizationUnitID,
            byte varStatusID,
            short varRequestTypeID,
            int varNumberingsystemID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            short varRefDocSoftwareSubComponentID,
            int varRefDocID,
            int varRefDocReferanceID,
            string varRemark,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_ItemAttribute_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            bool varAuthorize,
            out string varTransactionnumberCode,
            out int varRequestID,
            out int varRequestReferenceID
            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TRequest.Insert(Session, (short)varSoftwareSubComponentID,
             varOrganizationUnitID, varStatusID, varRequestTypeID, varNumberingsystemID,
             varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferanceID, varRemark,
             varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ItemAttribute_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize, out varTransactionnumberCode, out varRequestID, out varRequestReferenceID);
        }

        [WebMethod]
        public int MM_TRequest_Update
          (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varRequestID,
            int varReferenceID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            short varRefDocSoftwareSubComponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            string varRemark,
            bool varAutomaticNumberingSystem,
            bool varUpdateRefDocData,
            bool varAuthorize,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            DataSet SQL_MyDataSet_ItemAttribute_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TRequest.Update(Session, (short)varSoftwareSubComponentID, varRequestID,
            varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRemark,
            varAutomaticNumberingSystem, varUpdateRefDocData, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information,
            SQL_MyDataSet_ItemAttribute_Information);
        }

        [WebMethod]
        public int MM_TRequest_Delete
            (int varRequestID, int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TRequest.Delete(varRequestID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TRequest_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varRequestID,
                byte varStatusID,
                short varRequestTypeID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TRequest.MM_TRequest_Search(Session, (short)varSoftwareSubComponentID,
            varOrganizationUnitID, varRequestID, varStatusID,
            varRequestTypeID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber,
            varEntryDate, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varShortCloseReasonUserDefineTypeID, varRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_TRequest_Search_Detail_Information
         (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varRequestDetailID,
                int varReferenceID,
                int varRequestID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varSituationID
         )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TRequest();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TRequest.Search_Detail_Information(Session, (short)varSoftwareSubComponentID,
            varOrganizationUnitID, varRequestDetailID, varReferenceID, varRequestID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TRequest_QuickSearch
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                short varRequestTypeID,
                int varRequestID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TRequest.QuickSearch(Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID,
               varRequestTypeID, varRequestID, varReferenceID, varStatusID, varTransactionnumber, varSituationID, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public byte MM_TRequest_SavingValidations
            (
                int varOrganizationUnitID,
                Int16 varRefDocSoftwareSubComponentID,
                int varItemRequestID,
                int varReferenceID,
                DateTime varTransactionDate,
                DateTime varRefDocDate
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varOrganizationUnitID != 0)
            {
                BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }

            if (varRefDocSoftwareSubComponentID != 0 && varItemRequestID != 0)
            {
                BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TRequest();

                if (BL_MaterialManagement.MaterialManagement.ClsMM_TRequest.Check_MM_TRequest(varRefDocSoftwareSubComponentID, varItemRequestID, varReferenceID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                }
            }

            if (varRefDocDate != objLogin_Information.NullDate)
            {
                if (varRefDocDate.Date > varTransactionDate.Date)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
                }
            }
            return 0;
        }

        [WebMethod]
        public byte MM_TRequest_SavingValidations_Detail
            (
               DateTime varTransactionDate,
               DateTime varRequiredDate,
               Int16 varRefDocSoftwareSubComponentID,
               int varItemRequestID,
               int VarRefDocDetailID,
               int varReferenceID
            )
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (varRefDocSoftwareSubComponentID != 0 && varItemRequestID != 0 && VarRefDocDetailID != 0)
            {
                BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TRequest();

                if (BL_MaterialManagement.MaterialManagement.ClsMM_TRequest.Check_MM_TRequest(varRefDocSoftwareSubComponentID, varItemRequestID, varReferenceID, VarRefDocDetailID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                }
            }

            if (varRequiredDate != objLogin_Information.NullDate)
            {
                if (varRequiredDate.Date < varTransactionDate)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten;
                }
            }
            return 0;
        }

        #endregion

        #region MM_TPurchaseOrder
        [WebMethod]
        public int MM_TPurchaseOrder_Insert
        (
            int varLoginCompanyID,
            int varLoginOrganizationUnitID,
            byte varStatusID,
            byte varPurchaseCategoryID,
            int varExpenseTypeAccountDefinationID,
            int varNumberingsystemID,
            string varTransactionnumber,
            byte varAmendmentno,
            DateTime varTransactiondate,
            string varReferenceEntryNo,
            DateTime varEntryDate,
            int varPurchasingOrganizationID,
            byte varOnetimeRegularID,
            int varSupplierID,
            int varSupplierBranchID,
            int varClassManagementID,
            string varSuppliername,
            byte varCurrencyID,
            decimal varExchangeRate,
            int varPayTermID,
            int varGroupTCDID,
            short varRefDocSoftwareSubComponentID,
            int varRefDocID,
            int varRefDocReferanceID,
            int varSaleOrderID,
            int varSaleOrderReferenceID,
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
            DataSet SQL_MyDataSet_ItemWiseTCDDetail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            DataSet SQL_MyDataSet_AddressDetail_Information,
            DataSet SQL_MyDataSet_AddressDetail_LanguageSetting_Information,
            bool varAuthorize,
            bool varAmmend,
            int varBillToID,
            int varShipToID,
            int varDurationID,
            string varProformaInvoiceNo,
            DateTime varProformaInvoiceDate,
            out string varTransactionnumberCode,
            out int varPurchaseOrderID,
            out int varPurchaseOrderReferenceID,
            decimal varGSTAmount, string varShippingMode, string varShippingterm)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseOrder();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseOrder.Insert(Session, varLoginCompanyID, varLoginOrganizationUnitID, varStatusID, varPurchaseCategoryID, varExpenseTypeAccountDefinationID, varNumberingsystemID, varTransactionnumber, varAmendmentno, varTransactiondate, varReferenceEntryNo, varEntryDate, varPurchasingOrganizationID, varOnetimeRegularID, varSupplierID, varSupplierBranchID, varClassManagementID, varSuppliername, varCurrencyID, varExchangeRate, varPayTermID, varGroupTCDID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferanceID, varSaleOrderID, varSaleOrderReferenceID, varAmount, varTCDAmount, varItemTCDAmount, varTCDDiscountAmount, varItemTCDDiscountAmount, varAdjustmentAmount, varSuspenseAmount, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_ItemWiseTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, SQL_MyDataSet_AddressDetail_LanguageSetting_Information, varAuthorize, varAmmend, varBillToID, varShipToID, varDurationID, varProformaInvoiceNo, varProformaInvoiceDate, out varTransactionnumberCode, out varPurchaseOrderID, out varPurchaseOrderReferenceID, varGSTAmount,
                varShippingMode, varShippingterm);
        }

        [WebMethod]
        public DataSet PurchaseOrder_Import(
                 string varFileType, string varFilePath, int varLoginCompanyID,
                 int LoginOrganizationUnitID, int varLoginCurrencyID, int varSupplierID, 
                 int varLoginUserID,
                 DateTime varTransactionDateDate,
                out string varMessage
    )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseOrder();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseOrder.PurchaseOrder_Import(varFileType, varFilePath, varLoginCompanyID,
          LoginOrganizationUnitID, varLoginCurrencyID, varSupplierID, varLoginUserID,
          varTransactionDateDate,
        out varMessage);

        }

        [WebMethod]
        public DataSet Get_PP_MPricelist_Rate
            (
              int varItemID,
              int varPartyID,
              int varPriceListTypeID,
              int varQuantity,
              DateTime varTransactionDate
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseOrder();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseOrder.Get_PP_MPricelist_Rate(varItemID, varPartyID, varPriceListTypeID, varQuantity, varTransactionDate);
        }


        [WebMethod]
        public int MM_TPurchaseOrder_Update
            (
            int varPurchaseOrderID,
            int varReferenceID,
            byte varPurchaseCategoryID,
            int varExpenseTypeAccountDefinationID,
            string varTransactionnumber,
            byte varAmendmentno,
            DateTime varTransactiondate,
            string varReferenceEntryNo,
            DateTime varEntryDate,
            int varPurchasingOrganizationID,
            byte varOnetimeRegularID,
            int varSupplierID,
            int varSupplierBranchID,
            int varClassManagementID,
            string varSuppliername,
            byte varCurrencyID,
            decimal varExchangeRate,
            int varPayTermID,
            int varGroupTCDID,
            short varRefDocSoftwareSubComponentID,
            int varRefDocID,
            int varRefDocReferanceID,
            int varSaleOrderID,
            int varSaleOrderReferenceID,
            decimal varAmount,
            decimal varTCDAmount,
            decimal varItemTCDAmount,
            decimal varTCDDiscountAmount,
            decimal varItemTCDDiscountAmount,
            decimal varAdjustmentAmount,
            decimal varSuspenseAmount,
            string varRemark,
            bool varAutomaticNumberingSystem,
            bool varUpdateRefDocData,
            int varBillToID,
            int varShipToID,
            int varDurationID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
            DataSet SQL_MyDataSet_ItemWiseTCDDetail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            DataSet SQL_MyDataSet_AddressDetail_Information,
            DataSet SQL_MyDataSet_AddressDetail_LanguageSetting_Information,
            bool varAuthorize,
            string varProformaInvoiceNo,
            DateTime varProformaInvoiceDate,
            decimal varGSTAmount,
            string varShippingMode,
            string varShippingTerm
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseOrder();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseOrder.Update(Session, varPurchaseOrderID, varReferenceID,
                varPurchaseCategoryID, varExpenseTypeAccountDefinationID, varTransactionnumber, Convert.ToByte(varAmendmentno + 1),
                varTransactiondate, varReferenceEntryNo, varEntryDate, varPurchasingOrganizationID, varOnetimeRegularID, varSupplierID,
                varSupplierBranchID, varClassManagementID, varSuppliername, varCurrencyID, varExchangeRate, varPayTermID, varGroupTCDID,
                varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferanceID, varSaleOrderID, varSaleOrderReferenceID, varAmount,
                varTCDAmount, varItemTCDAmount, varTCDDiscountAmount, varItemTCDDiscountAmount, varAdjustmentAmount, varSuspenseAmount,
                varRemark, varAutomaticNumberingSystem, varUpdateRefDocData, varBillToID, varShipToID, varDurationID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_ItemWiseTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, SQL_MyDataSet_AddressDetail_LanguageSetting_Information, varAuthorize, varProformaInvoiceNo, varProformaInvoiceDate, varGSTAmount,
                varShippingMode, varShippingTerm);
        }

        [WebMethod]
        public int MM_TPurchaseOrder_Delete
            (int varPurchaseOrderID, int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseOrder();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseOrder.Delete(varPurchaseOrderID, varReferenceID);
        }

        [WebMethod]
        public int Delete_PO_Detail_Information_ON_Customer_Chenge
            (int varPurchaseOrderID, int varReferenceID, int varPurchaseOrderDetailID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseOrder();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseOrder.Delete_Detail_Information_ON_Customer_Chenge(varPurchaseOrderID, varReferenceID, varPurchaseOrderDetailID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TPurchaseOrder_Search
            (
           int varPurchaseOrderID,
             int varCompanyID,
             int varOrganizationUnitID,
            byte varStatusID,
            byte varPurchaseCategoryID,
            int varExpenseTypeAccountDefinationID,
            int varNumberingsystemID,
            string varTransactionnumber,
            byte varAmendmentno,
            DateTime varTransactiondate,
            string varReferenceEntryNo,
            DateTime varEntryDate,
            int varPurchasingOrganizationID,
            byte varOnetimeRegularID,
            int varSupplierID,
            int varSupplierBranchID,
            string varSupplierName,
            int varGroupTCDID,
            short varRefDocSoftwareSubComponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varSaleOrderID,
            int varSaleOrderReferenceID,
            int varShortCloseReasonUserDefineTypeID,
            byte varCurrencyID,
            int varPayTermID,
            string varRemark,
            string varProformaInvoiceNo,
            DateTime varProformaInvoiceDate,
            bool varAmendmentNoWise,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseOrder();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseOrder.Search(Session, varPurchaseOrderID, varCompanyID, varOrganizationUnitID, varStatusID, varPurchaseCategoryID, varExpenseTypeAccountDefinationID, varNumberingsystemID, varTransactionnumber, varAmendmentno, varTransactiondate, varReferenceEntryNo, varEntryDate, varPurchasingOrganizationID, varOnetimeRegularID, varSupplierID, varSupplierBranchID, varSupplierName, varGroupTCDID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varSaleOrderID, varSaleOrderReferenceID, varShortCloseReasonUserDefineTypeID, varCurrencyID, varPayTermID, varRemark, varProformaInvoiceNo, varProformaInvoiceDate, varAmendmentNoWise, out returnDataAdapter, out returnDataSet);
        }
        [WebMethod]
        public DataSet MM_TPurchaseOrder_Search_Detail_Information
                (
                int varCompanyID,
                int varOrganizationUnitID,
                int varPurchaseOrderDetailID,
                int varPurchaseOrderID,
                int varReferenceID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varSupplierID,
                int varSaleOrderID,
                int varSaleOrderReferenceID,
                bool varCalculateReferenceUnits,
                int varOrderDurationID,
                string varExtra1,
                int varExtra2,
                byte varSituationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseOrder();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseOrder.Search_Detail_Information(Session, varCompanyID,
                varOrganizationUnitID, varPurchaseOrderDetailID, varPurchaseOrderID, varReferenceID, varRefDocSoftwareSubComponentID, varRefDocID,
                varRefDocReferenceID, varSupplierID, varSaleOrderID, varSaleOrderReferenceID, varCalculateReferenceUnits, varOrderDurationID,
                varExtra1, varExtra2, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet MM_TPurchaseOrder_Search_CostCenter_Scheduling_GroupTCDDetail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
             byte varOrganizationLanguageID,
             byte varLanguageID,
             int varModuleID,
             int varModuleReferenceID,
             bool varIncludeTCDDetail,
             int varGroupTCDID)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseOrder();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseOrder.Search_CostCenter_Scheduling_GroupTCDDetail_Information(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLanguageID, varModuleID, varModuleReferenceID, varIncludeTCDDetail, varGroupTCDID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TPurchaseOrder_QuickSearch
        (
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varPurchaseOrderID,
                int varReferenceID,
                int varPurchasingOrganizationID,
                byte varStatusID,
                string varTransactionnumber,
                byte varOneTimeRegularID,
                int varSupplierID,
                string varSupplierName,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet Sql_MyDataSet)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseOrder();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseOrder.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, varPurchaseOrderID, varReferenceID, varPurchasingOrganizationID, varStatusID, varTransactionnumber, varOneTimeRegularID, varSupplierID, varSupplierName, varSituationID, out returnDataAdapter, out Sql_MyDataSet);
        }

        [WebMethod]
        public byte MM_TPurchaseOrder_SavingValidations
            (
             int varPurchaseOrderID,
               int varReferenceID,
               int varPurchasingOrganizationID,
               int varOrganizationUnitID,
               int varCompanyID,
               int varPaytermID,
               int varParentPayTermID,
               int varGroupTCDID,
               double varMinimumOrderValue,
               double varGrossAmount,
               short varSoftwareSubComponentID,
               int varPurchaseTypeID,
               int varLoginUserID,
               short varUDTSoftwareSubComponentID,
               int varShortCloseReasonID,
                Int16 varRefDocSoftwareSubComponentID,
                int varRefID,
                int varRefDocReferenceID,
                string varRefDocNo,
                string varTransactionNumber,
                DateTime varTransactionDate,
                byte varStatusID,
                byte varAmendCount
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPayTerm();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseOrder();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchaseCategory();
            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }

            if (varPurchasingOrganizationID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingOrganization.Check_MM_MPurchasingorganization_deactivate(varPurchasingOrganizationID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Purchasing_Organization;
                }
            }
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            if (varPaytermID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MPayTerm.Check_Acc_mpayterm_Deactivated(varParentPayTermID, varPaytermID) == true)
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
            if (BL_MaterialManagement.MaterialManagement.ClsMM_MPurchaseCategory.check_MM_mpurchaseCategory(varPurchaseTypeID, varLoginUserID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFour;
            }
            if (varShortCloseReasonID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(varUDTSoftwareSubComponentID, varShortCloseReasonID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Short_Close_Reason;
                }
            }
            if (varRefDocSoftwareSubComponentID != 0 && varStatusID != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Amend) && varStatusID != Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose) && varAmendCount == 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseOrder.Check_MM_TPurchaseOrder(varPurchaseOrderID, varReferenceID, varTransactionNumber, varTransactionDate, varRefDocSoftwareSubComponentID, varRefID, varRefDocReferenceID, varRefDocNo, 0, 0, 0, (byte)BL_Common.Common.Enum_SituationID.One) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftySix;
                }
            }
            if (varRefDocSoftwareSubComponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation))
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseOrder.Check_MM_TPurchaseOrder(varPurchaseOrderID, varReferenceID, varTransactionNumber, varTransactionDate, varRefDocSoftwareSubComponentID, varRefID, varRefDocReferenceID, varRefDocNo, 0, 0, 0, (byte)BL_Common.Common.Enum_SituationID.Four) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftySix;
                }
            }
            return 0;
        }

        [WebMethod]
        public byte MM_TPurchaseOrder_SavingValidations_Grid
            (
               System.Web.SessionState.HttpSessionState Session,
               int varPurchaseOrderID,
               int varReferenceID,
               string varTransactionNumber,
               byte varItemNatureID,
               int varCompanyID,
               int varOrganizationUnitID,
               int varItemID,
               int varUOMID,
               int varPriceListID,
               int varParentPriceListID,
               DateTime varTransactionDate,
               DateTime varItemNeedDate,
               int varGroupTCDID,
               int varGridOrganizationUnitID,
               int varWarehouseID,
               byte varCurrencyID,
               decimal varUnits,
               decimal varRate,
               decimal varGoodsReceiptUnits,
               out decimal varMinRate,
               Int16 varRefDocSoftwareSubComponentID,
               int varRefID,
               int varRefDocReferenceID,
               string varRefDocNo
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseOrder();
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            varMinRate = 0;

            if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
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

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible;
                }
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure;
            }
            if (varItemNeedDate.ToString() != objLogin_Information.NullDate.ToString())
            {
                if (varItemNeedDate.Date < varTransactionDate.Date)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty;
                }
            }
            if (varGridOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varGridOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            //if (varWarehouseID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse;
            //    }
            //}
            if (varGroupTCDID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD;
                }
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseOrder.Check_MM_TPurchaseOrder(varPurchaseOrderID, varReferenceID, varTransactionNumber, varTransactionDate, varRefDocSoftwareSubComponentID, varRefID, varRefDocReferenceID, varRefDocNo, varItemID, varUOMID, varUnits, (byte)BL_Common.Common.Enum_SituationID.Three) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFive;
            }
            if (varPriceListID != 0)
            {
                bool varIsValid;
                int varValidPriceListID;
                byte varOutPutSituationID;
                decimal veMaxRate;
                BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Check_SD_MPricelist_Valid_New(0, 0, 0, 0, varOrganizationUnitID, 0, varParentPriceListID, varPriceListID, varTransactionDate, varCurrencyID, varItemID, varUOMID, varUnits, varRate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out varIsValid, out varValidPriceListID, out varOutPutSituationID, out veMaxRate, out varMinRate);

                if (varIsValid == false)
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

            return 0;
        }


        [WebMethod]
        public byte MM_TPurchaseOrder_SavingValidations_Grid_Amend_Delete
            (
               System.Web.SessionState.HttpSessionState Session,
               int varPurchaseOrderID,
               int varReferenceID,
               string varTransactionNumber,
               int varItemID,
               int varUOMID,
               DateTime varTransactionDate,
               decimal varUnits,
               decimal varRate,
               Int16 varRefDocSoftwareSubComponentID,
               int varRefID,
               int varRefDocReferenceID,
               string varRefDocNo
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseOrder();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseOrder.Check_MM_TPurchaseOrder(varPurchaseOrderID, varReferenceID, varTransactionNumber, varTransactionDate, varRefDocSoftwareSubComponentID, varRefID, varRefDocReferenceID, varRefDocNo, varItemID, varUOMID, varUnits, (byte)BL_Common.Common.Enum_SituationID.Two) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftySeven;
            }

            return 0;
        }
        #endregion

        #region MM_TPurchase_Return


        [WebMethod]
        public int MM_TPurchaseReturn_Insert
            (int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                byte varOnetimeRegularID,
                int varSupplierID,
                int varSupplierBranchID,
                string varSuppliername,
                int varClassManagementID,
                string varContactPerson,
                byte varRoundTypeID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varCarrierDetail,
                string varPackingDetail,
                int varSupplierDebitCreditNoteNumberingSystemID,
                string varSupplierDebitCreditNoteNumber,
                DateTime varSupplierDebitCreditNoteDate,
                decimal varSupplierDebitCreditNoteAmount,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                decimal varOtherTCDAmount,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                out string varPurchaseReturnTransactionNumber,
                decimal GSTAmount)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseReturn.Insert(Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNo, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate,
                varOnetimeRegularID, varSupplierID, varSupplierBranchID, varSuppliername, varClassManagementID, varContactPerson, varRoundTypeID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varCarrierDetail, varPackingDetail, varSupplierDebitCreditNoteNumberingSystemID, varSupplierDebitCreditNoteNumber, varSupplierDebitCreditNoteDate, varSupplierDebitCreditNoteAmount, varCurrencyID, varExchangeRate,
                varGroupTCDID, varOtherGroupTCDID, varAmount, varTCDAmount, varItemTCDAmount, varAdjustmentAmount, varSuspenseAmount, varTCDDiscountAmount, varItemTCDDiscountAmount, varOtherTCDAmount,
                varRemark, varReversalRemark, varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information,
                SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, out varPurchaseReturnTransactionNumber, GSTAmount);
        }


        [WebMethod]
        public int MM_TPurchaseReturn_Update
         (int varPurchaseReturnID,
            int varReferenceID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceEntryNo,
            DateTime varEntryDate,
            byte varOnetimeRegularID,
            int varSupplierID,
            int varSupplierBranchID,
            string varSuppliername,
            int varClassManagementID,
            string varContactPerson,
            byte varRoundTypeID,
            short varRefDocSoftwareSubComponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            string varCarrierDetail,
            string varPackingDetail,
            byte varCurrencyID,
            decimal varExchangeRate,
            int varGroupTCDID,
            int varOtherGroupTCDID,
            decimal varAmount,
            decimal varTCDAmount,
            decimal varItemTCDAmount,
            decimal varAdjustmentAmount,
            decimal varSuspenseAmount,
            decimal varTCDDiscountAmount,
            decimal varItemTCDDiscountAmount,
            decimal varOtherTCDAmount,
            int varSupplierDebitCreditNoteNumberingSystemID,
            DateTime varSupplierDebitCreditNoteDate,
            decimal varSupplierDebitCreditNoteAmount,
            string varRemark,
            bool varAutomaticNumberingSystem,
            bool varUpdateRefDocData,
            bool varAuthorize,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
            DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            DataSet SQL_MyDataSet_AddressDetail_Information,
            decimal GSTAmount
               )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseReturn.Update(Session, varPurchaseReturnID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNo, varEntryDate, varOnetimeRegularID, varSupplierID, varSupplierBranchID, varSuppliername, varClassManagementID, varContactPerson, varRoundTypeID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varCarrierDetail, varPackingDetail, varCurrencyID, varExchangeRate,
                varGroupTCDID, varOtherGroupTCDID, varAmount, varTCDAmount, varItemTCDAmount, varAdjustmentAmount, varSuspenseAmount, varTCDDiscountAmount, varItemTCDDiscountAmount, varOtherTCDAmount,
                varSupplierDebitCreditNoteNumberingSystemID, varSupplierDebitCreditNoteDate, varSupplierDebitCreditNoteAmount, varRemark, varAutomaticNumberingSystem, varUpdateRefDocData, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information,
                SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, GSTAmount);
        }

        [WebMethod]
        public int MM_TPurchaseReturn_Delete
            (int varPurchaseReturnID,
             int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseReturn.Delete(varPurchaseReturnID, varReferenceID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TPurchaseReturn_Search
            (
                int varOrganizationUnitID,
                int varPurchaseReturnID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                byte varOnetimeRegularID,
                int varSupplierID,
                int varSupplierBranchID,
                string varSuppliername,
                byte varRoundTypeID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varCarrierDetail,
                string varPackingDetail,
                byte varCurrencyID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseReturn.Search(Session, varOrganizationUnitID, varPurchaseReturnID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNo, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varOnetimeRegularID, varSupplierID, varSupplierBranchID, varSuppliername, varRoundTypeID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varCarrierDetail, varPackingDetail, varCurrencyID, varGroupTCDID,
                varOtherGroupTCDID, varRemark, varReversalRemark, out returnDataSet, out returnDataAdapter);

        }

        //Grid New Code
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TPurchaseReturn_Search_Detail_Information
            (
                int varOrganizationUnitID,
                int varPurchaseReturnDetailID,
                int varReferenceID,
                int varPurchaseReturnID,
                bool varCalculateBalanceQuantity,
                byte varSituationID,
                int varOneTimeRegularID,
                int varSupplierID,
                string varSupplier,
                byte varCurrencyID,
                short varRefDocSoftwareSubcomponentID,
                string varFromRefDocNo,
                string varToRefDocNo,
                DateTime varFromRefDocDate,
                DateTime varToRefDocDate,
                DataSet varDataSet,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseReturn.Search_Detail_Information(Session, varOrganizationUnitID, varPurchaseReturnDetailID, varReferenceID, varPurchaseReturnID, varCalculateBalanceQuantity, varSituationID, varOneTimeRegularID, varSupplierID, varSupplier, varCurrencyID, varRefDocSoftwareSubcomponentID, varFromRefDocNo, varToRefDocNo, varFromRefDocDate, varToRefDocDate, varDataSet, out returnDataSet, out returnDataAdapter);
        }
        //   Grid New Code

        [WebMethod]
        public DataSet Barcode_For_PurchaseReturn
            (
                short varRefDocTypeID,
                string varBarCode,
                int varOrganizationUnitID,
                int varSupplierID,
                int RefDocID,
                int RefDocReferenceID,
                int RefDocDetailID,
                string RefDocNo,
                int InvoiceCategoryID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseReturn();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseReturn.Search_Barcode_For_PurchaseReturn(varRefDocTypeID, varBarCode, varOrganizationUnitID, varSupplierID,
                 RefDocID, RefDocReferenceID, RefDocDetailID, RefDocNo, InvoiceCategoryID);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TPurchaseReturn_QuickSearch
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varPurchaseReturnID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseReturn.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, varPurchaseReturnID, varStatusID, varTransactionnumber, varSituationID, out returnDataSet, out returnDataAdapter);

        }


        [WebMethod]
        public byte MM_TPurchase_Return_SavingValidations
            (
               int varCompanyID,
               int varReferenceID,
               int varOrganizationUnitID,
               byte varOnetimeRegularID,
               int varSupplierID,
               DateTime varPurchaseReturnDate,
               byte varCurrencyID,
               decimal varExchangeRate,
               short varSoftwaresubcomponentID,
               int varPageOrganizationUnitID

            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MExchangeRate();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }

            if (varSupplierID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(varCompanyID, varSupplierID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier;
                }
            }

            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            varError_Number = BL_Finance.Finance.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varPurchaseReturnDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
                    }
                }
            }
            if (varSoftwaresubcomponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt))
            {
                if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination, (byte)BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Supplier_Suspense, varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varPurchaseReturnDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
                }
            }
            else
            {
                if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination, varSupplierID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varOnetimeRegularID, varPurchaseReturnDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
                }
            }
            return 0;
        }
        [WebMethod]
        public byte MM_TPurchaseReturn_Stock_Account_check

         (
               int varItemID,
               int varReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate,
               byte varItemNatureID,
               int varPageOrganizationUnitID


            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();

            if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine;
            }


            return 0;
        }
        [WebMethod]
        public byte MM_TPurchaseReturn_Pending_Stock_Issue_check

         (
               int varItemID,
               int varReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate,
               byte varItemNatureID,
               int varPageOrganizationUnitID


            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();

            if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Pending_Stock_Issue, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty;
            }


            return 0;
        }

        [WebMethod]
        public byte MM_TPurchaseReturn_SavingValidations_Reverse

         (
               int varPurchasereturnID,
               int varReferenceID,
               byte varSituationID

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseReturn();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            bool varIsValid = false;
            byte varOutPutSituationID = 0;
            SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseReturn.Check_MM_TPurchaseReturn(Session, varPurchasereturnID, varReferenceID, 0, 0, 0, 0, 0, 0, 0, varSituationID, out varIsValid, out varOutPutSituationID);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                switch (varOutPutSituationID)
                {
                    case (byte)BL_Common.Common.Enum_SituationID.Three:
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;

                }
            }
            else
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
            }
            return 0;

        }


        [WebMethod]
        public byte MM_TPurchase_Return_SavingValidations_Grid
            (
               int varReferenceID,
               DateTime varTransactionDate,
               byte varItemNatureID,
               int varCompanyID,
               int varItemID,
               int varUOMID,
               int varParentPriceList,
               int varPriceList,
               int varGroupTCDID,
               int varOrgizationUnitID,
               int varWarehouseID
               )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();

            if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, varOrgizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked;
                }
                if (varOrgizationUnitID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrgizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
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

            if (BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Check_SD_mpricelist_parent_Deactivated(varParentPriceList, varPriceList) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List;
            }

            if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD;
            }

            if (varOrgizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrgizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            //if (varWarehouseID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse;
            //    }
            //}

            return 0;
        }

        #endregion

        #region MM_TRequestForQuotation

        [WebMethod]
        public int MM_TRequestForQuotation_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                byte varStatusID,
                short varRFQTypeUsageSSCID,
                int varNumberingsystemID,
                string varTransactionnumber,
                byte varAmendmentNo,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varRequestTrackingNumber,
                DateTime varRFQCloseDate,
                int varPurchasingOrganizationID,
                byte varCurrencyID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_ItemDetail_Information,
                DataSet SQL_MyDataSet_SupplierDetail_Information,
                DataSet SQL_MyDataSet_AddressContactDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_ItemAttribute_Information,
                bool varAuthorize,
                bool varAmmend,
                out string varTransactionCode,
                out int varRFQID,
                out int varRFQReferenceID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TRequestForQuotation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TRequestForQuotation.Insert(Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID,
                                        varStatusID, varRFQTypeUsageSSCID, varNumberingsystemID, varTransactionnumber, varAmendmentNo, varTransactiondate, varReferenceEntryNumber,
                                        varEntryDate, varRequestTrackingNumber, varRFQCloseDate, varPurchasingOrganizationID, varCurrencyID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_ItemDetail_Information, SQL_MyDataSet_SupplierDetail_Information, SQL_MyDataSet_AddressContactDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_ItemAttribute_Information, varAuthorize, varAmmend, out varTransactionCode, out varRFQID, out varRFQReferenceID);
        }

        [WebMethod]
        public int MM_TRequestForQuotation_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varRFQID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varAmendmentNo,
                string varRequestTrackingNumber,
                DateTime varRFQCloseDate,
                int varPurchasingOrganizationID,
                byte varCurrencyID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_ItemDetail_Information,
                DataSet SQL_MyDataSet_SupplierDetail_Information,
                DataSet SQL_MyDataSet_AddressContactDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_ItemAttribute_Information,
                bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TRequestForQuotation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TRequestForQuotation.Update(Session, (short)varSoftwareSubComponentID, varRFQID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varAmendmentNo, varRequestTrackingNumber, varRFQCloseDate, varPurchasingOrganizationID, varCurrencyID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_ItemDetail_Information, SQL_MyDataSet_SupplierDetail_Information, SQL_MyDataSet_AddressContactDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_ItemAttribute_Information, varAuthorize);
        }

        [WebMethod]
        public int MM_TRequestForQuotation_Delete
            (int varRFQID, int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TRequestForQuotation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TRequestForQuotation.Delete(varRFQID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TRequestForQuotation_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varRFQID,
                byte varStatusID,
                short varRFQTypeUsageSSCID,
                int varNumberingsystemID,
                string varTransactionnumber,
                byte varAmendmentNo,
                bool varAmendmentNoWise,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varRequestTrackingNumber,
                DateTime varRFQCloseDate,
                int varPurchasingOrganizationID,
                byte varCurrencyID,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TRequestForQuotation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TRequestForQuotation.Search(Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID,
                varRFQID, varStatusID, varRFQTypeUsageSSCID, varNumberingsystemID, varTransactionnumber, varAmendmentNo, varAmendmentNoWise, varTransactiondate,
                                    varReferenceEntryNumber, varEntryDate, varRequestTrackingNumber, varRFQCloseDate, varPurchasingOrganizationID, varCurrencyID,
                                    varShortCloseReasonUserDefineTypeID, varRemark, out returnDataAdapter, out returnDataSet);

        }

        [WebMethod]
        public DataSet MM_TRequestForQuotation_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varRFQSupplierDetailID,
                int varReferenceID,
                int varRFQID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TRequestForQuotation();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TRequestForQuotation.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varRFQSupplierDetailID, varReferenceID, varRFQID);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet MM_TRequestForQuotation_Search_ItemDetail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varRFQDetailID,
                int varReferenceID,
                int varRFQID,
                int varPurchasingOrganizationID,
                short varRefDocSoftwareSubComponentID,
                int varOrganizationUnitID,
                string varFromRefDocNo,
                string varToRefDocNo,
                DateTime varFromRefDocDate,
                DateTime varToRefDocDate,
                int varItemID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TRequestForQuotation();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TRequestForQuotation.Search_ItemDetail_Information(Session, (short)varSoftwareSubComponentID, varRFQDetailID, varReferenceID, varRFQID, varPurchasingOrganizationID, varRefDocSoftwareSubComponentID, varOrganizationUnitID, varFromRefDocNo, varToRefDocNo, varFromRefDocDate, varToRefDocDate, varItemID);

            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TRequestForQuotation_QuickSearch
        (
             BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
             int varCompanyID,
             int varOrganizationUnitID,
             int varPurchasingOrganizationID,
             short varRFQTypeID,
             int varRFQID,
             byte varStatusID,
             string varTransactionnumber,
             byte varSituationID,
             out SqlDataAdapter returnDataAdapter,
             out DataSet Sql_MyDataSet
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TRequestForQuotation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TRequestForQuotation.QuickSearch(Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varPurchasingOrganizationID, varRFQTypeID, varRFQID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out Sql_MyDataSet);
        }


        [WebMethod]
        public byte MM_TRequestForQuotation_SavingValidations_Item
            (
               System.Web.SessionState.HttpSessionState Session,
               byte varItemNatureID,
               int varCompanyID,
               int varItemID,
               int varUOMID,
               int varOrganizationUnitID,
               int varReferenceID,
               DateTime varItemNeedDate,
               DateTime varTransactionDate,
               DateTime varRefDocDate,
               Int16 varRefDocSoftwareSubComponentID,
               int varRefID,
               int varRefDocReferenceID,
               int varRefDocDetailID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_CompanyConfiguration();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TRequestForQuotation();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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

                if (varOrganizationUnitID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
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

            if (varItemNeedDate.ToString() != objLogin_Information.NullDate.ToString() && varItemNeedDate.Date < varTransactionDate.Date)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty;
            }


            if (varRefID != 0)
            {
                if (varTransactionDate < varRefDocDate)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_TRequestForQuotation.Check_MM_TRequstForQuotation(varRefDocSoftwareSubComponentID, varRefID, varRefDocReferenceID, varRefDocDetailID, (byte)BL_Common.Common.Enum_SituationID.One) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
                }

                if (varRefDocDetailID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_TRequestForQuotation.Check_MM_TRequstForQuotation(varRefDocSoftwareSubComponentID, varRefID, varRefDocReferenceID, varRefDocDetailID, (byte)BL_Common.Common.Enum_SituationID.Two) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
                    }
                }
            }




            return 0;
        }

        [WebMethod]
        public byte MM_TRequestForQuotation_SavingValidations_Supplier
            (
               int varCompanyID,
               byte varSupplierTypeID,
               int varSupplierID,
               int varPayTermID,
               int varParentPayTermID,
               int varClassManagementID
            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPayTerm();

            if (varSupplierTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(varCompanyID, varSupplierID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
                }
            }

            //if (varSupplierTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            //{
            //    if (BL_Admin.Admin.ClsAdmin_MClassManagement.Check_For_Admin_MClassManagement_Deactivate(varClassManagementID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine;
            //    }
            //}

            if (varPayTermID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                if (BL_Finance.Finance.ClsFI_ACC_MPayTerm.Check_Acc_mpayterm_Deactivated(varParentPayTermID, varPayTermID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
                }
            }

            return 0;
        }



        #endregion

        #region MM_TPurchaseQuotation

        [WebMethod]
        public int MM_TPurchaseQuotation_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                byte varStatusID,
                int varPurchasingOrganizationID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varAmendmentNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varParentPayTermID,
                int varGroupTCDID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varOnetimeRegularID,
                int varSupplierID,
                int varSupplierBranchID,
                int varClassManagementID,
                string varSupplierName,
                string varContactPerson,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                out string varPurchaseQuotationTransactionNumber,
                out int varPurchaseQuotationID,
                out int varPurchaseQuotationReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                bool varAmend,
                bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseQuotation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseQuotation.Insert(Session, (short)varSoftwareSubComponentID, varCompanyID,
                varOrganizationUnitID, varStatusID, varPurchasingOrganizationID, varNumberingsystemID, varTransactionnumber, varTransactiondate,
                varReferenceEntryNumber, varEntryDate, varAmendmentNo, varEffectiveFrom, varEffectiveTo, varCurrencyID, varExchangeRate,
                varParentPayTermID, varGroupTCDID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varOnetimeRegularID,
                varSupplierID, varSupplierBranchID, varClassManagementID, varSupplierName, varContactPerson, varAmount, varTCDAmount,
                varItemTCDAmount, varTCDDiscountAmount, varItemTCDDiscountAmount, varAdjustmentAmount, varSuspenseAmount,
                varRemark, varAutomaticNumberingSystem, out varPurchaseQuotationTransactionNumber, out varPurchaseQuotationID, out varPurchaseQuotationReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, varAmend, varAuthorize);

        }

        [WebMethod]
        public int MM_TPurchaseQuotation_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varPurchaseQuotationID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varAmendmentNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varParentPayTermID,
                int varGroupTCDID,
                int varClassManagementID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varOnetimeRegularID,
                int varSupplierID,
                int varSupplierBranchID,
                string varSupplierName,
                string varContactPerson,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateRefDocData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseQuotation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseQuotation.Update(Session, (short)varSoftwareSubComponentID,
                varPurchaseQuotationID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate,
                varAmendmentNo, varEffectiveFrom, varEffectiveTo, varCurrencyID, varExchangeRate, varParentPayTermID, varGroupTCDID, varClassManagementID,
                varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varOnetimeRegularID, varSupplierID, varSupplierBranchID,
                varSupplierName, varContactPerson, varAmount, varTCDAmount, varItemTCDAmount, varTCDDiscountAmount, varItemTCDDiscountAmount,
                varAdjustmentAmount, varSuspenseAmount, varRemark, varAutomaticNumberingSystem, varUpdateRefDocData,
                SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information,
                varAuthorize);
        }

        [WebMethod]
        public int MM_TPurchaseQuotation_Delete
            (int varPurchaseQuotationID, int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseQuotation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseQuotation.Delete(varPurchaseQuotationID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TPurchaseQuotation_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varPurchaseQuotationID,
                byte varStatusID,
                int varPurchasingOrganizationID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varAmendmentNo,
                bool varAmendmentWise,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                byte varCurrencyID,
                int varParentPayTermID,
                int varGroupTCDID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varOnetimeRegularID,
                int varSupplierID,
                int varSupplierBranchID,
                string varSupplierName,
                string varContactPerson,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseQuotation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseQuotation.Search(Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varPurchaseQuotationID, varStatusID, varPurchasingOrganizationID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varAmendmentNo, varAmendmentWise, varEffectiveFrom, varEffectiveTo, varCurrencyID, varParentPayTermID, varGroupTCDID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varOnetimeRegularID, varSupplierID, varSupplierBranchID, varSupplierName, varContactPerson, varRemark, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet MM_TPurchaseQuotation_Search_Detail_Information
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varPurchaseQuotationDetailID,
                int varReferenceID,
                int varPurchaseQuotationID,
                bool varGetDetail,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varSituationID,
                int varSupplierID,
                int varDurationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseQuotation();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseQuotation.Search_Detail_Information(Session, varCompanyID,
                varOrganizationUnitID, varPurchaseQuotationDetailID, varReferenceID, varPurchaseQuotationID, varGetDetail,
                varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varSituationID, varSupplierID, varDurationID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TPurchaseQuotation_QuickSearch
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varPurchasingOrganizationID,
                int varPurchaseQuotationID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseQuotation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseQuotation.QuickSearch(Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varPurchasingOrganizationID, varPurchaseQuotationID, varReferenceID, varStatusID, varTransactionnumber, varSituationID, out returnDataSet, out returnDataAdapter);
        }



        [WebMethod]
        public byte MM_TPurchaseQuotation_SavingValidations
            (
               int varPurchasingOrganizationID,
               int varSupplierID,
               int varPayTermID,
               int varAddressClassID,
               int varCompanyID,
               int varRefDocRFQID,
               int varReferenceID,
               DateTime varTransactionDate,
               DateTime varReferenceDocDate,
               decimal varExchangeRate,
               byte varCurrencyID,
               Int16 varRefDocSoftwareSubComponentID,
               int varRefID,
               int varRefDocReferenceID,
               byte varAmendmentNo
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPayTerm();
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MExchangeRate();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseQuotation();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (varPurchasingOrganizationID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingOrganization.Check_MM_MPurchasingorganization_deactivate(varPurchasingOrganizationID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
                }
            }
            if (varSupplierID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(varCompanyID, varSupplierID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                }
            }

            if (varPayTermID != 0)
            {

                if (BL_Finance.Finance.ClsFI_ACC_MPayTerm.Check_Acc_mpayterm_Deactivated(0, varPayTermID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                }
            }
            //if (varAddressClassID != 0)
            //{
            //    if (BL_Admin.Admin.ClsAdmin_MClassManagement.Check_For_Admin_MClassManagement_Deactivate(varAddressClassID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
            //    }
            //}
            if (varTransactionDate.Date < varReferenceDocDate.Date)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
            }


            if (varRefID != 0)
            {
                if (varAmendmentNo == 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseQuotation.Check_MM_TPurchaseQuotation(varTransactionDate, varRefDocSoftwareSubComponentID, varRefID, varRefDocReferenceID, 0, (byte)BL_Common.Common.Enum_SituationID.One) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty;
                    }
                }
                if (varRefDocSoftwareSubComponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation))
                {
                    if (varTransactionDate != objLogin_Information.NullDate)
                    {
                        if (BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseQuotation.Check_MM_TPurchaseQuotation(varTransactionDate, varRefDocSoftwareSubComponentID, varRefID, varRefDocReferenceID, 0, (byte)BL_Common.Common.Enum_SituationID.Three) == false)
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyTwo;
                        }
                    }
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
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
                    }
                }
            }
            return 0;
        }

        [WebMethod]
        public byte MM_TPurchaseQuotation_SavingValidations_Detail
            (
               DateTime varTransactionDate,
               DateTime varEffectiveFrom,
               DateTime varEffectiveTo,
               DateTime varRequiredDate,
               Int16 varRefDocSoftwareSubComponentID,
               int varRefID,
               int varRefDocReferenceID,
               int varRefDocDetailID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPurchaseQuotation();
            if (varRefID != 0 && varRefDocSoftwareSubComponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest))
            {
                if (varRefDocDetailID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_TPurchaseQuotation.Check_MM_TPurchaseQuotation(varTransactionDate, varRefDocSoftwareSubComponentID, varRefID, varRefDocReferenceID, varRefDocDetailID, (byte)BL_Common.Common.Enum_SituationID.Two) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne;
                    }
                }
            }

            if (varRequiredDate != objLogin_Information.NullDate)
            {
                if (varEffectiveFrom != objLogin_Information.NullDate)
                {
                    if (varRequiredDate.Date < varEffectiveFrom.Date)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree;
                    }
                }

                if (varEffectiveTo != objLogin_Information.NullDate)
                {
                    if (varRequiredDate.Date > varEffectiveTo.Date)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour;
                    }
                }
            }

            return 0;
        }

        #endregion

        #region MM_TMaterialRequestProcess

        [WebMethod]
        public int MM_TMaterialRequestProcess_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varReferenceID,
            byte varLanguageID,
            int varNumberingsystemID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceNumber,
            DateTime varEntryDate,
            string varRemark,
            short varCreatedbyID,
            short varModifyByID,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            out string varTransactionnumberCode
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TMaterialRequestProcess();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TMaterialRequestProcess.Insert((short)varSoftwareSubComponentID, varReferenceID, varLanguageID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceNumber, varEntryDate, varRemark,
            varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varTransactionnumberCode);
        }

        [WebMethod]
        public int MM_TMaterialRequestProcess_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
              int varMaterialRequestProcessID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                string varRemark,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TMaterialRequestProcess();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TMaterialRequestProcess.Update((short)varSoftwareSubComponentID, varMaterialRequestProcessID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceNumber, varEntryDate, varRemark, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int MM_TMaterialRequestProcess_Delete
            (int varMaterialRequestProcessID, int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TMaterialRequestProcess();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TMaterialRequestProcess.Delete(varMaterialRequestProcessID, varReferenceID);
        }

        [WebMethod]
        public DataSet MM_TMaterialRequestProcess_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                short varLoginUserID,
                int varMaterialRequestProcessID,
                int varReferenceID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varEntryNumber,
                DateTime varEntryDate,
                string varRemark,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TMaterialRequestProcess();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TMaterialRequestProcess.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varLoginUserID, varMaterialRequestProcessID, varReferenceID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varEntryNumber, varEntryDate, varRemark, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet MM_TMaterialRequestProcess_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLanguageID,
                int varLoginUserID,
                int varMaterialRequestProcessID,
                int varReferenceID,
                int varPurchasingOrganizationID,
                int varPurchasingGroupID,
                string varFromItemCode,
                string varToItemCode,
                DateTime varFromMRDate,
                DateTime varToMRDate,
                DateTime varFromNeedDate,
                DateTime varToNeedDate,
                DataSet SQL_MyDataSet_OrganizationUnit_Information,
                DataSet SQL_MyDataSet_WareHouse_Information
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TMaterialRequestProcess();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TMaterialRequestProcess.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLanguageID, varLoginUserID, varMaterialRequestProcessID, varReferenceID, varPurchasingOrganizationID, varPurchasingGroupID, varFromItemCode, varToItemCode, varFromMRDate, varToMRDate, varFromNeedDate, varToMRDate, SQL_MyDataSet_OrganizationUnit_Information, SQL_MyDataSet_WareHouse_Information);
            return Sql_MyDataSet;
        }


        #endregion

        #region MM_TItemRequest

        [WebMethod]
        public byte MM_TItemRequest_SavingValidations
            (
               int varOrganizationUnitID
            )
        {

            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            return 0;
        }

        [WebMethod]
        public byte MM_TItemRequest_SavingValidations_Detail
            (
               byte varItemNatureID,
               DateTime varTransactionDate,
               int varCompanyID,
               int varOrganizationUnitID,
               int varItemID,
               int varUOMID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();

            if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
                }
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
                }
                else
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
                }
            }

            if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
                }
            }


            return 0;
        }




        [WebMethod]
        public int MM_TItemRequest_Insert
            (
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                int varMRPID,
                int varMRPReferenceID,
                string varRequestTrackingno,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                out string varItemRequestTransactionNumber,
                out int varItemRequestID,
                out int varItemRequestReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_ItemAttribute_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemRequest.Insert(
Session, varOrganizationUnitID, varStatusID,
varNumberingsystemID, varTransactionnumber,
varTransactiondate, varReferenceNumber,
varEntryDate, varMRPID, varMRPReferenceID,
varRequestTrackingno, varShortCloseReasonUserDefineTypeID,
varRemark, varAutomaticNumberingSystem,
out varItemRequestTransactionNumber, out varItemRequestID, out varItemRequestReferenceID,
SQL_MyDataSet_Detail_Information,
SQL_MyDataSet_ItemAttribute_Information,
SQL_MyDataSet_LanguageSetting_Information,
varAuthorize);
        }

        [WebMethod]
        public int MM_TItemRequest_Update
            (
                int varItemRequestID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                int varMRPID,
                int varMRPReferenceID,
                string varRequestTrackingno,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_ItemAttribute_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemRequest.Update(Session, varItemRequestID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceNumber, varEntryDate, varMRPID, varMRPReferenceID, varRequestTrackingno, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ItemAttribute_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        }

        [WebMethod]
        public int MM_TItemRequest_Delete
            (int varItemRequestDetailID,
            int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemRequest.Delete(varItemRequestDetailID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TItemRequest_Search
            (
                int varOrganizationUnitID,
                int varItemRequestID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                int varMRPID,
                int varMRPReferenceID,
                string varRequestTrackingno,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemRequest.Search(Session, varOrganizationUnitID, varItemRequestID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceNumber, varEntryDate, varMRPID, varMRPReferenceID, varRequestTrackingno, varShortCloseReasonUserDefineTypeID, varRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_TItemRequest_Search_Detail_Information
            (
                int varItemRequestdetailID,
                int varReferenceID,
                int varItemRequestID,
                bool varProductStructerDetailWise,
                int varProductStructureID,
                decimal varQuantity
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemRequest();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TItemRequest.Search_Detail_Information(Session, varItemRequestdetailID, varReferenceID, varItemRequestID, varProductStructerDetailWise, varProductStructureID, varQuantity);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet MM_TItemRequest_Search_Scheduling_Information
            (
             int varModuleID,
             int varModuleReferenceID,
             bool varIncludeTCDDetail,
             int varGroupTCDID)
        {

            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemRequest();
            Sql_MyDataSet = Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TItemRequest.Search_Scheduling_Information(Session, varModuleID, varModuleReferenceID, varIncludeTCDDetail, varGroupTCDID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TItemRequest_QuickSearch
        (
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varItemRequestID,
            int varLoginReferenceID,
            byte varStatusID,
            string varTransactionnumber,
            short varRefDocSoftwaresubcomponentID,
            byte varSituationID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet
        )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemRequest.QuickSearch(Session,
                 varCompanyID, varOrganizationUnitID, varWarehouseID, varItemRequestID, varLoginReferenceID,
                 varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID,
                 varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public int MM_TItemRequest_Check_PP_MProductStructure_Items_Available
            (
                int varOrganizationUnitID,
                int varParentProductStructureID,
                int varProductStructureID,
                out bool varAllItemsAvailable,
                out string varItemCode,
                out string varItem
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemRequest();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemRequest.Check_PP_MProductStructure_Items_Available(Session, varOrganizationUnitID, varParentProductStructureID, varProductStructureID, out varAllItemsAvailable, out varItemCode, out varItem);
        }


        #endregion

        #region MM_TStockStatusConversion

        [WebMethod]
        public int MM_TStockStatusConversion_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varStatusID,
                int varCompanyID,
                int varWarehouseID,
                int varOrganizationUnitID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varStockStatusConversionTransactionNumber,
                out int varStockStatusConversionID,
                out int varStockStatusConversionReferenceID


            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockStatusConversion();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockStatusConversion.Insert(Session, (short)varSoftwareSubComponentID, varStatusID, varCompanyID, varWarehouseID, varOrganizationUnitID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRemark, varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varStockStatusConversionTransactionNumber, out varStockStatusConversionID, out varStockStatusConversionReferenceID);
        }

        [WebMethod]
        public int MM_TStockStatusConversion_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varStockStatusConversionID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                BL_Common.Common.Enum_SoftwareSubComponent varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockStatusConversion();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockStatusConversion.Update(Session, (short)varSoftwareSubComponentID, varStockStatusConversionID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, (short)varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        //[WebMethod]
        //public int MM_TStockStatusConversion_Delete
        //    (int varStockStatusConversionDetailID,
        //    int varReferenceID)
        //{
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockStatusConversion();
        //    return BL_MaterialManagement.MaterialManagement.ClsMM_TStockStatusConversion.Delete(varStockStatusConversionDetailID, varReferenceID);
        //}

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TStockStatusConversion_Search
            (short varSoftwareSubComponentID,
                int varStockStatusConversionID,
                byte varStatusID,
                int varCompanyID,
                int varWarehouseID,
                int varOrganizationUnitID,
                int varNumberingSystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockStatusConversion();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockStatusConversion.Search(Session, varSoftwareSubComponentID, varStockStatusConversionID, varStatusID, varCompanyID, varWarehouseID, varOrganizationUnitID, varNumberingSystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_TStockStatusConversion_Search_Detail_Information
            (
                short varSoftwareSubComponentID,
                int varStockStatusConversionDetailID,
                int varReferenceID,
                int varStockStatusConversionID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockStatusConversion();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TStockStatusConversion.Search_Detail_Information(Session, varSoftwareSubComponentID, varStockStatusConversionDetailID, varReferenceID, varStockStatusConversionID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TStockStatusConversion_QuickSearch
        (
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varStockStatusConversionID,
                string varTransactionnumber,
                byte varStatusID,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet Sql_MyDataSet)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStockStatusConversion();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TStockStatusConversion.QuickSearch(Session, varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varStockStatusConversionID, varTransactionnumber, varStatusID, varSituationID, out returnDataAdapter, out Sql_MyDataSet);
        }


        [WebMethod]
        public byte MM_TStockStatusConversion_SavingValidations
            (
               int varCompanyID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varRefDocID,
               DateTime varTransactionDate,
               DateTime varRefDocDate
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();

            if (Convert.ToInt32(varOrganizationUnitID) != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            //if (Convert.ToInt32(varWarehouseID) != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse;
            //    }
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_mwarehouse_company_mapped_And_Unlocked(varWarehouseID, varCompanyID) == false)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked;
            //    }

            //}

            if (Convert.ToInt32(varCompanyID) != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }

            if (varRefDocID != 0)
            {
                if (varRefDocDate.Date > varTransactionDate.Date)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty;
                }
            }

            return 0;
        }

        //[WebMethod]
        //public byte MM_TStockStatusConversion_SavingValidations_Detail
        //    (
        //       int varReferenceID,
        //       DateTime varTransactionDate,
        //       int varCompanyID,
        //       int varOrganizationUnitID,
        //       int varWarehouseID,
        //       int varItemID,
        //       int varUOMID,
        //       byte varFromStatusID,
        //       byte varToStatusID,
        //       int varStorageLocationID,
        //       int varStorageSectionID,
        //       int varStorageBinID,
        //       short varSoftwareSubComponentID,
        //       int varReasonID

        //    )
        //{
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_CompanyConfiguration();
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MStorageSection();
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MStorageBin();
        //    BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
        //    BL_Admin.Admin.Initialize_ClsAdmin_MCompany();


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
        //        if (varOrganizationUnitID != 0)
        //        {
        //            if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit;
        //            }
        //        }
        //        if (varWarehouseID != 0)
        //        {
        //            if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Six)) == true)
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse;
        //            }
        //        }

        //    }

        //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure;
        //    }
        //    if (varItemID != 0)
        //    {
        //        if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible;
        //        }
        //    }
        //    if (varFromStatusID == varToStatusID)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
        //    }
        //    if (varStorageLocationID != 0)
        //    {
        //        if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varStorageLocationID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location;
        //        }
        //    }

        //    if (varStorageSectionID != 0)
        //    {
        //        if (BL_MaterialManagement.MaterialManagement.ClsWM_MStorageSection.Check_WM_MStorageSection_Deactivate(varStorageSectionID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section;
        //        }
        //    }
        //    if (varStorageBinID != 0)
        //    {
        //        if (BL_MaterialManagement.MaterialManagement.ClsWM_MStorageBin.Check_WM_MStorageBin_Deactivate(varStorageBinID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Bin;
        //        }
        //    }
        //    if (varReasonID != 0)
        //    {
        //        if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(varSoftwareSubComponentID, varReasonID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
        //        }
        //    }


        //    return 0;
        //}



        #endregion

        #region MM_MSubcontractBOM

        [WebMethod]
        public int MM_MSubcontractBOM_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varReferenceID,
                byte varLoginLanguageID,
                byte varBOMTypeID,
                int varNumberingsystemID,
                string varCode,
                string varDescription,
                DateTime varBOMDate,
                int varItemID,
                int varUOMID,
                bool varIsDefaultBOM,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                decimal varQuantity,
                decimal varLeadTime,
                string varSpecialInstruction,
                string varRemark,
                short varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varTransactionnumberout
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSubcontractBOM();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSubcontractBOM.Insert((short)varSoftwareSubComponentID, varReferenceID,
            varLoginLanguageID, varBOMTypeID, varNumberingsystemID, varCode, varDescription, varBOMDate, varItemID, varUOMID,
            varIsDefaultBOM, varEffectiveFrom, varEffectiveTo, varQuantity, varLeadTime, varSpecialInstruction, varRemark,
            varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varTransactionnumberout);
        }

        [WebMethod]
        public int MM_MSubcontractBOM_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varSubContractBOMID,
                int varReferenceID,
                byte varBOMTypeID,
                string varCode,
                string varDescription,
                DateTime varBOMDate,
                int varItemID,
                int varUOMID,
                bool varIsDefaultBOM,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                decimal varQuantity,
                decimal varLeadTime,
                string varSpecialInstruction,
                string varRemark,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSubcontractBOM();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSubcontractBOM.Update((short)varSoftwareSubComponentID,
            varSubContractBOMID, varReferenceID, varBOMTypeID, varCode, varDescription, varBOMDate, varItemID, varUOMID,
            varIsDefaultBOM, varEffectiveFrom, varEffectiveTo, varQuantity, varLeadTime, varSpecialInstruction, varRemark,
            varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int MM_MSubcontractBOM_Delete
            (int varSubContractBOMID,
             int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSubcontractBOM();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSubcontractBOM.Delete(varSubContractBOMID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSubcontractBOM_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginUserID,
                int varSubContractBOMID,
                int varReferenceID,
                byte varBOMTypeID,
                int varNumberingsystemID,
                string varCode,
                string varDescription,
                DateTime varBOMDate,
                int varItemID,
                int varUOMID,
                decimal varLeadTime,
                string varSpecialInstruction,
                string varRemark,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSubcontractBOM();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MSubcontractBOM.Search((short)varSoftwareSubComponentID,
            varOrganizationLanguageID, varLoginLanguageid, varLoginUserID, varSubContractBOMID, varReferenceID, varBOMTypeID,
            varNumberingsystemID, varCode, varDescription, varBOMDate, varItemID, varUOMID, varLeadTime, varSpecialInstruction,
            varRemark, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_MSubcontractBOM_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varLoginUserID,
                int varSubContractBOMdetailID,
                int varReferenceID,
                int varSubContractBOMID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSubcontractBOM();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MSubcontractBOM.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID,
                                varLoginLanguageid, varLoginUserID, varSubContractBOMdetailID, varReferenceID, varSubContractBOMID);
            return Sql_MyDataSet;
        }

        #endregion

        #region MM_TSubContractOrder

        [WebMethod]
        public int MM_TSubContractOrder_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varReferenceID,
            byte varLanguageID,
            byte varSubcontractOrderTypeID,
            int varNumberingsystemID,
            string varTransactionnumber,
            byte varAmendmentno,
            DateTime varTransactiondate,
            string varReferanceEntryNo,
            DateTime varEntryDate,
            int varSupplierID,
            byte varCurrencyID,
            int varExchangeRate,
            int varPayTermID,
            short varRefDocSoftwareSubComponentID,
            int varRefDocID,
            int varRefDocReferanceID,
            string varContactPerson,
            int varGroupTCDID,
            string varRemark,
            short varCreatedbyID,
            short varModifyByID,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            out string varTransactionCode,
            out int varSubcontractOrderID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TSubContractOrder();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TSubContractOrder.Insert(Session, (short)varSoftwareSubComponentID,
                                varReferenceID, varLanguageID, varSubcontractOrderTypeID, varNumberingsystemID,
                                varTransactionnumber, varAmendmentno, varTransactiondate, varReferanceEntryNo,
                                varEntryDate, varSupplierID, varCurrencyID, varExchangeRate, varPayTermID,
                                varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferanceID,
                                varContactPerson, varGroupTCDID, varRemark, varCreatedbyID, varModifyByID,
                                varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information,
                                out varTransactionCode, out varSubcontractOrderID);

        }
        [WebMethod]
        public int MM_TSubContractOrder_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varSubcontractOrderID,
                int varReferenceID,
                byte varSubcontractOrderTypeID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferanceEntryNo,
                DateTime varEntryDate,
                int varSupplierID,
                byte varCurrencyID,
                int varExchangeRate,
                int varPayTermID,
                string varContactPerson,
                int varGroupTCDID,
                string varRemark,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TSubContractOrder();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TSubContractOrder.Update(Session, (short)varSoftwareSubComponentID, varSubcontractOrderID,
                varReferenceID, varSubcontractOrderTypeID, varTransactionnumber,
                varTransactiondate, varReferanceEntryNo, varEntryDate, varSupplierID,
                varCurrencyID, varExchangeRate, varPayTermID, varContactPerson, varGroupTCDID, varRemark, varModifyByID, varAutomaticNumberingSystem,
                SQL_MyDataSet_Detail_Information);

        }
        [WebMethod]
        public int MM_TSubContractOrder_Delete
            (int varSubcontractOrderID,
        int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TSubContractOrder();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TSubContractOrder.Delete(varSubcontractOrderID, varReferenceID);
        }

        [WebMethod]
        public DataSet MM_TSubContractOrder_Search
            (
             BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                 byte varOrganizationLanguageID,
                    byte varLoginLanguageid,
                    int varLoginUserID,
                    int varSubcontractOrderID,
                    int varReferenceID,
                    byte varSubcontractOrderTypeID,
                    int varNumberingsystemID,
                    string varTransactionnumber,
                    byte varAmendmentno,
                    DateTime varTransactiondate,
                    string varReferanceEntryNo,
                    DateTime varEntryDate,
                    int varSupplierID,
                    byte varCurrencyID,
                    int varExchangeRate,
                    int varPayTermID,
                    short varRefDocSoftwareSubComponentID,
                    int varRefDocID,
                    int varRefDocReferanceID,
                    string varContactPerson,
                    int varGroupTCDID,
                    string varRemark,
                    bool varAmendmentwise,
            out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TSubContractOrder();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TSubContractOrder.Search(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserID,
                    varSubcontractOrderID, varReferenceID, varSubcontractOrderTypeID,
                    varNumberingsystemID, varTransactionnumber, varAmendmentno, varTransactiondate,
                    varReferanceEntryNo, varEntryDate, varSupplierID, varCurrencyID, varExchangeRate,
                    varPayTermID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferanceID,
                    varContactPerson, varGroupTCDID, varRemark, varAmendmentwise, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet MM_TSubContractOrder_Search_Detail_Information
            (
             BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varLoginUserID,
                int varSubcontractOrderDetailID,
                int varReferenceID,
                int varSubcontractOrderID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TSubContractOrder();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TSubContractOrder.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserID, varSubcontractOrderDetailID, varReferenceID, varSubcontractOrderID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID);
            return Sql_MyDataSet;
        }


        #endregion

        #region MM_MItemGroup

        [WebMethod]
        public int MM_MItemGroup_Insert
            (
                string varCode,
                string varDescription,
                int varParentItemGroupID,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varItemGroupCode,
                out int varItemGroupID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemGroup.Insert(Session, varCode, varDescription, varParentItemGroupID, varIsPrimary, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varItemGroupCode, out varItemGroupID);
        }

        [WebMethod]
        public int MM_MItemGroup_Update
            (
                int varItemGroupID,
                string varCode,
                string varDescription,
                int varParentItemGroupID,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemGroup.Update(Session, varItemGroupID, varCode, varDescription, varParentItemGroupID, varIsPrimary, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_MItemGroup_Delete
            (int varItemGroupID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemGroup.Delete(varItemGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItemGroup_Search
            (
                string varCode,
                string varDescription,
                int varParentItemGroupID,
                bool varIsPrimary,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemGroup.Search(Session, varCode, varDescription, varParentItemGroupID, varIsPrimary, varShowAll, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItemGroup_QuickSearch
            (
                string varCodeDescription,
                int varItemGroupID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemGroup.QuickSearch(Session, varCodeDescription, varItemGroupID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_ItemGroup_IsMapped
            (
               int varItemGroupID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemGroup.Check_ItemGroup_IsMapped(varItemGroupID);
        }


        #endregion

        #region MM_MStorageLocation

        [WebMethod]
        public int MM_MStorageLocation_Insert
            (
                int varNumberingSystemID,
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                bool varDeactivate,
                bool varAutomaticNumberingSystem,
                out string varStorageLocationCode,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Insert(Session, varNumberingSystemID, varCode, varDescription, varOrganizationUnitID, varDeactivate, varAutomaticNumberingSystem, out varStorageLocationCode, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_MStorageLocation_Update
            (
                int varStorageLocationID,
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                bool varDeactivate,
                bool varAutomaticNumberingSystem,
                bool varIsActive,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Update(Session, varStorageLocationID, varCode, varDescription, varOrganizationUnitID, varDeactivate, varAutomaticNumberingSystem, varIsActive, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_MStorageLocation_Delete
            (int varStorageLocationID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Delete(varStorageLocationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MStoragelocation_Search
            (
                int varLoginCompanyID,
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                bool varDeactivate,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Search(Session, varLoginCompanyID, varCode, varDescription, varOrganizationUnitID, varDeactivate, varShowAll, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool MM_MStorageLocation_Check_MStorageLocation_IsMapped
            (int varStorageLocationID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MStorageLocation_IsMapped(varStorageLocationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MStoragelocation_QuickSearch
            (
                int varStorageLocationID,
                 string varCodeDescription,
                 int varOrganizationUnitID,
                 bool varDeactivate,
                 bool varShowAll,
                 byte varSituationID,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.MM_MStorageLocation_QuickSearch(Session, varStorageLocationID, varCodeDescription, varOrganizationUnitID, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_MM_MStorageLocation_Deactivate
            (
               int varStorageLocationID
            )
        {
            bool retValue;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            retValue = BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varStorageLocationID);
            return retValue;
        }

        #endregion

        #region MM_MPurchasingOrganization

        [WebMethod]
        public int MM_MPurchasingOrganization_Insert
            (
                byte varPurchaseOrganizationTypeID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                bool varAutomaticNumberingSystem,
                out string varPurchasingOrganizationCode,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingOrganization.Insert(Session, varPurchaseOrganizationTypeID, varCode, varDescription, varDeactivate, varAutomaticNumberingSystem, out varPurchasingOrganizationCode, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_MPurchasingOrganization_Update
            (
            int varPurchasingOrganizationID,
            byte varPurchaseOrganizationTypeID,
            string varCode,
            string varDescription,
            bool varDeactivate,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingOrganization.Update(Session, varPurchasingOrganizationID, varPurchaseOrganizationTypeID, varCode, varDescription, varDeactivate, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_MPurchasingOrganization_Delete
            (int varPurchasingOrganizationID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingOrganization.Delete(varPurchasingOrganizationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MPurchasingOrganization_Search
            (
                byte varPurchaseOrganizationTypeID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingOrganization.Search(Session, varPurchaseOrganizationTypeID, varCode, varDescription, varDeactivate, varShowAll, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public bool Check_PurchaseOrganization_Exist
            (
               int varPurchasingOrganizationID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingOrganization.Check_PurchaseOrganization_Exist(varPurchasingOrganizationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MPurchasingOrganization_Quicksearch
            (
                int varCompanyID,
                int varOrganizationUnitID,
                byte varPurchaseOrganizationTypeID,
                string varCodeDescription,
                bool varDeactivate,
                bool varShowAll,
                byte varExcludePurchaseOrganizationTypeID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingOrganization.MM_MPurchasingOrganization_Quicksearch(Session, varCompanyID, varOrganizationUnitID, varPurchaseOrganizationTypeID, varCodeDescription, varDeactivate, varShowAll, varExcludePurchaseOrganizationTypeID, varSituationID, out returnDataSet, out returnDataAdapter);
        }



        [WebMethod]
        public bool Check_MM_MPurchasingorganization_deactivate
            (
               int varPurchasingOrganizationID

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingOrganization.Check_MM_MPurchasingorganization_deactivate(varPurchasingOrganizationID);
        }

        #endregion

        #region MM_MPurchasingGroup

        [WebMethod]
        public int MM_MPurchasingGroup_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                out string varPurchasingGroupCode)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingGroup.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, out varPurchasingGroupCode);
        }

        [WebMethod]
        public int MM_MPurchasingGroup_Update
            (int varRoleID,
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingGroup.Update(Session, varRoleID, varCode, varDescription, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int MM_MPurchasingGroup_Delete
            (int varRoleID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingGroup.Delete(varRoleID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MPurchasingGroup_Search
            (
                string varCode,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingGroup.Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region MM_MUOM

        [WebMethod]
        public int MM_MUOM_Insert
            (
                string varCode,
                string varDescription,
                int varUniqueQuantityCode,
                bool varDecimalAllowed,
                bool varDeactivate,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varUOMCode
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Insert(Session, varCode, varDescription, varUniqueQuantityCode, varDecimalAllowed, varDeactivate, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varUOMCode);
        }

        [WebMethod]
        public int MM_MUOM_Update
            (
                int varUOMID,
                string varCode,
                string varDescription,
                int varUniqueQuantityCode,
                bool varDecimalAllowed,
                bool varDeactivate,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Update(Session, varUOMID, varCode, varDescription, varUniqueQuantityCode, varDecimalAllowed, varDeactivate, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_MUOM_Delete
            (int varUOMID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Delete(varUOMID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MUOM_Search
            (
                string varCode,
                string varDescription,
                bool varDeactivate,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.MM_MUOM_Search(Session, varCode, varDescription, varDeactivate, varShowAll, out returnDataSet, out returnDataAdapter);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MUOM_QuickSearch
            (
                string varCodeDescription,
                int varItemID,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.QuickSearch(Session, varCodeDescription, varItemID, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }
        [WebMethod]
        public bool Check_For_MM_MUOM
            (
               int varUOMID,
               int varItemID,
               byte varSituationID

            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, varSituationID);

        }

        [WebMethod]
        public decimal MM_MUOM_Get_BaseUOMUnits
            (
               int varItemID,
               int varUOMID,
               byte varSituationID

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Get_BaseUOMUnits(varItemID, varUOMID, varSituationID);

        }

        #endregion

        #region MM_TOpeningStock

        [WebMethod]
        public int MM_TOpeningStock_Insert
            (
                byte varStatusID,
                int varCompanyID,
                int varWarehouseID,
                int varOrganizationUnitID,
                int varNumberingsystemID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize,
                out string varTransactionNumber,
                out int varOpeningStockID,
                out int varOpeningStockReferenceID

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TOpeningStock();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TOpeningStock.Insert(Session, varStatusID, varCompanyID, varWarehouseID, varOrganizationUnitID, varNumberingsystemID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varEntryDate, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize, out varTransactionNumber, out varOpeningStockID, out varOpeningStockReferenceID);
        }

        [WebMethod]
        public int MM_TOpeningStock_Update
            (
                int varOpeningStockID,
                int varReferenceID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
                )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TOpeningStock();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TOpeningStock.Update(Session, varOpeningStockID, varReferenceID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varEntryDate, varRemark, varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public bool check_MM_topeningstock_Entry_Exists
            (
                int varReferenceID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                byte varStockTypeID,
                byte varStockSubTypeID,
                byte varStockStatusID,
                int varItemID,
                int varStorageLocationID,
                int varStorageSectionID,
                int varStorageBinID
            )
        {
            bool retValue;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TOpeningStock();
            retValue = BL_MaterialManagement.MaterialManagement.ClsMM_TOpeningStock.check_MM_topeningstock_Entry_Exists(varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varStockTypeID, varStockSubTypeID, varStockStatusID, varItemID, varStorageLocationID, varStorageSectionID, varStorageBinID);
            return retValue;
        }

        [WebMethod]
        public int MM_TOpeningStock_Delete
            (int varOpeningStockID, int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TOpeningStock();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TOpeningStock.Delete(varOpeningStockID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TOpeningStock_Search
            (short varSoftwareSubComponentID,
                int varOpeningStockID,
                byte varStatusID,
                int varCompanyID,
                int varWarehouseID,
                int varOrganizationUnitID,
                int varNumberingsystemID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
                )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TOpeningStock();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TOpeningStock.Search(Session, varSoftwareSubComponentID, varOpeningStockID, varStatusID, varCompanyID, varWarehouseID, varOrganizationUnitID, varNumberingsystemID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_TOpeningStock_Search_Detail_Information
            (short varSoftwareSubComponentID,
               int varOpeningStockDetailID,
               int varOpeningStockID,
               int varReferenceID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TOpeningStock();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TOpeningStock.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varOpeningStockDetailID, varOpeningStockID, varReferenceID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TOpeningStock_QuickSearch
        (
            short varSoftwareSubComponentID,
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varOpeningStockID,
            byte varStatusID,
            string varTransactionnumber,
            byte varSituationID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TOpeningStock();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TOpeningStock.QuickSearch(Session, varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varOpeningStockID, varStatusID, varTransactionnumber, Convert.ToByte(varSituationID), out returnDataAdapter, out returnDataSet);
        }
        [WebMethod]
        public byte MM_TOpeningStock_SavingValidations
            (
               int varCompanyID,
               int varOrganizationUnitID,
               int varWarehouseID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            // // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();

            if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
            }

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
                }
            }

            //if (varWarehouseID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
            //    }
            //}

            return 0;
        }

        //[WebMethod]
        //public byte MM_TOpeningStock_SavingValidations_Detail
        //    (
        //       int varLoginFinancialYearID,
        //       int varCompanyID,
        //       int varOrganizationUnitID,
        //       int varWarehouseID,
        //       short varRefDocSoftwaresubcomponentID,
        //       byte varItemNatureID,
        //       int varItemID,
        //       byte varCurrencyID,
        //       DateTime varTransactionDate,
        //       byte varAccountDefinationUsageTypeID,
        //       byte varCreditDebitID,
        //       byte varSituationID,
        //       int varUOMID,
        //       int varStorageLocationID,
        //       int varStorageSectionID,
        //       int varStorageBinID,
        //       byte varStockTypeID,
        //       byte varStockSubTypeID,
        //       byte varStockStatusID,
        //       int varReferenceID
        //    )
        //{
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MStorageSection();
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MStorageBin();
        //    BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TOpeningStock();

        //    if (BL_MaterialManagement.MaterialManagement.ClsMM_TOpeningStock.check_MM_topeningstock_Entry_Exists(varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varStockTypeID, varStockSubTypeID, varStockStatusID, varItemID, varStorageLocationID, varStorageSectionID, varStorageBinID) == true)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
        //    }

        //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
        //    }

        //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty;
        //    }

        //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
        //    }

        //    if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, varRefDocSoftwaresubcomponentID, varItemID, varReferenceID, varLoginFinancialYearID, varCompanyID, varWarehouseID, varOrganizationUnitID, varCurrencyID, varItemNatureID, varTransactionDate, varAccountDefinationUsageTypeID, varCreditDebitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
        //    }

        //    //if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(varRefDocSoftwaresubcomponentID, varItemID, varReferenceID, varCurrencyID, varItemNatureID, varTransactionDate, varAccountDefinationUsageTypeID, varCreditDebitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == false)
        //    //{
        //    //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
        //    //}
        //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
        //    }
        //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;

        //    }
        //    if (varStorageLocationID != 0)
        //    {
        //        if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varStorageLocationID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
        //        }
        //    }

        //    //if (varWarehouseID != 0)
        //    //{
        //    //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_mwarehouse_stockismanagedinsubdivison(varWarehouseID) == true)
        //    //    {
        //    //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
        //    //    }
        //    //}

        //    //if (varStorageSectionID != 0)
        //    //{
        //    //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MStorageSection.Check_WM_MStorageSection_Deactivate(varStorageSectionID) == true)
        //    //    {
        //    //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
        //    //    }

        //    //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MStorageSection.Check_WM_mstoragesection_stockismanagedinstoragebin(varStorageSectionID) == true)
        //    //    {
        //    //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen;
        //    //    }
        //    //}

        //    //if (varStorageBinID != 0)
        //    //{
        //    //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MStorageBin.Check_WM_MStorageBin_Deactivate(varStorageBinID) == true)
        //    //    {
        //    //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine;
        //    //    }
        //    //}

        //    return 0;
        //}


        #endregion

        #region MM_MAssignPurchasingOrganizationToCompany

        //Grid New Code
        [WebMethod]
        public DataSet MM_MAssignPurchasingOrganizationToCompany_Search_Detail_Information
        ()
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MAssignPurchasingOrganizationToCompany();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MAssignPurchasingOrganizationToCompany.Search_Detail_Information(Session);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int MM_MAssignPurchasingOrganizationToCompany_Save_Detail_Information
        (
        DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MAssignPurchasingOrganizationToCompany();
            returnVal = BL_MaterialManagement.MaterialManagement.ClsMM_MAssignPurchasingOrganizationToCompany.Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        #endregion

        #region MM_MAssignPurchasingOrganizationToOrganizationUnit

        //Grid New Code
        [WebMethod]
        public DataSet MM_MAssignPurchasingOrganizationToOrganizationUnit_Search_Detail_Information
        ()
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MAssignPurchasingOrganizationToOrganizationUnit();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MAssignPurchasingOrganizationToOrganizationUnit.Search_Detail_Information(Session);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int MM_MAssignPurchasingOrganizationToOrganizationUnit_Save_Detail_Information
        (
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MAssignPurchasingOrganizationToOrganizationUnit();
            returnVal = BL_MaterialManagement.MaterialManagement.ClsMM_MAssignPurchasingOrganizationToOrganizationUnit.Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        #endregion

        #region MM_MDefaultStorage

        [WebMethod]
        public int MM_MDefaultStorage_Save_Detail_Information
        (
            short varModuleSoftwareSubComponentID,
            int varModuleID,
            DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MDefaultStorage();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MDefaultStorage.Save_Detail_Information(Session, varModuleSoftwareSubComponentID, varModuleID, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public DataSet MM_MDefaultStorage_Search_Detail_Information
            (short varModuleSoftwareSubComponentID,
                int varModuleID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MDefaultStorage();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MDefaultStorage.Search_Detail_Information(Session, (short)varModuleSoftwareSubComponentID, varModuleID);
            return Sql_MyDataSet;
        }

        #endregion

        #region MM_MUOMGroup

        [WebMethod]
        public int MM_MUOMGroup_Insert
            (
                int varParentUOMGroupID,
                byte varStatusID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                byte varAmendmentNo,
                bool varIncludeItemIndependentUOMGroup,
                byte varUOMGroupTypeID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varUOMGroupCode,
                out int varUOMGroupID,
                bool varAmend,
                bool varAuthorize)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOMGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MUOMGroup.Insert(Session, varParentUOMGroupID, varStatusID, varCode, varDescription, varDeactivate, varAmendmentNo, varIncludeItemIndependentUOMGroup, varUOMGroupTypeID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varUOMGroupCode, out varUOMGroupID, varAmend, varAuthorize);
        }

        [WebMethod]
        public int MM_MUOMGroup_Update
            (
                int varUOMGroupID,
                int varParentUOMGroupID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                bool varIncludeItemIndependentUOMGroup,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOMGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MUOMGroup.Update(Session, varUOMGroupID, varParentUOMGroupID, varCode, varDescription, varDeactivate, varIncludeItemIndependentUOMGroup, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        }

        [WebMethod]
        public bool MM_MUOMGroup_check_item_independent_uom_conversion_exist()
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOMGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MUOMGroup.check_item_independent_uom_conversion_exist();
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MUOMGroup_Search
            (
                byte varStatusID,
                int varParentUOMGroupID,
                string varCode,
                string varDescription,
                byte varAmendNo,
                byte varUOMGroupTypeID,
                bool varAmendWise,
                bool varDeactivate,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOMGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MUOMGroup.Search(Session, varStatusID, varParentUOMGroupID, varCode, varDescription, varAmendNo, varUOMGroupTypeID, varAmendWise, varDeactivate, varShowAll, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        //Admin_Muser_companyorganizationunit_search
        public DataSet MM_MUOMGroup_Search_Detail_Information
            (
                int varUOMGroupDetailID,
                int varUOMGroupID)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOMGroup();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MUOMGroup.Search_Detail_Information(Session, varUOMGroupDetailID, varUOMGroupID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int MM_MUOMGroup_Delete
            (int varUOMGroupID,
            int varParentUOMGroupID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOMGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MUOMGroup.Delete(varUOMGroupID, varParentUOMGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MUOMGroup_QuickSearch
        (
            int varParentUOMGroupID,
            int varUOMGroupID,
            string varCodeDescription,
            byte varUOMGroupTypeID,
            bool varDeactivate,
            bool varShowAll,
            byte varSituationID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet Sql_MyDataSet)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOMGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MUOMGroup.QuickSearch(Session, varParentUOMGroupID, varUOMGroupID, varCodeDescription, varUOMGroupTypeID, varDeactivate, varShowAll, varSituationID, out returnDataAdapter, out Sql_MyDataSet);
        }

        #endregion

        #region MM_MItemCategory

        [WebMethod]
        public int MM_MItemCategory_Insert
            (
                string varCode,
                string varDescription,
                int varParentItemCategoryID,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
                out string varItemCategoryCode,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemCategory.Insert(Session, varCode, varDescription, varParentItemCategoryID, varIsPrimary, varAutomaticNumberingSystem, out varItemCategoryCode, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_MItemCategory_Update
            (
                int varItemCategoryID,
                string varCode,
                string varDescription,
                int varParentItemCategoryID,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemCategory.Update(Session, varItemCategoryID, varCode, varDescription, varParentItemCategoryID, varIsPrimary, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_MItemCategory_Delete
            (int varItemCategoryID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemCategory.Delete(varItemCategoryID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItemCategory_Search
            (
                string varCode,
                string varDescription,
                int varParentItemCategoryID,
                bool varIsPrimary,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemCategory.Search(Session, varCode, varDescription, varParentItemCategoryID, varIsPrimary, varShowAll, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItemCategory_QuickSearch
            (
                string varCodeDescription,
                 int varItemCategoryID,
                 byte varSituationID,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemCategory.QuickSearch(Session, varCodeDescription, varItemCategoryID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_ItemCategory_IsMapped
            (
               int varItemCategoryID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemCategory.Check_ItemCategory_IsMapped(varItemCategoryID);
        }

        [WebMethod]
        public bool Check_MM_mitemcategory_IsLastNode
            (
               int varItemCategoryID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemCategory.Check_For_MM_mitemcategory_IsLastNode(varItemCategoryID);
        }



        #endregion

        #region MM_MItemType

        [WebMethod]
        public int MM_MItemType_Insert
            (
                string varCode,
                string varDescription,
                bool varPreExists,
                int varReferenceItemTypeID,
                bool varBusinessItem,
                bool varScheduleLineAllowed,
                bool varIsReturns,
                bool varWithQuantityStructure,
                bool varWeightVolumeRelevant,
                bool varAutomaticBatchDetermination,
                bool varCreatePurchaseOrderAutomatically,
                bool varQuantityUpdating,
                bool varValueUpdating,
                int varAuthorizationGroupID,
                int varItemCategoryID,
                int varClassManagementID,
                bool varAllowNegativeStock,
                bool varAutomaticNumberingSystem,
                //  DataSet SQL_MyDataSet_Detail_Information,
                out string varItemCategoryCode,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemType();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemType.Insert(Session, varCode,
                                                                                     varDescription,
                                                                                     varPreExists,
                                                                                     varReferenceItemTypeID,
                                                                                     varBusinessItem,
                                                                                     varScheduleLineAllowed,
                                                                                     varIsReturns,
                                                                                     varWithQuantityStructure,
                                                                                     varWeightVolumeRelevant,
                                                                                     varAutomaticBatchDetermination,
                                                                                     varCreatePurchaseOrderAutomatically,
                                                                                     varQuantityUpdating,
                                                                                     varValueUpdating,
                                                                                     varAuthorizationGroupID,
                                                                                     varItemCategoryID,
                                                                                     varClassManagementID,
                                                                                     varAllowNegativeStock,
                                                                                     varAutomaticNumberingSystem, out varItemCategoryCode, SQL_MyDataSet_LanguageSetting_Information);

        }

        [WebMethod]
        public int MM_MItemType_Update
            (
                int varItemTypeID,
                string varCode,
                string varDescription,
                int varReferenceItemTypeID,
                bool varBusinessItem,
                bool varScheduleLineAllowed,
                bool varIsReturns,
                bool varWithQuantityStructure,
                bool varWeightVolumeRelevant,
                bool varAutomaticBatchDetermination,
                bool varCreatePurchaseOrderAutomatically,
                bool varQuantityUpdating,
                bool varValueUpdating,
                int varAuthorizationGroupID,
               int varItemCategoryID,
               int varClassManagementID,
                bool varAllowNegativeStock,
                bool varAutomaticNumberingSystem,
               // DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemType();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemType.Update(Session, varItemTypeID, varCode,
                                                                                     varDescription,
                                                                                     varReferenceItemTypeID,
                                                                                     varBusinessItem,
                                                                                     varScheduleLineAllowed,
                                                                                     varIsReturns,
                                                                                     varWithQuantityStructure,
                                                                                     varWeightVolumeRelevant,
                                                                                     varAutomaticBatchDetermination,
                                                                                     varCreatePurchaseOrderAutomatically,
                                                                                     varQuantityUpdating,
                                                                                     varValueUpdating,
                                                                                     varAuthorizationGroupID,
                                                                                     varItemCategoryID,
                                                                                     varClassManagementID, varAllowNegativeStock, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_MItemType_Delete
            (int varItemTypeID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemType();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemType.Delete(varItemTypeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItemType_Quicksearch
        (
            int varItemTypeID,
            string varCodeDescription,
            bool varPreExists,
            bool varShowAll,
            byte varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemType();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemType.ItemType_Quicksearch(Session, varItemTypeID, varCodeDescription, varPreExists,
                                          varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItemType_Search
        (
            int varItemTypeID,
            string varCode,
            string varDescription,
            int varReferenceItemTypeID,
            int varAuthorizationGroupID,
            int varItemCategoryID,
            int varClassManagementID,
            bool varPreExists,
            bool varShowAll,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemType();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemType.Search(Session, varItemTypeID, varCode, varDescription, varReferenceItemTypeID, varAuthorizationGroupID, varItemCategoryID, varClassManagementID, varPreExists, varShowAll, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public bool MM_MItemType_Check_ItemType_Mapping
            (
               int varItemTypeID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemType();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemType.Check_ItemType_Mapping(varItemTypeID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItemType_Note_search
        (int varItemTypeID,
         out DataSet returnDataSet)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemType();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemType.ItemTypeNote_search(Session, varItemTypeID, out returnDataSet);

        }


        //Grid New Code
        //[WebMethod]
        //public DataSet MM_MItemType_Search_Detail_Information
        //    (
        //        byte varLoginLanguageID,
        //        int varItemTypeID
        //    )
        //{
        //    DataSet Sql_MyDataSet;
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemType();
        // //   Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItemType.Search_Detail_Information(varLoginLanguageID, varItemTypeID);
        //    return Sql_MyDataSet;
        //}
        //Grid New Code

        #endregion

        [WebMethod]
        public DataSet Process_Details_SearchDetail
            (
            int varItemID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProcessMapping();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TProcessMapping.Search(varItemID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public DataSet Department_Details_SearchDetail
            (
            int varItemID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProcessMapping();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TProcessMapping.Search_Department(varItemID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int Process_Details_Save
            (
                int varItemID,
                int varUserID,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProcessMapping();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TProcessMapping.Process_Details_Insert(varItemID, varUserID, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int Process_Details_Delete
            (
                int varitemID
            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProcessMapping();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TProcessMapping.Delete(varitemID);

        }

        [WebMethod]
        public int Department_Details_Delete
            (
                int varitemID
            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProcessMapping();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TProcessMapping.Delete_Department(varitemID);

        }

        [WebMethod]
        public byte MM_TDepartmentMapping_SavingValidations
            (
               int varItemID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProcessMapping();
            if (varItemID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_TProcessMapping.Check_Allready_Inserted_value(varItemID) == true)
                {
                    return 1;
                }
            }
            return 0;
        }


        [WebMethod]
        public byte MM_TProcessMapping_SavingValidations
            (
               int varItemID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProcessMapping();
            if (varItemID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_TProcessMapping.Check_Allready_Inserted_value_Process(varItemID) == true)
                {
                    return 1;
                }
            }
            return 0;
        }
        #region MM_MItemType_NumberingSystem


        [WebMethod]
        public int ItemType_NumberingSystem_Insert
            (
                DataSet SQL_MyDataSet_Detail_Information
           )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemType_NumberingSystem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemType_NumberingSystem.SaveDetailInformation(Session, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet ItemType_NumberingSystem_Search
             (
                 int varItemTypeID,
                 int varNumberingSystemID,
                 int varReferenceItemTypeID,
                 bool varPreexists
             )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemType_NumberingSystem();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItemType_NumberingSystem.Search_Detail_Information(Session, varItemTypeID, varNumberingSystemID, varReferenceItemTypeID, varPreexists);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int ItemType_NumberingSystem_Delete
            (DataSet SQL_MyDataSet_Detail_Information)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemType_NumberingSystem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemType_NumberingSystem.DeleteDetailInformation(SQL_MyDataSet_Detail_Information);

        }

        #endregion

        #region MM_TLotCombineSplit

        [WebMethod]
        public int MM_TLotCombineSplit_Insert
            (
                //BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varReferenceID,
                byte varLoginLanguageID,
                short varTransactionTypeID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWareHouseID,
                int varStorageLocationID,
                int varStorageSectionID,
                int varStorageBinID,
                int varItemID,
                int varItemNumberingSystemID,
                int varUOMID,
                short varBatchLevelID,
                int varLotNumberID,
                int varLotNumberReferenceID,
                string varLotNumber,
                decimal varLotQuantity,
                byte varStockStatusID,
                string varRemark,
                short varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varTransactionCode
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TLotCombineSplit();
            //(short)varSoftwareSubComponentID,
            return BL_MaterialManagement.MaterialManagement.ClsMM_TLotCombineSplit.Insert(Session,
                varReferenceID, varLoginLanguageID, varTransactionTypeID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate,
                varReferenceEntryNumber, varEntryDate, varCompanyID, varOrganizationUnitID, varWareHouseID, varStorageLocationID, varStorageSectionID, varStorageBinID, varItemID, varItemNumberingSystemID, varUOMID, varBatchLevelID, varLotNumberID, varLotNumberReferenceID, varLotNumber, varLotQuantity, varStockStatusID, varRemark,
                varCreatedbyID,
                varModifyByID, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varTransactionCode);
        }

        [WebMethod]
        public int MM_TLotCombineSplit_Update
            (
                //BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varLotCombineSplitID,
                int varReferenceID,
                byte varLoginLanguageID,
                short varTransactionTypeID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWareHouseID,
                int varStorageLocationID,
                int varStorageSectionID,
                int varStorageBinID,
                int varItemID,
                int varItemNumberingSystemID,
                int varUOMID,
                short varBatchLevelID,
                int varLotNumberID,
                int varLotNumberReferenceID,
                string varLotNumber,
                decimal varLotQuantity,
                byte varStockStatusID,
                string varRemark,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TLotCombineSplit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TLotCombineSplit.Update(Session, varLotCombineSplitID,
                varReferenceID, varLoginLanguageID, varTransactionTypeID, varTransactionnumber, varTransactiondate,
                varReferenceEntryNumber, varEntryDate, varCompanyID, varOrganizationUnitID, varWareHouseID, varStorageLocationID, varStorageSectionID, varStorageBinID, varItemID, varItemNumberingSystemID, varUOMID, varBatchLevelID, varLotNumberID, varLotNumberReferenceID, varLotNumber, varLotQuantity, varStockStatusID, varRemark,
                varModifyByID, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);

        }

        [WebMethod]
        public int MM_TLotCombineSplit_Delete
            (int varLotCombineSplitID, int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TLotCombineSplit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TLotCombineSplit.Delete(varLotCombineSplitID, varReferenceID);
        }

        [WebMethod]
        public DataSet MM_TLotCombineSplit_Search
            (
                // BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varStatusID,
                int varLoginUserID,
                int varReferenceID,
                short varTransactionTypeID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWareHouseID,
                int varStorageLocationID,
                int varStorageSectionID,
                int varStorageBinID,
                int varItemID,
                int varUOMID,
                int varLotNumberID,
                int varLotNumberReferenceID,
                string varLotNumber,
                byte varStockStatusID,
                string varRemark,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TLotCombineSplit();
            //(short)varSoftwareSubComponentID, 
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TLotCombineSplit.Search(Session,
                varOrganizationLanguageID, varLoginLanguageid, varStatusID, varLoginUserID,
                varReferenceID, varTransactionTypeID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varCompanyID, varOrganizationUnitID, varWareHouseID, varStorageLocationID, varStorageSectionID, varStorageBinID, varItemID, varUOMID, varLotNumberID, varLotNumberReferenceID, varLotNumber, varStockStatusID, varRemark, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet MM_TLotCombineSplit_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginUserID,
                int varLotCombineSplitDetailID,
                int varLotCombineSplitID,
                int varReferenceID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TLotCombineSplit();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TLotCombineSplit.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserID, varLotCombineSplitDetailID, varLotCombineSplitID, varReferenceID);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet MM_TLotCombineSplit_Search_LotNumber_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
           int varReferenceID,
           byte varStatusID,
           string varLotNumber,
           int varExcludeLotNumberID,
           int varExcludeLotNumberReferenceID,
           string varExcludeLotNumber
)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TLotCombineSplit();
            Sql_MyDataSet = Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TLotCombineSplit.Search_LotNumber_Information(Session, (short)varSoftwareSubComponentID, varReferenceID, varStatusID, varLotNumber, varExcludeLotNumberID, varExcludeLotNumberReferenceID, varExcludeLotNumber);
            return Sql_MyDataSet;
        }

        #endregion

        #region MM_TItem_Locking

        [WebMethod]
        public DataSet MM_TItem_Locking_Search_Detail_Information
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varItemTypeID,
                int varItemGroupID,
                int varItemCategoryID,
                byte varLockStatusID,
                int varItemID,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItem_Locking();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TItem_Locking.Search_Detail_Information(Session,
                varCompanyID, varOrganizationUnitID, varWarehouseID, varItemTypeID, varItemGroupID,
                varItemCategoryID, varLockStatusID, varItemID, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int MM_TItem_Locking_Update
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
            DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItem_Locking();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItem_Locking.Save_Detail_Information(Session, varCompanyID, varOrganizationUnitID, varWarehouseID,
            SQL_MyDataSet_Detail_Information);
        }

        #endregion

        #region MM_TSchedulingAgreement

        [WebMethod]
        public int MM_TSchedulingAgreement_Insert
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varPurchasingOrganizationID,
                int varNumberingsystemID,
                byte varStatusID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varAmendmentNo,
                int varSupplierID,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varParentPayTermID,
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
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_ItemWiseTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAmend,
                bool varAuthorize,
                out string varSchedulingAgreementTransactionNumber,
                out int varSchedulingAgreementID,
                out int varSchedulingAgreementReferenceID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TSchedulingAgreement();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TSchedulingAgreement.Insert(Session, varCompanyID, varOrganizationUnitID,
              varPurchasingOrganizationID, varNumberingsystemID, varStatusID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber,
              varEntryDate, varAmendmentNo, varSupplierID, varCurrencyID, varExchangeRate, varParentPayTermID, varGroupTCDID, varAmount,
              varTCDAmount, varItemTCDAmount, varTCDDiscountAmount, varItemTCDDiscountAmount, varAdjustmentAmount, varSuspenseAmount, varRemark,
              varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information,
              SQL_MyDataSet_ItemWiseTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, varAmend, varAuthorize,
              out varSchedulingAgreementTransactionNumber, out varSchedulingAgreementID, out varSchedulingAgreementReferenceID);
        }

        [WebMethod]
        public int MM_TSchedulingAgreement_Update
            (
                    int varSchedulingAgreementID,
                    int varReferenceID,
                    int varPurchasingOrganizationID,
                    string varTransactionnumber,
                    DateTime varTransactiondate,
                    string varReferenceEntryNumber,
                    DateTime varEntryDate,
                    byte varAmendmentNo,
                    int varSupplierID,
                    byte varCurrencyID,
                    decimal varExchangeRate,
                    int varParentPayTermID,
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
                    DataSet SQL_MyDataSet_Detail_Information,
                    DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                    DataSet SQL_MyDataSet_ItemWiseTCDDetail_Information,
                    DataSet SQL_MyDataSet_LanguageSetting_Information,
                    bool varAuthorize
               )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TSchedulingAgreement();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TSchedulingAgreement.Update(Session, varSchedulingAgreementID, varReferenceID,
              varPurchasingOrganizationID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varAmendmentNo,
              varSupplierID, varCurrencyID, varExchangeRate, varParentPayTermID, varGroupTCDID, varAmount, varTCDAmount, varItemTCDAmount,
              varTCDDiscountAmount, varItemTCDDiscountAmount, varAdjustmentAmount, varSuspenseAmount, varRemark, varAutomaticNumberingSystem,
              SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_ItemWiseTCDDetail_Information,
              SQL_MyDataSet_LanguageSetting_Information, varAuthorize);

        }

        [WebMethod]
        public int MM_TSchedulingAgreement_Delete
            (int varSchedulingAgreementID, int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TSchedulingAgreement();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TSchedulingAgreement.Delete(varSchedulingAgreementID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TSchedulingAgreement_Search
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varSchedulingAgreementID,
                int varPurchasingOrganizationID,
                int varNumberingsystemID,
                byte varStatusID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varAmendmentNo,
                int varSupplierID,
                byte varCurrencyID,
                int varParentPayTermID,
                int varGroupTCDID,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                bool varAmendmentWise,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TSchedulingAgreement();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TSchedulingAgreement.Search(Session, varCompanyID, varOrganizationUnitID, varSchedulingAgreementID, varPurchasingOrganizationID, varNumberingsystemID, varStatusID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varAmendmentNo, varSupplierID, varCurrencyID, varParentPayTermID, varGroupTCDID, varShortCloseReasonUserDefineTypeID, varRemark, varAmendmentWise, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_TSchedulingAgreement_Search_Detail_Information
            (
                int varSchedulingAgreementDetailID,
                int varSchedulingAgreementID,
                int varReferenceID)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TSchedulingAgreement();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TSchedulingAgreement.Search_Detail_Information(Session, varSchedulingAgreementDetailID, varSchedulingAgreementID, varReferenceID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SchedulingAgreement_QuickSearch
        (
                int varCompanyID,
                int varOrganizationUnitID,
                int varPurchasingOrganizationID,
                int varSchedulingAgreementID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                int varSupplierID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TSchedulingAgreement();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TSchedulingAgreement.QuickSearch(Session,
                 varCompanyID, varOrganizationUnitID, varPurchasingOrganizationID, varSchedulingAgreementID,
                 varReferenceID, varStatusID, varTransactionnumber, varSupplierID, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public byte MM_TSchedulingAgreement_SavingValidations
            (
               int varPurchasingOrganizationID,
               int varCompanyID,
               int varOrganizationUnitID,
               int varSupplierID,
               int varGroupTCDID,
               int varPayTermID,
               DateTime varSchedulingAgreementDate,
               byte varCurrencyID,
               decimal varExchangeRate
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPayTerm();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MExchangeRate();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();

            if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
            }
            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
            }
            if (BL_MaterialManagement.MaterialManagement.ClsMM_MPurchasingOrganization.Check_MM_MPurchasingorganization_deactivate(varPurchasingOrganizationID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Purchasing_Organization;
            }


            if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD;
            }
            if (BL_Finance.Finance.ClsFI_ACC_MPayTerm.Check_Acc_mpayterm_Deactivated(0, varPayTermID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_PayTerm;
            }

            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            varError_Number = BL_Finance.Finance.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varSchedulingAgreementDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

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
        public byte MM_TSchedulingAgreement_SavingValidations_Detail
            (
               int varCompanyID,
               DateTime varTransactionDate,
               int varItemID,
               int varUOMID,
               int varPriceList,
               int varGroupTCDID,
               int varOrganizationUnitID,
               int varWarehouseID,
               DateTime varSchedulingAgreementDate,
               byte varCurrencyID,
               decimal varSchedulingUnits,
               decimal varRate
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MPriceList();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();

            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine;
            }

            if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight;
            }

            if (BL_ProductionPlanning.ProductionPlanning.ClsPP_MPriceList.Check_SD_mpricelist_parent_Deactivated(0, varPriceList) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
            }

            if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
            }

            return 0;
        }

        [WebMethod]
        public byte MM_TSchedulingAgreement_SavingValidations_Detail_Delete
            (
                int varSchedulingAgreementID,
                int varReferenceID,
                string varTransactionNumber,
                int varSchedulingAgreementDetailID,
                int varItemID,
                int varUOMID,
                decimal varUnits,
                byte varSituationID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TSchedulingAgreement();

            if (BL_MaterialManagement.MaterialManagement.ClsMM_TSchedulingAgreement.Check_For_MM_TSchedulingAgreement(varSchedulingAgreementID, varReferenceID, varTransactionNumber, varSchedulingAgreementDetailID, varItemID, varUOMID, varUnits, varSituationID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
            }

            return 0;
        }

        #endregion

        #region MM_TPackslip

        [WebMethod]
        public int MM_TPackslip_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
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
                int varCustomerID,
                int varCustomerBranchID,
                string varCarrierDetail,
                string varPackingDetail,
                short varRefDocSoftwaresubcomponentID,
                string varParticulars,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize,
                bool varAmmend,
                out string varPackSlipTransactionNumber,
                out int varPackSlipID,
                out int varPackSlipReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPackslip();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPackslip.Insert(Session, (short)varSoftwareSubComponentID, varStatusID, varCompanyID, varOrganizationUnitID, varWarehouseID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varCustomerID, varCustomerBranchID, varCarrierDetail, varPackingDetail, varRefDocSoftwaresubcomponentID, varParticulars, varReversalRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize, varAmmend, out varPackSlipTransactionNumber, out varPackSlipID, out varPackSlipReferenceID);
        }

        [WebMethod]
        public int MM_TPackslip_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varPackSlipID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCustomerID,
                int varCustomerBranchID,
                string varCarrierDetail,
                string varPackingDetail,
                short varRefDocSoftwaresubcomponentID,
                string varParticulars,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPackslip();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPackslip.Update(Session, (short)varSoftwareSubComponentID, varPackSlipID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varCustomerID, varCustomerBranchID, varCarrierDetail, varPackingDetail, varRefDocSoftwaresubcomponentID, varParticulars, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        }

        [WebMethod]
        public int MM_TPackslip_Delete
            (int varPackSlipID,
                int varReferenceID,
                int varSoftwareSubComponentID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPackslip();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPackslip.Delete(varPackSlipID, varReferenceID, varSoftwareSubComponentID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TPackslip_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varPackSlipID,
                short varPackSlipSoftwareSubComponentID,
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
                int varCustomerID,
                int varCustomerBranchID,
                string varCarrierDetail,
                string varPackingDetail,
                short varRefDocSoftwaresubcomponentID,
                string varParticulars,
                string varReversalRemark,
                DateTime varReversedDate,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPackslip();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPackslip.Search(Session, (short)varSoftwareSubcomponentID, varPackSlipID, varPackSlipSoftwareSubComponentID, varStatusID, varCompanyID, varOrganizationUnitID, varWarehouseID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varCustomerID, varCustomerBranchID, varCarrierDetail, varPackingDetail, varRefDocSoftwaresubcomponentID, varParticulars, varReversalRemark, varReversedDate, out returnDataSet, out returnDataAdapter);

        }
        [WebMethod]
        public DataSet MM_TPackslip_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varOrganizationUnitID,
                int varPackSlipDetailID,
                int varPackSlipID,
                int varReferenceID,
                bool varGetDetail,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocReferenceID,
                string varFromRefDocNo,
                string varToRefDocNo)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPackslip();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TPackslip.Search_Detail_Information(Session, (short)varSoftwareSubcomponentID, varOrganizationUnitID, varPackSlipDetailID, varPackSlipID, varReferenceID, varGetDetail, varRefDocSoftwaresubcomponentID, varRefDocReferenceID, varFromRefDocNo, varToRefDocNo);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TPackSlip_QuickSearch
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varPackSlipID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet Sql_MyDataSet)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TPackslip();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TPackslip.QuickSearch(Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varPackSlipID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out Sql_MyDataSet);
        }


        #endregion

        #region MM_TItemLossInTransit

        [WebMethod]
        public int MM_TItemLossInTransit_Insert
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
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemLossInTransit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemLossInTransit.Insert(Session, varStatusID, varCompanyID, varOrganizationUnitID, varWarehouseID, varItemLossInTransitSSCID, varNumberingsystemID, varTransactionnumber,
                varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varAdjustmentTypeID, varCustomerDebitCreditNoteDate, varCustomerDebitCreditNoteAmount,
                varCustomerDebitCreditNoteNumberingsystemID, varRemark, varReversalRemark, varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varitemLossInTransitTransactionNumber);
        }

        [WebMethod]
        public int MM_TItemLossInTransit_Update
            (
                int varItemLossInTransitID,
                int varReferenceID,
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
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemLossInTransit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemLossInTransit.Update(Session, varItemLossInTransitID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber,
                varEntryDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varAdjustmentTypeID, varCustomerDebitCreditNoteDate, varCustomerDebitCreditNoteAmount, varCustomerDebitCreditNoteNumberingsystemID, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int MM_TItemLossInTransit_Delete
            (int varMaterialLossInTransitID,
             int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemLossInTransit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemLossInTransit.Delete(varMaterialLossInTransitID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TItemLossInTransit_Search
            (
                short varSoftwareSubComponentID,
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

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemLossInTransit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemLossInTransit.Search(Session, varSoftwareSubComponentID, varItemLossInTransitSSCID, varItemLossInTransitID,
                  varStatusID, varCompanyID, varOrganizationUnitID, varWarehouseID, varNumberingsystemID, varTransactionnumber, varTransactiondate,
                  varReferenceEntryNumber, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varAdjustmentTypeID, varCustomerDebitCreditNoteDate, varCustomerDebitCreditNoteNumberingsystemID,
                  varRemark, varReversalRemark, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet MM_TItemLossInTransit_Search_Detail_Information
            (
                short varSoftwareSubComponentID,
                int varitemLossInTransitDetailID,
                int varitemLossInTransitID,
                int varReferenceID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varSituationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemLossInTransit();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TItemLossInTransit.Search_Detail_Information(Session, varSoftwareSubComponentID, varitemLossInTransitDetailID, varitemLossInTransitID, varReferenceID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varSituationID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TItemLossInTransit_QuickSearch
            (
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                short varItemLossInTransitSSCID,
                int varItemLossInTransitID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemLossInTransit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemLossInTransit.QuickSearch(Session, varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID,
                 varWarehouseID, varItemLossInTransitSSCID, varItemLossInTransitID, varReferenceID, varStatusID, varTransactionnumber, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public byte MM_TItemLossInTransit_SavingValidations
            (
               int varItemLossIntransitID,
               int varReferenceID,
               int varLoginFinancialYearID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varCompanyID,
               byte varCurrencyID,
               int varRefDocID,
               int varRefDocReferenceID,
               DateTime varRefDocDate,
               DateTime varTransactionDate,
               byte varStatusID,
               int varPageOrganizationUnitID

            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            // BL_MaterialManagement.MaterialManagement.Initialize_ClsWM_MWarehouse();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemLossInTransit();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            //if (varWarehouseID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse;
            //    }
            //    if (BL_MaterialManagement.MaterialManagement.ClsWM_MWarehouse.Check_WM_mwarehouse_company_mapped_And_Unlocked(varWarehouseID, varCompanyID) == false)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked;
            //    }

            //}
            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_TItemLossInTransit.Check_For_Valid_ItemLossInTransit(0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, varRefDocID, varRefDocReferenceID, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
            }

            if (varRefDocDate.Date > varTransactionDate.Date)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
            }

            if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination, Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Stock_Transfer_Stock_In_Transit), varReferenceID, varLoginFinancialYearID, varCompanyID, varWarehouseID, varOrganizationUnitID, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One),
               varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
            }

            if (varStatusID == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_TItemLossInTransit.Check_For_Valid_ItemLossInTransit(varItemLossIntransitID, varReferenceID, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, 0, 0, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
                }
            }
            return 0;
        }

        [WebMethod]
        public byte MM_TItemLossInTransit_SavingValidations_Grid
            (
               int varLoginFinancialYearID,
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


            if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, varRefDocSoftwaresubcomponentID, varItemID, varReferenceID, varLoginFinancialYearID, varCompanyID, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, varAccountDefinationUsageTypeID, varCreditDebitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
            }


            return 0;
        }

        #endregion

        #region MM_MItem_InquireStock

        [WebMethod]
        public DataSet MM_MItem_InquireStock_Search
            (
               int varItemID,
               int varCompanyID,
               int varWarehouseID,
               int varOrganizationUnitID,
               byte varStockType,
               byte varStockSubType,
               byte varStockStatus,
               out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_InquireStock();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_InquireStock.ItemStock_Search(Session, varItemID, varCompanyID, varWarehouseID, varOrganizationUnitID, varStockType, varStockSubType, varStockStatus, out returnDataAdapter);
            return Sql_MyDataSet;



        }

        [WebMethod]
        public DataSet MM_MItem_InquireStock_SearchDetail
            (
               int varItemID,
               int varCompanyID,
               int varWarehouseID,
               int varStorageSectionID,
               int varStorageLocationID,
               int varStorageBinID,
               int varOrganizationUnitID,
               byte varStockType,
               byte varStockSubType,
               byte varStockStatus,
               out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem_InquireStock();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MItem_InquireStock.ItemStock_SearchDetail(Session, varItemID, varCompanyID, varWarehouseID, varStorageSectionID, varStorageLocationID, varStorageBinID, varOrganizationUnitID, varStockType, varStockSubType, varStockStatus, out returnDataAdapter);
            return Sql_MyDataSet;



        }

        #endregion


        #region MM_MPurchaseCategory

        [WebMethod]
        public int MM_MPurchaseCategory_Insert
            (
                string varCode,
                string varDescription,
                int varAuthorizationGroupID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varRequiredPO,
                int varGeneralLedgerAccountID,
                out string varPurchaseTypeCode,
                DataSet SQL_MyDataSet_Detail_Information,
                 int varParentTCDID,
                 int varTypeID,
                 int varTaxType,
                 decimal varTaxTypePercentage,
             int varOrganizationUnitID

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchaseCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchaseCategory.Insert(Session, varCode, varDescription, varAuthorizationGroupID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, varRequiredPO, varGeneralLedgerAccountID, out varPurchaseTypeCode, SQL_MyDataSet_Detail_Information, varParentTCDID, varTypeID, varTaxType, varTaxTypePercentage, varOrganizationUnitID
);
        }

        [WebMethod]
        public int MM_MPurchaseCategory_Update
            (
                int varPurchaseTypeID,
                string varCode,
                string varDescription,
                int varAuthorizationGroupID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                 bool varRequiredPO,
                int varGeneralLedgerAccountID,
                DataSet SQL_MyDataSet_Detail_Information,
               int varParentTCDID,
               int varTaxType,
               decimal varTaxTypePercentage,
               int varOrganizationUnitID

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchaseCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchaseCategory.Update(Session, varPurchaseTypeID, varCode, varDescription, varAuthorizationGroupID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, varRequiredPO, varGeneralLedgerAccountID, SQL_MyDataSet_Detail_Information, varParentTCDID, varTaxType, varTaxTypePercentage, varOrganizationUnitID);
        }

        [WebMethod]
        public int MM_MPurchaseCategory_Delete
            (int varPurchaseTypeID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchaseCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchaseCategory.Delete(varPurchaseTypeID);
        }


        [WebMethod]
        public decimal MM_MPurchaseCategory_SavingValidations
            (
            int varPurchaseCategory,
            int varLoginUserID,
            int varSituationID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchaseCategory();

            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchaseCategory.Check_For_MM_MPurchaseCategory(varPurchaseCategory, varLoginUserID, varSituationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MPurchaseCategory_Search
            (
                string varCode,
                string varDescription,
                int varAuthorizationGroupID,
                int varGeneralLedgerAccountID,
                bool varRequiredPO,
                int varTypeID,
                int varOrganizationUnitID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchaseCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchaseCategory.MM_MPurchaseCategory_Search(Session, varCode, varDescription, varAuthorizationGroupID, varGeneralLedgerAccountID, varRequiredPO, varTypeID, varOrganizationUnitID, out returnDataSet, out returnDataAdapter);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MPurchaseCategory_QuickSearch
            (
                int varPurchaseTypeID,
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                bool varRequiredPO,
                bool varShowAll,
                int varOrganizationUnitID,
                string varTaxType
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchaseCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchaseCategory.QuickSearch(Session, varPurchaseTypeID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter, varRequiredPO, varShowAll, varOrganizationUnitID, varTaxType);
        }

        public DataSet MM_MPurchaseCategory_Search_Detail_Information
    (
        byte varOrganizationLanguageID,
        byte varLoginLanguageid,
        int varTCDAccountDefinationDetailID,
        int varTCDAccountDefinationID,
        int varLogingChartOfAccountID
    )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchaseCategory();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MPurchaseCategory.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageid, varTCDAccountDefinationDetailID, varTCDAccountDefinationID, varLogingChartOfAccountID);
            return Sql_MyDataSet;
        }


        #endregion
        #region MM_MPurchaseTypeGroup

        [WebMethod]
        public int MM_MPurchaseTypeGroup_Update
            (
                int varPurchaseTypeID,
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                int varGeneralLedgerAccountID,
                DataSet SQL_MyDataSet_Detail_Information,
                int varParentTCDID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchaseTypeGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchaseTypeGroup.Update(Session, varPurchaseTypeID, varCode, varDescription, varOrganizationUnitID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, varGeneralLedgerAccountID, SQL_MyDataSet_Detail_Information, varParentTCDID);
        }

        [WebMethod]
        public decimal MM_MPurchaseTypeGroup_SavingValidations
            (
            int varPurchaseCategory,
            int varLoginUserID,
            int varSituationID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchaseTypeGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchaseTypeGroup.Check_For_MM_MPurchaseTypeGroup(varPurchaseCategory, varLoginUserID, varSituationID);
        }

        [WebMethod]
        public int MM_MPurchaseTypeGroup_Insert
            (
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                int varGeneralLedgerAccountID,
                out string varPurchaseTypeCode,
                DataSet SQL_MyDataSet_Detail_Information,
                int varParentTCDID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchaseTypeGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchaseTypeGroup.Insert(Session, varCode, varDescription, varOrganizationUnitID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, varGeneralLedgerAccountID, out varPurchaseTypeCode, SQL_MyDataSet_Detail_Information, varParentTCDID);
        }

        [WebMethod]
        public int MM_MPurchaseTypeGroup_Delete
            (int varPurchaseTypeID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchaseTypeGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchaseTypeGroup.Delete(varPurchaseTypeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MPurchaseTypeGroup_Search
            (
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                int varGeneralLedgerAccountID,
                int varCompanyID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchaseTypeGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchaseTypeGroup.MM_MPurchaseTypeGroup_Search(Session, varCode, varDescription, varOrganizationUnitID, varGeneralLedgerAccountID, varCompanyID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MPurchaseTypeGroup_QuickSearch
            (
                int varPurchaseTypeID,
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                int varOrganizationUnitID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchaseTypeGroup();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MPurchaseTypeGroup.QuickSearch(Session, varPurchaseTypeID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter, varOrganizationUnitID);
        }

        public DataSet MM_MPurchaseTypeGroup_Search_Detail_Information
   (
       byte varOrganizationLanguageID,
       byte varLoginLanguageid,
       int varTCDAccountDefinationDetailID,
       int varTCDAccountDefinationID,
       int varLogingChartOfAccountID
   )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchaseTypeGroup();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_MPurchaseTypeGroup.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageid, varTCDAccountDefinationDetailID, varTCDAccountDefinationID, varLogingChartOfAccountID);
            return Sql_MyDataSet;
        }
        #endregion
        //CHANGED BY HEMANT

        #region LO_TPhysicalInventoryCount
        [WebMethod]
        public int LO_TPhysicalInventoryCount_Insert
            (
                 int varCompanyID,
                 byte varStatusID,
                 int varPhysicalInventoryPlanID,
                 int varPhysicalInventoryPlanReferenceID,
                 short varPILevelSoftwareSubComponentID,
                 int varStorageLocationID,
                 int varStorageSectionID,
                 int varStorageBinID,
                 bool varAuthorize,
                 DataSet SQL_MyDataSet_Detail_Information,
                 out int varPhysicalInventoryCountID,
                 out int varPhysicalInventoryCountReferenceID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TPhysicalInventoryCount();
            return BL_MaterialManagement.MaterialManagement.ClsLO_TPhysicalInventoryCount.Insert(Session, varCompanyID, varStatusID, varPhysicalInventoryPlanID, varPhysicalInventoryPlanReferenceID, varPILevelSoftwareSubComponentID, varStorageLocationID, varStorageSectionID, varStorageBinID, varAuthorize, SQL_MyDataSet_Detail_Information, out varPhysicalInventoryCountID, out varPhysicalInventoryCountReferenceID);
        }


        [WebMethod]
        public int LO_TPhysicalInventoryCount_Update
            (
                 int varPhysicalInventoryCountID,
                 int varPhysicalInventoryCountReferenceID,
                 bool varAuthorize,
                 DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TPhysicalInventoryCount();
            return BL_MaterialManagement.MaterialManagement.ClsLO_TPhysicalInventoryCount.Update(Session, varPhysicalInventoryCountID, varPhysicalInventoryCountReferenceID, varAuthorize, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful LO_TPhysicalInventoryCount_Search
            (
                int varCompanyID,
                int varPhysicalInventoryPlanID,
                int varPhysicalInventoryPlanReferenceID,
                short varPILevelSoftwareSubComponentID,
                int varStorageLocationID,
                int varStorageSectionID,
                int varStorageBinID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TPhysicalInventoryCount();
            return BL_MaterialManagement.MaterialManagement.ClsLO_TPhysicalInventoryCount.Search(Session, varCompanyID, varPhysicalInventoryPlanID, varPhysicalInventoryPlanReferenceID, varPILevelSoftwareSubComponentID, varStorageLocationID, varStorageSectionID, varStorageBinID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public DataSet LO_TPhysicalInventoryCount_Search_Detail_Information
            (
                int varOrganizationUnitID,
                int varWarehouseID,
                int varReferenceID,
                byte varStatusID,
                int varPhysicalInventoryCountID,
                int varPhysicalInventoryPlanID,
                int varPhysicalInventoryPlanReferenceID,
                short varPILevelSoftwareSubComponentID,
                short varPIStatusID,
                int varItemTypeID,
                int varItemGroupID,
                int varItemCategoryID,
                byte varStockTypeID,
                byte varStockSubTypeID,
                byte varStockStatusID,
                int varStorageLocationID,
                int varStorageSectionID,
                int varStorageBinID
)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TPhysicalInventoryCount();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsLO_TPhysicalInventoryCount.Search_Detail_Information(Session, varOrganizationUnitID, varWarehouseID, varReferenceID, varStatusID, varPhysicalInventoryCountID, varPhysicalInventoryPlanID, varPhysicalInventoryPlanReferenceID, varPILevelSoftwareSubComponentID, varPIStatusID, varItemTypeID, varItemGroupID, varItemCategoryID, varStockTypeID, varStockSubTypeID, varStockStatusID, varStorageLocationID, varStorageSectionID, varStorageBinID);
            return Sql_MyDataSet;
        }



        [WebMethod]
        public byte Get_PIStatus
            (

                decimal varStockUnits,
                decimal varCalculatedUnits,
                decimal varMinTolerancePercentage,
                decimal varMaxTolerancePercentage
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TPhysicalInventoryCount();
            return BL_MaterialManagement.MaterialManagement.ClsLO_TPhysicalInventoryCount.Get_PIStatus(varStockUnits, varCalculatedUnits, varMinTolerancePercentage, varMaxTolerancePercentage);
        }
        public byte LO_TPhysicalInventoryCount_SavingValidations
            (
               int varOrganizationUnitID,
               int varWarehouseID,
               int varStorageLocationID,
               int varStoragSectionID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            //BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            // BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageSection();



            //if (varOrganizationUnitID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsLO_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            //    {
            //        return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
            //    }
            //}

            //if (varWarehouseID != 0)
            //{
            //    if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
            //    {
            //        return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse;
            //    }

            //}
            //if (varStorageLocationID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varStorageLocationID) == true)
            //    {
            //        return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location;
            //    }
            //}
            //if (varStoragSectionID != 0)
            //{
            //    if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageSection.Check_WM_MStorageSection_Deactivate(varStoragSectionID) == true)
            //    {
            //        return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section;
            //    }
            //}
            return 0;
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
            BL_MaterialManagement.MaterialManagement.Initialize_SD_MPriceList();
            return BL_MaterialManagement.MaterialManagement.ClsSD_SD_MPriceList.Insert(Session,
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
            BL_MaterialManagement.MaterialManagement.Initialize_SD_MPriceList();
            return BL_MaterialManagement.MaterialManagement.ClsSD_SD_MPriceList.Update(Session, varPriceListID, varParentPriceListID, varCode, varDescription, varDeactivate, varEffectiveFrom, varEffectiveTo,
               varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int SD_MPriceList_Delete
            (int varPriceListID, int varParentPriceList)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_SD_MPriceList();
            return BL_MaterialManagement.MaterialManagement.ClsSD_SD_MPriceList.Delete(varPriceListID, varParentPriceList);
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

            BL_MaterialManagement.MaterialManagement.Initialize_SD_MPriceList();
            return BL_MaterialManagement.MaterialManagement.ClsSD_SD_MPriceList.Search(Session, varPriceListTypeID, varStatusID, varParentPriceListID, varCode, varDescription,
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

            BL_MaterialManagement.MaterialManagement.Initialize_SD_MPriceList();
            return BL_MaterialManagement.MaterialManagement.ClsSD_SD_MPriceList.QuickSearch(Session, varParentPriceListID, varPriceListID, varCodeDescription, varTransactionDate, varItemID, varUOMID, varCurrencyID, varPriceListTypeID, varQuantity, varDeactivate, varShowAll, (byte)varSituationID, out returnDataSet, out returnDataAdapter);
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

            BL_MaterialManagement.MaterialManagement.Initialize_SD_MPriceList();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsSD_SD_MPriceList.Search_Detail_Information(Session, varParentPriceListID, varPriceListID, varVersionno, varReferenceWise, varPricingFactor, varRoundTypeID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool Check_SD_mpricelist_parent_Deactivatee
            (
              int varParentPriceListID,
               int varPriceListID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_SD_MPriceList();
            return BL_MaterialManagement.MaterialManagement.ClsSD_SD_MPriceList.Check_SD_mpricelist_parent_Deactivated(varParentPriceListID, varPriceListID);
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
            BL_MaterialManagement.MaterialManagement.Initialize_SD_MPriceList();
            return BL_MaterialManagement.MaterialManagement.ClsSD_SD_MPriceList.Check_SD_MPricelist_Valid_New(varCustomerBranchID, varSalesTypeID, varSalesOrganizationID, varDistributionChannelID, varOrganizationUnitID, varWarehouseID, varParentPriceListID, varPriceListID, varTransactionDate, varCurrencyID, varItemID, varUOMID, varUnits, varRate, varSituationID, out varIsValid, out varValidPriceListID, out varOutPutSituationID, out varMaximumRate, out varMinimumRate);
        }

        public DataTable SD_MPricelist_Upload_Information
            (
                string varFileType, string varFilePath)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_SD_MPriceList();
            return BL_MaterialManagement.MaterialManagement.ClsSD_SD_MPriceList.Upload_Information(Session, varFileType, varFilePath);
        }

        #endregion

        #region LO_TStockTransferReceipt

        [WebMethod]
        public int LO_TStockTransferReceipt_Insert
            (
                byte varStatusID,
                int varCompanyID,
                int varReceivingOrganizationUnitID,
                int varReceivingWarehouseID,
                int varShippingOrganizationUnitID,
                int varShippingWarehouseID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                short varStockTransferNoteSoftwareSubComponentID,
                int varStockTransferNoteID,
                int varStockTransferNoteReferenceID,
                int varGroupTCDID,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varStockTransferReceiptTransactionNumber,
                out int varStockTransferReceiptID,
                out int varStockTransferReceiptReferenceID

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TStockTransferReceipt();
            return BL_MaterialManagement.MaterialManagement.ClsLO_TStockTransferReceipt.Insert(Session, varStatusID, varCompanyID, varReceivingOrganizationUnitID, varReceivingWarehouseID, varShippingOrganizationUnitID, varShippingWarehouseID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varStockTransferNoteSoftwareSubComponentID, varStockTransferNoteID, varStockTransferNoteReferenceID, varGroupTCDID, varRemark, varReversalRemark, varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information, out varStockTransferReceiptTransactionNumber, out varStockTransferReceiptID, out varStockTransferReceiptReferenceID);
        }
        [WebMethod]
        public int LO_TStockTransferReceipt_Update
            (
                int varReferenceID,
                int varStockTransferReceiptID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varStockTransferNoteSoftwaresubcomponentID,
                int varStockTransferNoteID,
                int varStockTransferNoteReferenceID,
                int varGroupTCDID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TStockTransferReceipt();
            return BL_MaterialManagement.MaterialManagement.ClsLO_TStockTransferReceipt.Update(Session, varReferenceID, varStockTransferReceiptID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varStockTransferNoteSoftwaresubcomponentID, varStockTransferNoteID, varStockTransferNoteReferenceID, varGroupTCDID, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        }

        [WebMethod]
        public int LO_TStockTransferReceipt_Delete
            (
                int varStockTransferReceiptID,
                int varReferenceID,
                short varSoftwareSubComponentID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TStockTransferReceipt();
            return BL_MaterialManagement.MaterialManagement.ClsLO_TStockTransferReceipt.Delete(varStockTransferReceiptID, varReferenceID, (short)varSoftwareSubComponentID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful LO_TStockTransferReceipt_Search
            (
                int varStockTransferReceiptID,
                byte varStatusID,
                int varCompanyID,
                int varReceivingOrganizationUnitID,
                int varReceivingWarehouseID,
                int varShippingOrganizationUnitID,
                int varShippingWarehouseID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                short varStockTransferNoteTypeSoftwaresubcomponentID,
                int varStockTransferNoteID,
                int varStockTransferNoteReferenceID,
                int varGroupTCDID,
                string varRemark,
                string varReversalRemark,
                DateTime varReversedDate,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TStockTransferReceipt();
            return BL_MaterialManagement.MaterialManagement.ClsLO_TStockTransferReceipt.Search(Session, varStockTransferReceiptID, varStatusID, varCompanyID, varReceivingOrganizationUnitID, varReceivingWarehouseID, varShippingOrganizationUnitID, varShippingWarehouseID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varStockTransferNoteTypeSoftwaresubcomponentID, varStockTransferNoteID, varStockTransferNoteReferenceID, varGroupTCDID, varRemark, varReversalRemark, varReversedDate, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public DataSet LO_TStockTransferReceipt_Search_Detail_Information
            (short varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWareHouseID,
                int varStockTransferReceiptDetailID,
                int varReferenceID,
                int varStockTransferReceiptID,
                short varStockTransferNoteSoftwaresubcomponentID,
                int varStockTransferNoteID,
                int varStockTransferNoteReferenceID,
                 byte varSituationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TStockTransferReceipt();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsLO_TStockTransferReceipt.Search_Detail_Information(Session, varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWareHouseID, varStockTransferReceiptDetailID, varReferenceID, varStockTransferReceiptID, varStockTransferNoteSoftwaresubcomponentID, varStockTransferNoteID, varStockTransferNoteReferenceID, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful LO_TStockTransferReceipt_QuickSearch
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varStockTransferNoteID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TStockTransferReceipt();
            return BL_MaterialManagement.MaterialManagement.ClsLO_TStockTransferReceipt.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, varStockTransferNoteID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out returnDataSet);
        }


        [WebMethod]
        public byte MM_TStockTransfereReceipt_SavingValidations
            (
               int varReferenceID,
               int varLoginFinancialYearID,
               int varCompanyID,
               int varReceivingOrganizationUnitID,
               int varShippingOrganizationUnitID,
               int varReceivingWarehouseID,
               int varShippingWarehouseID,
               DateTime varTransactionDate,
               byte varCurrencyID,
               int varGroupTCDID,
               int varStockTransferNoteID,
               int varStockTransferNoteReferenceID,
               DateTime varStockTransferNoteDate,
               int varPageOrganizationUnitID
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TStocktTransferNote();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TStockTransferReceipt();

            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }

            if (varGroupTCDID != 0)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD;
                }
            }

            if (varReceivingOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varReceivingOrganizationUnitID) == true)
                {
                    return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_OrganizationUnit;
                }
            }
            if (varShippingOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varShippingOrganizationUnitID) == true)
                {
                    return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_OrganizationUnit;
                }
            }




            if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination), Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Stock_Transfer_Stock_In_Transit), varReferenceID, varLoginFinancialYearID, varCompanyID, varReceivingWarehouseID, varReceivingOrganizationUnitID, 0, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item;
            }

            if (BL_MaterialManagement.MaterialManagement.ClsLO_TStockTransferReceipt.Check_LO_TStockTransferReceipt(Session, varStockTransferNoteID, varReferenceID, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
            }

            return 0;
        }

        [WebMethod]
        public byte MM_TStockReceiptDetail_SavingValidations_Detail
            (
               int varReferenceID,
               int varLoginFinancialYearID,
               int varCompanyID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varItemID,
               int varUOMID,
               int varStorageLocationID,
               int varStorageSectionID,
               int varStorageBinID,
               short varRefDocSoftwaresubcomponentID,
               byte varCurrencyID,
               byte varItemNatureID,
               DateTime varTransactionDate,
               byte varAccountDefinationUsageTypeID,
               byte varCreditDebitID,
               int varStockTransferNoteID,
               int varStockTransferReferenceID,
               int varStockTransferDetailID,
               decimal varReceivedUnits,
               int varPageOrganizationUnitID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TStockTransferReceipt();
            if (varItemID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
                {
                    return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked;
                }
                if (varOrganizationUnitID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
                    {
                        return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit;
                    }
                    if (varStorageLocationID != 0)
                    {
                        if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varStorageLocationID) == true)
                        {
                            //  return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location;
                        }
                    }
                }
                if (varWarehouseID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Six)) == false)
                    {
                        return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse;
                    }
                    if (varStorageSectionID != 0)
                    {

                    }
                    else
                    {
                        if (varWarehouseID != 0 && varStorageSectionID == 0)
                        {

                        }
                    }



                }
                if (BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL_MM(Session, 0, varRefDocSoftwaresubcomponentID, varItemID, varReferenceID, varLoginFinancialYearID, varCompanyID, varWarehouseID, varOrganizationUnitID, varCurrencyID, varItemNatureID, varTransactionDate, varAccountDefinationUsageTypeID, varCreditDebitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item;
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsLO_TStockTransferReceipt.Check_LO_TStockTransferReceipt(Session, varStockTransferNoteID, varStockTransferReferenceID, varStockTransferDetailID, varItemID, varUOMID, varReceivedUnits, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                }
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure;
            }

            return 0;
        }

        #endregion

        #region LO_TPhysicalInventoryPlan
        [WebMethod]
        public int LO_TPhysicalInventoryPlan_Insert
            (int varCompanyID,
            byte varStatusID,
            int varNumberingSystemID,
            string varTransactionNumber,
            string varPIDescription,
            int varOrganizationUnitID,
            int varStorageLocationID,
            int varWarehouseID,
            int varStorageSectionID,
            DateTime varValidFrom,
            decimal varReorderTolerancePositive,
            decimal varReorderToleranceNegative,
            int varStockAdjustmentNumberingSystemID,
            DateTime varStockAdjustmentTransactionDate,
            bool varAutomaticNumberingSystem,
            bool varAuthorize,
            out string varPhysicalInventoryTransactionNumber,
            DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TPhysicalInventoryPlan();
            return BL_MaterialManagement.MaterialManagement.ClsLO_TPhysicalInventoryPlan.Insert(Session,
            varCompanyID, varStatusID, varNumberingSystemID, varTransactionNumber, varPIDescription, varOrganizationUnitID,
            varStorageLocationID, varWarehouseID, varStorageSectionID, varValidFrom, varReorderTolerancePositive, varReorderToleranceNegative,
            varStockAdjustmentNumberingSystemID, varStockAdjustmentTransactionDate,
            varAutomaticNumberingSystem, varAuthorize, out varPhysicalInventoryTransactionNumber, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int LO_TPhysicalInventoryPlan_Update
            (int varPhysicalInventoryPlanID,
            int varReferenceID,
            string varTransactionNumber,
            string varPIDescription,
            int varOrganizationUnitID,
            int varStorageLocationID,
            int varWarehouseID,
            int varStorageSectionID,
            DateTime varValidFrom,
            DateTime varValidTo,
            decimal varReorderTolerancePositive,
            decimal varReorderToleranceNegative,
            int varStockAdjustmentNumberingSystemID,
            DateTime varStockAdjustmentTransactionDate,
            bool varAutomaticNumberingSystem,
            bool varAuthorize,
            DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TPhysicalInventoryPlan();
            return BL_MaterialManagement.MaterialManagement.ClsLO_TPhysicalInventoryPlan.Update(Session, varPhysicalInventoryPlanID, varReferenceID, varTransactionNumber,
            varPIDescription, varOrganizationUnitID, varStorageLocationID, varWarehouseID, varStorageSectionID, varValidFrom, varValidTo, varReorderTolerancePositive, varReorderToleranceNegative,
            varStockAdjustmentNumberingSystemID, varStockAdjustmentTransactionDate,
            varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int LO_TPhysicalInventoryPlan_Delete
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varPhysicalInventoryPlanID,
            int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TPhysicalInventoryPlan();
            return BL_MaterialManagement.MaterialManagement.ClsLO_TPhysicalInventoryPlan.Delete((short)varSoftwareSubComponentID, varPhysicalInventoryPlanID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful LO_TPhysicalInventoryPlan_Search
            (
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varPhysicalInventoryPlanID,
                byte varStatusID,
                int varNumberingSystemID,
                string varTransactionNumber,
                string varPIDescription,
                int varOrganizationUnitID,
                int varStorageLocationID,
                int varWarehouseID,
                int varStorageSectionID,
                DateTime varValidFrom,
                int varShortCloseReasonUserDefineTypeID,
                int varStockAdjustmentNumberingSystemID,
                DateTime varStockAdjustmentTransactionDate,
                out DataSet returnDataDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TPhysicalInventoryPlan();
            return BL_MaterialManagement.MaterialManagement.ClsLO_TPhysicalInventoryPlan.LO_TPhysicalInventoryPlan_Search(Session,
            varSoftwareSubComponentID, varCompanyID, varPhysicalInventoryPlanID, varStatusID, varNumberingSystemID, varTransactionNumber,
            varPIDescription, varOrganizationUnitID, varStorageLocationID, varWarehouseID, varStorageSectionID, varValidFrom, varShortCloseReasonUserDefineTypeID,
            varStockAdjustmentNumberingSystemID, varStockAdjustmentTransactionDate, out returnDataDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful LO_TPhysicalInventoryPlan_QuickSearch
            (
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varPhysicalInventoryPlanID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TPhysicalInventoryPlan();
            return BL_MaterialManagement.MaterialManagement.ClsLO_TPhysicalInventoryPlan.QuickSearch(Session, varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varPhysicalInventoryPlanID, varReferenceID, varStatusID, varTransactionnumber, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public void Check_Account_LO_TPhysicalInventoryPlan
            (
               int varPhysicalInventoryPlanID,
                int varPhysicalInventoryPlanReferenceID,
                DateTime varTransactionDate,
                int varOrganizationUnitID,
                int varStorageLocationID,
                int varCompanyID,
                int varWarehouseID,
                int varStorageSectionID,
                out bool varValid,
                out int varOutputSituationID,
                out string varOutItemCode
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsLO_TPhysicalInventoryPlan();
            BL_MaterialManagement.MaterialManagement.ClsLO_TPhysicalInventoryPlan.Check_LO_tphysicalinventoryplan_Account(Session, varPhysicalInventoryPlanID,
                 varPhysicalInventoryPlanReferenceID,
                 varTransactionDate,
                 varOrganizationUnitID,
                 varStorageLocationID,
                 varCompanyID,
                 varWarehouseID,
                 varStorageSectionID,
                out varValid,
                out varOutputSituationID,
                out varOutItemCode);
        }

        [WebMethod]
        public byte LO_TPhysicalInventoryPlan_SavingValidations
            (
               int varCompanyID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varStorageLocationID,
               int varStoragSectionID,
               int varPhysicalInventoryPlanID,
               int varReferenceID,
               byte varStatusID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();

            if (varStatusID == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }

                if (varOrganizationUnitID != 0)
                {
                    if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                    {
                        return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                    }
                }

                if (varWarehouseID != 0)
                {
                    //if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
                    //{
                    //    return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse;
                    //}
                    //if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_mwarehouse_company_mapped_And_Unlocked(varWarehouseID, varCompanyID) == false)
                    //{
                    //    return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked;
                    //}
                }
                //if (varStorageLocationID != 0)
                //{
                //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varStorageLocationID) == true)
                //    {
                //        return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location;
                //    }
                //}
                //if (varStoragSectionID != 0)
                //{
                //    if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageSection.Check_WM_MStorageSection_Deactivate(varStoragSectionID) == true)
                //    {
                //        return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section;
                //    }
                //}
            }
            else if (varStatusID == (byte)BL_Common.Common.Enum_Common_Status.Closed)
            {
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                bool varIsValid = false;
                byte varOutPutSituationID = 0;
                bool varAdjustmentExits = false;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SearchResult = BL_MaterialManagement.MaterialManagement.ClsLO_TPhysicalInventoryPlan.Check_LO_tphysicalinventoryplan(Session, varPhysicalInventoryPlanID, varReferenceID, (byte)BL_Common.Common.Enum_SituationID.One, out varOutPutSituationID, out varIsValid, out varAdjustmentExits);

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (varIsValid == true)
                    {
                        if (varAdjustmentExits == false)
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
                        }

                    }

                    else
                    {

                        switch (varOutPutSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen;


                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;

                        }
                    }
                }
            }

            return 0;
        }
        #endregion

        #region MM_TConsumption

        [WebMethod]
        public byte MM_TConsumption_SavingValidations
            (
               int varOrganizationUnitID
            )
        {

            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            return 0;
        }

        [WebMethod]
        public decimal MM_TConsumption_SavingValidations_Detail
            (
              int varItemconsumptionID, int varReferenceID, DateTime varTransactionDate,
            int varBarcodeID, int varBarcodeDetailID, string varBarcodeNo, int varItemID, byte varSituationID,
            int varshelvesID, int varBarcodeshelvesID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TConsumption();

            return BL_MaterialManagement.MaterialManagement.ClsMM_TConsumption.Check_For_MM_TItemconsumption(varItemconsumptionID, varReferenceID, varTransactionDate, varBarcodeID, varBarcodeDetailID, varBarcodeNo, varItemID, varSituationID, varshelvesID, varBarcodeshelvesID);

            //if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
            //    }

            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
            //    }

            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
            //    }
            //}

            //if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            //{
            //    if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
            //    }
            //    else
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
            //    }
            //}

            //if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
            //    }
            //}


            // return 0;
        }


        [WebMethod]
        public int MM_TConsumption_Insert
            (
                 int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varConsumptionTypeID,
                string varRemark,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                out string varItemRequestTransactionNumber,
                out int varItemconsumptionID,
                out int varItemConsumptionReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TConsumption();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TConsumption.Insert(
                    Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionnumber,
                    varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID, varRemark, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark, varAutomaticNumberingSystem,
                    out varItemRequestTransactionNumber, out varItemconsumptionID, out varItemConsumptionReferenceID,
                    SQL_MyDataSet_Detail_Information,
                    varAuthorize);
        }
        
        public DataSet Import_Item_Consumption_Data
            (
            string varFileType,
            string varFilePath,
            int varSSCID

            )
            {
                BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TConsumption();

                return BL_MaterialManagement.MaterialManagement.ClsMM_TConsumption.Import_Item_Consumption_Data(varFileType, varFilePath,
                varSSCID, Session);
            }



        [WebMethod]
        public int MM_TConsumption_Update
            (
             int varItemconsumptionID,
            int varReferenceID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceNumber,
            DateTime varEntryDate,
            string varRemark,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TConsumption();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TConsumption.Update(Session, varItemconsumptionID, varReferenceID, varTransactionnumber,
            varTransactiondate, varReferenceNumber, varEntryDate, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, varAuthorize);
        }

        [WebMethod]
        public int MM_TConsumption_Delete
            (int varItemconsumptionID,
             int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TConsumption();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TConsumption.Delete(varItemconsumptionID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TConsumption_Search
            (
                int varOrganizationUnitID,
                int varItemconsumptionID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varConsumptionTypeID,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TConsumption();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TConsumption.Search(Session, varOrganizationUnitID, varItemconsumptionID, varStatusID,
                varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark,
                 varRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_TConsumption_Search_Detail_Information
            (
                int varItemConsumptiondetailID,
                int varReferenceID,
                int varItemconsumptionID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TConsumption();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TConsumption.Search_Detail_Information(Session, varItemConsumptiondetailID,
                varReferenceID, varItemconsumptionID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TConsumption_QuickSearch
        (
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varItemRequestID,
            int varLoginReferenceID,
            byte varStatusID,
            string varTransactionnumber,
            short varRefDocSoftwaresubcomponentID,
            byte varSituationID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet
        )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TConsumption();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TConsumption.QuickSearch(Session,
                 varCompanyID, varOrganizationUnitID, varWarehouseID, varItemRequestID, varLoginReferenceID,
                 varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID,
                 varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public int MM_TConsumption_Update_ReturnUnits
            (
           int varItemConsumptionDetailID,
           int varReferenceID,
           int varItemConsumptionID,
           int varItemID,
           string varBarcodeNo,
           decimal varReturnUnits,
           string varReason,
           int varReturnById,
           int varBarcodeID,//Srinivas
           int varBarcodeDetailID,//Srinivas,
            int ShelvesID,//Vivek
            int BarcodeshelvesID//Vivek
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TConsumption();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TConsumption.Update_ReturnUnits(Session, varItemConsumptionDetailID, varReferenceID, varItemConsumptionID, varItemID, varBarcodeNo, varReturnUnits, varReason, varReturnById, varBarcodeID, varBarcodeDetailID, ShelvesID, BarcodeshelvesID);
        }


        [WebMethod]
        public int MM_TConsumption_Insert_Return
    (
         int varOrganizationUnitID,
        byte varStatusID,
        int varNumberingsystemID,
        string varTransactionnumber,
        DateTime varTransactiondate,
        string varReferenceNumber,
        DateTime varEntryDate,
        short varConsumptionTypeID,
        string varRemark,
        bool varAutomaticNumberingSystem,
        out string varItemRequestTransactionNumber,
        out int varItemconsumptionID,
        out int varItemConsumptionReferenceID,
        DataSet SQL_MyDataSet_Detail_Information,
        bool varAuthorize
    )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemConsumptionReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemConsumptionReturn.Insert_Return(
                    Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionnumber,
                    varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID, varRemark, varAutomaticNumberingSystem,
                    out varItemRequestTransactionNumber, out varItemconsumptionID, out varItemConsumptionReferenceID,
                    SQL_MyDataSet_Detail_Information,
                    varAuthorize);
        }

        [WebMethod]
        public int MM_TConsumption_Update_Return
            (
             int varItemconsumptionID,
            int varReferenceID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceNumber,
            DateTime varEntryDate,
            string varRemark,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            bool varAuthorize,
            int varConsumptionType
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemConsumptionReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemConsumptionReturn.Update_Return(Session, varItemconsumptionID, varReferenceID, varTransactionnumber,
            varTransactiondate, varReferenceNumber, varEntryDate, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, varAuthorize, varConsumptionType);
        }


        [WebMethod]
        public int MM_TConsumptionReturn_Delete_Retrun
            (
             int varDeletedItemConsumptionReturnID,
             int varDeletedReferenceID,
             int ConsumptionReturnTypeID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemConsumptionReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemConsumptionReturn.Delete_Return(varDeletedItemConsumptionReturnID, varDeletedReferenceID, ConsumptionReturnTypeID);
        }



        [WebMethod]
        public string Chk_MM_ConsumptionReturn_Check_Barcode
           (
                 int varItemConsumptionReturnID,
                int varReferenceID,
                int varLoginOUID,
                int varSituationID,
                int RefDocID,
                int RefDocDetailID,
                int RefDocReferenceID,
                int RefDocSoftwareSubComponentID,
                DateTime TransactionDate,
                int ConsumptionType
           )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemConsumptionReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemConsumptionReturn.MM_ConsumptionReturn_Check_Barcode(
               varItemConsumptionReturnID, varReferenceID, varLoginOUID, varSituationID,
                RefDocID, RefDocDetailID, RefDocReferenceID, RefDocSoftwareSubComponentID, TransactionDate, ConsumptionType
                );
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TConsumption_QuickSearch_Return
        (
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varItemRequestID,
            int varLoginReferenceID,
            byte varStatusID,
            string varTransactionnumber,
            short varRefDocSoftwaresubcomponentID,
            int varSituationID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet
        )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemConsumptionReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemConsumptionReturn.QuickSearch_Return(Session,
                 varCompanyID, varOrganizationUnitID, varWarehouseID, varItemRequestID, varLoginReferenceID,
                 varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID,
                 varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TConsumption_Search_Return
    (
        int varOrganizationUnitID,
        int varItemconsumptionID,
        byte varStatusID,
        int varNumberingsystemID,
        string varTransactionnumber,
        DateTime varTransactiondate,
        string varReferenceNumber,
        DateTime varEntryDate,
        short varConsumptionTypeID,
        string varRemark,
        out DataSet returnDataSet,
        out SqlDataAdapter returnDataAdapter
    )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemConsumptionReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemConsumptionReturn.Search_Return(Session, varOrganizationUnitID, varItemconsumptionID, varStatusID,
                varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID,
                 varRemark, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public DataSet MM_TConsumption_Search_Detail_Information_Return
           (
               int varItemConsumptiondetailID,
               int varReferenceID,
               int varItemconsumptionID,
               int varConsumptionType
           )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemConsumptionReturn();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TItemConsumptionReturn.Search_Detail_Information_Return(Session, varItemConsumptiondetailID,
                varReferenceID, varItemconsumptionID, varConsumptionType);
            return Sql_MyDataSet;
        }

        public DataTable MM_TConsumption_EmployeeWise(
         int varItemId,
         int varEmployeedId,
         int varOrganisationUnitId,
         string varBasedOn,
         int DepartmentId

           )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TConsumption();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TConsumption.MM_TConsumption_EmployeeWise(
                varItemId, varEmployeedId, varOrganisationUnitId, varBasedOn, DepartmentId);
        }
        #endregion

        #region validation with goods receipt TCD
        [WebMethod]
        public bool Check_For_MM_CommonValidations(
          short varSoftwareSubcomponentID,
          int varTransactionID,
          int varTransactionReferenceID,
          byte varStatusID,
          int varItemID,
          int varReferenceID,
          int varCompanyID,
          int varOrganizationUnitID,
          DateTime varTransactionDate,
          byte varSituationID)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_CommonValidations();
            return BL_MaterialManagement.MaterialManagement.ClsMM_CommonValidations.Check_For_MM_CommonValidations(Session, varSoftwareSubcomponentID, varTransactionID, varTransactionReferenceID, varStatusID, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varTransactionDate, varSituationID);
        }



        [WebMethod]
        public DataSet Search_PendingGoodsReceipt_Information(
              short varSoftwareSubComponentID,
              int varOrganizationUnitID,
              byte varSituationID)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGoodsReceipt_TCD();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt_TCD.Search_PendingGoodsReceipt_Information(Session, varSoftwareSubComponentID, varOrganizationUnitID, varSituationID);
        }
        [WebMethod]
        public DataSet Search_GoodsReceipt_TCD_Information(
              int varModuleSoftwaresubcomponentID,
             int varModuleID,
             int varModuleReferenceID,
             byte varSituationID)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGoodsReceipt_TCD();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt_TCD.Search_GoodsReceipt_TCD_Information(Session, varModuleSoftwaresubcomponentID,
                varModuleID, varModuleReferenceID, varSituationID);
        }

        [WebMethod]
        public int Save_GoodsReceipt_TCD
     (
         short varSoftwareSubComponentID,
         short varModuleSoftwareSubComponentID,
         int varModuleID,
         int varModuleReferenceID,
         byte varTCDTypeID,
         byte varTCDLevelID,
         DataSet GoodsReceipt_TCD_Information
     )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGoodsReceipt_TCD();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt_TCD.Save_GoodsReceipt_TCD(Session, 0, varModuleSoftwareSubComponentID,
                varModuleID, varModuleReferenceID, varTCDTypeID, varTCDLevelID, GoodsReceipt_TCD_Information);
        }

        [WebMethod]
        public int Update_GoodsReceipt_TCD_ItemWise
     (
         short varSoftwareSubComponentID,
         short varModuleSoftwareSubComponentID,
         int varModuleID,
         int varModuleReferenceID,
         decimal varTCDAmount,
         decimal varTotalAmount,
         byte varSituationID,
         string varBillOfEntryNumber
     )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGoodsReceipt_TCD();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGoodsReceipt_TCD.Update_GoodsReceipt_TCD_ItemWise(Session, 0, varModuleSoftwareSubComponentID,
                varModuleID, varModuleReferenceID, varTCDAmount, varTotalAmount, varSituationID, varBillOfEntryNumber);
        }
        #endregion

        #region MM_TDirectSale

        [WebMethod]
        public byte MM_TDirectSale_SavingValidations
            (
               int varOrganizationUnitID
            )
        {

            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            return 0;
        }

        [WebMethod]
        public decimal MM_TDirectSale_SavingValidations_Detail
            (
              int varItemconsumptionID, int varReferenceID, DateTime varTransactionDate,
            int varBarcodeID, int varBarcodeDetailID, string varBarcodeNo, int varItemID, byte varSituationID,
            int ShelvesID, int BarcodeshelvesID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();

            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.Check_For_MM_TItemDirectSale(varItemconsumptionID, varReferenceID, varTransactionDate, varBarcodeID, varBarcodeDetailID, varBarcodeNo, varItemID, varSituationID, ShelvesID, BarcodeshelvesID);

            //if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
            //    }

            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
            //    }

            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
            //    }
            //}

            //if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            //{
            //    if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
            //    }
            //    else
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
            //    }
            //}

            //if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
            //    }
            //}


            // return 0;
        }



        [WebMethod]
        public string MM_TDirectSale_Saving_Rate_Validations_Detail
    (
      int LoginReferenceID, decimal varExchangeRate,
    int varBarcodeID, int varBarcodeDetailID, string varBarcodeNo, int varItemID, byte varSituationID,
    decimal Rate, int OUID
    )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.Check_For_MM_TItemDirectSale_Rate_Validation(
                LoginReferenceID, varExchangeRate, varBarcodeID, varBarcodeDetailID, varBarcodeNo, varItemID, varSituationID, Rate, OUID);
        }

        [WebMethod]
        public string MM_TDirectSale_SavingValidations_Reve
            (
              int varItemconsumptionID, int varReferenceID, DateTime varTransactionDate,
            int varBarcodeID, int varBarcodeDetailID, string varBarcodeNo, int varItemID, byte varSituationID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.Check_For_MM_TItemDirectSale_Reve(varItemconsumptionID, varReferenceID, varTransactionDate, varBarcodeID, varBarcodeDetailID, varBarcodeNo, varItemID, varSituationID);
        }

        [WebMethod]
        public int MM_TDirectSale_Insert
            (
                 int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varConsumptionTypeID,
                int varCustomerID,
                int varBranchID,
                int varPaytermID,
                int varGroupTCDID,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varSalesPersonID,
                decimal varBaseAmount,
                decimal varTaxChargesAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
                string varRemark,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                decimal varAdjustmentAmount,
                byte varFormID,
                string varmode, string varText,
                out string varItemRequestTransactionNumber,
                out int varItemconsumptionID,
                out int varItemConsumptionReferenceID,
                int varSaleTypeGroupID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                bool varAuthorize,
                int varTransactionType,
                int varSaleTypeID,
                decimal varGSTAmount,
                int varRefDocNoID,
                int varRefDocReferenceID,
                int varSaleOrderSourceID,
                int varMaterialTypeID,
                bool varIsImportFromFile,

                DataSet dsImportData,
                out DataSet dsImportFileValidationData,
                 string varShippingBillNo,
                  string varSaleOrderTransactionNo,
                  DateTime varShippingBillDate,
                  bool PI_IsNew,
                  string PoNumber,
                  string EwayBillNo,
                  decimal varGSTAmount_SC_CGST,
                  decimal varGSTAmount_SC_SGST,
                  decimal varGSTAmount_SC_IGST
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.Insert(
                    Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionnumber,
                    varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID, varCustomerID, varBranchID,
                    varPaytermID, varGroupTCDID, varCurrencyID, varExchangeRate, varSalesPersonID, varBaseAmount, varTaxChargesAmount,
                    varDiscountAmount, varNetAmount, varRemark, varReversalTransactionnumber, varReversalTransactiondate,
                    varReversalRemark, varAutomaticNumberingSystem, varAdjustmentAmount, varFormID, varmode, varText,
                    out varItemRequestTransactionNumber, out varItemconsumptionID, out varItemConsumptionReferenceID, varSaleTypeGroupID,
                    SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information,
                    varAuthorize, varTransactionType, varSaleTypeID, varGSTAmount, varRefDocNoID, varRefDocReferenceID, varSaleOrderSourceID, varMaterialTypeID,
                    varIsImportFromFile, dsImportData, out dsImportFileValidationData, varShippingBillNo, varSaleOrderTransactionNo, varShippingBillDate
                    , PI_IsNew,
                     PoNumber,
                   EwayBillNo, varGSTAmount_SC_CGST, varGSTAmount_SC_SGST, varGSTAmount_SC_IGST);
        }

        [WebMethod]
        public int MM_TDirectSale_Update
            (
            int varOrganizationUnitID,
             int varItemconsumptionID,
            int varReferenceID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceNumber,
            DateTime varEntryDate,
            int varCustomerID,
            int varBranchID,
            int varPaytermID,
            int varGroupTCDID,
            int varOldGroupTCDID,
            byte varCurrencyID,
            decimal varExchangeRate,
            int varSalesPersonID,
            decimal varBaseAmount,
            decimal varTaxChargesAmount,
            decimal varDiscountAmount,
            decimal varNetAmount,
            string varRemark,
            int varSaleTypeGroupID,
            bool varAutomaticNumberingSystem,
            decimal varAdjustmentAmount,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
            bool varAuthorize,
            byte varFormID,
            int varTransactionType,
            int varSaleTypeID,
            string varmode, string varText,
            decimal varGSTAmount,
            int varSaleOrderSourceID,
            int varMaterialTypeID,
            string varShippingBillNo,
            DateTime varShippingBillDate,
            string varPoNo,
            string varEwayBillNo, 
            decimal varGSTAmount_SC_CGST,
                  decimal varGSTAmount_SC_SGST,
                  decimal varGSTAmount_SC_IGST
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.Update(Session, varOrganizationUnitID, varItemconsumptionID, varReferenceID, varTransactionnumber,
            varTransactiondate, varReferenceNumber, varEntryDate, varCustomerID, varBranchID, varPaytermID, varGroupTCDID, varOldGroupTCDID, varCurrencyID, varExchangeRate, varSalesPersonID,
            varBaseAmount, varTaxChargesAmount, varDiscountAmount, varNetAmount, varRemark, varSaleTypeGroupID, varAutomaticNumberingSystem, varAdjustmentAmount, SQL_MyDataSet_Detail_Information,
            SQL_MyDataSet_InvoiceTCDDetail_Information, varAuthorize, varFormID, varTransactionType, varSaleTypeID, varmode, varText, varGSTAmount, varSaleOrderSourceID, varMaterialTypeID, varShippingBillNo, varShippingBillDate,
              varPoNo,varEwayBillNo, varGSTAmount_SC_CGST, varGSTAmount_SC_SGST, varGSTAmount_SC_IGST);
        }

        [WebMethod]
        public int Delete_Detail_Information_ON_Customer_Chenge
            (int varReferenceID,
             int varDirectSaleID,
            int varDirectSaleDetailID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.Detail_Information_ON_Customer_Chenge(varReferenceID, varDirectSaleID, varDirectSaleDetailID);
        }


        [WebMethod]
        public int MM_TDirectSale_Delete
            (int varItemconsumptionID,
             int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.Delete(varItemconsumptionID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TDirectSale_Search
            (
                int varOrganizationUnitID,
                int varItemconsumptionID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varConsumptionTypeID,
                int varCustomerID,
                int varBranchID,
                int varPaytermID,
                int varGroupTCDID,
                byte varCurrencyID,
                int varSalesPersonID,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                string varRemark,
                byte varFormID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.Search(Session, varOrganizationUnitID, varItemconsumptionID, varStatusID,
                varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID, varCustomerID, varBranchID, varPaytermID, varGroupTCDID, varCurrencyID, varSalesPersonID, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark,
                 varRemark, varFormID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_TDirectSale_Search_Detail_Information
            (
                int varItemConsumptiondetailID,
                int varReferenceID,
                int varItemconsumptionID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.Search_Detail_Information(Session, varItemConsumptiondetailID,
                varReferenceID, varItemconsumptionID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Select_MM_TItemDirectSale_Saleorder_BalanceUnits
           (
               int varSaleOrderID,
               int varReferenceID
           )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.Select_MM_TItemDirectSale_Saleorder_BalanceUnits(varSaleOrderID,
                varReferenceID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TDirectSale_QuickSearch
        (
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varItemRequestID,
            int varLoginReferenceID,
            byte varStatusID,
            string varTransactionnumber,
            short varRefDocSoftwaresubcomponentID,
            byte varSituationID,
            int varPartyID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet
        )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.QuickSearch(Session,
                 varCompanyID, varOrganizationUnitID, varWarehouseID, varItemRequestID, varLoginReferenceID,
                 varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID,
                 varSituationID, varPartyID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public int MM_TDirectSale_Update_ReturnUnits
            (
           int varItemConsumptionDetailID,
           int varReferenceID,
           int varItemConsumptionID,
           int varItemID,
           string varBarcodeNo,
           decimal varReturnUnits,
           string varReason,
           int varReturnById
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.Update_ReturnUnits(Session, varItemConsumptionDetailID, varReferenceID, varItemConsumptionID, varItemID, varBarcodeNo, varReturnUnits, varReason, varReturnById);
        }

        [WebMethod]
        public int MM_TUpdateDetails_AfterAuthorize
           (

           int varSSCID,
            int varReferenceID,
            int varModuleID,
            int varChangesDoneByID,
            decimal varAmount,
            decimal varTCDAmount,
            decimal varItemTCDAmount,
            decimal varTCDDiscountAmount,
            decimal varItemTCDDiscountAmount,
            decimal varAdjustmentAmount,
            DataSet dt,
            DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
            decimal varExchangeRate,
            int varSupplierOrderInvoiceID,
            int varSoiReferenceID,
            string varBillOfEntryNumber,
            string varSupplierinvno,
            DateTime varSupplierDocumentDate, decimal varStockTaxAmt, decimal varGSTAmount
           )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.Update_Rate(Session, varSSCID,
                varReferenceID, varModuleID, varChangesDoneByID, varAmount, varTCDAmount, varItemTCDAmount, varTCDDiscountAmount,
                varItemTCDDiscountAmount, varAdjustmentAmount, dt, SQL_MyDataSet_InvoiceTCDDetail_Information, varExchangeRate, varSupplierOrderInvoiceID, varSoiReferenceID, varBillOfEntryNumber, varSupplierinvno, varSupplierDocumentDate,
                varStockTaxAmt, varGSTAmount);
        }

        #endregion

        #region MM_TDirectSaleInvoice

        [WebMethod]
        public byte MM_TDirectSaleInvoice_SavingValidations
            (
               int varOrganizationUnitID
            )
        {

            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            return 0;
        }

        [WebMethod]
        public decimal MM_TDirectSaleInvoice_SavingValidations_Detail
            (
              int varItemconsumptionID, int varReferenceID, DateTime varTransactionDate,
            int varBarcodeID, int varBarcodeDetailID, string varBarcodeNo, int varItemID, byte varSituationID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSaleInvoice();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSaleInvoice.Check_For_MM_TItemDirectSaleInvoice(varItemconsumptionID, varReferenceID, varTransactionDate, varBarcodeID, varBarcodeDetailID, varBarcodeNo, varItemID, varSituationID);
        }

        [WebMethod]
        public int MM_TDirectSaleInvoice_SavingValidations_Reve
            (
              int varItemconsumptionID, int varReferenceID, DateTime varTransactionDate,
            int varBarcodeID, int varBarcodeDetailID, string varBarcodeNo, int varItemID, byte varSituationID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSaleInvoice();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSaleInvoice.Check_For_MM_TItemDirectSaleInvoice_Reve(varItemconsumptionID, varReferenceID, varTransactionDate, varBarcodeID, varBarcodeDetailID, varBarcodeNo, varItemID, varSituationID);
        }

        [WebMethod]
        public int MM_TDirectSaleInvoice_Insert
            (
                 int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varConsumptionTypeID,
                int varCustomerID,
                int varBranchID,
                int varPaytermID,
                int varGroupTCDID,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varSalesPersonID,
                decimal varBaseAmount,
                decimal varTaxChargesAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
                string varRemark,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                decimal varAdjustmentAmount,
                byte varFormID,
                out string varItemRequestTransactionNumber,
                out int varItemconsumptionID,
                out int varItemConsumptionReferenceID,
                int varSaleTypeGroupID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSaleInvoice();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSaleInvoice.Insert(
                    Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionnumber,
                    varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID, varCustomerID, varBranchID,
                    varPaytermID, varGroupTCDID, varCurrencyID, varExchangeRate, varSalesPersonID, varBaseAmount, varTaxChargesAmount,
                    varDiscountAmount, varNetAmount, varRemark, varReversalTransactionnumber, varReversalTransactiondate,
                    varReversalRemark, varAutomaticNumberingSystem, varAdjustmentAmount, varFormID,
                    out varItemRequestTransactionNumber, out varItemconsumptionID, out varItemConsumptionReferenceID, varSaleTypeGroupID,
                    SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information,
                    varAuthorize);
        }

        [WebMethod]
        public int MM_TDirectSaleInvoice_Update
            (
            int varOrganizationUnitID,
             int varItemconsumptionID,
            int varReferenceID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceNumber,
            DateTime varEntryDate,
            int varCustomerID,
            int varBranchID,
            int varPaytermID,
            int varGroupTCDID,
            int varOldGroupTCDID,
            byte varCurrencyID,
            decimal varExchangeRate,
            int varSalesPersonID,
            decimal varBaseAmount,
            decimal varTaxChargesAmount,
            decimal varDiscountAmount,
            decimal varNetAmount,
            string varRemark,
            int varSaleTypeGroupID,
            bool varAutomaticNumberingSystem,
            decimal varAdjustmentAmount,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
            bool varAuthorize,
            byte varFormID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSaleInvoice();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSaleInvoice.Update(Session, varOrganizationUnitID, varItemconsumptionID, varReferenceID, varTransactionnumber,
            varTransactiondate, varReferenceNumber, varEntryDate, varCustomerID, varBranchID, varPaytermID, varGroupTCDID, varOldGroupTCDID, varCurrencyID, varExchangeRate, varSalesPersonID,
            varBaseAmount, varTaxChargesAmount, varDiscountAmount, varNetAmount, varRemark, varSaleTypeGroupID, varAutomaticNumberingSystem, varAdjustmentAmount, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, varAuthorize, varFormID);
        }

        [WebMethod]
        public int Delete_Detail_Information_ON_Customer_Chenge_Invoice
            (int varReferenceID,
             int varDirectSaleID,
            int varDirectSaleDetailID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSaleInvoice();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSaleInvoice.Detail_Information_ON_Customer_Chenge(varReferenceID, varDirectSaleID, varDirectSaleDetailID);
        }


        [WebMethod]
        public int MM_TDirectSaleInvoice_Delete
            (int varItemconsumptionID,
             int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSaleInvoice();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSaleInvoice.Delete(varItemconsumptionID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TDirectSaleInvoice_Search
            (
                int varOrganizationUnitID,
                int varItemconsumptionID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varConsumptionTypeID,
                int varCustomerID,
                int varBranchID,
                int varPaytermID,
                int varGroupTCDID,
                byte varCurrencyID,
                int varSalesPersonID,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                string varRemark,
                byte varFormID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSaleInvoice();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSaleInvoice.Search(Session, varOrganizationUnitID, varItemconsumptionID, varStatusID,
                varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID, varCustomerID, varBranchID, varPaytermID, varGroupTCDID, varCurrencyID, varSalesPersonID, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark,
                 varRemark, varFormID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_TDirectSaleInvoice_Search_Detail_Information
            (
                int varItemConsumptiondetailID,
                int varReferenceID,
                int varItemconsumptionID,
                int varCustomerID,
                int varSituationID,
                string varRefDocNo
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSaleInvoice();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSaleInvoice.Search_Detail_Information(Session, varItemConsumptiondetailID,
                varReferenceID, varItemconsumptionID, varCustomerID, varSituationID, varRefDocNo);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TDirectSaleInvoice_QuickSearch
        (
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varItemRequestID,
            int varLoginReferenceID,
            byte varStatusID,
            string varTransactionnumber,
            short varRefDocSoftwaresubcomponentID,
            byte varSituationID,
            int varPartyID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet
        )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSaleInvoice();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSaleInvoice.QuickSearch(Session,
                 varCompanyID, varOrganizationUnitID, varWarehouseID, varItemRequestID, varLoginReferenceID,
                 varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID,
                 varSituationID, varPartyID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public int MM_TDirectSaleInvoice_Update_ReturnUnits
            (
           int varItemConsumptionDetailID,
           int varReferenceID,
           int varItemConsumptionID,
           int varItemID,
           string varBarcodeNo,
           decimal varReturnUnits,
           string varReason,
           Int16 varReturnById
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSaleInvoice();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSaleInvoice.Update_ReturnUnits(Session, varItemConsumptionDetailID, varReferenceID, varItemConsumptionID, varItemID, varBarcodeNo, varReturnUnits, varReason, varReturnById);
        }

        [WebMethod]
        public int MM_TUpdateDetails_AfterAuthorize_Invoice
           (

           int varSSCID,
            int varReferenceID,
            int varModuleID,
            int varChangesDoneByID,
            decimal varAmount,
            decimal varTCDAmount,
            decimal varItemTCDAmount,
            decimal varTCDDiscountAmount,
            decimal varItemTCDDiscountAmount,
            decimal varAdjustmentAmount,
            DataSet dt,
            DataSet SQL_MyDataSet_InvoiceTCDDetail_Information
           )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSaleInvoice();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSaleInvoice.Update_Rate(Session, varSSCID,
                varReferenceID, varModuleID, varChangesDoneByID, varAmount, varTCDAmount, varItemTCDAmount, varTCDDiscountAmount,
                varItemTCDDiscountAmount, varAdjustmentAmount, dt, SQL_MyDataSet_InvoiceTCDDetail_Information);
        }


        [WebMethod]
        public string MM_TItemDirectSale_OtherInfo
         (
            DirectSaleOtherInfo DirectSaleOtherInfo

         )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.insertOtherInfo(DirectSaleOtherInfo);
        }





        [WebMethod]
        public DataSet MM_TItemDirectSale_OtherInfo_Search
           (
               int varDirectSaleID,
               int varReferenceID,
               int varBranchID,
               int varSSCID
           )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.OtherInfo_Search(varDirectSaleID, varReferenceID, varBranchID, varSSCID);
            return Sql_MyDataSet;
        }




        #endregion


        public bool Check_SD_MCustomer_Credit_Block(int varCustomerID,
                                                          int varCompanyID
                                                          )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.Check_SD_MCustomer_Credit_Block(varCustomerID, varCompanyID);
        }


        public DataSet Fn_Check_Item_ExistsORNot(int varBarcodeID, int varBarcodeDetailID, string varBarcodeNo, int varItemID, string SaleOrderNo
                                                         )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.Search_Fn_Check_Item_ExistsORNot(varBarcodeID, varBarcodeDetailID, varBarcodeNo, varItemID, SaleOrderNo);
        }




        [WebMethod]
        public DataSet Search_Entitlement_Information
            (
                int varSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.Search_Entitlement_Information(Session, varSoftwareSubComponentID,
                varRefDocID, varRefDocReferenceID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public int Save_Entitlement_Information
            (
              DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectSale();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectSale.Save_Entitlement_Information(Session, SQL_MyDataSet_Detail_Information);

        }
        #region MM_TGenerateItemKit

        [WebMethod]
        public byte MM_TGenerateItemKit_SavingValidations
            (
               int varOrganizationUnitID
            )
        {

            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            return 0;
        }

        [WebMethod]
        public decimal MM_TGenerateItemKit_SavingValidations_Detail
            (
              int varItemconsumptionID, int varReferenceID, DateTime varTransactionDate,
            int varBarcodeID, int varBarcodeDetailID, string varBarcodeNo, int varItemID, byte varSituationID,
            int ShelvesID, int BarcodeshelvesID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGenerateItemKit();

            return BL_MaterialManagement.MaterialManagement.ClsMM_TGenerateItemKit.Check_For_MM_TGenerateItemKit(varItemconsumptionID, varReferenceID, varTransactionDate, varBarcodeID, varBarcodeDetailID, varBarcodeNo, varItemID, varSituationID, ShelvesID, BarcodeshelvesID);

            //if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
            //    }

            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
            //    }

            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
            //    }
            //}

            //if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            //{
            //    if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
            //    }
            //    else
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
            //    }
            //}

            //if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
            //    }
            //}


            // return 0;
        }


        [WebMethod]
        public int MM_TGenerateItemKit_Insert
            (
                 int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varConsumptionTypeID,
                int varCustomerID,
                int varBranchID,
                int varPaytermID,
                int varGroupTCDID,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varSalesPersonID,
                decimal varBaseAmount,
                decimal varTaxChargesAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
                string varRemark,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                out string varItemRequestTransactionNumber,
                out int varItemconsumptionID,
                out int varItemConsumptionReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                bool varAuthorize,
                out string varBarcodeNumber,
                int varKitID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGenerateItemKit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGenerateItemKit.Insert(
                    Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionnumber,
                    varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID, varCustomerID, varBranchID, varPaytermID, varGroupTCDID, varCurrencyID, varExchangeRate, varSalesPersonID, varBaseAmount, varTaxChargesAmount, varDiscountAmount, varNetAmount, varRemark, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark, varAutomaticNumberingSystem,
                    out varItemRequestTransactionNumber, out varItemconsumptionID, out varItemConsumptionReferenceID,
                    SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information,
                    varAuthorize, out varBarcodeNumber, varKitID);
        }

        [WebMethod]
        public int MM_TGenerateItemKit_Update
            (
             int varItemconsumptionID,
            int varReferenceID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceNumber,
            DateTime varEntryDate,
            int varCustomerID,
            int varBranchID,
            int varPaytermID,
            int varGroupTCDID,
            byte varCurrencyID,
            decimal varExchangeRate,
            int varSalesPersonID,
            decimal varBaseAmount,
            decimal varTaxChargesAmount,
            decimal varDiscountAmount,
            decimal varNetAmount,
            string varRemark,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
            bool varAuthorize,
            int varKitID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGenerateItemKit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGenerateItemKit.Update(Session, varItemconsumptionID, varReferenceID, varTransactionnumber,
            varTransactiondate, varReferenceNumber, varEntryDate, varCustomerID, varBranchID, varPaytermID, varGroupTCDID, varCurrencyID, varExchangeRate, varSalesPersonID,
            varBaseAmount, varTaxChargesAmount, varDiscountAmount, varNetAmount, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, varAuthorize, varKitID);
        }

        [WebMethod]
        public int MM_TGenerateItemKit_Delete
            (int varItemconsumptionID,
             int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGenerateItemKit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGenerateItemKit.Delete(varItemconsumptionID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TGenerateItemKit_Search
            (
                int varOrganizationUnitID,
                int varItemconsumptionID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varConsumptionTypeID,
                int varCustomerID,
                int varBranchID,
                int varPaytermID,
                int varGroupTCDID,
                byte varCurrencyID,
                int varSalesPersonID,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                string varRemark,
                string KitBarcodeNo,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGenerateItemKit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGenerateItemKit.Search(Session, varOrganizationUnitID, varItemconsumptionID, varStatusID,
                varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID, varCustomerID, varBranchID, varPaytermID, varGroupTCDID, varCurrencyID, varSalesPersonID, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark,
                 varRemark, KitBarcodeNo, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_TGenerateItemKit_Search_Detail_Information
            (
                int varItemConsumptiondetailID,
                int varReferenceID,
                int varItemconsumptionID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGenerateItemKit();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TGenerateItemKit.Search_Detail_Information(Session, varItemConsumptiondetailID,
                varReferenceID, varItemconsumptionID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TGenerateItemKit_QuickSearch
        (
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varItemRequestID,
            int varLoginReferenceID,
            byte varStatusID,
            string varTransactionnumber,
            short varRefDocSoftwaresubcomponentID,
            byte varSituationID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet
        )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGenerateItemKit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGenerateItemKit.QuickSearch(Session,
                 varCompanyID, varOrganizationUnitID, varWarehouseID, varItemRequestID, varLoginReferenceID,
                 varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID,
                 varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public int MM_TGenerateItemKit_Update_ReturnUnits
            (
           int varItemConsumptionDetailID,
           int varReferenceID,
           int varItemConsumptionID,
           int varItemID,
           string varBarcodeNo,
           decimal varReturnUnits,
           string varReason,
           int varReturnById
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TGenerateItemKit();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TGenerateItemKit.Update_ReturnUnits(Session, varItemConsumptionDetailID, varReferenceID, varItemConsumptionID, varItemID, varBarcodeNo, varReturnUnits, varReason, varReturnById);
        }

        #endregion

        #region Assets

        [WebMethod]
        public DataSet Search_Asset_Associated_Information
            (
                int varSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TAssets();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TAssets.Search_Asset_Associated_Information(Session, varSoftwareSubComponentID,
                varRefDocID, varRefDocReferenceID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public int Save_Asset_Associated_Information
            (
              DataSet SQL_MyDataSet_Detail_Information,
              int IsAutoGeneratedSerialNo
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TAssets();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TAssets.Save_Asset_Associated_Information(Session, SQL_MyDataSet_Detail_Information, IsAutoGeneratedSerialNo);

        }

        [WebMethod]
        public int MM_TAssets_Insert
            (
                 int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                string varRemark,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                out string varItemRequestTransactionNumber,
                out int varItemconsumptionID,
                out int varItemConsumptionReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Maintenance_Information,
                bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TAssets();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TAssets.Insert(
                    Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionnumber,
                    varTransactiondate, varReferenceNumber, varEntryDate, varRemark, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark, varAutomaticNumberingSystem,
                    out varItemRequestTransactionNumber, out varItemconsumptionID, out varItemConsumptionReferenceID,
                    SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Maintenance_Information,
                    varAuthorize);
        }

        [WebMethod]
        public int MM_TAssets_Update
            (
             int varItemconsumptionID,
            int varReferenceID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceNumber,
            DateTime varEntryDate,
            string varRemark,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_Maintenance_Information,
            bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TAssets();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TAssets.Update(Session, varItemconsumptionID, varReferenceID, varTransactionnumber,
            varTransactiondate, varReferenceNumber, varEntryDate, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Maintenance_Information, varAuthorize);
        }

        [WebMethod]
        public int MM_TAssets_Delete
            (int varItemconsumptionID,
             int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TAssets();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TAssets.Delete(varItemconsumptionID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TAssets_Search
            (
                int varOrganizationUnitID,
                int varItemconsumptionID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TAssets();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TAssets.Search(Session, varOrganizationUnitID, varItemconsumptionID, varStatusID,
                varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceNumber, varEntryDate, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark,
                 varRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_TAssets_Search_Detail_Information
            (
                int varItemConsumptiondetailID,
                int varReferenceID,
                int varItemconsumptionID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TAssets();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TAssets.Search_Detail_Information(Session, varItemConsumptiondetailID,
                varReferenceID, varItemconsumptionID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public DataSet Search_Asset_Maintenance_Details
            (
                int varAssetsDetailID,
                int varReferenceID,
                int varBarcodeID,
                int varBarcodeDetailID,
                string varBarcodeNo,
                int varItemID,
                int varOUID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TAssets();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TAssets.Search_Asset_Maintenance_Details(Session,
            varAssetsDetailID, varReferenceID, varBarcodeID, varBarcodeDetailID, varBarcodeNo, varItemID, varOUID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public DataSet Search_Asset_Past_History
            (
                string varBarcodeNo,
                byte varCurrentStatusID,
                int varAssetsDetailID,
                int varOrganizationUnitID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TAssets();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TAssets.Search_Asset_Past_History(Session, varBarcodeNo, varCurrentStatusID, varAssetsDetailID, varOrganizationUnitID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TAssets_QuickSearch
        (
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varItemRequestID,
            int varLoginReferenceID,
            byte varStatusID,
            string varTransactionnumber,
            short varRefDocSoftwaresubcomponentID,
            byte varSituationID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet
        )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TAssets();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TAssets.QuickSearch(Session,
                 varCompanyID, varOrganizationUnitID, varWarehouseID, varItemRequestID, varLoginReferenceID,
                 varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID,
                 varSituationID, out returnDataAdapter, out returnDataSet);
        }


        #endregion


        #region MM_TItemKitReturn

        [WebMethod]
        public byte MM_TItemKitReturn_SavingValidations
           (
              int varOrganizationUnitID
           )
        {

            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            return 0;
        }

        [WebMethod]
        public int MM_TItemKitReturn_Insert
            (
                 int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varConsumptionTypeID,
                int varCustomerID,
                int varBranchID,
                int varPaytermID,
                int varGroupTCDID,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varSalesPersonID,
                decimal varBaseAmount,
                decimal varTaxChargesAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
                string varRemark,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                out string varItemRequestTransactionNumber,
                out int varItemconsumptionID,
                out int varItemConsumptionReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                bool varAuthorize,
                string varBarcodeNumber,
                int varKitID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.Insert(
                    Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionnumber,
                    varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID, varCustomerID, varBranchID, varPaytermID, varGroupTCDID, varCurrencyID, varExchangeRate, varSalesPersonID, varBaseAmount, varTaxChargesAmount, varDiscountAmount, varNetAmount, varRemark, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark, varAutomaticNumberingSystem,
                    out varItemRequestTransactionNumber, out varItemconsumptionID, out varItemConsumptionReferenceID,
                    SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information,
                    varAuthorize, varBarcodeNumber, varKitID);
        }


        [WebMethod]
        public int MM_TItemKitReturn_Update
          (
           int varItemconsumptionID,
          int varReferenceID,
          string varTransactionnumber,
          DateTime varTransactiondate,
          string varReferenceNumber,
          DateTime varEntryDate,
          int varCustomerID,
          int varBranchID,
          int varPaytermID,
          int varGroupTCDID,
          byte varCurrencyID,
          decimal varExchangeRate,
          int varSalesPersonID,
          decimal varBaseAmount,
          decimal varTaxChargesAmount,
          decimal varDiscountAmount,
          decimal varNetAmount,
          string varRemark,
          bool varAutomaticNumberingSystem,
          DataSet SQL_MyDataSet_Detail_Information,
          DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
          bool varAuthorize,
          int varKitID
          )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.Update(Session, varItemconsumptionID, varReferenceID, varTransactionnumber,
            varTransactiondate, varReferenceNumber, varEntryDate, varCustomerID, varBranchID, varPaytermID, varGroupTCDID, varCurrencyID, varExchangeRate, varSalesPersonID,
            varBaseAmount, varTaxChargesAmount, varDiscountAmount, varNetAmount, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, varAuthorize, varKitID);
        }


        [WebMethod]
        public int MM_TOpneKitItem_Insert
    (
         int varOrganizationUnitID,
        byte varStatusID,
        int varNumberingsystemID,
        string varTransactionnumber,
        DateTime varTransactiondate,
        string varReferenceNumber,
        DateTime varEntryDate,
        short varConsumptionTypeID,
        int varCustomerID,
        int varBranchID,
        int varPaytermID,
        int varGroupTCDID,
        byte varCurrencyID,
        decimal varExchangeRate,
        int varSalesPersonID,
        decimal varBaseAmount,
        decimal varTaxChargesAmount,
        decimal varDiscountAmount,
        decimal varNetAmount,
        string varRemark,
        string varReversalTransactionnumber,
        DateTime varReversalTransactiondate,
        string varReversalRemark,
        bool varAutomaticNumberingSystem,
        out string varItemRequestTransactionNumber,
        out int varItemconsumptionID,
        out int varItemConsumptionReferenceID,
        DataSet SQL_MyDataSet_Detail_Information,
        DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
        bool varAuthorize,
        string varBarcodeNumber,
        int varKitID,
        int HeaderBarcodeID,
        int HeaderBarcodeDetailID
    )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.Insert_OpneKitItem(
                    Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionnumber,
                    varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID, varCustomerID, varBranchID, varPaytermID, varGroupTCDID, varCurrencyID, varExchangeRate, varSalesPersonID, varBaseAmount, varTaxChargesAmount, varDiscountAmount, varNetAmount, varRemark, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark, varAutomaticNumberingSystem,
                    out varItemRequestTransactionNumber, out varItemconsumptionID, out varItemConsumptionReferenceID,
                    SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information,
                    varAuthorize, varBarcodeNumber, varKitID, HeaderBarcodeID, HeaderBarcodeDetailID);
        }


        [WebMethod]
        public int MM_TOpneKitItem_Update
          (
           int varItemconsumptionID,
          int varReferenceID,
          string varTransactionnumber,
          DateTime varTransactiondate,
          string varReferenceNumber,
          DateTime varEntryDate,
          int varCustomerID,
          int varBranchID,
          int varPaytermID,
          int varGroupTCDID,
          byte varCurrencyID,
          decimal varExchangeRate,
          int varSalesPersonID,
          decimal varBaseAmount,
          decimal varTaxChargesAmount,
          decimal varDiscountAmount,
          decimal varNetAmount,
          string varRemark,
          bool varAutomaticNumberingSystem,
          DataSet SQL_MyDataSet_Detail_Information,
          DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
          bool varAuthorize,
          int varKitID
          )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.Update_OpneKitItem(Session, varItemconsumptionID, varReferenceID, varTransactionnumber,
            varTransactiondate, varReferenceNumber, varEntryDate, varCustomerID, varBranchID, varPaytermID, varGroupTCDID, varCurrencyID, varExchangeRate, varSalesPersonID,
            varBaseAmount, varTaxChargesAmount, varDiscountAmount, varNetAmount, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, varAuthorize, varKitID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TItemKitReturn_Search
   (
       int varOrganizationUnitID,
       int varItemconsumptionID,
       byte varStatusID,
       int varNumberingsystemID,
       string varTransactionnumber,
       DateTime varTransactiondate,
       string varReferenceNumber,
       DateTime varEntryDate,
       short varConsumptionTypeID,
       int varCustomerID,
       int varBranchID,
       int varPaytermID,
       int varGroupTCDID,
       byte varCurrencyID,
       int varSalesPersonID,
       string varReversalTransactionnumber,
       DateTime varReversalTransactiondate,
       string varReversalRemark,
       string varRemark,
       out DataSet returnDataSet,
       out SqlDataAdapter returnDataAdapter
   )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.Search(Session, varOrganizationUnitID, varItemconsumptionID, varStatusID,
                varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID, varCustomerID, varBranchID, varPaytermID, varGroupTCDID, varCurrencyID, varSalesPersonID, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark,
                 varRemark, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TOpneKitItem_Search
           (
               int varOrganizationUnitID,
               int varItemconsumptionID,
               byte varStatusID,
               int varNumberingsystemID,
               string varTransactionnumber,
               DateTime varTransactiondate,
               string varReferenceNumber,
               DateTime varEntryDate,
               short varConsumptionTypeID,
               int varCustomerID,
               int varBranchID,
               int varPaytermID,
               int varGroupTCDID,
               byte varCurrencyID,
               int varSalesPersonID,
               string varReversalTransactionnumber,
               DateTime varReversalTransactiondate,
               string varReversalRemark,
               string varRemark,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter
           )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.Search_OpenKitItem(Session, varOrganizationUnitID, varItemconsumptionID, varStatusID,
                varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID, varCustomerID, varBranchID, varPaytermID, varGroupTCDID, varCurrencyID, varSalesPersonID, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark,
                 varRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_TItemKitReturn_Search_Detail_Information
           (
               int varItemConsumptiondetailID,
               int varReferenceID,
               int varItemconsumptionID
           )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.Search_Detail_Information(Session, varItemConsumptiondetailID,
                varReferenceID, varItemconsumptionID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet MM_TOpenKitItem_Search_Detail_Information
   (
       int varItemConsumptiondetailID,
       int varReferenceID,
       int varItemconsumptionID
   )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.Search_Detail_Information_OpenKitItem(Session, varItemConsumptiondetailID,
                varReferenceID, varItemconsumptionID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TItemKitReturn_QuickSearch
       (
           int varCompanyID,
           int varOrganizationUnitID,
           int varWarehouseID,
           int varItemRequestID,
           int varLoginReferenceID,
           byte varStatusID,
           string varTransactionnumber,
           short varRefDocSoftwaresubcomponentID,
           byte varSituationID,
           out SqlDataAdapter returnDataAdapter,
           out DataSet returnDataSet
       )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.QuickSearch(Session,
                 varCompanyID, varOrganizationUnitID, varWarehouseID, varItemRequestID, varLoginReferenceID,
                 varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID,
                 varSituationID, out returnDataAdapter, out returnDataSet);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TOpenKitItem_QuickSearch
       (
           int varCompanyID,
           int varOrganizationUnitID,
           int varWarehouseID,
           int varItemRequestID,
           int varLoginReferenceID,
           byte varStatusID,
           string varTransactionnumber,
           short varRefDocSoftwaresubcomponentID,
           byte varSituationID,
           out SqlDataAdapter returnDataAdapter,
           out DataSet returnDataSet
       )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.QuickSearch_OpenKitItem(Session,
                 varCompanyID, varOrganizationUnitID, varWarehouseID, varItemRequestID, varLoginReferenceID,
                 varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID,
                 varSituationID, out returnDataAdapter, out returnDataSet);
        }


        [WebMethod]
        public int MM_TOpenKitItem_Delete
    (int varPurchaseReturnID,
     int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.Delete(varPurchaseReturnID, varReferenceID);
        }


        [WebMethod]
        public string Chk_MM_OpenKitItem_Check_Barcode
   (
          int varItemConsumptionReturnID,
    int varReferenceID,
    int varSituationID,
    string varBarcodeNumber,
    DateTime TransactionDate
   )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.MM_OpenKitItem_Check_Barcode(
               varItemConsumptionReturnID, varReferenceID, varSituationID,
                   varBarcodeNumber, TransactionDate
                );
        }

        #endregion

        #region Stock Requirement
        [WebMethod]
        public DataSet GetListStockRequested(string TransactionNo, int LoginOrganizationUnitId, bool InStock, bool OutOfStock, bool CompletedStock, int SituationId, int LoginUserID, int LoginCompanyID,
            int LoginRoleID)
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectStockTransfer();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectStockTransfer.GetListStockRequested(TransactionNo, LoginOrganizationUnitId, InStock, OutOfStock, CompletedStock, SituationId, LoginUserID, LoginCompanyID,
                LoginRoleID);
        }
        #endregion

        #region MM_TDirectStockTransfer_BarcodeConfirmation
        [WebMethod]
        public DataSet Search_MM_TDirectStockTransfer_Dashboard
            (
                byte varSituationID
            )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectStockTransfer();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectStockTransfer.Search_MM_TDirectStockTransfer_Dashboard(Session, varSituationID);
        }

        [WebMethod]
        public int Save_MM_TDirectStockTransfer_Dashboard
        (
           byte varSituationID,
           DataSet DirectStockTransfer_Dashboard

        )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TDirectStockTransfer();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TDirectStockTransfer.Save_MM_TDirectStockTransfer_Dashboard(Session, varSituationID, DirectStockTransfer_Dashboard);
        }
        #endregion



        #region BarCode Lot Number
        [WebMethod]
        public DataSet LotNumber_Barcode
            (
                int varSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varItemID
            )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TAssets();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TAssets.LotNumber_Barcode(Session, varSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varItemID);
            return Sql_MyDataSet;
        }
        public int Update_LotItemBarCode_Information
            (
              DataSet SQL_MyDataSet_Detail_Information,
                int varSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TAssets();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TAssets.Update_LotItemBarCode_Information(Session, SQL_MyDataSet_Detail_Information, varSoftwareSubComponentID, varRefDocID, varRefDocReferenceID);

        }


        [WebMethod]
        public DataSet Get_InspectionDeatil
          (
             int varGoodsReceiptID,
             int varReferenceID,
             int varGoodsReceiptDetailID
          )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TAssets();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TAssets.Get_InspectionDeatil(Session, varGoodsReceiptID, varReferenceID, varGoodsReceiptDetailID);
            return Sql_MyDataSet;
        }


        public int Save_InspectionDeatil_Information
            (
                int varGoodsReceiptID,
                int varReferenceID,
                int varGoodsReceiptDetailID,
                string varComment,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TAssets();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TAssets.Save_InspectionDeatil_Information(Session, varGoodsReceiptID, varReferenceID, varGoodsReceiptDetailID, varComment, SQL_MyDataSet_Detail_Information);

        }


        [WebMethod]
        public DataSet Get_EvaluationDeatil
    (
        int varSupplierID,
        int varMonthID,
        int varYearID
    )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TAssets();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TAssets.Get_EvaluationDeatil(Session, varSupplierID, varMonthID, varYearID);
            return Sql_MyDataSet;
        }

        public int Save_EvaluationDeatil_Information
            (
                int varSupplierID,
                int varMonthID,
                int varYearID,
                DataSet SQL_MyDataSet_Detail_Information, DateTime VarEvaluationDate, DateTime VarNextEvaluationDate, string VarRemark
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TAssets();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TAssets.Save_EvaluationDeatil_Information(Session, varSupplierID, varMonthID, varYearID, SQL_MyDataSet_Detail_Information, VarEvaluationDate, VarNextEvaluationDate, VarRemark);

        }
        #endregion

        #region DiViSiOn vIvEk

        [WebMethod]
        public int MM_MDivision_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varDeliveryZoneCode)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MDivision();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MDivision.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varDeliveryZoneCode);
        }

        [WebMethod]
        public int MM_MDivision_Update
            (int varDepartmentID,
                string varCode,
                string varDescription,

                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MDivision();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MDivision.Update(varDepartmentID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int MM_MDivision_Delete
            (int varDepartmentID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MDivision();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MDivision.Delete(varDepartmentID);
        }



        [WebMethod]
        public bool fn_check_Divisionexist
            (
            int varDeletedDivisionID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MDivision();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MDivision.fn_Check_Divisionexist(varDeletedDivisionID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MDivision_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MDivision();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MDivision.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }


        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItemSubCategory_Search
        //   (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
        //       byte varOrganizationLanguageID,
        //       byte varLoginLanguageID,
        //       string varCode,
        //       string varDescription,
        //       bool varForQuickSearch,
        //       out DataSet returnDataSet,
        //       out SqlDataAdapter returnDataAdapter)
        //{
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemSubCategory();
        //    return BL_MaterialManagement.MaterialManagement.ClsMM_MItemSubCategory.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        //}

        #endregion

        #region ItemSubCategory rupesh

        [WebMethod]
        public int MM_MItemSubCategory_Insert
           (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               byte varLoginLanguageID,
               string varCode,
               string varDescription,
               int varCreatedByID,
               int varModifyByID,
               bool varAutomaticNumberingSystem,
               out string varDeliveryZoneCode)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemSubCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemSubCategory.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varDeliveryZoneCode);
        }


        [WebMethod]
        public int MM_MItemSubCategory_Update
          (int varDepartmentID,
              string varCode,
              string varDescription,

              int varModifyByID,
              bool varAutomaticNumberingSystem)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemSubCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemSubCategory.Update(varDepartmentID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem);
        }


        [WebMethod]
        public int MM_MItemSubCategory_Delete
          (int varDepartmentID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemSubCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemSubCategory.Delete(varDepartmentID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItemSubCategory_Search
           (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
               byte varOrganizationLanguageID,
               byte varLoginLanguageID,
               string varCode,
               string varDescription,
               bool varForQuickSearch,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItemSubCategory();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItemSubCategory.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }


        #endregion

        #region ItemTaxMapping
        [WebMethod]
        public DataSet GetItemTaxMapping_SearchDetail(int varModuleID, int varSSCID, out string varErrorMsg)
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProcessMapping();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TProcessMapping.GetItemTaxMapping_SearchDetail(varModuleID, varSSCID, out varErrorMsg);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public string Save_ItemTaxMapping
           (
               int varUserID,
               int varSSCID,
               int varModuleID,
               int varIGST_SaleTypeID,
               int varCGST_SaleTypeID,
               int varSGST_SaleTypeID,

               int varIGST_ParentTCDID,
               int varCGST_ParentTCDID,
               int varSGST_ParentTCDID,

               decimal varIGST_SalePercentage,
               decimal varCGST_SalePercentage,
               decimal varSGST_SalePercentage,

               int varIGST_LocalPurchaseTypeID,
               int varCGST_LocalPurchaseTypeID,
               int varSGST_LocalPurchaseTypeID,


               int varIGST_ImportPurchaseTypeID,
               int varCGST_ImportPurchaseTypeID,
               int varSGST_ImportPurchaseTypeID,

               decimal varIGST_PurchasePercentage,
               decimal varCGST_PurchasePercentage,
               decimal varSGST_PurchasePercentage,

               int varIGST_ExportSaleTypeID,
               int varCGST_ExportSaleTypeID,
               int varSGST_ExportSaleTypeID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProcessMapping();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TProcessMapping.Save_ItemTaxMapping(varUserID, varSSCID, varModuleID,
                                                                                                    varIGST_SaleTypeID, varCGST_SaleTypeID, varSGST_SaleTypeID,
                                                                                                    varIGST_ParentTCDID, varCGST_ParentTCDID, varSGST_ParentTCDID,
                                                                                                    varIGST_SalePercentage, varCGST_SalePercentage, varSGST_SalePercentage,
                                                                                                     varIGST_LocalPurchaseTypeID, varCGST_LocalPurchaseTypeID, varSGST_LocalPurchaseTypeID,
                                                                                                    varIGST_ImportPurchaseTypeID, varCGST_ImportPurchaseTypeID, varSGST_ImportPurchaseTypeID,
                                                                                                    varIGST_PurchasePercentage, varCGST_PurchasePercentage, varSGST_PurchasePercentage,
                                                                                                    varIGST_ExportSaleTypeID, varCGST_ExportSaleTypeID, varSGST_ExportSaleTypeID);
        }
        #endregion

        #region Miscellaneous Outward
        [WebMethod]
        public int MM_TMiscellaneousOutward_Insert
            (
                 int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varConsumptionTypeID,
                string varRemark,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                out string varItemRequestTransactionNumber,
                out int varItemconsumptionID,
                out int varItemConsumptionReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TMiscellaneousOutward();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TMiscellaneousOutward.Insert(
                    Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionnumber,
                    varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID, varRemark, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark, varAutomaticNumberingSystem,
                    out varItemRequestTransactionNumber, out varItemconsumptionID, out varItemConsumptionReferenceID,
                    SQL_MyDataSet_Detail_Information,
                    varAuthorize);
        }

        [WebMethod]
        public int MM_TMiscellaneousOutward_Update
            (
             int varItemconsumptionID,
            int varReferenceID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceNumber,
            DateTime varEntryDate,
            string varRemark,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            bool varAuthorize
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TMiscellaneousOutward();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TMiscellaneousOutward.Update(Session, varItemconsumptionID, varReferenceID, varTransactionnumber,
            varTransactiondate, varReferenceNumber, varEntryDate, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, varAuthorize);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TMiscellaneousOutward_Search
           (
               int varOrganizationUnitID,
               int varItemconsumptionID,
               byte varStatusID,
               int varNumberingsystemID,
               string varTransactionnumber,
               DateTime varTransactiondate,
               string varReferenceNumber,
               DateTime varEntryDate,
               short varConsumptionTypeID,
               string varReversalTransactionnumber,
               DateTime varReversalTransactiondate,
               string varReversalRemark,
               string varRemark,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter
           )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TMiscellaneousOutward();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TMiscellaneousOutward.Search(Session, varOrganizationUnitID, varItemconsumptionID, varStatusID,
                varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark,
                 varRemark, out returnDataSet, out returnDataAdapter);
        }
        [WebMethod]
        public DataSet MM_TMiscellaneousOutward_Search_Detail_Information
           (
               int varItemConsumptiondetailID,
               int varReferenceID,
               int varItemconsumptionID
           )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TMiscellaneousOutward();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TMiscellaneousOutward.Search_Detail_Information(Session, varItemConsumptiondetailID,
                varReferenceID, varItemconsumptionID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TMiscellaneousOutward_QuickSearch
        (
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varItemRequestID,
            int varLoginReferenceID,
            byte varStatusID,
            string varTransactionnumber,
            short varRefDocSoftwaresubcomponentID,
            byte varSituationID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet
        )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TMiscellaneousOutward();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TMiscellaneousOutward.QuickSearch(Session,
                 varCompanyID, varOrganizationUnitID, varWarehouseID, varItemRequestID, varLoginReferenceID,
                 varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID,
                 varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public int MM_TMiscellaneousOutward_Update_ReturnUnits
           (
          int varItemConsumptionDetailID,
          int varReferenceID,
          int varItemConsumptionID,
          int varItemID,
          string varBarcodeNo,
          decimal varReturnUnits,
          string varReason,
         int varReturnById,
          int varBarcodeID,
          int varBarcodeDetailID,
          int ShelvesID,
          int BarcodeshelvesID
           )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TMiscellaneousOutward();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TMiscellaneousOutward.Update_ReturnUnits(Session, varItemConsumptionDetailID, varReferenceID, varItemConsumptionID, varItemID, varBarcodeNo, varReturnUnits, varReason, varReturnById, varBarcodeID, varBarcodeDetailID,
               ShelvesID, BarcodeshelvesID);
        }

        public DataTable MM_TMiscellaneousOutward_EmployeeWise(
         int varItemId,
         int varEmployeedId,
         int varOrganisationUnitId,
         string varBasedOn,
         int DepartmentId

           )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TMiscellaneousOutward();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TMiscellaneousOutward.MM_TConsumption_EmployeeWise(
                varItemId, varEmployeedId, varOrganisationUnitId, varBasedOn, DepartmentId);
        }
        #endregion


        #region MM_TProduceItem

        [WebMethod]
        public byte MM_TItemProduceReturn_SavingValidations
           (
              int varOrganizationUnitID
           )
        {

            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            return 0;
        }

        //[WebMethod]
        //public int MM_TItemKitReturn_Insert
        //    (
        //         int varOrganizationUnitID,
        //        byte varStatusID,
        //        int varNumberingsystemID,
        //        string varTransactionnumber,
        //        DateTime varTransactiondate,
        //        string varReferenceNumber,
        //        DateTime varEntryDate,
        //        short varConsumptionTypeID,
        //        int varCustomerID,
        //        int varBranchID,
        //        int varPaytermID,
        //        int varGroupTCDID,
        //        byte varCurrencyID,
        //        decimal varExchangeRate,
        //        int varSalesPersonID,
        //        decimal varBaseAmount,
        //        decimal varTaxChargesAmount,
        //        decimal varDiscountAmount,
        //        decimal varNetAmount,
        //        string varRemark,
        //        string varReversalTransactionnumber,
        //        DateTime varReversalTransactiondate,
        //        string varReversalRemark,
        //        bool varAutomaticNumberingSystem,
        //        out string varItemRequestTransactionNumber,
        //        out int varItemconsumptionID,
        //        out int varItemConsumptionReferenceID,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
        //        bool varAuthorize,
        //        string varBarcodeNumber,
        //        int varKitID
        //    )
        //{
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
        //    return BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.Insert(
        //            Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionnumber,
        //            varTransactiondate, varReferenceNumber, varEntryDate, varConsumptionTypeID, varCustomerID, varBranchID, varPaytermID, varGroupTCDID, varCurrencyID, varExchangeRate, varSalesPersonID, varBaseAmount, varTaxChargesAmount, varDiscountAmount, varNetAmount, varRemark, varReversalTransactionnumber, varReversalTransactiondate, varReversalRemark, varAutomaticNumberingSystem,
        //            out varItemRequestTransactionNumber, out varItemconsumptionID, out varItemConsumptionReferenceID,
        //            SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information,
        //            varAuthorize, varBarcodeNumber, varKitID);
        //}


        //[WebMethod]
        //public int MM_TItemKitReturn_Update
        //  (
        //   int varItemconsumptionID,
        //  int varReferenceID,
        //  string varTransactionnumber,
        //  DateTime varTransactiondate,
        //  string varReferenceNumber,
        //  DateTime varEntryDate,
        //  int varCustomerID,
        //  int varBranchID,
        //  int varPaytermID,
        //  int varGroupTCDID,
        //  byte varCurrencyID,
        //  decimal varExchangeRate,
        //  int varSalesPersonID,
        //  decimal varBaseAmount,
        //  decimal varTaxChargesAmount,
        //  decimal varDiscountAmount,
        //  decimal varNetAmount,
        //  string varRemark,
        //  bool varAutomaticNumberingSystem,
        //  DataSet SQL_MyDataSet_Detail_Information,
        //  DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
        //  bool varAuthorize,
        //  int varKitID
        //  )
        //{
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
        //    return BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.Update(Session, varItemconsumptionID, varReferenceID, varTransactionnumber,
        //    varTransactiondate, varReferenceNumber, varEntryDate, varCustomerID, varBranchID, varPaytermID, varGroupTCDID, varCurrencyID, varExchangeRate, varSalesPersonID,
        //    varBaseAmount, varTaxChargesAmount, varDiscountAmount, varNetAmount, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, varAuthorize, varKitID);
        //}
        [WebMethod]
        public int Update_LotNumber_MM_TProduceItem(string TransactionNumber, string NewLotNumber, int varUserLoginId, string PreviousLotNumber)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProduceItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TProduceItem.Update_LotNumber_MM_TProduceItem(TransactionNumber, NewLotNumber, varUserLoginId, PreviousLotNumber);
        }

        [WebMethod]
        public int MM_TProduceItem_Insert
    (
         int varOrganizationUnitID,
          byte varStatusID,
          int varNumberingsystemID,
          string varTransactionnumber,
          DateTime varTransactiondate,
          DateTime varEntryDate,
          string varBarcodeNumber,
          int HeaderBarcodeID,
          int HeaderBarcodeDetailID,
          int HeaderBarcodeShelvesID,

          byte varCurrencyID,
          decimal varExchangeRate,

          string varRemark,

          bool varAutomaticNumberingSystem,
          out string varItemRequestTransactionNumber,
          out int varGenerateProduceItemID,
          out int varGenerateProduceItemReferenceID,
          DataSet SQL_MyDataSet_Detail_Information,
          bool varAuthorize,
          int varHeaderAvailableUnits,
          string varLotNumber
    )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProduceItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TProduceItem.Insert_ProduceItem(
                    Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionnumber,
                    varTransactiondate, varEntryDate, varBarcodeNumber, HeaderBarcodeID, HeaderBarcodeDetailID, HeaderBarcodeShelvesID,
                    varCurrencyID, varExchangeRate, varRemark, varAutomaticNumberingSystem,
                    out varItemRequestTransactionNumber, out varGenerateProduceItemID, out varGenerateProduceItemReferenceID,
                    SQL_MyDataSet_Detail_Information,
                    varAuthorize, varHeaderAvailableUnits, varLotNumber);
        }


        [WebMethod]
        public int MM_TProduceItem_Update
          (
            int varGenerateProduceItemID,
         int varReferenceID,
         string varTransactionnumber,
         DateTime varTransactiondate,

         DateTime varEntryDate,
         byte varCurrencyID,
         decimal varExchangeRate,
         string varRemark,
         bool varAutomaticNumberingSystem,
         DataSet SQL_MyDataSet_Detail_Information,
         bool varAuthorize,
         string varLotNumber
          )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProduceItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TProduceItem.Update_ProduceItem(Session, varGenerateProduceItemID, varReferenceID, varTransactionnumber,
            varTransactiondate, varEntryDate, varCurrencyID, varExchangeRate, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, varAuthorize, varLotNumber);
        }




        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TProduceItem_Search
           (

             int varOrganizationUnitID,
             int varProduceItemID,
             byte varStatusID,
             int varNumberingsystemID,
             string varTransactionnumber,
             DateTime varTransactiondate,
             DateTime varEntryDate,

             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter
           )
        {

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProduceItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TProduceItem.Search_ProduceItem(Session, varOrganizationUnitID, varProduceItemID, varStatusID,
                varNumberingsystemID, varTransactionnumber, varTransactiondate, varEntryDate, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet MM_TProduceItem_Search_Detail_Information
           (
               int varProduceItemdetailID,
               int varReferenceID,
               int varProduceItemID
           )
        {
            DataSet Sql_MyDataSet;
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProduceItem();
            Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TProduceItem.Search_Detail_Information_ProduceItem(Session, varProduceItemdetailID,
                varReferenceID, varProduceItemID);
            return Sql_MyDataSet;
        }

        //     [WebMethod]
        //     public DataSet MM_TOpenKitItem_Search_Detail_Information
        //(
        //    int varItemConsumptiondetailID,
        //    int varReferenceID,
        //    int varItemconsumptionID
        //)
        //     {
        //         DataSet Sql_MyDataSet;
        //         BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
        //         Sql_MyDataSet = BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.Search_Detail_Information_OpenKitItem(Session, varItemConsumptiondetailID,
        //             varReferenceID, varItemconsumptionID);
        //         return Sql_MyDataSet;
        //     }

        // [WebMethod]
        // public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TItemKitReturn_QuickSearch
        //(
        //    int varCompanyID,
        //    int varOrganizationUnitID,
        //    int varWarehouseID,
        //    int varItemRequestID,
        //    int varLoginReferenceID,
        //    byte varStatusID,
        //    string varTransactionnumber,
        //    short varRefDocSoftwaresubcomponentID,
        //    byte varSituationID,
        //    out SqlDataAdapter returnDataAdapter,
        //    out DataSet returnDataSet
        //)
        // {
        //     BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
        //     return BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.QuickSearch(Session,
        //          varCompanyID, varOrganizationUnitID, varWarehouseID, varItemRequestID, varLoginReferenceID,
        //          varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID,
        //          varSituationID, out returnDataAdapter, out returnDataSet);
        // }


        // [WebMethod]
        // public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TOpenKitItem_QuickSearch
        //(
        //    int varCompanyID,
        //    int varOrganizationUnitID,
        //    int varWarehouseID,
        //    int varItemRequestID,
        //    int varLoginReferenceID,
        //    byte varStatusID,
        //    string varTransactionnumber,
        //    short varRefDocSoftwaresubcomponentID,
        //    byte varSituationID,
        //    out SqlDataAdapter returnDataAdapter,
        //    out DataSet returnDataSet
        //)
        // {
        //     BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemKitReturn();
        //     return BL_MaterialManagement.MaterialManagement.ClsMM_TItemKitReturn.QuickSearch_OpenKitItem(Session,
        //          varCompanyID, varOrganizationUnitID, varWarehouseID, varItemRequestID, varLoginReferenceID,
        //          varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID,
        //          varSituationID, out returnDataAdapter, out returnDataSet);
        // }


        [WebMethod]
        public int MM_TProduceItem_Delete
    (int varProduceItemID,
     int varReferenceID)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProduceItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TProduceItem.Delete(varProduceItemID, varReferenceID);
        }


        [WebMethod]
        public string Chk_MM_ProduceItem_Check_Barcode
   (
          int varProduceItemID,
    int varReferenceID,
    int varSituationID,
    string varBarcodeNumber,
    DateTime TransactionDate
   )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProduceItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TProduceItem.MM_ProduceItem_Check_Barcode(
               varProduceItemID, varReferenceID, varSituationID,
                   varBarcodeNumber, TransactionDate
                );
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TProduceItem_QuickSearch
     (
         int varCompanyID,
         int varOrganizationUnitID,
         int varWarehouseID,
         int varItemRequestID,
         int varLoginReferenceID,
         byte varStatusID,
         string varTransactionnumber,
         short varRefDocSoftwaresubcomponentID,
         byte varSituationID,
         out SqlDataAdapter returnDataAdapter,
         out DataSet returnDataSet
     )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TProduceItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_TProduceItem.QuickSearch_MM_TProduceItem(Session,
                 varCompanyID, varOrganizationUnitID, varWarehouseID, varItemRequestID, varLoginReferenceID,
                 varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID,
                 varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public byte MM_TProduceItem_SavingValidations
          (
             int varOrganizationUnitID
          )
        {

            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            return 0;
        }






        #endregion

        #region RemoveImagePath

        [WebMethod]
        public int MM_MItem_Remove_ImagePath(string ItemCode)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.MM_MItem_Remove_ImagePath(ItemCode);//varDivisionID, 
        }

        #endregion

        #region UpdateImagePath

        [WebMethod]
        public int MM_MItem_Update_ImagePath(string ItemCode, string VirtualPath, string PhysicalPath)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.MM_MItem_Update_ImagePath(ItemCode, VirtualPath, PhysicalPath);//varDivisionID, 
        }
        #endregion
        #region MM_MItemConfiguration
        public int MM_MItem_Configuration(int ItemId, string LocationStorageId, int LoginUserID,
            string varBasicUDIDI, string varUDIDI, int varProductTypeID, string varDescriptionOfGoods)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.MM_MItem_Configuration(ItemId, LocationStorageId, LoginUserID,
                  varBasicUDIDI, varUDIDI, varProductTypeID, varDescriptionOfGoods);
        }
        public string GetSelectedStorageLocationId(int IntemId)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.GetSelectedStorageLocationId(IntemId);
        }
        #endregion


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_MM_MItemConfiguration
            (
            int varItemID,

            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            return BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Search_MM_MItemConfiguration(Session, varItemID, out returnDataSet, out returnDataAdapter);
        }

    }
}

