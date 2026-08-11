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
    /// Summary description for WS_Admin
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class WS_Admin : System.Web.Services.WebService
    {
        #region Get_Screen_Initial_Information

        [WebMethod]
        public DataSet Get_Screen_Initial_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varLoginUserID,
                byte varRoleTypeID)
        {
            BL_Common.Common objCommon = new BL_Common.Common();
            return objCommon.Get_Screen_Initial_Information(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varLoginUserID, varRoleTypeID);
        }


        [WebMethod]
        public DataSet Get_Labguru_Updates_Detail
           (int varLoginUserID,
               int varRoleID,
               string varLoginuser)
        {
            BL_Common.Common objCommon = new BL_Common.Common();
            return objCommon.Get_Labguru_Updates_Detail(varLoginUserID, varRoleID, varLoginuser);
        }
        [WebMethod]
        public int update_Labguru_Release_Flag
            (int varLoginUserID,
               int varRoleID,
             string varLoginuser)
        {
            BL_Common.Common objCommon = new BL_Common.Common();
            return objCommon.update_Labguru_Release_Flag(varLoginUserID, varRoleID, varLoginuser);
        }


        #endregion

        #region Admin_MCalendar

        [WebMethod]
        public int Admin_MCalendar_Insert
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginLanguageID,
            string varCode,
            string varDescription,
            DateTime varEffectiveFrom,
            DateTime varEffectiveTo,
            int varCreatedbyID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            out string varCalendarCode
         )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCalendar();
            return BL_Admin.Admin.ClsAdmin_MCalendar.Insert(Convert.ToInt16(varSoftwareSubComponentID), varLoginLanguageID, varCode, varDescription, varEffectiveFrom, varEffectiveTo, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, out varCalendarCode);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_MCalendar_QuickSearch
            (
                int varCompanyID,
                int varCalendarID,
                string varCodeDescription,
                byte varCalendarTypeID,
                DateTime varTransactionDate,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCalendar();
            return BL_Admin.Admin.ClsAdmin_MCalendar.QuickSearch(Session, varCompanyID, varCalendarID, varCodeDescription, varCalendarTypeID, varTransactionDate, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public int Admin_MCalendar_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCalendarID,
                string varCode,
                string varDescription,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCalendar();
            return BL_Admin.Admin.ClsAdmin_MCalendar.Update(Convert.ToInt16(varSoftwareSubComponentID), varCalendarID, varCode, varDescription, varEffectiveFrom, varEffectiveTo, varModifyByID, varAutomaticNumberingSystem);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_MAuthorizationGroup_QuickSearch
            (
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Admin.Admin.Initialize_ClsAdmin_MAuthorizationGroup();
            return BL_Admin.Admin.ClsAdmin_MAuthorizationGroup.QuickSearch(Session, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_MCalendar_Detail_QuickSearch
            (int varCalendarID,
            string varCodeDescription,
            byte varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCalendar();
            return BL_Admin.Admin.ClsAdmin_MCalendar.Detail_QuickSearch(Session, varCalendarID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public int Admin_MCalendar_Delete
            (int varCalendarID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCalendar();
            return BL_Admin.Admin.ClsAdmin_MCalendar.Delete(varCalendarID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_MCalendar_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCalendarID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCalendar();
            return BL_Admin.Admin.ClsAdmin_MCalendar.Search(Convert.ToInt16(varSoftwareSubComponentID), varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varCalendarID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_For_Calendar_Mapping
            (int varCalendarID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCalendar();
            return BL_Admin.Admin.ClsAdmin_MCalendar.Check_For_Calendar_Mapping(varCalendarID);
        }

        [WebMethod]
        public bool Check_For_Calendar_Valid_Starting_Ending_Date
            (DateTime varStartingDate, DateTime varEndingDate, int varCalendarID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCalendar();
            return BL_Admin.Admin.ClsAdmin_MCalendar.Check_For_Calendar_Valid_Starting_Ending_Date(varStartingDate, varEndingDate, varCalendarID);
        }

        #endregion

        #region Admin_MClassAttribute

        [WebMethod]
        public DataSet Admin_MClassAttribute_Search_Detail_Information
            (byte varLoginLanguageID,
                byte varInfoTypeID)
        {
            DataSet Sql_MyDataSet;
            BL_Admin.Admin.Initialize_ClsAdmin_MClassAttribute();
            Sql_MyDataSet = BL_Admin.Admin.ClsAdmin_MClassAttribute.Search_Detail_Information(varLoginLanguageID, varInfoTypeID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Admin_MClass_Attribute_QuickSearch
            (
                int varClassManagementID,
                byte varInfotypeID,
                byte varLoginLanguageID,
                byte varOrganizationLanguageID,
                string varAttribute,
                bool varShowOnlyMultiPage,
                bool varShowOnlyMultiSite
            )
        {
            DataSet Sql_MyDataSet;
            BL_Admin.Admin.Initialize_ClsAdmin_MClassAttribute();
            Sql_MyDataSet = BL_Admin.Admin.ClsAdmin_MClassAttribute.Search_attribute_quicksearch(varClassManagementID, varInfotypeID, varLoginLanguageID, varOrganizationLanguageID, varAttribute, varShowOnlyMultiPage, varShowOnlyMultiSite);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Admin_MClassAttribute_Search_ValidRange_Information
            (byte varInfoTypeID,
                int varAttributeID,
                byte varLoginLanguageID)
        {
            DataSet Sql_MyDataSet;
            BL_Admin.Admin.Initialize_ClsAdmin_MClassAttribute();
            Sql_MyDataSet = BL_Admin.Admin.ClsAdmin_MClassAttribute.Admin_MClassAttribute_Search_ValidRange_Information(varInfoTypeID, varAttributeID, varLoginLanguageID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int Save_Detail_Information
          (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
            int varInfoTypeID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_Detail_Information_ValidRange)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MClassAttribute();
            return BL_Admin.Admin.ClsAdmin_MClassAttribute.Save_Detail_Information((short)varSoftwareSubcomponentID, varInfoTypeID, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_Information_ValidRange);
        }

        [WebMethod]
        public bool Check_For_ClassAttribute_Mapping(int varClassManagementID, int varAttributeID, byte varInfotypeID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MClassAttribute();
            return BL_Admin.Admin.ClsAdmin_MClassAttribute.Check_For_ClassAttribute_Mapping(varClassManagementID, varAttributeID, varInfotypeID);
        }

        #endregion

        #region Admin_MClassManagement

        [WebMethod]
        public int Admin_MClassManagement_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                byte varInfoTypeID,
                byte varInfosubtypeID,
                string varCode,
                string varDescription,
                bool varIsDeactivate,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_DetailInformation_Module,
                DataSet SQL_MyDataSet_DetailInformation_Attribute,
                DataSet SQL_MyDataSet_DetailInformation_Attribute_ValidRange,
                out string varClassManagementCode
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();
            return BL_Admin.Admin.ClsAdmin_MClassManagement.Insert(Convert.ToInt16(varSoftwareSubComponentID), varLoginLanguageID, varInfoTypeID, varInfosubtypeID, varCode, varDescription, varIsDeactivate, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_DetailInformation_Module, SQL_MyDataSet_DetailInformation_Attribute, SQL_MyDataSet_DetailInformation_Attribute_ValidRange, out varClassManagementCode);
        }

        [WebMethod]
        public int Admin_MClassManagement_Update
            (int varClassManagementID,
                string varCode,
                string varDescription,
                bool varIsDeactivate,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_DetailInformation_Module,
                DataSet SQL_MyDataSet_DetailInformation_Attribute,
                DataSet SQL_MyDataSet_DetailInformation_Attribute_ValidRange
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();
            return BL_Admin.Admin.ClsAdmin_MClassManagement.Update(varClassManagementID, varCode, varDescription, varIsDeactivate, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_DetailInformation_Module, SQL_MyDataSet_DetailInformation_Attribute, SQL_MyDataSet_DetailInformation_Attribute_ValidRange);
        }

        [WebMethod]
        public int Admin_MClassManagement_Delete
            (int varClassManagementID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();
            return BL_Admin.Admin.ClsAdmin_MClassManagement.Delete(varClassManagementID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_MClassManagement_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varInfoTypeID,
                byte varInfosubtypeID,
                string varCode,
                string varDescription,
                short varApplicableToSSCID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();
            return BL_Admin.Admin.ClsAdmin_MClassManagement.Search(Convert.ToInt16(varSoftwareSubComponentID), varOrganizationLanguageID, varLoginLanguageid, varInfoTypeID, varInfosubtypeID, varCode, varDescription, varApplicableToSSCID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }




        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_UserDefineCode_QuickSearch
        (
            int varUserDefineTypeID,
            BL_Common.Common.Enum_SoftwareSubComponent varModuleSoftwareSubComponentID,
            string varCodeDescription,
            bool varDeactivate,
            bool varShowAll,
            byte varSituationID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet

        )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            return BL_Admin.Admin.ClsAdmin_MUserDefinedType.QuickSearch_UserDefineCode(Session, varUserDefineTypeID, (short)varModuleSoftwareSubComponentID, varCodeDescription, varDeactivate, varShowAll, varSituationID, out returnDataAdapter, out returnDataSet);

        }



        [WebMethod]
        public DataSet Admin_MClassManagement_Search_Detail_Information_Module
            (int varClassManagementID,
                byte varLoginLanguageID,
                short varSoftwaresubcomponentID,
                bool varCopyFrom
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();
            return BL_Admin.Admin.ClsAdmin_MClassManagement.Search_Detail_Information_Module(varClassManagementID, varLoginLanguageID, varSoftwaresubcomponentID, varCopyFrom);
        }

        [WebMethod]
        public DataSet Admin_MClassManagement_Search_Detail_Information_Attribute
            (int varClassManagementID,
                byte varInfoTypeID,
                byte varLoginLanguageID,
                bool varCopyFrom)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();
            return BL_Admin.Admin.ClsAdmin_MClassManagement.Search_Detail_Information_Attribute(varClassManagementID, varInfoTypeID, varLoginLanguageID, varCopyFrom);
        }

        [WebMethod]
        public DataSet Admin_MClassManagement_Search_Detail_Information_Attribute_ValidRange
            (
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varInfoTypeID,
                int varClassManagementID,
                bool varCopyFrom
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();
            return BL_Admin.Admin.ClsAdmin_MClassManagement.Search_Detail_Information_Attribute_ValidRange(varOrganizationLanguageID, varLoginLanguageID, varInfoTypeID, varClassManagementID, varCopyFrom);
        }

        [WebMethod]
        public DataSet Admin_MClassManagement_Search_Attribute_ValidRange
            (
               BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               byte varOrganizationLanguageID,
               byte varLoginLanguageID,
               int varAttributeID,
               byte varInfoTypeID,
               string varValidRange_Text,
               decimal varValidRange_Number,
               DateTime varValidRange_Date
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();
            return BL_Admin.Admin.ClsAdmin_MClassManagement.Search_Attribute_ValidRange((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varAttributeID, varInfoTypeID, varValidRange_Text, varValidRange_Number, varValidRange_Date);
        }

        [WebMethod]
        public DataSet Admin_MClassManagement_SearchClassForRegular
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varInfoTypeID,
                int varModuleID,
                int varModuleReferenceID,
                string varDescription
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();
            return BL_Admin.Admin.ClsAdmin_MClassManagement.SearchClassForRegular((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varInfoTypeID, varModuleID, varModuleReferenceID, varDescription);
        }

        [WebMethod]
        public bool Check_For_ClassManagement_Mapping
            (int varClassManagementID, short varSoftwareSubComponentID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();
            return BL_Admin.Admin.ClsAdmin_MClassManagement.Check_For_ClassManagement_Mapping(varClassManagementID, varSoftwareSubComponentID);
        }

        [WebMethod]
        public bool Check_For_Default_ApplicableTo_Exists
            (byte varInfoType, short varSoftwareSubComponentID, int varExcludeClassManagementID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MClassManagement();
            return BL_Admin.Admin.ClsAdmin_MClassManagement.Check_For_Default_ApplicableTo_Exists(varInfoType, varSoftwareSubComponentID, varExcludeClassManagementID);
        }


        #endregion

        #region Admin_MCompany

        [WebMethod]
        public int Admin_MCompany_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID, //loginlanguageid trupti
                string varCode,
                string varDescription,
                byte varCurrencyID,
                int varChartofaccountID,
                int varOrganizationID,
                int varCalendarID,
                byte[] varCompanyLogo,
                byte varNatureOfBusinessID,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Address_Information,
                out string varCompanyCode)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            return BL_Admin.Admin.ClsAdmin_MCompany.Insert(Convert.ToInt16(varSoftwareSubComponentID), varLoginLanguageID, varCode, varDescription, varCurrencyID, varChartofaccountID, varOrganizationID, varCalendarID,
                                                                   varCompanyLogo, varNatureOfBusinessID, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Address_Information, out varCompanyCode);
        }

        [WebMethod]
        public int Admin_MCompany_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varCompanyID,
                string varCode,
                string varDescription,
                byte varCurrencyID,
                int varChartofaccountID,
                int varOrganizationID,
                int varCalendarID,
                byte[] varCompanyLogo,
                byte varNatureOfBusinessID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Address_Information)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            return BL_Admin.Admin.ClsAdmin_MCompany.Update(Convert.ToInt16(varSoftwareSubComponentID), varLoginLanguageID, varCompanyID, varCode, varDescription, varCurrencyID, varChartofaccountID, varOrganizationID, varCalendarID,
                                                                 varCompanyLogo, varNatureOfBusinessID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Address_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_MCompany_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                byte varCurrencyID,
                int varChartofaccountID,
                int varOrganizationID,
                int varCalendarID,
                int varLoginUserID,
                byte varNatureOfBusinessID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            return BL_Admin.Admin.ClsAdmin_MCompany.Search(Convert.ToInt16(varSoftwareSubcomponentID), varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varCurrencyID, varChartofaccountID, varOrganizationID, varCalendarID, varLoginUserID, varNatureOfBusinessID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public DataSet Admin_MCompany_Customer_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varParentCustomerID,
            int varCustomerID,
            string varCodeDescription,
            out SqlDataAdapter returnDataAdapter,
            int varLoginCompanyID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            return BL_Admin.Admin.ClsAdmin_MCompany.Company_Customer_Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varParentCustomerID, varCustomerID, varCodeDescription, out returnDataAdapter, varLoginCompanyID);
        }


        [WebMethod]
        public DataSet Admin_MCompany_Supplier_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varSupplierID,
            string varCodeDescription,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            return BL_Admin.Admin.ClsAdmin_MCompany.Company_Supplier_Search((short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varSupplierID, varCodeDescription, out returnDataAdapter);
        }


        [WebMethod]
        public bool Check_Admin_MCompany_Deactivate
            (
               int varCompanyID
            )
        {
            bool retValue;
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            retValue = BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID);
            return retValue;
        }




        #endregion

        #region Admin_NumberingSystem

        [WebMethod]
        public int Admin_NumberingSystem_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varCompanyID,
                int varOrganizationUnitID,
                short varSoftware_SubComponentID,
                bool varManualNumberingtype,
                bool varManualNumberingtypeIsDefault,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MNumberingSystem();
            return BL_Admin.Admin.ClsAdmin_MNumberingSystem.Insert(Convert.ToInt16(varSoftwareSubComponentID), varLoginLanguageID, varCompanyID, varOrganizationUnitID, varSoftware_SubComponentID, varManualNumberingtype, varManualNumberingtypeIsDefault, varCreatedbyID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int Admin_NumberingSystem_Update
            (
                short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varNumberingsystemID,
                bool varManualNumberingtype,
                bool varManualNumberingtypeIsDefault,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MNumberingSystem();
            return BL_Admin.Admin.ClsAdmin_MNumberingSystem.Update(varSoftwareSubComponentID, varLoginLanguageID, varNumberingsystemID, varManualNumberingtype, varManualNumberingtypeIsDefault, varModifyByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int Admin_NumberingSystem_Delete
            (int varParentNumberingsystemID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MNumberingSystem();
            return BL_Admin.Admin.ClsAdmin_MNumberingSystem.Delete(varParentNumberingsystemID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_NumberingSystem_Search
            (byte varLoginLanguageID,
                int varCompanyID,
                int varOrganizationUnitID,
                short varSoftwareSubComponentID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MNumberingSystem();
            return BL_Admin.Admin.ClsAdmin_MNumberingSystem.Search(varLoginLanguageID, varCompanyID, varOrganizationUnitID, varSoftwareSubComponentID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet Admin_NumberingSystem_Search_Scope
            (byte varLoginLanguageID,
                int varSoftwareComponentID,
                short varSoftwareSubComponentID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MNumberingSystem();
            return BL_Admin.Admin.ClsAdmin_MNumberingSystem.Search_Scope(varLoginLanguageID, varSoftwareComponentID, varSoftwareSubComponentID);
        }

        [WebMethod]
        public DataSet Admin_NumberingSystem_Search_Detail_Information
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varLoginReferenceID,
                int varNumberingsystemDetailID,
                int varNumberingsystemID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MNumberingSystem();
            return BL_Admin.Admin.ClsAdmin_MNumberingSystem.Search_Detail_Information((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varLoginReferenceID, varNumberingsystemDetailID, varNumberingsystemID);
        }


        [WebMethod]
        public DataSet SearchForDescription
            (short varSoftwareSubComponentID,
            int varNumberingsystemID,
            out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_Admin.Admin.Initialize_ClsAdmin_MNumberingSystem();
            Sql_MyDataSet = BL_Admin.Admin.ClsAdmin_MNumberingSystem.SearchForDescription(varSoftwareSubComponentID, varNumberingsystemID, out returnDataAdapter);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool Admin_NumberingSystem_Check_Numbering_System_Detail_Used
            (
               int varNumberingSystemDetailID
            )
        {
            bool retValue;
            BL_Admin.Admin.Initialize_ClsAdmin_MNumberingSystem();
            retValue = BL_Admin.Admin.ClsAdmin_MNumberingSystem.Check_Numbering_System_Detail_Used(varNumberingSystemDetailID);
            return retValue;
        }

        #endregion

        #region Admin_MOrganization

        [WebMethod] //Check. parameter convention is not proper.
        public int Admin_MOrganization_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varOrganizationAbbreviation,
                string varDescription,
                string varPassword,
                int varCreatedByID,
                int varModificationByID,
                DataSet SQL_MyDataSet_Address_Information)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganization();
            return BL_Admin.Admin.ClsAdmin_MOrganization.Insert(Convert.ToInt16(varSoftwareSubComponentID),
                varLoginLanguageID, varOrganizationAbbreviation, varDescription, varPassword, varCreatedByID, varModificationByID, SQL_MyDataSet_Address_Information);
        }

        [WebMethod]
        public int Admin_MOrganization_Update
                (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varOrganizationID,
                string varOrganizationAbbreviation,
                string varDescription,
                int varModifyByID,
                DataSet SQL_MyDataSet_Address_Information)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganization();
            return BL_Admin.Admin.ClsAdmin_MOrganization.Update(Convert.ToInt16(varSoftwareSubComponentID), varLoginLanguageID, varOrganizationID, varOrganizationAbbreviation, varDescription, varModifyByID, SQL_MyDataSet_Address_Information);
        }

        [WebMethod]
        public int Admin_MOrganization_Delete
            (int varOrganizationID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganization();
            return BL_Admin.Admin.ClsAdmin_MOrganization.Delete(varOrganizationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_MOrganization_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varOrganizationAbbreviation,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganization();
            return BL_Admin.Admin.ClsAdmin_MOrganization.Search(Convert.ToInt16(varSoftwareSubcomponentID), varOrganizationLanguageID, varLoginLanguageID, varOrganizationAbbreviation, varDescription, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region Admin_MOrganizationUnit

        [WebMethod]
        public int Admin_MOrganizationUnit_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
             byte varLoginLanguageID,
            int varCompanyID,
            string varCode,
            string varDescription,
            int varCalendarID,
            byte varRegionalLanguageID,
            bool varMaintainIndependentStandardCost,
            byte varOrganizationUnitTypeID,
            int varCreatedByID,
            int varModifyByID,
            byte[] varCompanyLogo,//VivEk
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Address_Information,
            out string varOrganizationUnitCode,
            string varLegacyCode,
            string varOrganizationUnit_GroupName,
            int varStateID,
            string varGSTName,string varShortCode)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            return BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Insert(Convert.ToInt16(varSoftwareSubComponentID), varLoginLanguageID, varCompanyID, varCode, varDescription, varCalendarID, varRegionalLanguageID, varMaintainIndependentStandardCost, varOrganizationUnitTypeID, varCreatedByID, varModifyByID, varCompanyLogo, varAutomaticNumberingSystem, SQL_MyDataSet_Address_Information, out varOrganizationUnitCode, varLegacyCode, varOrganizationUnit_GroupName, varStateID,
                varGSTName, varShortCode);

        }

        [WebMethod]
        public int Admin_MOrganizationUnit_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varQualityCodeGroupID,
                int varCompanyID,
                string varCode,
                string varDescription,
                bool varMaintainIndependentStandardCost,
                byte varOrganizationUnitTypeID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                byte[] varCompanyLogo,//VivEk
                DataSet SQL_MyDataSet_Address_Information,
                string varLegacyCode,
                string varOrganizationUnit_GroupName,
                string varGSTName,string varShortCode, bool varIsDeactivate)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            return BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Update(Convert.ToInt16(varSoftwareSubComponentID), varLoginLanguageID, varQualityCodeGroupID, varCompanyID, varCode, varDescription, varMaintainIndependentStandardCost, varOrganizationUnitTypeID, varModifyByID, varAutomaticNumberingSystem, varCompanyLogo, SQL_MyDataSet_Address_Information, varLegacyCode, varOrganizationUnit_GroupName,
                varGSTName, varShortCode, varIsDeactivate);

        }

        [WebMethod]
        public int Admin_MOrganizationUnit_Delete
            (int varQualityCodeGroupID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            return BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Delete(varQualityCodeGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_MOrganizationUnit_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varLoginUserID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varCompanyID,
                string varCode,
                string varDescription,
                int varCalendarID,
                byte varRegionalLanguageID,
                byte varOrganizationUnitTypeID,
                int varOrganizationUnitID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            return BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Search(Convert.ToInt16(varSoftwareSubcomponentID), varLoginUserID, varOrganizationLanguageID, varLoginLanguageID, varCompanyID, varCode, varDescription, varCalendarID, varRegionalLanguageID, varOrganizationUnitTypeID, varOrganizationUnitID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet Admin_MOrganizationUnit_WithUser_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varOrganizationLanguageID,
                int varLoginLanguageID,
                int varLoginCompanyID,
                int varLoginOrganizationUnitID,
                int varUserID,
                string varCodeDescription,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            return BL_Admin.Admin.ClsAdmin_MOrganizationUnit.OrganizationUnit_WithUser_Search(Convert.ToInt16(varSoftwareSubcomponentID), varOrganizationLanguageID, varLoginLanguageID, varLoginCompanyID, varLoginOrganizationUnitID, varUserID, varCodeDescription, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet Admin_MOrganizationUnit_Without_UserAccess_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varOrganizationLanguageID,
                int varLoginLanguageID,
                int varLoginCompanyID,
                int varLoginOrganizationUnitID,
                int varUserID,
                string varCodeDescription,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            return BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Admin_MOrganizationUnit_Without_UserAccess_Search(Convert.ToInt16(varSoftwareSubcomponentID), varOrganizationLanguageID, varLoginLanguageID, varLoginCompanyID, varLoginOrganizationUnitID, varUserID, varCodeDescription, out returnDataAdapter);
        }

        #endregion

        #region Admin_MRole

        [WebMethod]
        public int Admin_MRole_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varIsFixedUser,
                byte varRoleTypeID,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varRoleCode,
                out int varRoleID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MRole();
            return BL_Admin.Admin.ClsAdmin_MRole.Insert(Convert.ToInt16(varSoftwareSubComponentID), varLoginLanguageID, varCode, varDescription, varIsFixedUser, varRoleTypeID, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varRoleCode, out varRoleID);
        }

        [WebMethod]
        public int Admin_MRole_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varRoleID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                byte varRoleTypeID,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MRole();
            return BL_Admin.Admin.ClsAdmin_MRole.Update(Convert.ToInt16(varSoftwareSubComponentID), varRoleID, varLoginLanguageID, varCode, varDescription, varRoleTypeID, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int Admin_MRole_Delete
            (int varRoleID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MRole();
            return BL_Admin.Admin.ClsAdmin_MRole.Delete(varRoleID);
        }

        [WebMethod]
        public int Check_Admin_mrole(string varRoleCode, int varRoleID, out string varMessage)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MRole();
            return BL_Admin.Admin.ClsAdmin_MRole.Check_Admin_mrole(varRoleCode, varRoleID, out varMessage);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_MRole_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                byte varRoleTypeID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MRole();
            return BL_Admin.Admin.ClsAdmin_MRole.Search(Convert.ToInt16(varSoftwareSubcomponentID), varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varRoleTypeID, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Admin_MRole_Check_Role_Exists

            (
               int varRoleID

            )
        {
            bool retValue;
            BL_Admin.Admin.Initialize_ClsAdmin_MRole();
            retValue = BL_Admin.Admin.ClsAdmin_MRole.Admin_MRole_Exists(varRoleID);
            return retValue;
        }

        #endregion

        //#region Admin_MRolePrivilege

        //    [WebMethod]
        //    public int Admin_MRolePrivilege_SavePrivilegesInformation
        //        (int varRoleID,
        //         short varCreatedByID,
        //         DataSet SQL_MyDataSet_Detail_Information)
        //    {
        //        BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
        //        return BL_Admin.Admin.ClsAdmin_MRolePrivilege.Admin_MRolePrivilege_SavePrivilegesInformation(varRoleID, varCreatedByID, SQL_MyDataSet_Detail_Information);
        //    }

        //    [WebMethod]
        //    public DataSet Admin_MRolePrivilege_Search_Detail_Information
        //        (
        //            int varRoleID,
        //            byte varLoginLanguageID,
        //            byte varOrganizationLanguageID,
        //            short varSoftwarecomponentID,
        //            byte varInterfaceTypeID
        //        )
        //    {
        //        BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
        //        return BL_Admin.Admin.ClsAdmin_MRolePrivilege.Search_Detail_Information(varRoleID, varLoginLanguageID, varOrganizationLanguageID, varSoftwarecomponentID, varInterfaceTypeID);
        //    }


        //    [WebMethod]
        //    public int Admin_MRolePrivilege_SaveSpecialPrivilegesInformation
        //        (int varRoleID,
        //         short varCreatedByID,
        //         DataSet SQL_MyDataSet_Detail_Information)
        //    {
        //        BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
        //        return BL_Admin.Admin.ClsAdmin_MRolePrivilege.Admin_MRolePrivilege_SaveSpecialPrivilegesInformation(varRoleID, varCreatedByID, SQL_MyDataSet_Detail_Information);
        //    }

        //    [WebMethod]
        //    public DataSet Admin_MRoleSpecialPrivilege_Search_Detail_Information
        //        (
        //        int varRoleID,
        //        byte varLoginLanguageID,
        //        byte varOrganizationLanguageID,
        //        short varSoftwareSubcomponentID
        //        )
        //    {
        //        BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
        //        return BL_Admin.Admin.ClsAdmin_MRolePrivilege.Search_Detail_SpecialPrivilegeInformation(varRoleID, varLoginLanguageID, varOrganizationLanguageID, varSoftwareSubcomponentID);
        //    }

        //#endregion

        #region Admin_MRolePrivilege

        [WebMethod]
        public int Admin_MRolePrivilege_SavePrivilegesInformation
            (int varRoleID,
             DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
            return BL_Admin.Admin.ClsAdmin_MRolePrivilege.Admin_MRolePrivilege_SavePrivilegesInformation(Session, varRoleID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet Admin_MRolePrivilege_Search_Detail_Information
            (
                int varRoleTypeID,
                int varRoleID,
                int varMenuItemID,
                byte varInterfaceTypeID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
            Sql_MyDataSet = BL_Admin.Admin.ClsAdmin_MRolePrivilege.Search_Detail_Information(Session, varRoleTypeID, varRoleID, varMenuItemID, varInterfaceTypeID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public int Admin_MRolePrivilege_SaveSpecialPrivilegesInformation
            (int varRoleID,
             DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
            return BL_Admin.Admin.ClsAdmin_MRolePrivilege.Admin_MRolePrivilege_SaveSpecialPrivilegesInformation(Session, varRoleID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet Admin_RoleSpecialPrivilege_Search_Detail_Information
            (
                int varRoleID,
                int varSoftwareSubcomponentID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
            Sql_MyDataSet = BL_Admin.Admin.ClsAdmin_MRolePrivilege.Search_Detail_SpecialPrivilegeInformation(Session, varRoleID, varSoftwareSubcomponentID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_Admin_MRolePrivililege_Allowed
            (short varSoftwaresubcomponentID,
            int varLoginRoleID,
            decimal varTotalInvoiceAmount,
            decimal varTotalDiscountAmount,
            out bool varValid,
            out decimal varValue,
            out byte OutputSituationID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
            return BL_Admin.Admin.ClsAdmin_MRolePrivilege.Check_Admin_MRolePrivililege_Discount_Allowed(Session, varSoftwaresubcomponentID, varLoginRoleID, varTotalInvoiceAmount, varTotalDiscountAmount, out varValid, out varValue, out OutputSituationID);
        }

        #endregion

        #region Admin_MUser

        [WebMethod]
        public int Admin_MUser_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                string varPassword,
                bool varIsFixedUser,
                bool varDeactive,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                bool varTerritoryUser,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varUserCode,
                bool varOrganizationUser,
                bool varCompanyUser,
                bool varChangePrice,
                string varEmailID,
                DataSet Const_Admin_City_Mapping,
                DataSet Const_Admin_Station_Mapping,
                DataSet SQL_MyDataSet_CustomerArea,
                bool varIsGroupUser,
                string varLanguage, string varPhoneno, bool varAllowCaseDiscard,
                bool varIsNotEmployee,
                bool varIPAddress,
                int LoginTypeID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Insert(Convert.ToInt16(varSoftwareSubComponentID), varLoginLanguageID, varCode, varDescription, varPassword, varIsFixedUser, varDeactive, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, varTerritoryUser, SQL_MyDataSet_Detail_Information, Const_Admin_City_Mapping, Const_Admin_Station_Mapping, SQL_MyDataSet_CustomerArea, out varUserCode, varOrganizationUser,
                varCompanyUser, varChangePrice, varEmailID, varIsGroupUser, varLanguage, varPhoneno, varAllowCaseDiscard, varIsNotEmployee, varIPAddress, LoginTypeID);
        }


        //RUPESH

        [WebMethod]
        public int Admin_MUser_ForgotPassword
               (
                   string varUserCode,
                  out string varMessage

               )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.CheckUser_MUser_ForgotPassword(varUserCode, out varMessage);
        }



        [WebMethod]
        public int Save_Detail_Information_Admin_MUser_IPADDRESSMapping(int varUserID, System.Web.SessionState.HttpSessionState Session, int varCreatedByID, int varModifyByID,
         DataSet SQL_MyDataSet_Detail_Information
         )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Save_Information_pg_pp_Admin_MUser_IPADDRESSMapping(varUserID, Session, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public DataSet Search_Detail_Information_pg_pp_Admin_MUser_IPADDRESSMapping(
          int varUserID

          )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Admin_MUser_IPADDRESSMapping(varUserID);
        }




















        [WebMethod]
        public int Admin_MUser_Update
            (int varUserID,
                string varCode,
                string varDescription,
                string varPassword,
                bool varDeactive,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varOrganizationUser,
                bool varCompanyUser,
                bool varOrganizationUser_Old,
                bool varCompanyUser_Old,
                bool varChangePrice,
                string varEmailID,
                bool varTerritoryUser,
                DataSet Const_Admin_City_Mapping,
                DataSet SQL_MyDataSet_CustomerArea,
                DataSet Const_Admin_Station_Mapping,
                bool varIsGroupUser,
                string varLanguage, string varPhoneno, bool varAllowCaseDiscard,
                bool varIsNotEmployee,
                bool varIPAddress,
                int LoginTypeID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Update(varUserID, varCode, varDescription, varPassword, varDeactive, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information,
                 varOrganizationUser, varCompanyUser, varOrganizationUser_Old, varCompanyUser_Old, varChangePrice, varEmailID, varTerritoryUser, Const_Admin_City_Mapping, SQL_MyDataSet_CustomerArea, Const_Admin_Station_Mapping, varIsGroupUser, varLanguage, varPhoneno, varAllowCaseDiscard,
                 varIsNotEmployee, varIPAddress, LoginTypeID);
        }

        [WebMethod]
        public int Admin_MUser_Delete
            (int varUserID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Delete(varUserID);
        }


        [WebMethod]
        public int Admin_MPageGroup_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                string varCode,
        string varDescription,
        int varRoleTypeID,
        string varPages,
        int varCreatedbyID,
        bool varAutomaticNumberingSystem,
        out string varCityCode)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Admin_MPageGroup_Insert((short)varSoftwareSubcomponentID,
                varCode, varDescription, varRoleTypeID, varPages, varCreatedbyID,
                varAutomaticNumberingSystem, out varCityCode);
        }

        [WebMethod]
        public int Admin_MPageGroup_Update
            (int varPageGroupID,
        string varCode,
        string varDescription,
        int varRoleTypeID,
        string Pages,
        bool varAutomaticNumberingSystem,
        int varModifyByID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Admin_MPageGroup_Update(
                 varPageGroupID, varCode, varDescription, varRoleTypeID,
         Pages, varAutomaticNumberingSystem, varModifyByID);
        }

        [WebMethod]
        public int Admin_MPageGroup_Delete
            (int varPageGroupID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Admin_MPageGroup_Delete(varPageGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_MPageGroup_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                int varOrganizationUnitID,
                string varCode,
                string varDescription,
                int varRoleTypeID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                bool varShowAll,
                int varExcludePageGroupID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Admin_MPageGroup_Search((short)varSoftwareSubcomponentID,
                 varOrganizationUnitID, varCode, varDescription, varRoleTypeID, varForQuickSearch,
                out returnDataSet, out returnDataAdapter, varShowAll,
                 varExcludePageGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_MUser_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                bool varShowAll,
                bool varFromQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Search(Convert.ToInt16(varSoftwareSubcomponentID), varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varDeactivate, varShowAll, varFromQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        //Grid New Code
        [WebMethod]
        public DataSet Admin_MUser_Search_Detail_Information
            (
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varUserID,
                int varState,
                int varCity,
                int varStation,
                int varArea
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageID, varUserID, varState, varCity, varStation, varArea);
        }


        public DataSet Admin_MUser_Customer_Search_Detail_Information
            (
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varUserID                
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Search_Detail_Information_Customer(varOrganizationLanguageID, varLoginLanguageID, varUserID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_TExploreVoucherStatuss_QuickSearch
                (
                    short varSoftwaresubcomponentID,
                    int varCompanyID,
                    int varOrganizationUnitID,
                    int varWarehouseID,
                    int varPurchasingOrganizationID,
                     int varSalesOrganizationID,
                    int varDistributionChannelID,
                    byte varStatusID,
                    string varTransactionNo,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter
                )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_TExploreVoucherStatus();
            return BL_Admin.Admin.ClsAdmin_TExploreVoucherStatus.QuickSearch(Session, varSoftwaresubcomponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varPurchasingOrganizationID, varSalesOrganizationID, varDistributionChannelID, varStatusID, varTransactionNo, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet Admin_MUser_CustomerArea_Search_Detail_Information
            (
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varUserID,
                int varState,
                int varCity,
                int varStation,
                int varSitutionID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.CustomerArea_Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageID, varUserID, varState, varCity, varStation, varSitutionID);
        }
        //Grid New Code

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Authenticate_User_Information
            (string varUser,
             string varPassword,
            out bool varIsdeactivate,
            out bool varRoleNotMap,
            out bool varIncorrectLoginInformation,
            out int varUserID,
            out bool IsFirstTimeLogin, out string varmessage, string varIPADDRESS)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Authenticate_User_Information(varUser, varPassword, out varIsdeactivate, out varRoleNotMap, out varIncorrectLoginInformation, out varUserID, out IsFirstTimeLogin, out varmessage, varIPADDRESS);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Authenticate_Customer_Information
            (string varUser,
             string varPassword,
             byte varLoginTypeID,
            out bool varIsdeactivate,
            out int varCustomerPortalID,
            out bool varIncorrectLoginInformation,
            out int varCustomerID,
            out string varCustomerCode,
            out string varCustomer,
            out int varPreferenceFeedBackID,
            out bool varNewlyCreated,
            out string varCompanyName,
            out bool varLoginAvailable,
            out string varEmailIDForQualityFeedBack,
            out int LoginCompanyID,
            out int LoginOUID,
            out string LoginCompany,
            out string LoginOU,
            out bool varParentCustomer)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Authenticate_Customer_Information(varUser, varPassword, varLoginTypeID, out varIsdeactivate,
                out varCustomerPortalID, out varIncorrectLoginInformation, out varCustomerID, out varCustomerCode, out varCustomer,
                out varPreferenceFeedBackID, out varNewlyCreated, out varCompanyName, out varLoginAvailable, out varEmailIDForQualityFeedBack,
               out LoginCompanyID, out LoginOUID, out LoginCompany, out LoginOU, out varParentCustomer);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Authenticate_Customer_Information_ChangePassWord
            (
            int varCustomerPortalID,
            int varCustomerID,
            string varPassword
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Authenticate_Customer_Information_ChangePassWord(varCustomerPortalID, varCustomerID, varPassword);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_NumberingSystem_Search_Scope
            (
                short varSoftwareComponentID,
                short varSoftwareSubComponentID,
                out DataSet returnDataSet)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MNumberingSystem();
            return BL_Admin.Admin.ClsAdmin_MNumberingSystem.Search_Scope(Session, varSoftwareComponentID, varSoftwareSubComponentID, out returnDataSet);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_TExploreVoucherStatus_Search_Detail_Information
                (
                    short varSoftwaresubcomponentID,
                    int varCompanyID,
                    int varOrganizationUnitID,
                    int varWarehouseID,
                    int varPurchasingOrganizationID,
                    int varSalesOrganizationID,
                    int varDistributionChannelID,
                    byte varStatusID,
                    string varFromNo,
                    string varToNo,
                    DateTime varFromDate,
                    DateTime varToDate,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter
                )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_TExploreVoucherStatus();
            return BL_Admin.Admin.ClsAdmin_TExploreVoucherStatus.Search_Detail_Information(Session, varSoftwaresubcomponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varPurchasingOrganizationID, varSalesOrganizationID, varDistributionChannelID, varStatusID, varFromNo, varToNo, varFromDate, varToDate, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet Admin_Company_Information_Detail
            (byte varOrganizationLanguageID,
                int varParentCustomerID,
                bool varDisplayAll,
                bool varDisplayBlank)
        {
            DataSet Sql_MyDataset;
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            Sql_MyDataset = BL_Admin.Admin.ClsAdmin_MUser.Admin_Company_Customer(varOrganizationLanguageID, varParentCustomerID, varDisplayAll, varDisplayAll);
            return Sql_MyDataset;
        }

        [WebMethod]
        public int Deactivate_User
            (string varUsername,
            bool varDeactivate,
            short varApplicationCompanyID)
        {
            int returnValue = 0;
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            returnValue = BL_Admin.Admin.ClsAdmin_MUser.Deactivate_User(varUsername, varDeactivate, varApplicationCompanyID);
            return returnValue;
        }

        [WebMethod]
        public int MUser_BranchDoctor_Mapping
            (int varBranchMappingID,
            int varBranchID,
            string varDoctorIDs, int UserID)
        {
            int returnValue = 0;
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            returnValue = BL_Admin.Admin.ClsAdmin_MUser.MUser_BranchDoctor_Mapping(varBranchMappingID, varBranchID, varDoctorIDs, UserID);
            return returnValue;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Authenticate_Login_Information
            (string varUserID,
            string varEmailID,
            string varNewPassword,
            out bool varCorrectInformation,
             out string varEmailAddress,
            out string varPassword)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Authenticate_Login_Information(varUserID, varEmailID, varNewPassword, out varCorrectInformation, out varEmailAddress, out varPassword);
        }


        [WebMethod]
        public DataSet Search_User_SalesAreaDetail_Information
           (short varSoftwareSubComponentID,
               int varUserID)
        {
            DataSet Sql_MyDataset;
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            Sql_MyDataset = BL_Admin.Admin.ClsAdmin_MUser.Search_User_SalesAreaDetail_Information(varSoftwareSubComponentID, varUserID);
            return Sql_MyDataset;
        }


        [WebMethod]
        public int Save_SalesArea_Detail_Information
          (int varUserID,
              int varCreatedByID,
              DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnValue = 0;
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            returnValue = BL_Admin.Admin.ClsAdmin_MUser.Save_SalesArea_Detail_Information(varUserID, varCreatedByID, SQL_MyDataSet_Detail_Information);
            return returnValue;
        }


        [WebMethod]
        public bool Check_UserCodeInCustomerPortal
            (
            string varCode,
            int varSituationID
            )
        {

            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Check_UserCodeInCustomerPortal(varCode, varSituationID);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_MUser_QuickSearch
          (
              string varDescription,
              int varSituationID,
              out DataSet returnDataSet,
              out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.UserQuickSearch(varDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }
        #endregion

        #region Admin_MUserDefinedType

        [WebMethod]
        public DataSet Admin_MUserDefinedType_Search_Detail_Information
        (
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            short varUserDefineTypeSoftwareSubComponentID
        )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            return BL_Admin.Admin.ClsAdmin_MUserDefinedType.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageID, varUserDefineTypeSoftwareSubComponentID);
        }

        [WebMethod]
        public int Admin_MUserDefinedType_Save_Detail_Information
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginLanguageID,
            short varUserDefineTypeSoftwareSubComponentID,
            bool varAutomaticNumberingSystem,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            return BL_Admin.Admin.ClsAdmin_MUserDefinedType.Save_Detail_Information(Convert.ToInt16(varSoftwareSubComponentID), varLoginLanguageID, varUserDefineTypeSoftwareSubComponentID, varAutomaticNumberingSystem, varCreatedByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public bool Admin_MUserDefinedType_Check_UserDefineType_Mapped
            (
               short varSoftwareSubComponentID,
               int varUserDefineTypeID
            )
        {
            bool retValue;
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            retValue = BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Mapped(varSoftwareSubComponentID, varUserDefineTypeID);
            return retValue;
        }
        //Grid New Code

        [WebMethod]
        public DataSet UserDefineCode_Search
        (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varUserDefineTypeID,
            string varCodeDescription,
            byte varDeactivate,
            byte varShowAll,
            int varSituationID
        )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            return BL_Admin.Admin.ClsAdmin_MUserDefinedType.Search_UserDefineCode((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varUserDefineTypeID, varCodeDescription, varDeactivate, varShowAll, varSituationID);
        }

        #endregion

        #region Admin_MDataBaseBackUp

        [WebMethod]
        public string Admin_MDataBaseBackUp_Save_BackUpFile
        (string varFolderPath,
            string varDataBaseName
         )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MDataBaseBackUp();
            return BL_Admin.Admin.ClsAdmin_MDataBaseBackUp.Save_BackUpFile(varFolderPath, varDataBaseName);
        }



        #endregion


        #region Admin_MPhase

        [WebMethod]
        public int Admin_MPhase_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                out string varPhaseCode,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_UPhase();
            return BL_Admin.Admin.ClsAdmin_UPhase.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, out varPhaseCode, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int Admin_MPhase_Update
            (
                int varPhaseID,
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_UPhase();
            return BL_Admin.Admin.ClsAdmin_UPhase.Update(Session, varPhaseID, varCode, varDescription, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int Admin_MPhase_Delete
            (int varPhaseID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_UPhase();
            return BL_Admin.Admin.ClsAdmin_UPhase.Delete(varPhaseID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_MPhase_Search
            (
                string varCode,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_UPhase();
            return BL_Admin.Admin.ClsAdmin_UPhase.Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet Admin_UPhase_Search_Detail_Information
            (
                int varPhaseID,
                int varPhaseDetailID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Admin.Admin.Initialize_ClsAdmin_UPhase();
            Sql_MyDataSet = BL_Admin.Admin.ClsAdmin_UPhase.Search_Detail_Information(Session, varPhaseID, varPhaseDetailID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_MPhase_QuickSearch
            (
                int varPhaseID,
                 string varCodeDescription,
                 byte varSituationID,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_UPhase();
            return BL_Admin.Admin.ClsAdmin_UPhase.Admin_MPhase_QuickSearch(Session, varPhaseID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_Systemconfiguration_MPhase
            (
               int varCompanyID,
               short varSituationID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_UPhase();
            return BL_Admin.Admin.ClsAdmin_UPhase.Check_Systemconfiguration_Phase(varCompanyID, varSituationID);
        }

        #endregion

        #region Admin_ChangePassword

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_ChangePassword
            (
                byte varApplicationID,
            int varUserID,
            string varPassword_Old,
            string varPassword,
            byte varSituationID,
            out bool varChanged_SuccessFully
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_ChangePassword();
            return BL_Admin.Admin.ClsAdmin_ChangePassword.Admin_ChangePassword_Changed(varApplicationID, varUserID, varPassword_Old, varPassword, varSituationID, out varChanged_SuccessFully);
        }

        #endregion

        #region Admin_ProductCorrection
        [WebMethod]
        public int Admin_ProductCorrection_Save_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varLoginUserID,
             DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_TProductCorrection();
            return BL_Admin.Admin.ClsAdmin_TProductCorrection.Save_Detail_Information((short)varSoftwareSubComponentID, varLoginUserID, SQL_MyDataSet_Detail_Information);
        }



        [WebMethod]
        public DataSet Admin_ProductCorrection_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginUserid,
            int varLoginReferenceID,
            int varLoginOrganizationUnitID,
            int varCustomerID,
            int varBranchID,
            int varDoctorID,
            DateTime varFromDate,
            DateTime varToDate,
            string varFromImpressionNo,
            string varToImpressionNo,
            string varExtra)
        {
            DataSet Sql_MyDataSet;
            BL_Admin.Admin.Initialize_ClsAdmin_TProductCorrection();
            Sql_MyDataSet = BL_Admin.Admin.ClsAdmin_TProductCorrection.Search_Detail_Information((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginUserid, varLoginReferenceID, varLoginOrganizationUnitID, varCustomerID, varBranchID, varDoctorID, varFromDate, varToDate, varFromImpressionNo, varToImpressionNo, varExtra);
            return Sql_MyDataSet;
        }

        #endregion
        #region Admin_MImportInformation

        public DataSet Admin_Import_Information
            (
                short varSoftwareSubComponentID,
                string varFileType,
                string varFilePath,
                int varCreatedByID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MImportInformation();
            return BL_Admin.Admin.ClsAdmin_MImportInformation.Import_Information(varSoftwareSubComponentID, varFileType, varFilePath, varCreatedByID);
        }

        #endregion

        [WebMethod]
        public bool Check_Admin_morganizationunit_deactivate(int varOrganizationUnitID)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            return BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_Admin_morganizationunit_deactivate(varOrganizationUnitID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_NumberingSystemQuicksearch
            (
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varPurchasingOrganizationID,
            int varSalesOrganizationID,
            short varModuleSoftwareSubComponentID,
            int varParentNumberingsystemID,
            int varNumberingSystemID,
            string varCodeDescription,
            byte varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MNumberingSystem();
            return BL_Admin.Admin.ClsAdmin_MNumberingSystem.NumberingSystem_Quicksearch(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, varPurchasingOrganizationID, varSalesOrganizationID, varModuleSoftwareSubComponentID,
                 varParentNumberingsystemID, varNumberingSystemID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        //rupesh(getuserAccessDetail)

        [WebMethod]
        public DataSet GetUserAccessDetail
      (int varAccesstypeID,
          int varModualID)
        {
            DataSet Sql_MyDataset;
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            Sql_MyDataset = BL_Admin.Admin.ClsAdmin_MUser.UserAccess_Detail_Information(varAccesstypeID, varModualID);
            return Sql_MyDataset;
        }


        #region Admin_USystemConfiguration_HRConfig

        [WebMethod]
        public int Admin_USystemConfiguration_HRConfig_Update
        (
            bool varDisplaySupplierItemInReport,
            byte varMinimumEmploymentAge,
            int varGroupInfoLevel,
            string varCustomerName,
            int varConsolidatedReportingPhaseID,
            int varStampValidDuration,
            bool varBankCashAccountInJV
        )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration_HRConfig();
            return BL_Admin.Admin.ClsAdmin_USystemConfiguration_HRConfig.Update((bool)varDisplaySupplierItemInReport, varMinimumEmploymentAge, varGroupInfoLevel, varCustomerName, varConsolidatedReportingPhaseID, varStampValidDuration, varBankCashAccountInJV);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_USystemConfiguration_HRConfig_Search
        (
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
         )
        {

            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration_HRConfig();
            return BL_Admin.Admin.ClsAdmin_USystemConfiguration_HRConfig.Search(Session, out returnDataSet, out returnDataAdapter);

        }

        #endregion

        #region Admin_USystemConfiguration_SDConfig

        //Grid New Code
        [WebMethod]
        public DataSet Admin_USystemConfiguration_SDConfig_Search_Detail_Information
        (int varSDConfigID, int varCompanyID)
        {
            DataSet Sql_MyDataSet;
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration_SDConfig();
            Sql_MyDataSet = BL_Admin.Admin.ClsAdmin_USystemConfiguration_SDConfig.Search_Detail_Information(Session, varSDConfigID, varCompanyID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int Save_Detail_Information
        (int varCompanyID,
        DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal;
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration_SDConfig();
            returnVal = BL_Admin.Admin.ClsAdmin_USystemConfiguration_SDConfig.Save_Detail_Information(Session, varCompanyID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        [WebMethod]
        public byte Admin_USystemConfiguration_SDConfig_SavingValidations_Detail
         (
               int varCompanyID,
               int varSalesOrgID,
               int varDistributionChannelID,
               int varCommissionGroupID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //   BL_Finance.Finance.Initialize_ClsFI_MCompany();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();

            //if (varCompanyID != 0)
            //{
            //    if (BL_Finance.Finance.ClsFI_MCompany.Check_FI_MCompany_Deactivate(varCompanyID) == true)
            //    {
            //        return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
            //    }
            //}
            if (varSalesOrgID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrgID) == true)
                {
                    return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization;
                }
            }
            if (varCommissionGroupID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Check_SD_MCommissionGroup_parent_Deactivated(varCommissionGroupID, 0) == true)
                {
                    return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Commission_Group;
                }
            }
            return 0;
        }
        #endregion

        #region Admin_USystemConfiguration_Update


        [WebMethod]
        public int Admin_USystemConfiguration_Insert
            (
                int varOrganizationUnitID,
                Int16 varReceiptTypeID,
                Int16 varReceiptModeID,
                int varPriceListID,
                int varGroupTCDID,
                bool varIsfixed,
                int varCreditSalePriceListID,
                int varCreditSaleGroupTCDID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration();
            return BL_Admin.Admin.ClsAdmin_USystemConfiguration.Insert(Session, varOrganizationUnitID, varReceiptTypeID, varReceiptModeID, varPriceListID, varGroupTCDID, varIsfixed, varCreditSalePriceListID, varCreditSaleGroupTCDID
                );
        }

        [WebMethod]
        public int Admin_USystemConfiguration_Insert_WH
            (
                int varWarehouseID,
                Int16 varReceiptTypeID,
                Int16 varReceiptModeID,
                int varPriceListID,
                int varGroupTCDID,
                bool varIsfixed
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration();
            return BL_Admin.Admin.ClsAdmin_USystemConfiguration.Insert_WH(Session, varWarehouseID, varReceiptTypeID, varReceiptModeID, varPriceListID, varGroupTCDID, varIsfixed);
        }


        [WebMethod]
        public int Admin_USystemConfiguration_Update
            (
                int varCompanyID,
                byte varPaymentReceiptInstrumentExpireInMonth,
                byte varNoOfDaysForCollecton,
                decimal varAdhocItemCommissionPercentage,
                bool varPrintReportHeader,
                bool varPrintCompanyInformation,
                decimal varZoomLevel,
                decimal varDeductionRate,
                decimal varOvertimeRate,
                decimal varAbsentDeduction,
                bool varIgnorezerocreditlimit,
                bool varIncludeDeactiveInformationInReport,
                int varResidentAttributeID,
                int varOfficeAttributeID,
                bool varDeductPenaltyOnSaleReturn,
                int varAddressTemplateID,
                int varContactTemplateID,
                int varFaxAttributeID,
                int varSaleOrganizationID,
                int varDistributionChannelID,
                int varDefaultWholeSalePriceListID,
                int varDefaultRetailPriceListID,
                bool varAllowPurchaseReturnWithouReference,
                bool varAllowSaleReturnWithouReference,
                bool varAllowSaleReturnInDifferentOU,
                bool varAllowZeroValuePurchase,
                bool varAllowZeroValueSale,
                string varInvoicePrint,
                bool varShowDateInOtherLanguage,
                int varTransactionPhaseID,
                int varSupplierStatementPhaseID,
                int varCustomerStatementPhaseID,
                int varEmployeeStatementPhaseID,
                int varConsiderMonthsSaleInformation,
                int varPositiveStockAdjustmentByValueAuthorizationGroupID,
                int varNegativeStockAdjustmentByValueAuthorizationGroupID,
                int varPositiveStockAdjustmentByUnitsAuthorizationGroupID,
                int varNegativeStockAdjustmentByUnitsAuthorizationGroupID,
                bool varAllowPositiveStockAdjustmentByValue,
                bool varAllowNegativeStockAdjustmentByValue,
                bool varAllowPositiveStockAdjustmentByUnits,
                bool varAllowNegativeStockAdjustmentByUnits,
                string varItemRelatedRemark,
                int varPackSlipSignatureAuthorityEmployeeID,
                int varWeightUOMID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Reminder_Detail_Information
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration();
            return BL_Admin.Admin.ClsAdmin_USystemConfiguration.Update(Session, varCompanyID, varPaymentReceiptInstrumentExpireInMonth, varNoOfDaysForCollecton, varAdhocItemCommissionPercentage, varPrintReportHeader, varPrintCompanyInformation, varZoomLevel, varDeductionRate, varOvertimeRate, varAbsentDeduction, varIgnorezerocreditlimit, varIncludeDeactiveInformationInReport, varResidentAttributeID, varOfficeAttributeID, varFaxAttributeID, varDeductPenaltyOnSaleReturn, varAddressTemplateID, varContactTemplateID,
            varSaleOrganizationID, varDistributionChannelID, varDefaultWholeSalePriceListID, varDefaultRetailPriceListID, varAllowPurchaseReturnWithouReference, varAllowSaleReturnWithouReference, varAllowSaleReturnInDifferentOU, varAllowZeroValuePurchase, varAllowZeroValueSale, varInvoicePrint, varShowDateInOtherLanguage, varTransactionPhaseID, varSupplierStatementPhaseID, varCustomerStatementPhaseID, varEmployeeStatementPhaseID, varConsiderMonthsSaleInformation,
                 varPositiveStockAdjustmentByValueAuthorizationGroupID, varNegativeStockAdjustmentByValueAuthorizationGroupID, varPositiveStockAdjustmentByUnitsAuthorizationGroupID, varNegativeStockAdjustmentByUnitsAuthorizationGroupID, varAllowPositiveStockAdjustmentByValue, varAllowNegativeStockAdjustmentByValue, varAllowPositiveStockAdjustmentByUnits, varAllowNegativeStockAdjustmentByUnits, varItemRelatedRemark, varPackSlipSignatureAuthorityEmployeeID, varWeightUOMID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Reminder_Detail_Information);
        }

        [WebMethod]
        public int SystemConfiguration_OU_Update
            (
                int varOrganizationUnitID,
                Int16 varReceiptTypeID,
                Int16 varReceiptModeID,
                int varBankID,
                int varCashID,
                int varPriceListID,
                int varGroupTCDID,
                bool varIsfixed,
                int varCreditSalePriceListID,
                int varCreditSaleGroupTCDID,
                bool varAllowZeroValuePurchase,
                bool varAllowZeroValueSale,
                int varPurchaseAuthorizationGroupID,
                int varSaleAuthorizationGroupID,
                DataSet SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration();
            return BL_Admin.Admin.ClsAdmin_USystemConfiguration.Update_SystemConfiguration_OU(Session, varOrganizationUnitID, varReceiptTypeID, varReceiptModeID, varBankID, varCashID, varPriceListID, varGroupTCDID, varIsfixed, varCreditSalePriceListID, varCreditSaleGroupTCDID, varAllowZeroValuePurchase, varAllowZeroValueSale, varPurchaseAuthorizationGroupID, varSaleAuthorizationGroupID, SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType);
        }

        [WebMethod]
        public int SystemConfiguration_warehouse_Update
            (
                int varWarehouseID,
                Int16 varReceiptTypeID,
                Int16 varReceiptModeID,
                int varBankID,
                int varCashID,
                int varPriceListID,
                int varGroupTCDID,
                bool varIsfixed,
                bool varAllowZeroValuePurchase,
                bool varAllowZeroValueSale,
                int varPurchaseAuthorizationGroupID,
                int varSaleAuthorizationGroupID,
                DataSet SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration();
            return BL_Admin.Admin.ClsAdmin_USystemConfiguration.Update_SystemConfiguration_warehouse(Session, varWarehouseID, varReceiptTypeID, varReceiptModeID, varBankID, varCashID, varPriceListID, varGroupTCDID, varIsfixed, varAllowZeroValuePurchase, varAllowZeroValueSale, varPurchaseAuthorizationGroupID, varSaleAuthorizationGroupID, SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_USystemConfiguration_Search
            (int varCompanyID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration();
            return BL_Admin.Admin.ClsAdmin_USystemConfiguration.Systemconfiguration_companywise_Search(varCompanyID, out returnDataSet, out returnDataAdapter);
        }
        //sudhir
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_USystemConfiguration_OU_Search
            (int varOrganizationUnitID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration();
            return BL_Admin.Admin.ClsAdmin_USystemConfiguration.Systemconfiguration_OUWise_Search(Session, varOrganizationUnitID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_USystemConfiguration_OU_SSCSalesType_Search
            (
                BL_Common.Common.Enum_SoftwareSubComponent VarSoftwareSubComponentID,
                int varOrganizationUnitID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration();
            return BL_Admin.Admin.ClsAdmin_USystemConfiguration.SystemConfiguration_OUWise_SSCSalesType_Search(Session, (short)VarSoftwareSubComponentID, varOrganizationUnitID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_USystemConfiguration_warehouse_Search
            (int varWarehouseID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration();
            return BL_Admin.Admin.ClsAdmin_USystemConfiguration.Systemconfiguration_WHWise_Search(Session, varWarehouseID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet Admin_USystemConfiguration_Search_Detail_Information
            ()
        {
            DataSet Sql_MyDataSet;
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration();
            Sql_MyDataSet = BL_Admin.Admin.ClsAdmin_USystemConfiguration.Search_Detail_Information(Session);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Admin_USystemConfiguration_Search_Detail_Alert_Information
            (int varReminderConfigID)
        {
            DataSet Sql_MyDataSet;
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration();
            Sql_MyDataSet = BL_Admin.Admin.ClsAdmin_USystemConfiguration.Search_Detail_Information_Alert_Information(Session, varReminderConfigID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_USystemConfiguration_SystemConfiguration_OUWise_SSCSalesType_Search
            (short varSoftwareSubComponentID,
                int varOrganizationUnitID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration();
            return BL_Admin.Admin.ClsAdmin_USystemConfiguration.SystemConfiguration_OUWise_SSCSalesType_Search(Session, varSoftwareSubComponentID, varOrganizationUnitID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_USystemConfiguration_SystemConfiguration_WHWise_SSCSalesType_Search
            (short varSoftwareSubComponentID,
                int varWarehouseID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration();
            return BL_Admin.Admin.ClsAdmin_USystemConfiguration.SystemConfiguration_WHWise_SSCSalesType_Search(Session, varSoftwareSubComponentID, varWarehouseID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public byte Check_ZeroValue_Purchase_Sale(int OrganizationUnitID, int varWareHouseID, byte varSituationID)
        {
            // byte retValue;
            BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration();
            return BL_Admin.Admin.ClsAdmin_USystemConfiguration.Check_ZeroValue_Purchase_Sale(Session, OrganizationUnitID, varWareHouseID, varSituationID);
            // return retValue;

        }

        //[WebMethod]
        //public int Admin_USystemConfiguration_Save_Detail_Information
        //  (System.Web.SessionState.HttpSessionState Session,
        //      int CompanyID,
        //      DataSet SQL_MyDataSet_Detail_Information
        //    )
        //{
        //    int returnVal;
        //    BL_Admin.Admin.Initialize_ClsAdmin_USystemConfiguration();
        //    returnVal = BL_Admin.Admin.ClsAdmin_USystemConfiguration.Save_Detail_Information(Session,CompanyID,SQL_MyDataSet_Detail_Information);
        //    return returnVal;
        //}
        #endregion
        #region Gokul
        [WebMethod]
        public bool Check_UserDefineType_Deactivate
            (
               short varSoftwareSubComponentID,
               int varUserDefineTypeID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            return BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(varSoftwareSubComponentID, varUserDefineTypeID);
        }
        #endregion

        #region City_Station_Mapping
        [WebMethod]
        public DataSet Select_City_Mapping(int varTerritoryID, int varUserID)
        {
            DataSet Sql_MyDataSet;
            BL_Admin.Admin.Initialize_ClsAdmin_TCity_Mapping();
            Sql_MyDataSet = BL_Admin.Admin.ClsAdmin_TCity_Mapping.Search_Detail_Information(varTerritoryID, varUserID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Select_Station_Mapping(int varUserID, int varTerritoryID, int varCityID)
        {
            DataSet Sql_MyDataSet;
            BL_Admin.Admin.Initialize_ClsAdmin_TCity_Mapping();
            Sql_MyDataSet = BL_Admin.Admin.ClsAdmin_TCity_Mapping.Search_Detail_Information_Station(varUserID, varTerritoryID, varCityID);
            return Sql_MyDataSet;
        }
        #endregion

        #region
        [WebMethod]
        public DataSet Search_Documnet_SubCategory(int varSoftwareSubComponentID, int varSituationID, int varDocumnetCategoryID)
        {
            DataSet Sql_MyDataSet;
            BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
            Sql_MyDataSet = BL_Admin.Admin.ClsAdmin_MRolePrivilege.Search_Documnet_SubCategory(varSoftwareSubComponentID, varSituationID, varDocumnetCategoryID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Search_Documnet_SubCategoryDetail(int varDocumnetSubCategoryID, int varDocumnetCategoryID, int varSituationID, int varStatusID)
        {
            DataSet Sql_MyDataSet;
            BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
            Sql_MyDataSet = BL_Admin.Admin.ClsAdmin_MRolePrivilege.Search_Detail_Information1(varDocumnetSubCategoryID, varDocumnetCategoryID, varSituationID, varStatusID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int Insert
           (

                int vaDocumentSubCategoryID,
                int vaDocumentCategoryID,
                DataSet SQL_MyDataSet_Detail_Information

           )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
            return BL_Admin.Admin.ClsAdmin_MRolePrivilege.Insert(Session, vaDocumentSubCategoryID, vaDocumentCategoryID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int Update
            (int varDetailID, int varStatusID, string varStatus, int varModifybyID
                )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
            return BL_Admin.Admin.ClsAdmin_MRolePrivilege.Update(varDetailID, varStatusID, varStatus, varModifybyID);
        }

        #endregion


        [WebMethod]
        public DataSet Admin_MUser_ProcessMapping_Search_Detail_Information(
        
          int varUserID
          )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Admin_MUser_ProcessMapping_Search_Detail_Information( varUserID);
        }

        [WebMethod]
        public int Admin_MUser_ProcessMapping_Save_Information( int varUserID, int varCreatedByID, int varModifyByID,
     DataSet SQL_MyDataSet_Detail_Information
     )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUser();
            return BL_Admin.Admin.ClsAdmin_MUser.Admin_MUser_ProcessMapping_Save_Information(varUserID, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }


    }
}
