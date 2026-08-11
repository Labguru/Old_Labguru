using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;

namespace WS_DentaSoft
{
    /// <summary>
    /// Summary description for WS_General
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class WS_General : System.Web.Services.WebService
    {
        #region Get_Screen_Initial_Information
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


        #region General_Material_Info
        [WebMethod]
        public int General_Material_Info_Save
           (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            short varModuleSoftwareSubComponentID,
            int varModuleReferenceID,
            int varModuleID,
            int varJobEntryID,
            int varJobEntryReferenceID,
            int varCreatedByID,
            int varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information
              )
        {
            int returnVal;
            BL_General.General.Initialize_ClsGeneral_Material_Info();
            returnVal = BL_General.General.ClsGeneral_Material_Info.Save((short)varSoftwareSubComponentID, varModuleSoftwareSubComponentID,
            varModuleReferenceID, varModuleID, varJobEntryID, varJobEntryReferenceID, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information);
            return returnVal;

        }

        [WebMethod]
        public DataSet Common_Material_Info_Search_Detail_Information
                (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                   byte varOrganizationLanguageID,
                   byte varLoginLanguageId,
                    short varLoginUserID,
                   int varMaterialInformationID,
                   int varModuleReferenceID,
                   short varModuleSoftwareSubComponentID,
                   int varModuleID,
                   byte varMaterialTypeID,
                   int varMaterialID,
                    byte varMovementTypeID
                )
        {
            DataSet Sql_MyDataSet;
            BL_General.General.Initialize_ClsGeneral_Material_Info();
            Sql_MyDataSet = BL_General.General.ClsGeneral_Material_Info.Search_Detail_Information(varOrganizationLanguageID,
           varLoginLanguageId, varLoginUserID, varMaterialInformationID, varModuleReferenceID, varModuleSoftwareSubComponentID, varModuleID, varMaterialTypeID, varMaterialID, varMovementTypeID);
            return Sql_MyDataSet;
        }



        [WebMethod]
        public DataSet Material_Info_Search_Customer_Material_Summary
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varReferenceID,
                int varJobEntryID,
                int varJobEntryReferenceID,
                byte varMaterialTypeID,
                int varMaterialID,
                int varCustomerID,
                bool varIncludeAllImpression,
                bool varOnlyNonZeroQuantitiy
            )
        {
            DataSet Sql_MyDataSet;
            BL_General.General.Initialize_ClsGeneral_Material_Info();
            Sql_MyDataSet = BL_General.General.ClsGeneral_Material_Info.Search_Customer_Material_Summary((short)varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageid, varLoginOrganizationUnitID, varLoginUserid,
                varReferenceID, varJobEntryID, varJobEntryReferenceID, varMaterialTypeID, varMaterialID,
                varCustomerID, varIncludeAllImpression, varOnlyNonZeroQuantitiy);
            return Sql_MyDataSet;
        }






        [WebMethod]
        public int Common_Material_Info_Delete
            (
                int varMaterialInformationID,
                short varModuleSoftwareSubComponentID,
                int varModuleID,
                int varModuleReferenceID
            )
        {
            BL_General.General.Initialize_ClsGeneral_Material_Info();
            return BL_General.General.ClsGeneral_Material_Info.Delete(varMaterialInformationID, varModuleSoftwareSubComponentID, varModuleID, varModuleReferenceID);
        }

        [WebMethod]
        public DataSet General_Material_TransactionNumber_ModuleWise
            (int varModuleSoftwaresubComponentID,
                    int varModuleID,
                    int varModuleReferenceID,
                    string varJobEntryNo)
        {
            DataSet Sql_MyDataSet;
            BL_General.General.Initialize_ClsGeneral_Material_Info();
            Sql_MyDataSet = BL_General.General.ClsGeneral_Material_Info.TransactionNumber_ModuleWise(varModuleSoftwaresubComponentID, varModuleID, varModuleReferenceID, varJobEntryNo);
            return Sql_MyDataSet;
        }

        #endregion

        #region Common_TCD_Detail

