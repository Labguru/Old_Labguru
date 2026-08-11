using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;

namespace WS_DentaSoft
{
    /// <summary>
    /// Summary description for WS_Finance
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class WS_Finance : System.Web.Services.WebService
    {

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


        #region FI_ACC_MAccountGroup
        //Checked
        [WebMethod]
        public int FI_ACC_MAccountGroup_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginLanguageID,
            string varCode,
            string varDescription,
            string varLegacycode,
            int varChartofaccountID,
            int varParentgroupID,
            string varParticular,
            bool varPreExist,
            int varCreatedByID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            out string varAccountGroupCode)
        {

            BL_Finance.Finance.Initialize_ClsFI_ACC_MAccountGroup();
            return BL_Finance.Finance.ClsFI_ACC_MAccountGroup.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varLegacycode, varChartofaccountID, varParentgroupID, varParticular, varPreExist, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varAccountGroupCode);
        }

        [WebMethod]
        public int FI_ACC_MAccountGroup_Update
            (int varAccountGroupID,
            string varCode,
            string varDescripiton,
            string varLegacycode,
            int varChartofaccountID,
            int varParentgroupID,
            string varParticular,
            bool varPreExist,
            int varModifyByID,
            bool varAutomaticNumberingSystem
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MAccountGroup();
            return BL_Finance.Finance.ClsFI_ACC_MAccountGroup.Update(varAccountGroupID, varCode, varDescripiton, varLegacycode, varChartofaccountID, varParentgroupID, varParticular, varPreExist, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int FI_ACC_MAccountGroup_Delete
            (int varAccountGroupID, int varChartofaccountID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MAccountGroup();
            return BL_Finance.Finance.ClsFI_ACC_MAccountGroup.Delete(varAccountGroupID, varChartofaccountID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MAccountGroup_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            string varCode,
            string varDescription,
            int varChartofaccountID,
            string varLegacyCode,
            int varParentgroupID,
            string varParticular,
            bool varIsPrimary,
            bool varIsLastNode,
            bool varShowAll,
            bool varForQuickSearch,
            int varExcludeAccountGroupID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            //DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MAccountGroup();
            return BL_Finance.Finance.ClsFI_ACC_MAccountGroup.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varCode, varDescription, varChartofaccountID, varLegacyCode, varParentgroupID, varParticular, varIsPrimary, varIsLastNode, varShowAll, varForQuickSearch, varExcludeAccountGroupID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet FI_ACC_MAccountGroup_QuickSearch
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCodeDescription,
                int varChartOfAccountID,
                int varParentAccountGroup1ID,
                int varParentAccountGroup2ID,
                int varParentAccountGroup3ID,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MAccountGroup();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_MAccountGroup.QuickSearch(
                 (short)varSoftwareSubComponentID,
                 varOrganizationLanguageID,
                 varLoginLanguageID,
                 varCodeDescription,
                 varChartOfAccountID,
                 varParentAccountGroup1ID,
                 varParentAccountGroup2ID,
                 varParentAccountGroup3ID,
                out returnDataAdapter);
            return Sql_MyDataSet;
        }

        #endregion
        //GOkul Added
        #region MyRegion
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_MCompany_Currency_QuickSearch
            (
               string varCodeDescription,
                bool varDeactivate,
                bool varShowAll,
                int varChartOfAccountID,
                int varExcludeCompanyID,
                byte varCurrencyID,
                int varControllinAreaID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            //BL_Finance.Finance.Initialize_ClsFI_MCompany();
            return BL_Admin.Admin.ClsAdmin_MCompany.Company_Currency_QuickSearch(Session, varCodeDescription, varDeactivate, varShowAll, varChartOfAccountID, varExcludeCompanyID, varCurrencyID, varControllinAreaID, varSituationID, out returnDataSet, out returnDataAdapter);

        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_MCompany_QuickSearch
            (
                int varPurchasingOrganizationID,
                int varWarehouseID,
                string varCodeDescription,
                bool varDeactivate,
                bool varShowAll,
                int varChartOfAccountID,
                byte varNatureOfBusinessID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            // BL_Finance.Finance.Initialize_ClsFI_MCompany();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            //return  BL_Admin.Admin.ClsAdmin_MCompany
            return BL_Admin.Admin.ClsFI_MCompany.QuickSearch(Session, varPurchasingOrganizationID, varWarehouseID, varCodeDescription, varDeactivate, varShowAll, varChartOfAccountID, varNatureOfBusinessID, varSituationID, out returnDataSet, out returnDataAdapter);

        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_MChartOfAccount_QuickSearch
            (
                int varChartOfAccountID,
                string varCodeDescription,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Finance.Finance.Initialize_ClsFI_ChartOfAccount();

            return BL_Finance.Finance.ClsFI_ChartOfAccount.QuickSearch(Session, varChartOfAccountID, varCodeDescription, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }
        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_MCreditControlArea_Search
        //    (
        //        string varCode,
        //        string varDescription,
        //        byte varCurrencyID,
        //        bool varForQuickSearch,
        //        out DataSet returnDataSet,
        //        out SqlDataAdapter returnDataAdapter)
        //{

        //    BL_Finance.Finance.Initialize_ClsFI_CreditControlArea();
        //    BL_Admin.Admin.Initialize_ClsFI_CreditControlArea();
        //    return BL_Finance.Finance.clsFI_CreditControlArea.Search(Session, varCode, varDescription, varCurrencyID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        //}
        #endregion


        //


        #region FI_ACC_MBankCashAccountDefinition

        [WebMethod]
        public int FI_ACC_MBankCashAccountDefinition_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                byte varCurrencyID,
                int varChartOfAccountID,
                int varBankCashAccountID,
                bool varIsCashAccount,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                //DataSet SQL_MyDataSet_Detail_Information,
                out string varBankCashAccountDefinitionCode,
                out int varBankCashAccountDefinitionID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MBankCashAccountDefinition();
            return BL_Finance.Finance.ClsFI_ACC_MBankCashAccountDefinition.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCurrencyID, varChartOfAccountID, varBankCashAccountID, varIsCashAccount, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, out varBankCashAccountDefinitionCode, out varBankCashAccountDefinitionID);
        }

        [WebMethod]
        public int FI_ACC_MBankCashAccountDefinition_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varBankCashAccountDefinitionID,
                string varCode,
                string varDescription,
                byte varCurrencyID,
                int varChartOfAccountID,
                int varBankCashAccountID,
                bool varIsCashAccount,
                int varModifyByID,
                bool varAutomaticNumberingSystem
            //DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MBankCashAccountDefinition();
            return BL_Finance.Finance.ClsFI_ACC_MBankCashAccountDefinition.Update((short)varSoftwareSubComponentID, varBankCashAccountDefinitionID, varCode, varDescription, varCurrencyID, varChartOfAccountID, varBankCashAccountID, varIsCashAccount, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int FI_ACC_MBankCashAccountDefinition_Delete
            (int varBankCashAccountDefinitionID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MBankCashAccountDefinition();
            return BL_Finance.Finance.ClsFI_ACC_MBankCashAccountDefinition.Delete(varBankCashAccountDefinitionID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MBankCashAccountDefinition_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            string varCode,
            string varDescription,
            byte varCurrencyID,
            int varChartOfAccountID,
            int varBankCashAccountID,
            bool varIsCashAccount,
            bool varForQuickSearch,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            //DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MBankCashAccountDefinition();
            return BL_Finance.Finance.ClsFI_ACC_MBankCashAccountDefinition.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varCurrencyID, varChartOfAccountID, varBankCashAccountID, varIsCashAccount, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        //[WebMethod]
        //public bool Check_FI_MCompany_Deactivate
        //    (
        //       int varCompanyID
        //    )
        //{
        //    bool retValue;
        //    BL_Finance.Finance.Initialize_ClsFI_MCompany();
        //    retValue = BL_Finance.Finance.ClsFI_MCompany.Check_FI_MCompany_Deactivate(varCompanyID);
        //    return retValue;
        //}

        [WebMethod]
        //Admin_Muser_companyorganizationunit_search
        public DataSet FI_ACC_MBankCashAccountDefinition_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
               int varBankCashAccountDefinitionID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MBankCashAccountDefinition();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_MBankCashAccountDefinition.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varBankCashAccountDefinitionID);
            return Sql_MyDataSet;
        }
        //[WebMethod]
        //public bool Check_FI_MCompany_Deactivate
        //    (
        //       int varCompanyID
        //    )
        //{
        //    bool retValue;
        //    BL_Finance.Finance.Initialize_ClsFI_MCompany();
        //    retValue = BL_Finance.Finance.ClsFI_MCompany.Check_FI_MCompany_Deactivate(varCompanyID);
        //    return retValue;
        //}

        [WebMethod]
        public bool FI_MChartOfAccount_IsDeactivate
        (int varChartofAccountID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ChartOfAccount();
            return BL_Finance.Finance.ClsFI_ChartOfAccount.FI_MChartOfAccount_IsDeactivate(varChartofAccountID);
        }
        #endregion

        #region FI_ACC_MChartOfAccount

        [WebMethod]
        public int FI_ACC_MChartOfAccount_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varChartofaccountCode
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MChartOfAccount();
            return BL_Finance.Finance.ClsFI_ACC_MChartOfAccount.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, out varChartofaccountCode);
        }

        [WebMethod]
        public int FI_ACC_MChartOfAccount_Update
            (
                int varChartofaccountID,
                string varCode,
                string varDescription,
                int varModifyByID,
                bool varAutomaticNumberingSystem

            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MChartOfAccount();
            return BL_Finance.Finance.ClsFI_ACC_MChartOfAccount.Update(varChartofaccountID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int FI_ACC_MChartOfAccount_Delete
            (int varChartofaccountID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MChartOfAccount();
            return BL_Finance.Finance.ClsFI_ACC_MChartOfAccount.Delete(varChartofaccountID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MChartOfAccount_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MChartOfAccount();
            return BL_Finance.Finance.ClsFI_ACC_MChartOfAccount.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool FI_ACC_MChartOfAccount_Check_For_Existing_ChartofAccount
            (
               int varChartofAccountID
            )
        {
            bool retValue;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MChartOfAccount();
            retValue = BL_Finance.Finance.ClsFI_ACC_MChartOfAccount.Check_For_Existing_ChartofAccount(varChartofAccountID);
            return retValue;
        }

        #endregion

        #region FI_Acc_MCustomerGroupAccountDefination

        [WebMethod]
        public int FI_Acc_MCustomerGroupAccountDefination_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLanguageID,
                string varCode,
                string varDescription,
                int varNumberingsystemID,
                bool varOneTimeCustomer,
                int varCreatedByID,
                int varModificationByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varCustomerAccountDefinationCode)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MCustomerGroupAccountDefination();
            return BL_Finance.Finance.ClsFI_ACC_MCustomerGroupAccountDefination.Insert(Session, (short)varSoftwareSubComponentID, varLanguageID, varCode, varDescription, varNumberingsystemID, varOneTimeCustomer, varCreatedByID, varModificationByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varCustomerAccountDefinationCode);
        }

        [WebMethod]
        public int FI_Acc_MCustomerGroupAccountDefination_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varCustomerAccountDefinationID,
                string varCode,
                string varDescription,
                int varNumberingsystemID,
                bool varOneTimeCustomer,
                int varModificationByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MCustomerGroupAccountDefination();
            return BL_Finance.Finance.ClsFI_ACC_MCustomerGroupAccountDefination.Update(Session, (short)varSoftwareSubcomponentID, varCustomerAccountDefinationID, varCode, varDescription, varNumberingsystemID, varOneTimeCustomer, varModificationByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int FI_Acc_MCustomerGroupAccountDefination_Delete
            (int varCustomerAccountDefinationID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MCustomerGroupAccountDefination();
            return BL_Finance.Finance.ClsFI_ACC_MCustomerGroupAccountDefination.Delete(varCustomerAccountDefinationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_Acc_MCustomerGroupAccountDefination_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
            byte varOrganizationLanguageID,
            byte varLanguageID,
            string varCode,
            string varDescription,
            int varNumberingsystemID,
            bool varOneTimeCustomer,
            bool varShowAll,
            bool varForQuickSearch,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MCustomerGroupAccountDefination();
            return BL_Finance.Finance.ClsFI_ACC_MCustomerGroupAccountDefination.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLanguageID, varCode, varDescription, varNumberingsystemID, varOneTimeCustomer, varShowAll, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        //Admin_Muser_companyorganizationunit_search
        public DataSet FI_Acc_MCustomerGroupAccountDefination_Search_Detail_Information
            (byte varOrganizationLanguageID,
                byte varLoginLanguageID,
               int varCustomerGroupAccount
            )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MCustomerGroupAccountDefination();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_MCustomerGroupAccountDefination.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageID, varCustomerGroupAccount);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool FI_Acc_MCustomerGroupAccountDefination_One_Time_Customer
            (
               int varCustomerGroupAccount
            )
        {
            bool retValue;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MCustomerGroupAccountDefination();
            retValue = BL_Finance.Finance.ClsFI_ACC_MCustomerGroupAccountDefination.One_Time_Customer(varCustomerGroupAccount);
            return retValue;
        }

        [WebMethod]
        public bool FI_Acc_MCustomerGroupAccountDefination_Check_MCustomerGroupAccountDefination_IsMapped
            (
                int varCustomerGroupAccountDefinationID
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MCustomerGroupAccountDefination();
            return BL_Finance.Finance.ClsFI_ACC_MCustomerGroupAccountDefination.Check_MCustomerGroupAccountDefination_IsMapped(varCustomerGroupAccountDefinationID);
        }
        #endregion

        #region Acc_MGeneralLedgerAccount
        [WebMethod]
        public int Acc_MGeneralLedgerAccount_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varChartofaccountID,
                int varAccountGroupID,
                string varCode,
                string varDescription,
                string varLegacyCode,
                byte varControlAccountTypeID,
                byte varPostingAccountTypeID,
                bool varPreExist,
                string varParticulars,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varGeneralLedgerAccountCode,
                out int varGeneralLedgerAccountID,
               string varGSTNumber,
               string varPANNumber, int varMISAccountGroupID,
            string varSelectedReportNameList
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            return BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varChartofaccountID, varAccountGroupID, varCode, varDescription, varLegacyCode, varControlAccountTypeID, varPostingAccountTypeID, varPreExist, varParticulars, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, out varGeneralLedgerAccountCode, out varGeneralLedgerAccountID, varGSTNumber, varPANNumber, varMISAccountGroupID, varSelectedReportNameList);
        }

        [WebMethod]
        public int Acc_MGeneralLedgerAccount_Update
            (int varGeneralLedgerAccountID,
                int varChartofaccountID,
                int varAccountGroupID,
                string varCode,
                string varDescription,
                string varLegacyCode,
                byte varControlAccountTypeID,
                byte varPostingAccountTypeID,
                string varParticulars,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                string varGSTNumber,
                string varPANNumber, int varMISAccountGroupID,
            string varSelectedReportNameList)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            return BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Update(varGeneralLedgerAccountID, varChartofaccountID, varAccountGroupID, varCode, varDescription, varLegacyCode, varControlAccountTypeID, varPostingAccountTypeID, varParticulars, varModifyByID, varAutomaticNumberingSystem, varGSTNumber, varPANNumber, varMISAccountGroupID, varSelectedReportNameList);
        }

        [WebMethod]
        public int Acc_MGeneralLedgerAccount_Delete
            (int varGeneralLedgerAccountID,
            string varSelectedReportNameList)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            return BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Delete(varGeneralLedgerAccountID, varSelectedReportNameList);
        }


        [WebMethod]
        public bool Acc_MGeneralLedgerAccount_Check_Parent_Child_Relation
            (
                int varAccountGroupID,
                int varChartOfAccountID,
                int varControlAccountTypeID
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            return BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Parent_Child_Relation(varAccountGroupID, varChartOfAccountID, varControlAccountTypeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Acc_MGeneralLedgerAccount_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varChartofaccountID,
                int varAccountGroupID,
                string varCode,
                string varDescription,
                string varLegacyCode,
                byte varControlAccountTypeID,
                byte varPostingAccountTypeID,
                string varParticulars,
                bool varForQuickSearch,
                byte varExcludeControlAccountTypeID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            return BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varChartofaccountID, varAccountGroupID, varCode, varDescription, varLegacyCode, varControlAccountTypeID, varPostingAccountTypeID, varParticulars, varForQuickSearch, varExcludeControlAccountTypeID, out returnDataSet, out returnDataAdapter);
        }
        //rupesh


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful GetMapping_GenrealLedgerAccount
     (

         int varGenrealLedgerAccountID,
         out DataSet returnDataSet,
         out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            return BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.GetMapping_GenrealLedgerAccount_search(varGenrealLedgerAccountID, out returnDataSet, out returnDataAdapter);
        }




        [WebMethod]
        public DataSet Acc_MGeneralLedgerAccount_QuickSearch
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            int varCompanyID,
            string varCodeDescription,
            int varChartOfAccountID,
            byte varControlAccountTypeID,
            bool varParentWise,
            int varParentAccountGroup1ID,
            int varParentAccountGroup2ID,
            int varParentAccountGroup3ID,
            // out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.QuickSearch(
                 (short)varSoftwareSubComponentID,
                 varOrganizationLanguageID,
                 varLoginLanguageID,
                 varCompanyID,
                 varCodeDescription,
                 varChartOfAccountID,
                 varControlAccountTypeID,
                 varParentWise,
                 varParentAccountGroup1ID,
                 varParentAccountGroup2ID,
                 varParentAccountGroup3ID,
                //out returnDataSet,
                out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Acc_MGeneralLedgerAccount_QuickSearch_New
           (
           int varCompanyID,
           string varCodeDescription,
           int varChartOfAccountID,
           byte varControlAccountTypeID,
           byte varSituationID,
           out SqlDataAdapter returnDataAdapter,
           int varOrganizationUnitID,
            int varLoginRoleID,
            int varLoginUserID)
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.QuickSearch_New(
                 varCompanyID,
                 varCodeDescription,
                 varChartOfAccountID,
                 varControlAccountTypeID,
                 varSituationID,
                out returnDataAdapter,
                varOrganizationUnitID,
                 varLoginRoleID,
                 varLoginUserID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Acc_MGeneralLedgerAccount_Bank_CashQuickSearch
    (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
    byte varOrganizationLanguageID,
    byte varLoginLanguageID,
    int varCompanyID,
    string varCodeDescription,
    int varChartOfAccountID,
    byte varControlAccountTypeID,
    bool varParentWise,
    int varAccountDefinationUsageTypeID,
    int varSituationID,
    out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.QuickSearch_Bank_Cash(
                 (short)varSoftwareSubComponentID,
                 varOrganizationLanguageID,
                 varLoginLanguageID,
                 varCompanyID,
                 varCodeDescription,
                 varChartOfAccountID,
                 varControlAccountTypeID,
                 varParentWise,
                 varAccountDefinationUsageTypeID,
                 varSituationID,
                out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool FI_ACC_MGeneralLedgerAccount_Check_GeneralLedgerAccount_Mapped
            (
               int varGeneralLedgerAccountID
            )
        {
            bool retValue;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            retValue = BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_GeneralLedgerAccount_Mapping(varGeneralLedgerAccountID);
            return retValue;
        }

        [WebMethod]
        public bool Check_FI_ACC_ControlAccountType_GeneralLedger_Exists
            (
               byte varControlAccountTypeID,
            int varChartOfAccountID,
            int varExcludeGeneralLedgerAccountID
            )
        {
            bool retValue;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            retValue = BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_FI_ACC_ControlAccountType_GeneralLedger_Exists(varControlAccountTypeID, varChartOfAccountID, varExcludeGeneralLedgerAccountID);
            return retValue;
        }


        [WebMethod]
        public bool Check_Accountdefination_GL
            (
                int varReferenceID,
                byte varCurrencyID,
                short varSoftwaresubcomponentID,
                byte varOneTimeRegularID,
                int varModuleID,
                DateTime varTransactionDate,
                int varPageOrganizationUnitID
            )
        {

            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            return BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varReferenceID, varCurrencyID, varSoftwaresubcomponentID, varOneTimeRegularID, varModuleID, varTransactionDate, varPageOrganizationUnitID);
        }
        [WebMethod]
        public bool Check_UsageGeleralLedgerAccountExists
        (
            DateTime varTransactionDate,
            int varAccountDefinationUsageTypeID,
            int varOrganizationUnitID
            
        )
        {

            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            return BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Check_UsageGeleralLedgerAccountExists(varTransactionDate, varAccountDefinationUsageTypeID, varOrganizationUnitID);
        }


        [WebMethod]
        public decimal Reverify_Debit_Credit_Amount
            (
            int ModuleReferenceID,
            int ModuleID,
            int ModuleSoftwareSubComponentID,
            string RefDocNumber
            )
        {

            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            return BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Reverify_Debit_Credit_Amount(
                 ModuleReferenceID, ModuleID, ModuleSoftwareSubComponentID, RefDocNumber
                );
        }


        [WebMethod]
        public decimal Get_document_amount
           (
            int varModuleSoftwaresubcomponentID,
            int varModuleID,
            int varModuleReferenceID,
            int varModuleDetailID,
            decimal varModuleAmount,
            int varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varRefDocDetailID,
            decimal varRefDocAmount,
            DateTime varAsOnDate
           )
        {

            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount();
            return BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount.Get_document_amount(Session, varModuleSoftwaresubcomponentID, varModuleID, varModuleReferenceID,
             varModuleDetailID, varModuleAmount, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varRefDocAmount,
             varAsOnDate);

        }


        #endregion

        # region FI_ACC_MGeneralLedgerAccount_CompanyConfiguration

        [WebMethod]
        public int FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varGeneralLedgerAccountID,
                int varCompanyID,
                byte varCurrencyID,
                bool varBlockForPosting,
                bool varOnlyBalanceInLocalCurrency, bool varCostCentermandatory,
                int varCreatedbyID,
                int varModifyByID,
                int varLoginReferenceID,
                bool varEmployeeMandatory,
                DataSet SQL_MyDataSet_DetailInformation
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount_CompanyConfiguration();
            return BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount_CompanyConfiguration.Insert((short)varSoftwareSubComponentID, varGeneralLedgerAccountID, varCompanyID, varCurrencyID, varBlockForPosting, varOnlyBalanceInLocalCurrency, varCostCentermandatory, varCreatedbyID, varModifyByID, varLoginReferenceID, varEmployeeMandatory, SQL_MyDataSet_DetailInformation);
        }

        [WebMethod]
        public int FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varGeneralLedgerAccountID,
                int varCompanyID,
                byte varCurrencyID,
                bool varBlockForPosting,
                bool varOnlyBalanceInLocalCurrency,
                bool varCostCentermandatory,
                int varModifyByID,
                int varLoginReferenceID,
                bool varEmployeeMandatory,
                DataSet SQL_MyDataSet_DetailInformation
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount_CompanyConfiguration();
            return BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount_CompanyConfiguration.Update((short)varSoftwareSubComponentID, varGeneralLedgerAccountID, varCompanyID, varCurrencyID, varBlockForPosting, varOnlyBalanceInLocalCurrency, varCostCentermandatory, varModifyByID, varLoginReferenceID, varEmployeeMandatory, SQL_MyDataSet_DetailInformation);
        }

        [WebMethod]
        public int FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Delete
            (int varGeneralLedgerAccountID,
                int varCompanyID
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount_CompanyConfiguration();
            return BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount_CompanyConfiguration.Delete(varGeneralLedgerAccountID, varCompanyID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varGeneralLedgerAccountID,
                int varCompanyID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount_CompanyConfiguration();
            return BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount_CompanyConfiguration.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varGeneralLedgerAccountID, varCompanyID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Search_Detail_Information
            (
                int varGeneralLedgerAccountID,
                int varCompanyID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount_CompanyConfiguration();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount_CompanyConfiguration.Search_Detail_Information(varGeneralLedgerAccountID, varCompanyID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Check_GeneralLedgerAccount_Company_Mapped
            (
               int varGeneralLedgerAccountID,
               int varCompanyID
            )
        {
            bool retValue;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount_CompanyConfiguration();
            retValue = BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount_CompanyConfiguration.Check_GeneralLedger_Company_Used(varGeneralLedgerAccountID, varCompanyID);
            return retValue;
        }

        [WebMethod]
        public int FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Save_Detail_Information
        (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varGeneralLedgerAccountID,
            int varCompanyID,
            short varCreatedByID,
            short varModifyByID,
            int varLoginReferenceID,
            DataSet SQL_MyDataSet_Detail_Information,
            int a)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGeneralLedgerAccount_CompanyConfiguration();
            return BL_Finance.Finance.ClsFI_ACC_MGeneralLedgerAccount_CompanyConfiguration.Save_Detail_Information((short)varSoftwareSubComponentID, varGeneralLedgerAccountID, varCompanyID, varCreatedByID, varModifyByID, varLoginReferenceID, SQL_MyDataSet_Detail_Information, null, null);
        }

        #endregion

        #region FI_ACC_MGroupTCDDetail

        [WebMethod]
        public int FI_ACC_MGroupTCDDetail_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               byte varLanguageID,
               string varCode,
               string varDescription,
               bool varDeactivate,
               int varCreatedbyID,
               int varModifyByID,
               bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information,
               out string varGroupTCDCode)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            return BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Insert((short)varSoftwareSubComponentID, varLanguageID, varCode, varDescription, varDeactivate, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varGroupTCDCode);

        }

        [WebMethod]
        public int FI_ACC_MGroupTCDDetail_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varGroupTCDID,
           string varCode,
           string varDescription,
           bool varDeactivate,
           int varModifyByID,
            bool varAutomaticNumberingSystem,
           DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            return BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Update((short)varSoftwareSubComponentID, varGroupTCDID, varCode, varDescription, varDeactivate, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);

        }

        [WebMethod]
        public int FI_ACC_MGroupTCDDetail_Delete
            (int varGroupTCDCodeID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            return BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Delete(varGroupTCDCodeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MGroupTCDDetail_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
           byte varOrganizationLanguageID,
           byte varLoginLanguageID,
           string varCode,
           string varDescription,
           bool varDeactivate,
           bool varShowall,
           bool varForQuickSearch,
           out DataSet returnDataSet,
           out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            return BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varDeactivate, varShowall, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        //Admin_Muser_companyorganizationunit_search
        public DataSet FI_ACC_MGroupTCDDetail_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               byte varOrganizationLanguageID,
               byte varLoginLanguageID,
               int varGroupTCDID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MGroupTCDDetail();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_MGroupTCDDetail.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varGroupTCDID);
            return Sql_MyDataSet;
        }

        #endregion

        #region ACC_MPayTerm

        [WebMethod]
        public int FI_ACC_MPayTerm_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varDuedays,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varPayterrmCode,
                out int varPaytermID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPayTerm();
            return BL_Finance.Finance.ClsFI_ACC_MPayTerm.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varDuedays, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varPayterrmCode, out varPaytermID);
        }

        [WebMethod]
        public int FI_ACC_MReports_GeneralLedgerAccount
           (
              int varGeneralLedgerAccountID,
               string varSelectedReportList,
               short varCreatedByID,
               short varModifyByID,
               int varTypeID

               )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPayTerm();
            return BL_Finance.Finance.ClsFI_ACC_MPayTerm.Insert_MReports_GeneralLedgerAccount(
                varGeneralLedgerAccountID, varSelectedReportList, varCreatedByID, varModifyByID, varTypeID);
        }







        [WebMethod]
        public int FI_ACC_MPayTerm_Update
            (int varPaytermID,
                string varCode,
                string varDescription,
                int varDuedays,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPayTerm();
            return BL_Finance.Finance.ClsFI_ACC_MPayTerm.Update(varPaytermID, varCode, varDescription, varDuedays, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int FI_ACC_MPayTerm_Delete
            (int varAlloyID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPayTerm();
            return BL_Finance.Finance.ClsFI_ACC_MPayTerm.Delete(varAlloyID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MPayTerm_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPayTerm();
            return BL_Finance.Finance.ClsFI_ACC_MPayTerm.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region FI_Acc_MSupplierGroupAccountDefination

        [WebMethod]
        public int FI_Acc_MSupplierGroupAccountDefination_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLanguageID,
                string varCode,
                string varDescription,
                int varNumberingsystemDetailID,
                bool varOneTimeSupplier,
                int varCreatedByID,
                int varModificationByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varSupplierAccountDefinationCode)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MSupplierGroupAccountDefination();
            return BL_Finance.Finance.ClsFI_ACC_MSupplierGroupAccountDefination.Insert(Session, (short)varSoftwareSubComponentID, varLanguageID, varCode, varDescription, varNumberingsystemDetailID, varOneTimeSupplier, varCreatedByID, varModificationByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varSupplierAccountDefinationCode);
        }

        [WebMethod]
        public int FI_Acc_MSupplierGroupAccountDefination_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varSupplierAccountDefinationID,
                string varCode,
                string varDescription,
                int varNumberingsystemDetailID,
                bool varOneTimeSupplier,
                int varModificationByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MSupplierGroupAccountDefination();
            return BL_Finance.Finance.ClsFI_ACC_MSupplierGroupAccountDefination.Update(Session, (short)varSoftwareSubcomponentID, varSupplierAccountDefinationID, varCode, varDescription, varNumberingsystemDetailID, varOneTimeSupplier, varModificationByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int FI_Acc_MSupplierGroupAccountDefination_Delete
            (int varSupplierAccountDefinationID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MSupplierGroupAccountDefination();
            return BL_Finance.Finance.ClsFI_ACC_MSupplierGroupAccountDefination.Delete(varSupplierAccountDefinationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_Acc_MSupplierGroupAccountDefination_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
            byte varOrganizationLanguageID,
            byte varLanguageID,
            string varCode,
            string varDescription,
            int varNumberingsystemDetailID,
            bool varOneTimeSupplier,
            bool varShowAll,
            bool varForQuickSearch,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MSupplierGroupAccountDefination();
            return BL_Finance.Finance.ClsFI_ACC_MSupplierGroupAccountDefination.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLanguageID, varCode, varDescription, varNumberingsystemDetailID, varOneTimeSupplier, varShowAll, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        //Admin_Muser_companyorganizationunit_search
        public DataSet FI_Acc_MSupplierGroupAccountDefination_Search_Detail_Information
            (byte varOrganizationLanguageID,
                byte varLoginLanguageID,
               int varSupplierGroupAccountDefinationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MSupplierGroupAccountDefination();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_MSupplierGroupAccountDefination.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageID, varSupplierGroupAccountDefinationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        //Admin_Muser_companyorganizationunit_search
        public bool FI_Acc_MSupplierGroupAccountDefination_One_Time_Supplier
            (
               int varSupplierGroupAccount
            )
        {
            bool retValue;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MSupplierGroupAccountDefination();
            retValue = BL_Finance.Finance.ClsFI_ACC_MSupplierGroupAccountDefination.One_Time_Supplier(varSupplierGroupAccount);
            return retValue;
        }
        [WebMethod]

        public bool FI_Acc_MSupplierGroupAccountDefination_Check_MSupplierGroupAccountDefination_IsMapped
            (
                int varSupplierGroupAccountDefinationID
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MSupplierGroupAccountDefination();
            return BL_Finance.Finance.ClsFI_ACC_MSupplierGroupAccountDefination.Check_MSupplierGroupAccountDefination_IsMapped(varSupplierGroupAccountDefinationID);
        }
        #endregion

        #region FI_ACC_MTCD

        [WebMethod]
        public int FI_ACC_MTCD_Insert
            (
                byte varStatusID,
                int varParentTCDID,
                byte varTCDTaxCategoryID,
                byte varTCDSubCategoryID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                byte varTCDTypeID,
                byte varAmendmentNo,
                byte varTCDBasisID,
                byte varTCDAppliedOnID,
                byte varTCDAccountRuleID,
                bool varIsFixed,
                byte varCalculationTypeID,
                bool varHasEffectOnNetRate,
                bool varSupplierIsMandatory,
                decimal varValue,
                byte varRoundTypeID,
                bool varSlabBased,
                byte varSlabBasisID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_TCDSlabDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAmend,
                bool varAuthorize,
                bool varExcludefromReport,
                out string varTCDCode,
                out int varTCDID,
                out int varOutPutParentTCDID,
                bool varCalculateGST
                )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCD();
            return BL_Finance.Finance.ClsFI_ACC_MTCD.Insert(Session, varStatusID, varParentTCDID, varTCDTaxCategoryID, varTCDSubCategoryID, varCode, varDescription, varDeactivate, varTCDTypeID, varAmendmentNo, varTCDBasisID, varTCDAppliedOnID, varTCDAccountRuleID, varIsFixed, varCalculationTypeID, varHasEffectOnNetRate, varSupplierIsMandatory, varValue, varRoundTypeID, varSlabBased, varSlabBasisID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_TCDSlabDetail_Information, SQL_MyDataSet_LanguageSetting_Information, varAmend, varAuthorize, varExcludefromReport, out varTCDCode, out varTCDID, out varOutPutParentTCDID, varCalculateGST);
        }

        [WebMethod]
        public int FI_ACC_MTCD_Update
            (
                int varTCDID,
                int varParentTCDID,
                byte varTCDTaxCategoryID,
                byte varTCDSubCategoryID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                byte varTCDTypeID,
                byte varTCDBasisID,
                byte varTCDAppliedOnID,
                byte varTCDAccountRuleID,
                bool varIsFixed,
                byte varCalculationTypeID,
                bool varHasEffectOnNetRate,
                bool varSupplierIsMandatory,
                decimal varValue,
                byte varRoundTypeID,
                bool varSlabBased,
                byte varSlabBasisID,
                string varRemark,
                bool varExcludefromReport,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_TCDSlabDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize, bool varCalculateGST
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCD();
            return BL_Finance.Finance.ClsFI_ACC_MTCD.Update(Session, varTCDID, varParentTCDID, varTCDTaxCategoryID, varTCDSubCategoryID, varCode, varDescription, varDeactivate, varTCDTypeID, varTCDBasisID, varTCDAppliedOnID, varTCDAccountRuleID, varIsFixed, varCalculationTypeID, varHasEffectOnNetRate, varSupplierIsMandatory, varValue, varRoundTypeID, varSlabBased, varSlabBasisID, varRemark, varExcludefromReport, varAutomaticNumberingSystem, varUpdateReferenceData, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_TCDSlabDetail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize, varCalculateGST);
        }

        [WebMethod]
        public int FI_ACC_MTCD_Delete
            (int varTCDID, int varParentTCDID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCD();
            return BL_Finance.Finance.ClsFI_ACC_MTCD.Delete(varTCDID, varParentTCDID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MTCD_Search
            (
                int varTCDID,
                byte varStatusID,
                byte varTCDTaxCategoryID,
                byte varTCDSubCategoryID,
                string varCode,
                string varDescription,
                byte varTCDTypeID,
                byte varAmendmentNo,
                bool varAmendmentWise,
                byte varTCDBasisID,
                byte varTCDAppliedOnID,
                byte varTCDAccountRuleID,
                byte varCalculationTypeID,
                string varRemark,
                bool varDeactivate,
                bool varShowAll,
                int varExcludeTCDID,
                //bool varExcludefromReport,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCD();
            return BL_Finance.Finance.ClsFI_ACC_MTCD.Search(Session, varTCDID, varStatusID, varTCDTaxCategoryID, varTCDSubCategoryID, varCode, varDescription, varTCDTypeID, varAmendmentNo, varAmendmentWise, varTCDBasisID, varTCDAppliedOnID, varTCDAccountRuleID, varCalculationTypeID, varRemark, varDeactivate, varShowAll, varExcludeTCDID, out returnDataSet, out returnDataAdapter);

        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MTCD_QuickSearch
            (
                string varDescription,
                byte varTCDTypeID,
                byte varTCDBasisID,
                byte varTCDAppliedOnID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCD();
            return BL_Finance.Finance.ClsFI_ACC_MTCD.QuickSearch(Session, varDescription, varTCDTypeID, varTCDBasisID, varTCDAppliedOnID, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet FI_ACC_MTCD_Search_Detail_Information
            (
            int varTCDID)
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCD();
            Sql_MyDataSet = Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_MTCD.Search_Detail_Information(Session, varTCDID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MTCD_QuickSearch
            (
                int varParentTCDID,
                int varTCDID,
                string varCodeDescription,
                byte varTCDTypeID,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCD();
            return BL_Finance.Finance.ClsFI_ACC_MTCD.QuickSearch(Session, varParentTCDID, varTCDID, varCodeDescription, varTCDTypeID, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region FI_TYearEndProcess
        [WebMethod]
        public DataSet FI_TYearEndProcess_Search
        (
            int varFinancialYearID,
            int varCompanyID
        )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_varClsFI_TYearEndProcess();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_TYearEndProcess.Search_Detail_Information(Session, varFinancialYearID, varCompanyID);
            return Sql_MyDataSet;
        }

        public int FI_TYearEndProcess_Save_Detail_Information
        (
            int varOldFinancialYearID,
            int varNewFinancialYearID,
            int varNewPayrollCalendarID,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            BL_Finance.Finance.Initialize_varClsFI_TYearEndProcess();
            return BL_Finance.Finance.ClsFI_TYearEndProcess.Save_Detail_Information(Session, varOldFinancialYearID, varNewFinancialYearID, varNewPayrollCalendarID,
            SQL_MyDataSet_Detail_Information);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_FI_TYearEndProcess
        (
            int varOldFinancialYearID,
            int varNewFinancialYearID,
            int varCompanyID,
            out bool varValid,
            out byte varOutPutSituationID,
            out string varReturnCurrencyISOCode
        )
        {
            BL_Finance.Finance.Initialize_varClsFI_TYearEndProcess();
            return BL_Finance.Finance.ClsFI_TYearEndProcess.Check_FI_TYearEndProcess(varOldFinancialYearID, varNewFinancialYearID, varCompanyID,
            out varValid, out varOutPutSituationID, out varReturnCurrencyISOCode);
        }

        #endregion

        #region FI_ACC_MTCDAccountDefination

        [WebMethod]
        public int FI_ACC_MTCDAccountDefination_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varParentTCDID,
                int varCreatedbyID,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information,
                out int varTCDAccountDefinationID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCDAccountDefination();
            return BL_Finance.Finance.ClsFI_ACC_MTCDAccountDefination.Insert(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varParentTCDID, varCreatedbyID, varModifyByID, SQL_MyDataSet_Detail_Information, out varTCDAccountDefinationID);
        }

        [WebMethod]
        public int FI_ACC_MTCDAccountDefination_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varTCDAccountDefinationID,
                int varParentTCDID,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCDAccountDefination();
            return BL_Finance.Finance.ClsFI_ACC_MTCDAccountDefination.Update(Session, (short)varSoftwareSubComponentID, varTCDAccountDefinationID, varParentTCDID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int FI_ACC_MTCDAccountDefination_Delete
            (int varTCDAccountDefinationID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCDAccountDefination();
            return BL_Finance.Finance.ClsFI_ACC_MTCDAccountDefination.Delete(varTCDAccountDefinationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MTCDAccountDefination_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varParentTCDID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCDAccountDefination();
            return BL_Finance.Finance.ClsFI_ACC_MTCDAccountDefination.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varParentTCDID, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        //Admin_Muser_companyorganizationunit_search
        public DataSet FI_ACC_MTCDAccountDefination_Search_Detail_Information
            (
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varTCDAccountDefinationDetailID,
                int varTCDAccountDefinationID,
                int varLogingChartOfAccountID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCDAccountDefination();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_MTCDAccountDefination.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageid, varTCDAccountDefinationDetailID, varTCDAccountDefinationID, varLogingChartOfAccountID);
            return Sql_MyDataSet;
        }

        #endregion

        #region FI_ACC_MTCDSlabDetail

        [WebMethod]
        public int FI_ACC_MTCDSlabDetail_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLanguageID,
            int varTCDID,
            byte varTCDSlabBasisID,
            short varCreatedbyID,
            short varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information,
            out int varTCDSlabID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCDSlabDetail();
            return BL_Finance.Finance.ClsFI_ACC_MTCDSlabDetail.Insert((short)varSoftwareSubComponentID, varLanguageID, varTCDID, varTCDSlabBasisID, varCreatedbyID, varModifyByID, SQL_MyDataSet_Detail_Information, out varTCDSlabID);
        }

        [WebMethod]
        public int FI_ACC_MTCDSlabDetail_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
           int varTCDSlabID,
            int varTCDID,
            byte varTCDSlabBasisID,
            short varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCDSlabDetail();
            return BL_Finance.Finance.ClsFI_ACC_MTCDSlabDetail.Update((short)varSoftwareSubComponentID, varTCDSlabID, varTCDID, varTCDSlabBasisID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int FI_ACC_MTCDSlabDetail_Delete
            (int varTCDSlabID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCDSlabDetail();
            return BL_Finance.Finance.ClsFI_ACC_MTCDSlabDetail.Delete(varTCDSlabID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MTCDSlabDetail_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            int varTCDID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCDSlabDetail();
            return BL_Finance.Finance.ClsFI_ACC_MTCDSlabDetail.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varTCDID, out returnDataSet, out returnDataAdapter);
        }
        [WebMethod]
        public DataSet FI_ACC_MTCDSlabDetail_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
           byte varOrganizationLanguageID,
           byte varLanguageID,
           int varTCDSlabID)
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MTCDSlabDetail();
            Sql_MyDataSet = Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_MTCDSlabDetail.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLanguageID, varTCDSlabID);
            return Sql_MyDataSet;
        }


        #endregion

        #region FI_ACC_MVoucherSetting
        [WebMethod]
        public int FI_ACC_MVoucherSetting_Insert
        (short varSoftwareSubComponentID,
         short varVoucherTypeSoftwareSubComponentID,
         bool varRequiredBankInstrumentInfo,
         bool varOnlyBankandCashAccount,
         int varCreatedbyID,
         int varModifyByID,
         out int varVoucherSettingID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MVoucherSetting();
            return BL_Finance.Finance.ClsFI_ACC_MVoucherSetting.Insert((short)varSoftwareSubComponentID, varVoucherTypeSoftwareSubComponentID, varRequiredBankInstrumentInfo, varOnlyBankandCashAccount, varCreatedbyID, varModifyByID, out varVoucherSettingID);

        }

        [WebMethod]
        public int FI_ACC_MVoucherSetting_Update
            (int varVoucherSettingID,
            short varVoucherTypeSoftwareSubComponentID,
            bool varRequiredBankInstrumentInfo,
            bool varOnlyBankandCashAccount,
            int varModifyByID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MVoucherSetting();
            return BL_Finance.Finance.ClsFI_ACC_MVoucherSetting.Update(varVoucherSettingID, varVoucherTypeSoftwareSubComponentID, varRequiredBankInstrumentInfo, varOnlyBankandCashAccount, varModifyByID);

        }

        [WebMethod]
        public int FI_ACC_MVoucherSetting_Delete
            (int varVoucherSettingID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MVoucherSetting();
            return BL_Finance.Finance.ClsFI_ACC_MVoucherSetting.Delete(varVoucherSettingID);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MVoucherSetting_Search
            (short varSoftwareSubComponentID,
             byte varOrganizationLanguageID,
             byte varLoginLanguageid,
             int varVoucherSettingID,
             short varVoucherTypeSoftwareSubComponentID,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MVoucherSetting();
            return BL_Finance.Finance.ClsFI_ACC_MVoucherSetting.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varVoucherSettingID, varVoucherTypeSoftwareSubComponentID, out returnDataSet, out returnDataAdapter);

        }

        #endregion

        #region FI_ACC_TContra

        [WebMethod]
        public int FI_ACC_TContra_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
             int varReferenceID,
            byte varLanguageID,
            int varNumberingsystemID,
            string varContraNo,
            DateTime varContraDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            string varParticulars,
            short varCreatedbyID,
            short varModifyByID,
            bool varAutomaticNumberingSystem,
            out string varOutPutContraNo,
            out int varContraID,
            DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TContra();
            return BL_Finance.Finance.ClsFI_ACC_TContra.Insert((short)varSoftwareSubComponentID, varReferenceID,
            varLanguageID, varNumberingsystemID, varContraNo, varContraDate, varReferenceEntryNo, varReferenceEntryDate,
            varParticulars, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, out varOutPutContraNo,
            out varContraID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int FI_ACC_TContra_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varContraID,
            int varReferenceID,
            string varContraNo,
            DateTime varContraDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            string varParticulars,
            short varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TContra();
            return BL_Finance.Finance.ClsFI_ACC_TContra.Update((short)varSoftwareSubComponentID, varContraID,
            varReferenceID, varContraNo, varContraDate, varReferenceEntryNo, varReferenceEntryDate, varParticulars,
            varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int FI_ACC_TContra_Delete
            (int varContraID, int varReferenceID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TContra();
            return BL_Finance.Finance.ClsFI_ACC_TContra.Delete(varContraID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TContra_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            short varLoginUserID,
            int varContraID,
            int varNumberingsystemID,
            int varReferenceID,
            string varContraNo,
            DateTime varContraDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            string varParticulars,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TContra();
            return BL_Finance.Finance.ClsFI_ACC_TContra.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID,
            varLoginLanguageid, varLoginUserID, varContraID, varNumberingsystemID, varReferenceID, varContraNo, varContraDate,
            varReferenceEntryNo, varReferenceEntryDate, varParticulars, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet FI_ACC_TContra_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varLoginUserid,
                int varContraDetailID,
                int varReferenceID,
                int varContraID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_TContra();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_TContra.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid,
            varLoginUserid, varContraDetailID, varReferenceID, varContraID);
            return Sql_MyDataSet;
        }


        #endregion

        #region FI_acc_mexchangerate

        [WebMethod]
        public int FI_acc_mexchangerate_Delete
            (
                 DateTime varAsOnDate,
                 int varFromCurrency,
                 int varToCurrency)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MExchangeRate();
            return BL_Finance.Finance.ClsFI_ACC_MExchangeRate.Delete(varAsOnDate, varFromCurrency, varToCurrency);
        }


        public int FI_acc_mexchangerate_Save
           (
               DateTime varAsOnDate,
               DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MExchangeRate();
            return BL_Finance.Finance.ClsFI_ACC_MExchangeRate.Save_Detail_Information(Session, varAsOnDate, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_acc_mexchangerate_Search
            (
                DateTime varAsOnDate,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Finance.Finance.Initialize_ClsFI_ACC_MExchangeRate();
            return BL_Finance.Finance.ClsFI_ACC_MExchangeRate.Search(Session, varAsOnDate, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Fi_Acc_mexchangerate_QuickSearch
            (DateTime varAsOnDate,
            int varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MExchangeRate();
            return BL_Finance.Finance.ClsFI_ACC_MExchangeRate.QuickSearch(Session, varAsOnDate, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DateTime Check_Get_ExchangeRate_AsOnDate_Latest
            (
            )
        {
            DateTime retValue;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MExchangeRate();
            retValue = BL_Finance.Finance.ClsFI_ACC_MExchangeRate.Check_Get_ExchangeRate_AsOnDate_Latest(Session);
            return retValue;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Fi_acc_mexchangerate_currency_QuickSearch
            (
            int varCurrencyID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Finance.Finance.Initialize_ClsFI_ACC_MExchangeRate();
            return BL_Finance.Finance.ClsFI_ACC_MExchangeRate.ExchangeRate_Currency_QuickSearch(Session, varCurrencyID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region FI_ACC_TCreateInitialBalances

        [WebMethod]
        public int FI_ACC_TCreateInitialBalances_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               int varReferenceID,
               byte varStatusID,
               int varCreatedbyID,
               int varModifyByID,
               DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TCreateInitialBalances();
            return BL_Finance.Finance.ClsFI_ACC_TCreateInitialBalances.Insert((short)varSoftwareSubComponentID, varReferenceID, varStatusID, varCreatedbyID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int FI_ACC_TCreateInitialBalances_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
              int varReferenceID,
                short varModifyByID,
                byte varStatusID,
                DataSet SQL_MyDataSet_Detail_Information
                )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TCreateInitialBalances();
            return BL_Finance.Finance.ClsFI_ACC_TCreateInitialBalances.Update((short)varSoftwareSubComponentID, varReferenceID, varModifyByID, varStatusID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int FI_ACC_TCreateInitialBalances_Delete
            (int varJournalVoucherID, int varReferenceID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TCreateInitialBalances();
            return BL_Finance.Finance.ClsFI_ACC_TCreateInitialBalances.Delete(varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TCreateInitialBalances_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varLoginUserID,
            int varLoginReferenceID,
            int varReferenceID,
            byte varStatusID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TCreateInitialBalances();
            return BL_Finance.Finance.ClsFI_ACC_TCreateInitialBalances.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserID, varLoginReferenceID, varReferenceID, varStatusID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet FI_ACC_TCreateInitialBalances_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varCompanyChartOfAccountID,
                int varLoginUserID,
                int varLoginReferenceID,
                int varAccountGroupID,
                int varStatus
            )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_TCreateInitialBalances();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_TCreateInitialBalances.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID,
                                varLoginLanguageid, varCompanyChartOfAccountID, varLoginUserID, varLoginReferenceID, varAccountGroupID, varStatus);
            return Sql_MyDataSet;
        }


        #endregion


        #region FI_ACC_TJournalVouchers

        [WebMethod]
        public int FI_ACC_TJournalVouchers_Insert
           (System.Web.SessionState.HttpSessionState Session,
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varReferenceID,
            byte varLoginLanguageID,
            short varVoucherTypeSoftwareSubComponentID,
            int varNumberingsystemDetailID,
            string varVoucherNo,
            DateTime varJournalVoucherDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            string varParticulars,
            short varCreatedByID,
            short varModifyByID,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            out string varJournalVoucherNo,
            out int varJournalvoucherID,
            out int varJournalvoucherReferenceID,
            int DocumentProcessID,
                string SourceEntry)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.Insert(Session, (short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varReferenceID, varLoginLanguageID, varVoucherTypeSoftwareSubComponentID, varNumberingsystemDetailID, varVoucherNo, varJournalVoucherDate, varReferenceEntryNo, varReferenceEntryDate, varParticulars, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varJournalVoucherNo, out varJournalvoucherID, out varJournalvoucherReferenceID, null,
                 DocumentProcessID, SourceEntry);
        }

        [WebMethod]
        public int FI_ACC_TJournalVouchers_Update
            (System.Web.SessionState.HttpSessionState Session,
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varJournalVoucherID,
            int varReferenceID,
            string varJournalVoucherNo,
            DateTime varJournalVoucherDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            string varParticulars,
            short varModifyByID,
            bool varAutomaticNumberingSystem,
            short varVoucherTypeSoftwareSubComponentID,
            DataSet SQL_MyDataSet_Detail_Information,
            int DocumentProcessID,
            string SourceEntry)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.Update(Session, (short)varSoftwareSubComponentID, varJournalVoucherID, varReferenceID, varJournalVoucherNo, varJournalVoucherDate, varReferenceEntryNo, varReferenceEntryDate, varParticulars, varModifyByID, varAutomaticNumberingSystem, varVoucherTypeSoftwareSubComponentID, SQL_MyDataSet_Detail_Information, null,
                 DocumentProcessID, SourceEntry);
        }

        [WebMethod]
        public int FI_ACC_TJournalVouchers_Delete
            (int varJournalVoucherID, int varReferenceID, int cmbVoucherType, int varLoginUserID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.Delete(varJournalVoucherID, varReferenceID, cmbVoucherType, varLoginUserID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TJournalVouchers_Search
        (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                short varLoginUserID,
                int varJournalVoucherID,
                int varReferenceID,
                short varVoucherTypeSoftwareSubComponentID,
                int varNumberingsystemDetailID,
                string varJournalVoucherNo,
                DateTime varJournalVoucherDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varParticulars,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, varJournalVoucherID, varReferenceID, varVoucherTypeSoftwareSubComponentID, varNumberingsystemDetailID, varJournalVoucherNo, varJournalVoucherDate, varReferenceEntryNo, varReferenceEntryDate, varParticulars, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TJournalVouchers_QuickSearch
(
        BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
        byte varOrganizationLanguageID,
        byte varLoginLanguageid,
        byte varLoginRoleTypeID,
        int varLoginOrganizationUnitID,
        short varLoginUserID,
        int varJournalVoucherID,
        int varReferenceID,
        short varVoucherTypeSoftwareSubComponentID,
        int varNumberingsystemDetailID,
        string varJournalVoucherNo,
        DateTime varJournalVoucherDate,
        string varReferenceEntryNo,
        DateTime varReferenceEntryDate,
        string varParticulars,
        int varSupplierID,
        out DataSet returnDataSet,
        out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.Search_QuickSearch((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, varJournalVoucherID, varReferenceID, varVoucherTypeSoftwareSubComponentID, varNumberingsystemDetailID, varJournalVoucherNo, varJournalVoucherDate, varReferenceEntryNo, varReferenceEntryDate, varParticulars, varSupplierID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public DataSet FI_ACC_TJournalVouchers_Search_Detail_Information
            (System.Web.SessionState.HttpSessionState Session,
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varLoginUserID,
                int varJournalVoucherDetailID,
                int varReferenceID,
                int varJournalVoucherID,
                short varVoucherTypeSoftwareSubComponentID,
                int varCopyfrom
            )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID,
                                varLoginLanguageid, varLoginUserID, varJournalVoucherDetailID, varReferenceID, varJournalVoucherID, varVoucherTypeSoftwareSubComponentID, varCopyfrom);
            return Sql_MyDataSet;
        }


        #endregion

        #region FI_ACC_TVoucher

        [WebMethod]
        public int FI_ACC_TVoucher_Insert
           (System.Web.SessionState.HttpSessionState Session,
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varReferenceID,
            byte varLoginLanguageID,
            short varVoucherTypeSoftwareSubComponentID,
            int varNumberingsystemDetailID,
            string varVoucherNo,
            DateTime varJournalVoucherDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            string varParticulars,
            int varCreatedByID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            out string varJournalVoucherNo,
            out int varJournalvoucherID,
            out int varJournalvoucherReferenceID,
            DataSet SQL_MyDataSet_CostCenterDetail_Information,
            int DocumentProcessID,
            string SourceEntry)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.Insert(Session, (short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varReferenceID, varLoginLanguageID, varVoucherTypeSoftwareSubComponentID, varNumberingsystemDetailID, varVoucherNo, varJournalVoucherDate, varReferenceEntryNo, varReferenceEntryDate, varParticulars, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varJournalVoucherNo, out varJournalvoucherID, out varJournalvoucherReferenceID, SQL_MyDataSet_CostCenterDetail_Information, DocumentProcessID,
            SourceEntry);
        }

        [WebMethod]
        public int FI_ACC_TVoucher_Update
            (System.Web.SessionState.HttpSessionState Session,
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varJournalVoucherID,
            int varReferenceID,
            string varJournalVoucherNo,
            DateTime varJournalVoucherDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            string varParticulars,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            short varVoucherTypeSoftwareSubComponentID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_CostCenterDetail_Information,
            int DocumentProcessID,
            string SourceEntry)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.Update(Session, (short)varSoftwareSubComponentID, varJournalVoucherID, varReferenceID, varJournalVoucherNo, varJournalVoucherDate, varReferenceEntryNo, varReferenceEntryDate, varParticulars, varModifyByID, varAutomaticNumberingSystem, varVoucherTypeSoftwareSubComponentID, SQL_MyDataSet_Detail_Information,
                SQL_MyDataSet_CostCenterDetail_Information,
             DocumentProcessID,
             SourceEntry);
        }

        [WebMethod]
        public string FI_ACC_TVoucher_Confirm_From_DataSet(System.Web.SessionState.HttpSessionState Session, int varJournalVoucherID, int varReferenceID, int varSituationID, string varSupplierNo, int ReceiptCategory, int cmbVoucherType, int varJournalVoucherDetailID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.Check_For_fi_acc_TVoucher(Session, varJournalVoucherID, varReferenceID, varSituationID, varSupplierNo, ReceiptCategory, cmbVoucherType, varJournalVoucherDetailID);
        }



        [WebMethod]
        public string Get_JVProvision_Validation()
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.Get_JVProvision_Validation();
        }

        [WebMethod]
        public int FI_ACC_TVoucher_Delete
            (int varJournalVoucherID, int varReferenceID, int cmbVoucherType, int varLoginUserID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.Delete(varJournalVoucherID, varReferenceID, cmbVoucherType, varLoginUserID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TVoucher_Search
        (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserID,
                int varJournalVoucherID,
                int varReferenceID,
                short varVoucherTypeSoftwareSubComponentID,
                int varNumberingsystemDetailID,
                string varJournalVoucherNo,
                DateTime varJournalVoucherDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varParticulars,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, varJournalVoucherID, varReferenceID, varVoucherTypeSoftwareSubComponentID, varNumberingsystemDetailID, varJournalVoucherNo, varJournalVoucherDate, varReferenceEntryNo, varReferenceEntryDate, varParticulars, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet FI_ACC_TVoucher_Search_Detail_Information
            (System.Web.SessionState.HttpSessionState Session,
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginUserID,
                int varJournalVoucherDetailID,
                int varReferenceID,
                int varJournalVoucherID,
                short varVoucherTypeSoftwareSubComponentID,
                int varFromCopy
            )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID,
                                varLoginLanguageid, varLoginUserID, varJournalVoucherDetailID, varReferenceID, varJournalVoucherID, varVoucherTypeSoftwareSubComponentID, varFromCopy);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Get_PP_MCustomer_detail
          (System.Web.SessionState.HttpSessionState Session,
              int varGeneralLedgerAccountID,
              int varCompanyID,
              int varSituationID,int varOrganizationUnitID
          )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.Get_PP_MCustomer_detail(Session, varGeneralLedgerAccountID, varCompanyID, varSituationID, varOrganizationUnitID);
            return Sql_MyDataSet;
        }
        #endregion







        #region FI_ACC_TJvprovision


        [WebMethod]
        public int FI_ACC_TJvprovision_Insert
           (System.Web.SessionState.HttpSessionState Session,
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varReferenceID,
            byte varLoginLanguageID,
            short varVoucherTypeSoftwareSubComponentID,
            int varNumberingsystemDetailID,
            string varVoucherNo,
            DateTime varJournalVoucherDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            string varParticulars,
            int varCreatedByID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            DateTime varReversalEntryDate,
            bool varchkReversalentry,
            string varoldVoucherNo,
            bool varIsReversal,
            out string varJournalVoucherNo,
            out int varJournalvoucherID,
            out int varJournalvoucherReferenceID,
            DataSet SQL_MyDataSet_CostCenterDetail_Information)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.FI_ACC_TJvprovision_Insert(Session, (short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varReferenceID, varLoginLanguageID, varVoucherTypeSoftwareSubComponentID, varNumberingsystemDetailID, varVoucherNo, varJournalVoucherDate, varReferenceEntryNo, varReferenceEntryDate, varParticulars, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, varReversalEntryDate, varchkReversalentry, varoldVoucherNo, varIsReversal, out varJournalVoucherNo, out varJournalvoucherID, out varJournalvoucherReferenceID, SQL_MyDataSet_CostCenterDetail_Information);
        }


        [WebMethod]
        public int FI_ACC_TJvprovision_Update
            (System.Web.SessionState.HttpSessionState Session,
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varJournalVoucherID,
            int varReferenceID,
            string varJournalVoucherNo,
            DateTime varJournalVoucherDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            string varParticulars,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            short varVoucherTypeSoftwareSubComponentID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_CostCenterDetail_Information)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.FI_ACC_TJvprovision_Update(Session, (short)varSoftwareSubComponentID, varJournalVoucherID, varReferenceID, varJournalVoucherNo, varJournalVoucherDate, varReferenceEntryNo, varReferenceEntryDate, varParticulars, varModifyByID, varAutomaticNumberingSystem, varVoucherTypeSoftwareSubComponentID, SQL_MyDataSet_Detail_Information,
                SQL_MyDataSet_CostCenterDetail_Information);
        }



        [WebMethod]
        public int FI_ACC_TJvprovision_Delete(int varJournalVoucherID, int varReferenceID, int cmbVoucherType)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.FI_ACC_TJvprovision_Delete(varJournalVoucherID, varReferenceID, cmbVoucherType);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TJvprovision_Search
        (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserID,
                int varJournalVoucherID,
                int varReferenceID,
                short varVoucherTypeSoftwareSubComponentID,
                int varNumberingsystemDetailID,
                string varJournalVoucherNo,
                DateTime varJournalVoucherDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varParticulars,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.FI_ACC_TJvprovision_Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, varJournalVoucherID, varReferenceID, varVoucherTypeSoftwareSubComponentID, varNumberingsystemDetailID, varJournalVoucherNo, varJournalVoucherDate, varReferenceEntryNo, varReferenceEntryDate, varParticulars, out returnDataSet, out returnDataAdapter);
        }
        public DataSet FI_ACC_TJvprovision_Search_Detail_Information
            (System.Web.SessionState.HttpSessionState Session,
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginUserID,
                int varJournalVoucherDetailID,
                int varReferenceID,
                int varJournalVoucherID,
                short varVoucherTypeSoftwareSubComponentID,
                bool varFromCopy,
                int varFromCopyVoucherType
            )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.FI_ACC_TJvprovision_Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID,
                                varLoginLanguageid, varLoginUserID, varJournalVoucherDetailID, varReferenceID, varJournalVoucherID, varVoucherTypeSoftwareSubComponentID, varFromCopy, varFromCopyVoucherType);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TJvprovision_QuickSearch
(
        BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
        byte varOrganizationLanguageID,
        byte varLoginLanguageid,
        byte varLoginRoleTypeID,
        int varLoginOrganizationUnitID,
        short varLoginUserID,
        int varJournalVoucherID,
        int varReferenceID,
        short varVoucherTypeSoftwareSubComponentID,
        int varNumberingsystemDetailID,
        string varJournalVoucherNo,
        DateTime varJournalVoucherDate,
        string varReferenceEntryNo,
        DateTime varReferenceEntryDate,
        string varParticulars,
        out DataSet returnDataSet,
        out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.FI_ACC_TJvprovision_QuickSearch((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserID, varJournalVoucherID, varReferenceID, varVoucherTypeSoftwareSubComponentID, varNumberingsystemDetailID, varJournalVoucherNo, varJournalVoucherDate, varReferenceEntryNo, varReferenceEntryDate, varParticulars, out returnDataSet, out returnDataAdapter);
        }













        #endregion
        #region FI_ACC_TRecurringVoucherTemplate

        [WebMethod]
        public int FI_ACC_TRecurringVoucherTemplate_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
              int varReferenceID,
                byte varLanguageID,
                int varNumberingsystemID,
                string varTemplateNo,
                string varTemplateDescription,
                byte varDurationID,
                int varRecuVoucNumberingsystemID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                string varParticulars,
                short varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varTemplateCode)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TRecurringVoucherTemplate();
            return BL_Finance.Finance.ClsFI_ACC_TRecurringVoucherTemplate.Insert((short)varSoftwareSubComponentID, varReferenceID,
            varLanguageID, varNumberingsystemID, varTemplateNo, varTemplateDescription, varDurationID, varRecuVoucNumberingsystemID,
            varEffectiveFrom, varEffectiveTo, varParticulars, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information,
           out varTemplateCode);
        }

        [WebMethod]
        public int FI_ACC_TRecurringVoucherTemplate_Update
           (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varRecurringVoucherID,
            int varReferenceID,
            string varTemplateNo,
            string varTemplateDescription,
            byte varDurationID,
            int varRecuVoucNumberingsystemID,
            DateTime varEffectiveFrom,
            DateTime varEffectiveTo,
            string varParticulars,
            short varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TRecurringVoucherTemplate();
            return BL_Finance.Finance.ClsFI_ACC_TRecurringVoucherTemplate.Update((short)varSoftwareSubComponentID, varRecurringVoucherID, varReferenceID, varTemplateNo, varTemplateDescription, varDurationID, varRecuVoucNumberingsystemID, varEffectiveFrom, varEffectiveTo, varParticulars, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int FI_ACC_TRecurringVoucherTemplate_Delete
            (int varRecurringVoucherID, int varReferenceID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TRecurringVoucherTemplate();
            return BL_Finance.Finance.ClsFI_ACC_TRecurringVoucherTemplate.Delete(varRecurringVoucherID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TRecurringVoucherTemplate_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
             byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varLoginUserid,
                int varRecurringVoucherID,
                int varReferenceID,
                int varNumberingsystemID,
                string varTemplateNo,
                string varTemplateDescription,
                byte varDurationID,
                int varRecuVoucNumberingsystemID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                string varParticulars,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TRecurringVoucherTemplate();
            return BL_Finance.Finance.ClsFI_ACC_TRecurringVoucherTemplate.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserid, varRecurringVoucherID, varReferenceID, varNumberingsystemID, varTemplateNo, varTemplateDescription, varDurationID, varRecuVoucNumberingsystemID, varEffectiveFrom, varEffectiveTo, varParticulars, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet FI_ACC_TRecurringVoucherTemplate_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varLoginUserID,
                int varRecurringVoucherDetailID,
                int varReferenceID,
                int varRecurringVoucherID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_TRecurringVoucherTemplate();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_TRecurringVoucherTemplate.Search_Detail_Information((short)varSoftwareSubComponentID, varOrganizationLanguageID,
                                varLoginLanguageid, varLoginUserID, varRecurringVoucherDetailID, varReferenceID, varRecurringVoucherID);
            return Sql_MyDataSet;
        }

        #endregion


        #region FI_ACC_MPurchaseAccountDefination

        [WebMethod]
        public int FI_ACC_MPurchaseAccountDefination_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginLanguageID,
            int varPurchaseTypeID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_DetailInformation
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPurchaseAccountDefination();
            return BL_Finance.Finance.ClsFI_ACC_MPurchaseAccountDefination.Save_Detail_Information((short)varSoftwareSubComponentID, varLoginLanguageID, varPurchaseTypeID, varCreatedByID, SQL_MyDataSet_DetailInformation);
        }


        [WebMethod]
        public DataSet FI_ACC_MPurchaseAccountDefination_Search
        (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varPurchaseTypeAccountDefinationID,
            int varPurchaseTypeID)
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPurchaseAccountDefination();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_MPurchaseAccountDefination.Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varPurchaseTypeAccountDefinationID, varPurchaseTypeID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int FI_ACC_MPurchaseAccountDefination_Delete
            (
                int varPurchaseTypeID,
                int varPurchaseTypeAccountDefinationID
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MPurchaseAccountDefination();
            return BL_Finance.Finance.ClsFI_ACC_MPurchaseAccountDefination.Delete(varPurchaseTypeID, varPurchaseTypeAccountDefinationID);
        }

        #endregion


        #region FI_ACC_TYearEndProcess
        [WebMethod]
        public DataSet FI_ACC_TYearEndProcess_Search
        (
            int varFinancialYearID,
            int varCompanyID
        )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_TYearEndProcess();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_TYearEndProcess.Search_Detail_Information(Session, varFinancialYearID, varCompanyID);
            return Sql_MyDataSet;
        }
        #endregion

        #region FI_ACC_TYearEndProcess
        [WebMethod]
        public DataSet FI_ACC_TYearEnd_Process
        (
            int varOldFinancialYearID,
            int varNewFinancialYearID,
            int varCompanyID,
            bool varYearclose,
            bool varConfirmYearend,
            int varModifyByID
        )
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_TYearEndProcess();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_TYearEndProcess.FI_ACC_TYearEnd_Process(Session, varOldFinancialYearID,
             varNewFinancialYearID, varCompanyID, varYearclose, varConfirmYearend, varModifyByID);
            return Sql_MyDataSet;
        }
        #endregion

        #region FI_acc_MItemAccountDefination

        [WebMethod]
        public int FI_acc_MItemAccountDefination_Insert
            (
                string varCode,
                string varDescription,
                bool varAdhocItem,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varItemAccountDefinationCode)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MItemAccountDefination();
            return BL_Finance.Finance.clsFI_ACC_MItemAccountDefination.Insert(Session, varCode, varDescription, varAdhocItem, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varItemAccountDefinationCode);
        }

        [WebMethod]
        public int FI_acc_MItemAccountDefination_Update
            (
            int varItemAccountDefinationID,
            string varCode,
            string varDescripiton,
            bool varAdhocItem,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MItemAccountDefination();
            return BL_Finance.Finance.clsFI_ACC_MItemAccountDefination.Update(Session, varItemAccountDefinationID, varCode, varDescripiton, varAdhocItem, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_acc_MItemAccountDefination_Delete
            (int varItemAccountDefinationCodeID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MItemAccountDefination();
            return BL_Finance.Finance.clsFI_ACC_MItemAccountDefination.Delete(varItemAccountDefinationCodeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_acc_MItemAccountDefination_Search
            (
            string varCode,
            string varDescription,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Finance.Finance.Initialize_ClsFI_ACC_MItemAccountDefination();
            return BL_Finance.Finance.clsFI_ACC_MItemAccountDefination.Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet FI_acc_MItemAccountDefination_Search_Detail_Information
               (
                    int varItemAccountDefinationDetailID,
                     int varItemAccountDefinationID)
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MItemAccountDefination();
            Sql_MyDataSet = BL_Finance.Finance.clsFI_ACC_MItemAccountDefination.Search_Detail_Information(Session, varItemAccountDefinationDetailID, varItemAccountDefinationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MItemAccountDefination_QuickSearch
            (
                string varCodeDescription,
                bool varAdhocItem,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MItemAccountDefination();
            return BL_Finance.Finance.clsFI_ACC_MItemAccountDefination.QuickSearch(Session, varCodeDescription, varAdhocItem, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        //[WebMethod]
        //public bool Check_Accountdefination_GL
        //  (
        //    short varRefDocSoftwareSubComponentID,
        //    int varRefDocID,
        //    int varReferenceID,
        //    byte varCurrencyID,
        //    byte varOneTimeRegularID,
        //    DateTime varTransactionDate,
        //    byte varAccountDefinationUsageTypeID,
        //    byte varCreditDebitID,
        //    byte varSituationID
        //  )
        //{
        //    bool retValue;
        //    BL_Finance.Finance.Initialize_ClsACC_MGeneralLedgerAccount();
        //    retValue = BL_Finance.Finance.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(varRefDocSoftwareSubComponentID, varRefDocID, varReferenceID, varCurrencyID, varOneTimeRegularID, varTransactionDate, varAccountDefinationUsageTypeID, varCreditDebitID, varSituationID);
        //    return retValue;
        //}

        [WebMethod]
        public bool FI_Acc_MItemGroupAccountDefination_One_Time_Item
            (
               int varItemAccountDefinationID
            )
        {
            bool retValue;
            BL_Finance.Finance.Initialize_ClsFI_ACC_MItemAccountDefination();
            retValue = BL_Finance.Finance.clsFI_ACC_MItemAccountDefination.One_Time_Item(varItemAccountDefinationID);
            return retValue;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MSupplierGroupAccountDefination_QuickSearch
            (
                int varSupplierAccountDefinationID,
                string varCodeDescription,
                bool varOneTimeSupplier,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MItemAccountDefination();
            return BL_Finance.Finance.clsFI_ACC_MItemAccountDefination.QuickSearch(Session, varSupplierAccountDefinationID, varCodeDescription, varOneTimeSupplier, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #region FI_Acc_MPostingAccountDefination
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_Acc_MPostingAccountDefination_Search_Detail_Information
            (
                int varPostingAccountDefinationID,
                byte varControlAccountTypeID,
                byte varPostingAccountTypeID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Finance.Finance.Initialize_ClsFI_Acc_MPostingAccountDefination();
            return BL_Finance.Finance.ClsFI_Acc_MPostingAccountDefination.Search_Detail_Information(Session, varPostingAccountDefinationID, varControlAccountTypeID,
            varPostingAccountTypeID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public int FI_Acc_MPostingAccountDefination_Save
            (
                byte varControlAccountTypeID,
                byte varPostingAccountTypeID,
                bool varCheckDeleteID,
            DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Finance.Finance.Initialize_ClsFI_Acc_MPostingAccountDefination();
            return BL_Finance.Finance.ClsFI_Acc_MPostingAccountDefination.Save_Detail_Information(Session, varControlAccountTypeID, varPostingAccountTypeID, varCheckDeleteID,
            SQL_MyDataSet_Detail_Information);
        }
        #endregion



        #endregion


        [WebMethod]
        public DataSet Fi_acc_TPageLockingSystem_Search
        (byte varOrganizationLanguageID, byte varLoginLanguageID)
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFi_acc_tPageLockingSystem();
            Sql_MyDataSet = BL_Finance.Finance.ClsFi_acc_tPageLockingSystem.Search(varOrganizationLanguageID, varLoginLanguageID);
            return Sql_MyDataSet;
        }
        public DataSet Fi_acc_TPageLockingSystem_USer_Search()
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFi_acc_tPageLockingSystem();
            Sql_MyDataSet = BL_Finance.Finance.ClsFi_acc_tPageLockingSystem.Fi_acc_TPageLockingSystem_USer_Search();
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int Save_Exceptionaluser_Information(DataSet Sql_MyDataSet_Exceptionaluser, int varModifyby)
        {
            BL_Finance.Finance.Initialize_ClsFi_acc_tPageLockingSystem();
            return BL_Finance.Finance.ClsFi_acc_tPageLockingSystem.Save_Exceptionaluser_Information(Sql_MyDataSet_Exceptionaluser, varModifyby);
        }
        public int Save_Detail_Information_Select(DataSet Sql_MyDataSet_Select, int varModifyby)
        {
            BL_Finance.Finance.Initialize_ClsFi_acc_tPageLockingSystem();
            return BL_Finance.Finance.ClsFi_acc_tPageLockingSystem.Save_Detail_Information_Select(Sql_MyDataSet_Select, varModifyby);
        }
        public int Update_financialyear(int varFinancialyearID, bool varLockEntireLabguru, int varLoginUserID)
        {
            BL_Finance.Finance.Initialize_ClsFi_acc_tPageLockingSystem();
            return BL_Finance.Finance.ClsFi_acc_tPageLockingSystem.Update_financialyear(Session, varFinancialyearID, varLockEntireLabguru, varLoginUserID);
        }

        public DataSet FinancialYear_Search(int varFinancialyearID, bool varLockEntireLabguru, int varLoginUserID)
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFi_acc_tPageLockingSystem();
            Sql_MyDataSet = BL_Finance.Finance.ClsFi_acc_tPageLockingSystem.FinancialYear_Search(varFinancialyearID, varLockEntireLabguru, varLoginUserID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet ACCRUAL_SETUP_Search()
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFi_acc_tPageLockingSystem();
            Sql_MyDataSet = BL_Finance.Finance.ClsFi_acc_tPageLockingSystem.ACCRUAL_SETUP_Search(Session);
            return Sql_MyDataSet;
        }
        public int Save_Accrual_setup_Select(DataSet Sql_MyDataSet_Select, int varModifyby)
        {
            BL_Finance.Finance.Initialize_ClsFi_acc_tPageLockingSystem();
            return BL_Finance.Finance.ClsFi_acc_tPageLockingSystem.Save_Accrual_setup_Select(Sql_MyDataSet_Select, varModifyby);
        }



        public DataSet JV_Voucher_DashBoard(int varLoginOrganizationUnitID, int varMonth, int varYear)
        {

            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.JV_Voucher_DashBoard(varLoginOrganizationUnitID, varMonth, varYear);

        }

        public DataSet JV_Voucher_Report(int vargeneralledgeraccountID, DateTime varFromDate, DateTime varTodate,int TransactionTypeID)
        {

            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.JV_Voucher_Report(vargeneralledgeraccountID, varFromDate, varTodate, TransactionTypeID);

        }

        [WebMethod]
        public int Save_MIS_Information(DataSet Sql_MyDataSet_Exceptionaluser, int varModifyby)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.Save_MIS_Information(Sql_MyDataSet_Exceptionaluser, varModifyby);
        }
        [WebMethod]
        public DataSet Search_Detail_Information()
        {
            DataSet Sql_MyDataSet;
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();
            Sql_MyDataSet = BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.Search_Detail_Information();
            return Sql_MyDataSet;
        }





        [WebMethod]
        public DataSet JV_Import(

        string varFileType,
        string varFilePath, int varLoginCompanyID, int LoginCompanyChartOfAccountID,
        int varOrganizationUnitID
        )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_TJournalVouchers();

            return BL_Finance.Finance.ClsFI_ACC_TJournalVouchers.JV_Import(varFileType, varFilePath, varLoginCompanyID, LoginCompanyChartOfAccountID, varOrganizationUnitID);

        }

    }
}
