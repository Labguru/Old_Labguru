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
    /// Summary description for Controlling
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class WS_Controlling : System.Web.Services.WebService
    {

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

        #region Ctrl_MProfitCenterGroup

        [WebMethod]
        public int Ctrl_MProfitCenter_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                short varCreatedbyID,
                short varModifyByID,
                bool varManualNumberingtype,
                out string varProfitCenterCode
            )
        {

            BL_Controlling.Controlling.Initialize_ClsCtrl_MProfitCenterGroup();
            return BL_Controlling.Controlling.ClsCtrl_MProfitCenterGroup.Insert
                (
                     (short)varSoftwareSubComponentID,
                     varOrganizationLanguageID,
                     varLoginLanguageID,
                     varCode,
                     varDescription,
                     varCreatedbyID,
                     varModifyByID,
                     varManualNumberingtype,
                     out varProfitCenterCode
                );
        }

        [WebMethod]
        public int Ctrl_MProfitCenter_Update
            (
                int varProfitCenterID,
                string varCode,
                string varDescription,
                short varModifyByID
            )
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MProfitCenterGroup();
            return BL_Controlling.Controlling.ClsCtrl_MProfitCenterGroup.Update
                (
                    varProfitCenterID,
                    varCode,
                    varDescription,
                    varModifyByID
                );
        }

        [WebMethod]
        public int Ctrl_MProfitCenter_Delete
            (
                int varProfitCenterID
            )
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MProfitCenterGroup();
            return BL_Controlling.Controlling.ClsCtrl_MProfitCenterGroup.Delete
                (
                    varProfitCenterID
                );
        }

        [WebMethod]
        public DataSet Ctrl_MProfitCenter_Search
            (
                int varProfitCenterID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,

                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet Sql_MyDataSet;
            BL_Controlling.Controlling.Initialize_ClsCtrl_MProfitCenterGroup();
            Sql_MyDataSet = BL_Controlling.Controlling.ClsCtrl_MProfitCenterGroup.Search
                (
                  varProfitCenterID,
                  varLoginLanguageID,
                  varCode,
                  varDescription,
                  out returnDataAdapter
                );
            return Sql_MyDataSet;
        }

        #endregion

        #region Ctrl_MCostCenterGroup

        [WebMethod]
        public int Ctrl_MCostCenterGroup_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varCostCenterGroupCode)
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MCostCenterGroup();
            return BL_Controlling.Controlling.ClsCtrl_MCostCenterGroup.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varCostCenterGroupCode);
        }

        [WebMethod]
        public int Ctrl_MCostCenterGroup_Update
            (int varCostCenterGroupID,
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MCostCenterGroup();
            return BL_Controlling.Controlling.ClsCtrl_MCostCenterGroup.Update(Session, varCostCenterGroupID, varCode, varDescription, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int Ctrl_MCostCenterGroup_Delete
            (int varCostCenterGroupID)
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MCostCenterGroup();
            return BL_Controlling.Controlling.ClsCtrl_MCostCenterGroup.Delete(varCostCenterGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Ctrl_MCostCenterGroup_Search
            (
                string varCode,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Controlling.Controlling.Initialize_ClsCtrl_MCostCenterGroup();
            return BL_Controlling.Controlling.ClsCtrl_MCostCenterGroup.Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CTRL_MCostCenterGroup_QuickSearch
            (
                string varCodeDescription,
                int varCostCenterGroupID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MCostCenterGroup();
            return BL_Controlling.Controlling.ClsCtrl_MCostCenterGroup.QuickSearch(Session, varCodeDescription, varCostCenterGroupID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region CTRL_MCostCenter

        [WebMethod]
        public int CTRL_MCostCenter_Insert
            (
                string varCode,
                string varDescription,
                int varCostCenterGroupID,
                int varParentCostCenterID,
                int varControllingAreaID,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
                int varEmployeeID,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varItemGroupCode,
                out int varItemGroupID,
                DataSet SQL_MyDataSet_Detail_Information,
                int varCityGroupID)
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MCostCenter();
            return BL_Controlling.Controlling.ClsCtrl_MCostCenter.Insert(Session, varCode, varDescription, varCostCenterGroupID, varParentCostCenterID, varControllingAreaID, varIsPrimary, varAutomaticNumberingSystem, varEmployeeID, SQL_MyDataSet_LanguageSetting_Information, out varItemGroupCode, out varItemGroupID, SQL_MyDataSet_Detail_Information, varCityGroupID);
        }

        [WebMethod]
        public int CTRL_MCostCenter_Update
            (
               int varCostCenterID,
                string varCode,
                string varDescription,
                int varCostCenterGroupID,
                int varParentCostCenterID,
                int varControllingAreaID,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
                int varEmployeeID,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                 DataSet SQL_MyDataSet_Detail_Information,
                  int varCityGroupID,
                  bool IsDeactivate)
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MCostCenter();
            return BL_Controlling.Controlling.ClsCtrl_MCostCenter.Update(Session, varCostCenterID, varCode, varDescription, varCostCenterGroupID, varParentCostCenterID, varControllingAreaID, varIsPrimary, varAutomaticNumberingSystem, varEmployeeID, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information, varCityGroupID, IsDeactivate);
        }

        [WebMethod]
        public int CTRL_MCostCenter_Delete
            (int varItemGroupID)
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MCostCenter();
            return BL_Controlling.Controlling.ClsCtrl_MCostCenter.Delete(varItemGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CTRL_MCostCenter_Search
            (
                string varCode,
                string varDescription,
                int varCostCenterGroupID,
                int varParentCostCenterID,
                int varControllingAreaID,
                bool varIsPrimary,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MCostCenter();
            return BL_Controlling.Controlling.ClsCtrl_MCostCenter.Search(Session, varCode, varDescription, varCostCenterGroupID, varParentCostCenterID, varControllingAreaID, varIsPrimary, varShowAll, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet Search_Detail_Information
       (
          int varCostcenteID
       )
        {
            DataSet Sql_MyDataSet;
            BL_Controlling.Controlling.Initialize_ClsCtrl_MCostCenter();
            Sql_MyDataSet = BL_Controlling.Controlling.ClsCtrl_MCostCenter.Search_Detail_Information(varCostcenteID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CTRL_MCostCenter_QuickSearch
            (
                string varCodeDescription,
                int varCostCenterID,
                int varParentCostCenterID,
                    int varCompanyID,
                    int varControllingAreaID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MCostCenter();
            return BL_Controlling.Controlling.ClsCtrl_MCostCenter.QuickSearch(Session, varCodeDescription, varCostCenterID, varParentCostCenterID, varCompanyID, varControllingAreaID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_CostCenter_IsMapped
            (
               int varCostCenterID
            )
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MCostCenter();
            return BL_Controlling.Controlling.ClsCtrl_MCostCenter.Check_CostCenter_IsMapped(varCostCenterID);
        }

        [WebMethod]
        public byte Check_CTRL_MCostCenter_Parent_Available
            (
               int varCostCenterID,
               int varNewParentCostCenterID
            )
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MCostCenter();
            return BL_Controlling.Controlling.ClsCtrl_MCostCenter.Check_CTRL_MCostCenter_Parent_Available(varCostCenterID, varNewParentCostCenterID);
        }

        [WebMethod]
        public byte Check_CTRL_tcostcenter_hierarchychange
            (
              int varFromParentCostCenterID,
                int varToParentCostCenterID,
                int varCostCenterID,
                DateTime varTransactionDate,
                byte varSituationID
            )
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MCostCenter();
            return BL_Controlling.Controlling.ClsCtrl_MCostCenter.Check_CTRL_tcostcenter_hierarchychange(varFromParentCostCenterID, varToParentCostCenterID, varCostCenterID, varTransactionDate, varSituationID);
        }



        #endregion

        #region Ctrl_TChangeCostCenterHierarchy

        [WebMethod]
        public int Ctrl_TChangeCostCenterHierarchy_Insert
            (
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCostCenterID,
                int varFromParentCostCenterID,
                int varToParentCostCenterID,
                string varRemark,
                int varControllingAreaID,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varCostCenterHierarchyTransactionNumber
                )
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_TChangeCostCenterHierarchy();
            return BL_Controlling.Controlling.ClsCtrl_TChangeCostCenterHierarchy.Insert(Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varCostCenterID,
                varFromParentCostCenterID, varToParentCostCenterID, varRemark, varControllingAreaID, varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varCostCenterHierarchyTransactionNumber);
        }

        [WebMethod]
        public int Ctrl_TChangeCostCenterHierarchy_Update
            (
               int varCostCenterHierarchyID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCostCenterID,
                int varFromParentCostCenterID,
                int varToParentCostCenterID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varFromAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_TChangeCostCenterHierarchy();
            return BL_Controlling.Controlling.ClsCtrl_TChangeCostCenterHierarchy.Update(Session, varCostCenterHierarchyID, varReferenceID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate,
                varCostCenterID, varFromParentCostCenterID, varToParentCostCenterID, varRemark, varAutomaticNumberingSystem, varFromAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int Ctrl_TChangeCostCenterHierarchy_Delete
            (int varCostCenterHierarchyID,
            int varReferenceID)
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_TChangeCostCenterHierarchy();
            return BL_Controlling.Controlling.ClsCtrl_TChangeCostCenterHierarchy.Delete(varCostCenterHierarchyID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Ctrl_TChangeCostCenterHierarchy_Search
            (
                int varCostCenterHierarchyID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCostCenterID,
                int varFromParentCostCenterID,
                int varToParentCostCenterID,
                string varRemark,
                int varControllingAreaID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_TChangeCostCenterHierarchy();
            return BL_Controlling.Controlling.ClsCtrl_TChangeCostCenterHierarchy.Search(Session, varCostCenterHierarchyID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varCostCenterID, varFromParentCostCenterID, varToParentCostCenterID, varRemark, varControllingAreaID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Ctrl_TChangeCostCenterHierarchy_QuickSearch
            (
               int varCompanyID,
                int varOrganizationUnitID,
                int varCostCenterHierarchyID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
                )
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_TChangeCostCenterHierarchy();
            return BL_Controlling.Controlling.ClsCtrl_TChangeCostCenterHierarchy.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varCostCenterHierarchyID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public byte Ctrl_TChangeCostCenterHierarchy_SavingValidations
            (
                //int varOrganizationUnitID,
                int varFromParentCostCenterID,
                int varToParentCostCenterID,
                int varCostCenterID,
                DateTime varTransactionDate,
                byte varSituationID
            )
        {
            //BL_Logistic.Logistic.Initialize_ClsLO_MOrganizationUnit();
            BL_Controlling.Controlling.Initialize_ClsCtrl_TChangeCostCenterHierarchy();

            //if (BL_Logistic.Logistic.ClsLO_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve;
            //}

            byte returnVal = BL_Controlling.Controlling.ClsCtrl_TChangeCostCenterHierarchy.Check_CTRL_TCostCenter_HierarchyChange(varFromParentCostCenterID, varToParentCostCenterID, varCostCenterID, varTransactionDate, varSituationID);
            switch (returnVal)
            {
                case (byte)BL_Common.Common.Enum_SituationID.One:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
                    }
                case (byte)BL_Common.Common.Enum_SituationID.Two:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
                    }
                case (byte)BL_Common.Common.Enum_SituationID.Three:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
                    }
            }

            return 0;
        }

        [WebMethod]
        public DataSet Ctrl_TChangeCostCenterHierarchy_Search_Detail_Information
            (
                int varCostCenterHierarchyDetailID,
                int varCostCenterHierarchyID,
                int varReferenceID,
                int varOrganizationUnit
            )
        {
            DataSet Sql_MyDataSet = null;
            BL_Controlling.Controlling.Initialize_ClsCtrl_TChangeCostCenterHierarchy();
            Sql_MyDataSet = BL_Controlling.Controlling.ClsCtrl_TChangeCostCenterHierarchy.Search_Detail_Information(Session,
                                 varCostCenterHierarchyDetailID, varCostCenterHierarchyID, varReferenceID, varOrganizationUnit);
            return Sql_MyDataSet;
        }

        #endregion

        #region Ctrl_MControllingArea

        [WebMethod]
        public int Ctrl_MControllingArea_Insert
            (
                string varCode,
                string varDescription,
                bool varDeactivate,
                bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_LanguageSetting_Information,int varOrganizationUnitID,
                out string varControllingAreaCode
            )
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MControllingArea();
            return BL_Controlling.Controlling.ClsCtrl_MControllingArea.Insert(Session, varCode, varDescription, varDeactivate, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, varOrganizationUnitID, out varControllingAreaCode);
        }

        [WebMethod]
        public int Ctrl_MControllingArea_Update
            (
                int varControllingAreaID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                bool varAutomaticNumberingSystem,
             DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MControllingArea();
            return BL_Controlling.Controlling.ClsCtrl_MControllingArea.Update(Session, varControllingAreaID, varCode, varDescription, varDeactivate, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int Ctrl_MControllingArea_Delete
            (int varControllingAreaID)
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MControllingArea();
            return BL_Controlling.Controlling.ClsCtrl_MControllingArea.Delete(varControllingAreaID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Ctrl_MControllingArea_Search
            (
                string varCode,
                string varDescription,
                bool varDeactivate,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Controlling.Controlling.Initialize_ClsCtrl_MControllingArea();
            return BL_Controlling.Controlling.ClsCtrl_MControllingArea.Search(Session, varCode, varDescription, varDeactivate, varShowAll, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Ctrl_MControllingArea_QuickSearch
            (
                int varControllingAreaID,
                string varCodeDescription,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Controlling.Controlling.Initialize_ClsCtrl_MControllingArea();
            return BL_Controlling.Controlling.ClsCtrl_MControllingArea.QuickSearch(Session, varControllingAreaID, varCodeDescription, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Ctrl_MControllingArea_IsDeactivate
        (int varControllingAreaID)
        {
            BL_Controlling.Controlling.Initialize_ClsCtrl_MControllingArea();
            return BL_Controlling.Controlling.ClsCtrl_MControllingArea.Ctrl_MControllingArea_IsDeactivate(varControllingAreaID);
        }

        #endregion
    }
}