        [WebMethod]
        public DataSet Common_TCD_Detail_Search
           (
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            BL_Common.Common.Enum_SoftwareSubComponent varModuleSoftwareSubComponentID,
            int varModuleID,
            int varModuleReferenceID,
            int varGroupTCDID,
            DateTime varTransactionDate,
            byte varTCDLevelID,
            byte varTCDTypeID,
            byte varSituationID)
        {
            DataSet Sql_MyDataSet;
            BL_General.General.Initialize_ClsCommon_TCD_Detail();
            Sql_MyDataSet = BL_General.General.ClsCommon_TCD_Detail.Search(Session, (short)varModuleSoftwareSubComponentID, varModuleID, varModuleReferenceID,
                                varGroupTCDID, varTransactionDate, varTCDLevelID, varTCDTypeID, varSituationID);
            return Sql_MyDataSet;
        }


        /// <summary>
        /// Customer - Invoice - Archive
        /// </summary>
        /// <param name="SQL_MyDataTable_TCD_Information"></param>
        /// <returns></returns>
         [WebMethod]
        public DataSet Common_TCD_Detail_Archive_Search
           (
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            BL_Common.Common.Enum_SoftwareSubComponent varModuleSoftwareSubComponentID,
            int varModuleID,
            int varModuleReferenceID,
            int varGroupTCDID,
            DateTime varTransactionDate,
            byte varTCDLevelID,
            byte varTCDTypeID,
            byte varSituationID)
        {
            DataSet Sql_MyDataSet;
            BL_General.General.Initialize_ClsCommon_TCD_Detail();
            Sql_MyDataSet = BL_General.General.ClsCommon_TCD_Detail.Archive_Search(Session, (short)varModuleSoftwareSubComponentID, varModuleID, varModuleReferenceID,
                                varGroupTCDID, varTransactionDate, varTCDLevelID, varTCDTypeID, varSituationID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public decimal Compute_Net_Amount
            (
                DataTable SQL_MyDataTable_TCD_Information
            )
        {
            BL_General.General.Initialize_ClsCommon_TCD_Detail();
            return BL_General.General.ClsCommon_TCD_Detail.Compute_Net_Amount(SQL_MyDataTable_TCD_Information);
        }

        public void Calculate_Grid_Percentage_Amount
            (decimal varGrossAmount, decimal varNetAmount, DataTable SQL_DataTable_TCD, DataTable SQL_DataTable_Slab, DataTable SQL_DataTable_OtherTCD, bool varFromTextChanged)
        {
            BL_General.General.Initialize_ClsCommon_TCD_Detail();
            BL_General.General.ClsCommon_TCD_Detail.Calculate_Grid_Percentage_Amount(varGrossAmount, varNetAmount, SQL_DataTable_TCD, SQL_DataTable_Slab, SQL_DataTable_OtherTCD, varFromTextChanged);
        }

        public void Calculate_Grid_Percentage_Amount_New
            (decimal varGrossAmount, decimal varNetAmount, DataTable SQL_DataTable_TCD, DataTable SQL_DataTable_Slab, DataTable SQL_DataTable_OtherTCD, bool varFromTextChanged)
        {
            BL_General.General.Initialize_ClsCommon_TCD_Detail();
            BL_General.General.ClsCommon_TCD_Detail.Calculate_Grid_Percentage_Amount_New(varGrossAmount, varNetAmount, SQL_DataTable_TCD, SQL_DataTable_Slab, SQL_DataTable_OtherTCD, varFromTextChanged);
        }

        public decimal Calculate_TDS_Amount
            (decimal varNetAmount, bool varFromTextChange, DataTable SQL_DataTable_TCD)
        {
            BL_General.General.Initialize_ClsCommon_TCD_Detail();
            return BL_General.General.ClsCommon_TCD_Detail.Calculate_TDS_Amount(varNetAmount, varFromTextChange, SQL_DataTable_TCD);
        }

        #endregion

        #region General_MScanClassDetailInformation
        [WebMethod]
        public int General_MScanClassDetailInformation_Save_Detail_Information
            (
               short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varClassManagementID,
                int varModuleID,
                int varModuleReferenceID,
                int varCreatedByID,
                string varDBCode,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnVal;
            BL_General.General.Initialize_ClsGeneral_MScanClassDetailInformation();
            returnVal = BL_General.General.ClsGeneral_MScanClassDetailInformation.Save_Detail_Information((short)varSoftwareSubComponentID, varLoginLanguageID, varClassManagementID, varModuleID, varModuleReferenceID, varCreatedByID, varDBCode, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        [WebMethod]
        public DataSet General_MScanClassDetailInformation_Search_Detail_Information
        (
             byte varOrganizationLanguageID,
              byte varLoginLanguageID,
              int varScanClassDetailInformationID,
              short varSoftwaresubcomponentID,
              int varClassManagementID,
              int varModuleID,
              int varModuleReferenceID,
              string varDBCode
        )
        {
            DataSet Sql_MyDataSet;
            BL_General.General.Initialize_ClsGeneral_MScanClassDetailInformation();
            Sql_MyDataSet = BL_General.General.ClsGeneral_MScanClassDetailInformation.Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageID, varScanClassDetailInformationID, varSoftwaresubcomponentID, varClassManagementID, varModuleID, varModuleReferenceID, varDBCode);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool Has_Available_Class_Attribute(int varClassManagementID, int varOrganizationUnitID)
        {
            BL_General.General.Initialize_ClsGeneral_MScanClassDetailInformation();
            return BL_General.General.ClsGeneral_MScanClassDetailInformation.Has_Available_Class_Attribute(varClassManagementID, varOrganizationUnitID);
        }

        #endregion

        #region Common_AvailiblityRule

        [WebMethod]
        public int Common_AvailiblityRule_Insert
            (
                short varSoftwareSubComponentID,
                int varModuleID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_General.General.Initialize_ClsCommon_AvailiblityRule();

            return BL_General.General.ClsCommon_AvailiblityRule.SaveDetailInformation(varSoftwareSubComponentID, varModuleID, varCreatedByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet Common_AvailiblityRule_Search
            (short varSoftwareSubComponentID,
                 int varModuleID,
                 byte varLoginLanguageID)
        {
            DataSet Sql_MyDataSet;
            BL_General.General.Initialize_ClsCommon_AvailiblityRule();
            Sql_MyDataSet = BL_General.General.ClsCommon_AvailiblityRule.Search_Detail_Information(varSoftwareSubComponentID, varModuleID, varLoginLanguageID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool Common_AvailiblityRule_Check_Availability_Rule_Exists
            (
               short varSoftwareSubComponentID,
               int varModuleID,
               int varCompanyID,
               int varExcludeModuleID
            )
        {
            bool retValue;
            BL_General.General.Initialize_ClsCommon_AvailiblityRule();
            retValue = BL_General.General.ClsCommon_AvailiblityRule.Check_Availability_Rule_Exists(varSoftwareSubComponentID, varModuleID, varCompanyID, varExcludeModuleID);
            return retValue;
        }

        #endregion

        #region Common_CommunicationRule - Added by Vikash

        [WebMethod]
        public int Common_CommunicationRule_Insert
            (
                short varSoftwareSubComponentID,
                int varModuleID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_General.General.Initialize_ClsCommon_CommunicationRule();

            return BL_General.General.ClsCommon_CommunicationRule.SaveDetailInformation(varSoftwareSubComponentID, varModuleID, varCreatedByID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public DataSet Common_CommunicationRule_Search
            (short varSoftwareSubComponentID,
                 int varModuleID,
                 byte varLoginLanguageID,
                int varLoginCompanyID,
                int varLoginOrganisationUnitID
            )
        {
            DataSet Sql_MyDataSet;
            BL_General.General.Initialize_ClsCommon_CommunicationRule();
            Sql_MyDataSet = BL_General.General.ClsCommon_CommunicationRule.Search_Detail_Information(varSoftwareSubComponentID, varModuleID, varLoginLanguageID, varLoginCompanyID, varLoginOrganisationUnitID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool Common_CommunicationRule_Check_Communication_Rule_Exists
            (
               short varSoftwareSubComponentID,
               int varModuleID,
               int varCompanyID,
               int varExcludeModuleID
            )
        {
            bool retValue;
            BL_General.General.Initialize_ClsCommon_CommunicationRule();
            retValue = BL_General.General.ClsCommon_CommunicationRule.Check_Communication_Rule_Exists(varSoftwareSubComponentID, varModuleID, varCompanyID, varExcludeModuleID);
            return retValue;
        }

        #endregion
        //added by sudhir
        public DataSet Common_TCD_Detail_Search
      (
           BL_Common.Common.Enum_SoftwareSubComponent varModuleSoftwareSubComponentID,
           int varModuleID,
           int varModuleReferenceID,
           int varGroupTCDID,
           DateTime varTransactionDate,
           byte varTCDTypeID,
           byte varTCDLevelID,
           byte varSituationID)
        {
            DataSet Sql_MyDataSet;
            BL_General.General.Initialize_ClsCommon_TCD_Detail();
            Sql_MyDataSet = BL_General.General.ClsCommon_TCD_Detail.Search(Session, (short)varModuleSoftwareSubComponentID, varModuleID, varModuleReferenceID,
                                varGroupTCDID, varTransactionDate, varTCDLevelID, varTCDTypeID, varSituationID);
            return Sql_MyDataSet;
        }
        //added by sudhir
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_TCD_Detail_DataSet
       (
       DataSet Common_TCD_Detail,
       RadGrid grdInvoiceTCD,
       out DataSet Sql_MyDataSet
       )
        {
            BL_General.General.Initialize_ClsCommon_TCD_Detail();
            return BL_General.General.ClsCommon_TCD_Detail.Update_Into_TCD_Detail_DataSet(Common_TCD_Detail, grdInvoiceTCD, out Sql_MyDataSet); ;
        }

        #region Common_CostCenterDetail
        [WebMethod]
        public DataSet Common_CostCenterDetail_Search
        (
            int varCostCenterDetailID,
            short varRefDocSoftwareSubComponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varRefDocDetailID,
            bool VarCopyFrom)
        {
            DataSet returnDataSet = new DataSet();
            BL_General.General.Initialize_ClsCommon_CostCenterDetail();
            return BL_General.General.ClsCommon_CostCenterDetail.Search_Detail_Information(Session, varCostCenterDetailID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, VarCopyFrom);
        }

        public DataSet Common_CostCenterDetail_Search_JVProvision
       (
           int varCostCenterDetailID,
           short varRefDocSoftwareSubComponentID,
           int varRefDocID,
           int varRefDocReferenceID,
           int varRefDocDetailID,
           bool VarCopyFrom,int varCopyFromVoucherType)
        {
            DataSet returnDataSet = new DataSet();
            BL_General.General.Initialize_ClsCommon_CostCenterDetail();
            return BL_General.General.ClsCommon_CostCenterDetail.Search_Detail_Information_JVProvision(Session, varCostCenterDetailID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, VarCopyFrom, varCopyFromVoucherType);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_TCD_Detail_DataSet_New
      (
      DataSet Common_TCD_Detail,
      RadGrid grdInvoiceTCD,
      BL_Common.Common.Enum_SoftwareComponent varSoftwareComponent,
      BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo varRounding_UpTo,
      out DataSet Sql_MyDataSet
      )
        {
            BL_General.General.Initialize_ClsCommon_TCD_Detail();
            Sql_MyDataSet = null;
            return BL_General.General.ClsCommon_TCD_Detail.Update_Into_TCD_Detail_DataSet_New(Session, Common_TCD_Detail, grdInvoiceTCD,
             varSoftwareComponent, varRounding_UpTo, out Sql_MyDataSet); 
        }


       public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_TCD_Detail_DataSet_New1
      (
      DataSet Common_TCD_Detail,
      RadGrid grdInvoiceTCD,
      BL_Common.Common.Enum_SoftwareComponent varSoftwareComponent,
      BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo varRounding_UpTo,
      out DataSet Sql_MyDataSet
      )
        {
            BL_General.General.Initialize_ClsCommon_TCD_Detail();
            Sql_MyDataSet = null;
            return BL_General.General.ClsCommon_TCD_Detail.Update_Into_TCD_Detail_DataSet_New1(Session, Common_TCD_Detail, grdInvoiceTCD,
             varSoftwareComponent, varRounding_UpTo, out Sql_MyDataSet);
        }

        public decimal Compute_Net_Amount_New
            (
                decimal varAdjustmentamount,
                decimal varGrossamount,
                DataTable SQL_MyDataTable_TCD_Information
            )
        {
            BL_General.General.Initialize_ClsCommon_TCD_Detail();
            return BL_General.General.ClsCommon_TCD_Detail.Compute_Net_Amount(varAdjustmentamount, varGrossamount, SQL_MyDataTable_TCD_Information);
        }
        public decimal Compute_Net_Amount_New1
           (
               decimal varAdjustmentamount,
               decimal varGrossamount,
               DataTable SQL_MyDataTable_TCD_Information
           )
        {
            BL_General.General.Initialize_ClsCommon_TCD_Detail();
            return BL_General.General.ClsCommon_TCD_Detail.Compute_Net_Amount_New(varAdjustmentamount, varGrossamount, SQL_MyDataTable_TCD_Information);
        }
        #endregion

    }
}
        