using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using Ionic.Zip;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Globalization;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using Microsoft.WindowsAzure.Storage.Auth;
using System.Net;
using RestSharp;
using Newtonsoft.Json;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TCustomerInvoice : System.Web.UI.Page
    {

        //*** Replace PP_TCustomerInvoice With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TCustomerInvoice = 0;
        //const byte pconstDataSet_Table_PP_MPriceList = 1;
        //const byte pconstDataSet_Table_PP_MAlloy = 2;

        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Finance objWS_Finance;
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;
        string FolderPath = string.Empty;
        const string pconst_grdInvoiceInformation_Select = "Select";
        const string pconst_grdInvoiceInformation_CustomerInvoiceDetailID = "CustomerInvoiceDetailID";
        const string pconst_grdInvoiceInformation_ReferenceID = "ReferenceID";
        const string pconst_grdInvoiceInformation_CustomerInvoiceID = "CustomerInvoiceID";
        const string pconst_grdInvoiceInformation_JobEntryID = "JobEntryID";
        const string pconst_grdInvoiceInformation_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdInvoiceInformation_JobEntryNo = "JobEntryNo";
        const string pconst_grdInvoiceInformation_JobEntryDate = "JobEntryDate";
        const string pconst_grdInvoiceInformation_JobEntryReferenceEntryNo = "JobEntryReferenceEntryNo";
        const string pconst_grdInvoiceInformation_Patient = "Patient";
        const string pconst_grdInvoiceInformation_ReferenceCustomerID = "CustomerID";
        const string pconst_grdInvoiceInformation_ReferenceCustomerCode = "CustomerCode@";
        const string pconst_grdInvoiceInformation_ReferenceCustomer = "Customer";
        const string pconst_grdInvoiceInformation_CustomerID = "ReferenceCustomerID";
        const string pconst_grdInvoiceInformation_CustomerCode = "ReferenceCustomerCode@";
        const string pconst_grdInvoiceInformation_Customer = "ReferenceCustomer";
        const string pconst_grdInvoiceInformation_ProductID = "ProductID";
        const string pconst_grdInvoiceInformation_ProductCode = "ProductCode";
        const string pconst_grdInvoiceInformation_Product = "Product";
        const string pconst_grdInvoiceInformation_Tooth = "Tooth";
        const string pconst_grdInvoiceInformation_Unit = "Unit";
        const string pconst_grdInvoiceInformation_UnitRate = "UnitRate";
        const string pconst_grdInvoiceInformation_AlloyWeight = "AlloyWeight";
        const string pconst_grdInvoiceInformation_AlloyRate = "AlloyRate";
        const string pconst_grdInvoiceInformation_TotalPrice = "TotalPrice";
        const string pconst_grdInvoiceInformation_Remark = "Remark";
        const string pconst_grdInvoiceInformation_Createdby = "Createdby";
        const string pconst_grdInvoiceInformation_CreationDate = "CreationDate";
        const string pconst_grdInvoiceInformation_ModifyBy = "ModifyBy";
        const string pconst_grdInvoiceInformation_ModificationDate = "ModificationDate";

        //********
        const int pconst_grdInvoiceInformation_ColIndex_Edit = 0;
        const int pconst_grdInvoiceInformation_ColIndex_Delete = 1;
        const int pconst_grdInvoiceInformation_ColIndex_Select = 2;
        const int pconst_grdInvoiceInformation_ColIndex_CustomerInvoiceDetailID = 3;
        const int pconst_grdInvoiceInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdInvoiceInformation_ColIndex_CustomerInvoiceID = 5;
        const int pconst_grdInvoiceInformation_ColIndex_JobEntryID = 6;
        const int pconst_grdInvoiceInformation_ColIndex_JobEntryReferenceID = 7;
        const int pconst_grdInvoiceInformation_ColIndex_JobEntryNo = 8;
        const int pconst_grdInvoiceInformation_ColIndex_JobEntryDate = 9;
        const int pconst_grdInvoiceInformation_ColIndex_JobEntryReferenceEntryNo = 10;
        const int pconst_grdInvoiceInformation_ColIndex_Patient = 11;
        const int pconst_grdInvoiceInformation_ColIndex_CustomerID = 12;
        const int pconst_grdInvoiceInformation_ColIndex_CustomerCode = 13;
        const int pconst_grdInvoiceInformation_ColIndex_Customer = 14;
        const int pconst_grdInvoiceInformation_ColIndex_ReferenceCustomerID = 15;
        const int pconst_grdInvoiceInformation_ColIndex_ReferenceCustomerCode = 16;
        const int pconst_grdInvoiceInformation_ColIndex_ReferenceCustomer = 17;
        const int pconst_grdInvoiceInformation_ColIndex_ProductID = 18;
        const int pconst_grdInvoiceInformation_ColIndex_ProductCode = 19;
        const int pconst_grdInvoiceInformation_ColIndex_Product = 20;
        const int pconst_grdInvoiceInformation_ColIndex_Tooth = 21;
        const int pconst_grdInvoiceInformation_ColIndex_Unit = 22;
        const int pconst_grdInvoiceInformation_ColIndex_UnitRate = 23;
        const int pconst_grdInvoiceInformation_ColIndex_AlloyWeight = 24;
        const int pconst_grdInvoiceInformation_ColIndex_AlloyRate = 25;
        const int pconst_grdInvoiceInformation_ColIndex_TotalPrice = 26;
        const int pconst_grdInvoiceInformation_ColIndex_Remark = 27;
        const int pconst_grdInvoiceInformation_ColIndex_Createdby = 28;
        const int pconst_grdInvoiceInformation_ColIndex_CreationDate = 29;
        const int pconst_grdInvoiceInformation_ColIndex_ModifyBy = 30;
        const int pconst_grdInvoiceInformation_ColIndex_ModificationDate = 31;


        //******

        //const string pconstDataSet_Table_PP_MPriceList_PriceListID = "PriceListID";
        //const string pconstDataSet_Table_PP_MPriceList_JobEntryID = "JobEntryID";
        //const string pconstDataSet_Table_PP_MPriceList_JobEntryReferenceID = "JobEntryReferenceID";
        //const string pconstDataSet_Table_PP_MPriceList_ProductID = "ProductID";
        //const string pconstDataSet_Table_PP_MPriceList_PriceListEffectiveFrom = "PriceListEffectiveFrom";
        //const string pconstDataSet_Table_PP_MPriceList_PriceListEffectiveTo = "PriceListEffectiveTo";
        //const string pconstDataSet_Table_PP_MPriceList_UnitRate = "UnitRate";
        //const string pconstDataSet_Table_PP_MPriceList_PricingFactor = "PricingFactor";
        //const string pconstDataSet_Table_PP_MPriceList_RoundTypeID = "RoundTypeID";
        //const string pconstDataSet_Table_PP_MPriceList_ActualRate = "ActualRate";
        //const string pconstDataSet_Table_PP_MPriceList_FixedRate = "FixedRate";
        //const string pconstDataSet_Table_PP_MPriceList_MinimumRate = "MinimumRate";
        //const string pconstDataSet_Table_PP_MPriceList_MaximumRate = "MaximumRate";

        //******
        //const string pconstDataSet_Table_PP_MAlloy_AlloyID = "AlloyID";
        //const string pconstDataSet_Table_PP_MAlloy_JobEntryID = "JobEntryID";
        //const string pconstDataSet_Table_PP_MAlloy_JobEntryReferenceID = "JobEntryReferenceID";
        //const string pconstDataSet_Table_PP_MAlloy_ProductID = "ProductID";
        //const string pconstDataSet_Table_PP_MAlloy_AlloyEffectiveFrom = "AlloyEffectiveFrom";
        //const string pconstDataSet_Table_PP_MAlloy_AlloyEffectiveTo = "AlloyEffectiveTo";
        //const string pconstDataSet_Table_PP_MAlloy_Rate = "Rate";
        //const string pconstDataSet_Table_PP_MAlloy_CurrencyID = "CurrencyID";

        //******
        const string pconst_grdInvoiceTCD_Edit = "Edit";
        const string pconst_grdInvoiceTCD_Delete = "Delete";
        const string pconst_grdInvoiceTCD_TCDID = "TCDID#";
        const string pconst_grdInvoiceTCD_GroupTCDID = "GroupTCDID";
        const string pconst_grdInvoiceTCD_TCDCode = "TCDCode@";
        const string pconst_grdInvoiceTCD_TCD = "TCD$";
        const string pconst_grdInvoiceTCD_TCDType = "TCDType";
        const string pconst_grdInvoiceTCD_HasEffectOnNetRate = "HasEffectOnNetRate";
        const string pconst_grdInvoiceTCD_Percentage = "Percentage";
        const string pconst_grdInvoiceTCD_Amount = "Amount";
        const string pconst_grdInvoiceTCD_SupplierID = "SupplierID";
        const string pconst_grdInvoiceTCD_SupplierCode = "SupplierCode";
        const string pconst_grdInvoiceTCD_Supplier = "Supplier";
        const string pconst_grdInvoiceTCD_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdInvoiceTCD_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdInvoiceTCD_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdInvoiceTCD_CommonGroupTCDDetailID = "CommonGroupTCDDetailID";
        const string pconst_grdInvoiceTCD_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
        const string pconst_grdInvoiceTCD_ModuleID = "ModuleID";
        const string pconst_grdInvoiceTCD_ModuleReferenceID = "ModuleReferenceID";
        const string pconst_grdInvoiceTCD_Fixed = "Fixed";
        const string pconst_grdInvoiceTCD_TCDTypeID = "TCDTypeID";
        const string pconst_grdInvoiceTCD_TCDBasisID = "TCDBasisID";
        const string pconst_grdInvoiceTCD_TCDLevelID = "TCDLevelID";
        const string pconst_grdInvoiceTCD_SerialNo = "SerialNo";
        const string pconst_grdInvoiceTCD_Remark = "Remark";
        const string pconst_grdInvoiceTCD_TCDAppliedOnID = "TCDAppliedOnID";
        const string pconst_grdInvoiceTCD_TCDAccountRuleID = "TCDAccountRuleID";
        const string pconst_grdInvoiceTCD_RoundTypeID = "RoundTypeID";
        const string pconst_grdInvoiceTCD_SupplierIsMandatory = "SupplierIsMandatory";
        const string pconst_grdInvoiceTCD_Value = "Value";
        const string pconst_grdInvoiceTCD_SlabBased = "SlabBased";
        const string pconst_grdInvoiceTCD_CalculateGST = "CalculateGST";

        const int pconst_grdInvoiceTCD_ColIndex_Edit = 0;
        const int pconst_grdInvoiceTCD_ColIndex_Delete = 1;
        const int pconst_grdInvoiceTCD_ColIndex_TCDID = 2;
        const int pconst_grdInvoiceTCD_ColIndex_GroupTCDID = 3;
        const int pconst_grdInvoiceTCD_ColIndex_TCDCode = 4;
        const int pconst_grdInvoiceTCD_ColIndex_TCD = 5;
        const int pconst_grdInvoiceTCD_ColIndex_TCDType = 6;

        const int pconst_grdInvoiceTCD_ColIndex_HasEffectOnNetRate = 7;
        const int pconst_grdInvoiceTCD_ColIndex_Percentage = 8;
        const int pconst_grdInvoiceTCD_ColIndex_Amount = 9;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierID = 10;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierCode = 11;
        const int pconst_grdInvoiceTCD_ColIndex_Supplier = 12;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccountID = 13;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccountCode = 14;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccount = 15;
        const int pconst_grdInvoiceTCD_ColIndex_CommonGroupTCDDetailID = 16;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleSoftwareSubComponentID = 17;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleID = 18;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleReferenceID = 19;
        const int pconst_grdInvoiceTCD_ColIndex_Fixed = 20;
        const int pconst_grdInvoiceTCD_ColIndex_TCDTypeID = 21;
        const int pconst_grdInvoiceTCD_ColIndex_TCDBasisID = 22;
        const int pconst_grdInvoiceTCD_ColIndex_TCDLevelID = 23;
        const int pconst_grdInvoiceTCD_ColIndex_SerialNo = 24;
        const int pconst_grdInvoiceTCD_ColIndex_Remark = 25;
        const int pconst_grdInvoiceTCD_ColIndex_TCDAppliedOnID = 26;
        const int pconst_grdInvoiceTCD_ColIndex_TCDAccountRuleID = 27;
        const int pconst_grdInvoiceTCD_ColIndex_RoundTypeID = 28;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierIsMandatory = 29;
        const int pconst_grdInvoiceTCD_ColIndex_Value = 30;
        const int pconst_grdInvoiceTCD_ColIndex_SlabBased = 31;
        #endregion

        # region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationUnitCode.ErrorMessage = (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvInvoiceNo.ErrorMessage = (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvdtpInvoiceDate.ErrorMessage = (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvBillingBranchCode.ErrorMessage = (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvCustomer.ErrorMessage = (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                //$$$ If code generation setting is automatic.

                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet) == null ? null : (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet) == null ? null : (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["CustomerInvoiceID"] = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CustomerInvoiceID"].ToString();
                ViewState["ReferenceID"] = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                ViewState["CC_Email_ID"] = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CC_Email_ID"].ToString();
                ViewState["CC_PhoneNo"] = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CC_PhoneNo"].ToString();
                ViewState["ZohoID"] = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]
                    ["ZohoID"].ToString();
                ViewState["Message"] = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]
                    ["Message"].ToString();


                hdfOrganizationUnitID.Value = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();

                ViewState["LegacyCode"] = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["LegacyCode"].ToString();

                // Added by Sudhir
                bool FinancialYearClose_New = BL_Common.Form_Common_Method.Check_FinancialYearClose_New_OR_Not(Convert.ToInt16(ViewState["ReferenceID"]));
                objLogin_Information.FinancialYearClose_New = FinancialYearClose_New;
                // End

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                cmbNumberingType.Items.Clear();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                cmbNumberingType.SelectedValue = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                txtNumberingTypeDescription.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                cmbNumberingType.Enabled = false;
                Set_Numbering_System_ViewState();

                txtInvoiceNo.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                dtpInvoiceDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Transactiondate"]);

                //<<rupesh
                dtpOperationalDate_Top.Value = Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                //>>

                txtReferenceEntryNo.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["EntryDate"]);

                hdfCustomerID.Value = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                hdfGeneralLedgerAccountID.Value = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"].ToString();
                txtCustomerCode.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomer.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Customer"].ToString();

                txtCustomerCreditLimit.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CustomerCreditLimit"].ToString();
                txtInvoiceCreditLimit.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["InvoiceCreditLimit"].ToString();
                txtOutStandingDueAmount.Text = Math.Round(Convert.ToDecimal((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["PreviousBalance"]), 2).ToString();

                txtCustomerCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;
                // AdDeD bY vIVEk
                txtAdjustmentAmount.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString();
                cmbFormtoReceive.SelectedValue = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["FormID"].ToString();
                txtFormSerialNo.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["FormSerialNo"].ToString();
                if ((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["FormIssueDate"] == DBNull.Value)
                {
                    dtpFormIssueDate.SelectedDate = null;
                }
                else
                {
                    dtpFormIssueDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["FormIssueDate"]);
                }
                hdfReferenceCustomerID.Value = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ReferenceCustomerID"].ToString();
                txtReferenceCustomerCode.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ReferenceCustomerCode"].ToString();
                txtReferenceCustomer.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ReferenceCustomer"].ToString();

                txtReferenceCustomerCode.ReadOnly = true;
                imgbtnReferenceCustomer.Enabled = false;

                hdfBillingBranchID.Value = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CustomerBranchID"].ToString();
                txtBillingBranchCode.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"].ToString();
                txtBillingBranch.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CustomerBranch"].ToString();

                hdfPayTermID.Value = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                txtPayTermCode.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                txtPayTerm.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();

                hdfCourierID.Value = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CourierID"].ToString();
                txtCourierCode.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CourierCode"].ToString();
                txtCourier.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Courier"].ToString();

                txtAirwayBillNo.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["AirwayBillNumber"].ToString();

                hdfGroupTCDID.Value = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCD.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();

                hdfEmergencyGroupTCDID.Value = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["EmergencyGroupTCDID"].ToString();
                txtEmergencyGroupTCDCode.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["EmergencyGroupTCDCode"].ToString();
                txtEmergencyGroupTCD.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["EmergencyGroupTCD"].ToString();
                //txtShippingInbound.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ShippingCharges"].ToString();
                hdfSearchComponent.Value = "";

                hdfLoginOULegacyCode.Value = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["LegacyCode"].ToString();
                if ((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["DueDate"] == DBNull.Value)
                {
                    dtpConsideredJobDueDate.SelectedDate = null;
                }
                else
                {
                    if (Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["DueDate"]) == objLogin_Information.NullDate)
                    {
                        dtpConsideredJobDueDate.SelectedDate = null;
                    }
                    else
                    {
                        dtpConsideredJobDueDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["DueDate"]);
                    }
                }
                btnAccountEffect.Visible = true;
                btnAccountEffect_Top.Visible = true;
                if (objLogin_Information.LoginCompanyCode == "Laxmi Dental" || objLogin_Information.LoginCompanyCode == "Laxmi-USA")
                {
                    lnkbtnOtherInfo.Visible = true;
                    lnkbtnOtherInfo_Top.Visible = true;
                }
                lblCity.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CityName"].ToString();
                hdfDeliveryZoneID.Value = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["DeliveryZoneID"].ToString();

                txtRemarks.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                txtTCDAmount.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["TCDAmount"].ToString();
                txtDiscount.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["DisCountAmount"].ToString();
                txtLateFee.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["LateFeeAmount"].ToString();
                txtConvenienceCharge.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ConvenienceFeeAmount"].ToString();
                txtShippingInbound.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["InboundShippingAmount"].ToString();
                txtShippingOutbound.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["OutboundShippingAmount"].ToString();
                txtCreditAmount.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CreditCasesAmount"].ToString();
                txtArticulator.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ArticulatorAmount"].ToString();
                txtMillingCaseAmt.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["MillingCaseAmt"].ToString();
                cmbCurrency.SelectedValue = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();


                chkIs3ShapeInvoice.Enabled = true;
                chkIs3ShapeInvoice.Checked = Convert.ToBoolean((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Is3ShapeInvoice"].ToString());
                chkIs3ShapeInvoice.Enabled = false;
                cmbCurrency.Enabled = false;
                if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    txtExchangeRate.ReadOnly = true;
                }
                else
                {
                    txtExchangeRate.ReadOnly = false;
                }
                txtExchangeRate.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();
                //*** Screen wise changes

                lblCreatedBy.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                lblBooksInvoiceID.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ZohoID"].ToString()  == "0"
                    ? "" : (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ZohoID"].ToString();
                lblBooksInvoiceNo.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ZohoNo"].ToString() == "0"
                    ? "" : (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ZohoNo"].ToString();


                //txtGSTAmount_SC.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GSTAmount_SC"].ToString());

                //ViewState["GSTAmount_SC_IGST"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_IGST"].ToString());
                txtShippingBillNo.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ShippingBillNo"].ToString();


                if (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ShippingBillDate"] == DBNull.Value)
                {
                    dtpShippingBillDate.SelectedDate = null;
                }
                else
                {
                    dtpShippingBillDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ShippingBillDate"]);
                }

                txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord_Top.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows.Count.ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows.Count.ToString();
                if (ViewState["Common_Invoice_TCD_DataSet"] != null)
                {
                    (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).AcceptChanges();

                }

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false);
                Get_Document_Amount(Convert.ToInt32(ViewState["CustomerInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]));
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, false, false);
                // Set_Invoice_TCD();
                if (ViewState["Common_Invoice_TCD_DataSet"] != null)
                {
                    objWS_General = new WS_DentaSoft.WS_General();
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
                }
                else
                {
                }
                ViewState["InvoiceOUID"] = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["InvoiceOUID"].ToString();
                ViewState["InvoiceOrganizationunit"] = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["InvoiceOrganizationunit"].ToString();
                ViewState["InvoiceOrganizationUnitCode"] = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["InvoiceOrganizationUnitCode"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);

                txtGSTAmount_SC.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GSTAmount_SC"].ToString());

                ViewState["GSTAmount_SC_IGST"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_IGST"].ToString());
                ViewState["GSTAmount_SC_CGST"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_CGST"].ToString());
                ViewState["GSTAmount_SC_SGST"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_SGST"].ToString());

                string[] varAdjustmentamountEffectiveDate = Convert.ToString(BL_Common.Common.Const_Adjustmentamount_EffectiveDate).Split('-').ToArray();
                DateTime newAdjustmentamountEffectDate = new DateTime(Convert.ToInt32(varAdjustmentamountEffectiveDate[0]), Convert.ToInt32(varAdjustmentamountEffectiveDate[1]), Convert.ToInt32(varAdjustmentamountEffectiveDate[2]));

                //var varparameterDate = DateTime.ParseExact("10-04-2018", "dd-MM-yyyy", CultureInfo.InvariantCulture);
                var vartransactiondate = dtpInvoiceDate.SelectedDate;

                if (vartransactiondate <= newAdjustmentamountEffectDate.Date || cmbCurrency.SelectedItem.Value != Convert.ToString(BL_Common.Common.Const_CurrencyID_INR))
                {
                    txtAdjustmentAmount.Text = "0";
                    txtAdjustmentAmount.ReadOnly = false;

                    if (Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text) != 1)
                    {
                        txtNetAmount.Text = (
                                             (
                                             Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                             Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                             Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                             Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text) +
                                             Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                             Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                             Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                             Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                             Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                             Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text)) -
                                             (
                                              Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                              Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                             ).ToString();
                    }
                    else
                    {
                        txtNetAmount.Text = (
                                             (
                                             Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                             Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                             Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                             Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text) +
                                             Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                             Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                             Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                             Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                             Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                             Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text) +
                                             Convert.ToDecimal(txtGSTAmount_SC.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount_SC.Text)) -
                                             (
                                              Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                              Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                             ).ToString();
                    }
                }
                else
                {
                    txtAdjustmentAmount.ReadOnly = true;

                    if (Convert.ToDecimal(txtExchangeRate.Text) != 1)
                    {
                        txtNetAmount.Text = (
                                            (
                                            Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                            Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                            Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                            Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                            Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                            Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                            Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                            Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                            Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text)) -
                                            (
                                             Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                             Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                            ).ToString();
                    }
                    else
                    {
                        txtNetAmount.Text = (
                                            (
                                            Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                            Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                            Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                            Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                            Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                            Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                            Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                            Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                            Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text) +
                                            Convert.ToDecimal(txtGSTAmount_SC.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount_SC.Text)) -
                                            (
                                             Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                             Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                            ).ToString();
                    }

                    if (vartransactiondate <= newAdjustmentamountEffectDate.Date || cmbCurrency.SelectedItem.Value != Convert.ToString(BL_Common.Common.Const_CurrencyID_INR))
                    {
                        txtAdjustmentAmount.Text = "0";
                        txtAdjustmentAmount.ReadOnly = false;
                    }
                    else
                    {
                        txtAdjustmentAmount.Text = Convert.ToString(
                                              (Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0)
                                              - Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 2)
                                              ));
                    }
                    txtNetAmount.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0));




                }
                txtNetAmountinINR.Text = (Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) *
                                        Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();

                // SetOULogo(Convert.ToInt32(ViewState["InvoiceOUID"]), Convert.ToString(ViewState["InvoiceOrganizationunit"]));

                //if ((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
                //{
                //    SetOULogo(Convert.ToInt32(ViewState["InvoiceOUID"]), Convert.ToString(ViewState["InvoiceOrganizationunit"]));
                //}
                ////if (Convert.ToInt32(hdfDeliveryZoneID.Value == "" ? "0" : hdfDeliveryZoneID.Value) == 372 && Convert.ToInt32(hdfOrganizationUnitID.Value) == 7) //lmc 
                ////{
                ////    SetOULogo(Convert.ToInt32(14), "Lab Milling Centre");
                ////}
                //else
                //{
                //    SetOULogo(Convert.ToInt32(hdfOrganizationUnitID.Value), txtOrganizationUnit.Text.Trim());
                //}

                if (objLogin_Information.LoginCompanyCode == "Laxmi Dental" || objLogin_Information.LoginCompanyCode == "Laxmi-USA")
                {
                    Activate_Related_Buttons();
                }

                if (Convert.ToDecimal(txtExchangeRate.Text) == 1)
                {
                    btnExportGST.Visible = false;
                }
                else
                {
                    btnExportGST.Visible = true;
                }


                objWS_General.Dispose();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        public bool Check_Zoho_State(long ZohoID)
        {
            try
            {
                if (ZohoID == 0)
                {
                    return false;
                }
                var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Odoo/Invoice_Search?id=" + ZohoID);

                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                request.AddHeader("postman-token", "6c934297-79cb-766a-0bc2-bd1ce60840f6");
                request.AddHeader("cache-control", "no-cache");
                IRestResponse response = client.Execute(request);
                dynamic json = JsonConvert.DeserializeObject(response.Content);
                if (json.data[0] != null)
                {
                    if (json.data[0].state.ToString() != "draft")
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                    //json.data[0].state.ToString()
                }
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert(ex.Message);
                return false;
            }
            
            return false;
        }

        public bool Delete_Zoho_Invoice(long ZohoID)
        {
            try
            {
                if (ZohoID == 0)
                {
                    return true;
                }

                //var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Zoho/DeleteInvoice?InvoiceID=" + ZohoID + "&OUID="+ hdfOrganizationUnitID.Value);
                var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Zoho/DeleteInvoice");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("postman-token", "6c934297-79cb-766a-0bc2-bd1ce60840f6");
                request.AddHeader("cache-control", "no-cache");
                request.AddHeader("Content-Type", "application/json");
                var body = @"{""InvoiceID"":" + @"""" + Convert.ToString(ZohoID) + @"""" + "," +
                                @"""OUID"":"  + Convert.ToInt32(hdfOrganizationUnitID.Value) + @"}";
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                dynamic json = JsonConvert.DeserializeObject(response.Content);
                return true;
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert(ex.Message);
                return false;
            }

        }

        //public void Zoho_Cancel_Invoice(long ZohoID)
        //{
        //    try
        //    {
        //        if (ZohoID != 0)
        //        {
        //            var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Odoo/Invoice_Cancel?id=" + ZohoID);

        //            client.Timeout = -1;
        //            var request = new RestRequest(Method.GET);
        //            request.AddHeader("postman-token", "6c934297-79cb-766a-0bc2-bd1ce60840f6");
        //            request.AddHeader("cache-control", "no-cache");
        //            IRestResponse response = client.Execute(request);
        //            dynamic json = JsonConvert.DeserializeObject(response.Content);
        //        }           
                
                
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert(ex.Message);
               
        //    }

            
        //}

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, txtInvoiceNo, txtInvoiceNo.ID, imgbtnInvoiceNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode, txtPayTermCode.ID, imgbtnPayTerm.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtEmergencyGroupTCDCode, txtEmergencyGroupTCDCode.ID, imgbtnEmergencyGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtBranchCode, txtBranchCode.ID, imgbtnBranchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtBillingBranchCode, txtBillingBranchCode.ID, imgbtnBillingBranchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtReferenceCustomerCode, txtReferenceCustomerCode.ID, imgbtnReferenceCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtImpressionNo, txtImpressionNo.ID, imgbtnImpressionNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtCourierCode, txtCourierCode.ID, imgbtnCourier.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, hlnkHelp);
        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoice, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_invoicetype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoice1, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_invoicetype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFormtoReceive, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_Form, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_Form), objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtInvoiceNo.Text.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Transactiondate"] = dtpInvoiceDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"] = txtReferenceEntryNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CustomerID"] = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomer.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["PayTermID"] = Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["PayTermCode"] = txtPayTermCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["PayTerm"] = txtPayTerm.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CourierID"] = Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CourierCode"] = txtCourierCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Courier"] = txtCourier.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["AirwayBillNumber"] = txtAirwayBillNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCD.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["EmergencyGroupTCDID"] = Convert.ToInt32(hdfEmergencyGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmergencyGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["EmergencyGroupTCDCode"] = txtEmergencyGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["EmergencyGroupTCD"] = txtEmergencyGroupTCD.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["DueDate"] = Convert.ToDateTime(dtpConsideredJobDueDate.SelectedDate == null ? objLogin_Information.NullDate : dtpConsideredJobDueDate.SelectedDate);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim());

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CustomerBranchID"] = Convert.ToInt32(hdfBillingBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBillingBranchID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"] = txtBillingBranchCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CustomerBranch"] = txtBillingBranch.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ReferenceCustomerID"] = hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ReferenceCustomerCode"] = txtReferenceCustomerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ReferenceCustomer"] = txtReferenceCustomer.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["TCDAmount"] = txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["FormID"] = cmbFormtoReceive.SelectedValue;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ShippingCharges"] = txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Is3ShapeInvoice"] = chkIs3ShapeInvoice.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GSTAmount_SC"] = txtGSTAmount_SC.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGSTAmount_SC.Text.Trim());

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_IGST"] = ViewState["GSTAmount_SC_IGST"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_CGST"] = ViewState["GSTAmount_SC_CGST"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_SGST"] = ViewState["GSTAmount_SC_SGST"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ShippingBillNo"] = txtShippingBillNo.Text.Trim();
                if (dtpShippingBillDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ShippingBillDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ShippingBillDate"] = dtpShippingBillDate.SelectedDate;
                }


                //*** Screen wise changes
                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_TCustomerInvoice_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }
        #endregion

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                decimal varTotalPrice = 0;
                SQL_MyDataSet_Detail_Information = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet);
                for (int i = 0; i < grdInvoiceInformation.Items.Count; i++)
                {
                    // no need for this calculation
                    //decimal varAlloyRate = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyRate]) * Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyWeight] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyWeight]));

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_Select] = (grdInvoiceInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_UnitRate] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyWeight] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyRate] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_AlloyRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_AlloyRate].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_TotalPrice] = Math.Round((Convert.ToDecimal((grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text)), 2);// + varAlloyRate), 2);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_Remark] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_Remark].Controls[0] as TextBox).Text;
                    varTotalPrice = varTotalPrice + Math.Round((Convert.ToDecimal((grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text)), 2);// + varAlloyRate), 2);
                }
                txtGrossAmount.Text = varTotalPrice.ToString();
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                ViewState["PP_TCustomerInvoice_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                Get_Base_Amount(true);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet;
            if (SQL_MyDataSet_Detail_Information != null)
            {
                for (int i = 0; i < grdInvoiceInformation.MasterTableView.Items.Count; i++)
                {
                    (grdInvoiceInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceInformation_Select]);
                }
            }
        }

        protected void grdInvoiceInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            Update_Into_Detail_DataSet();
            Get_Base_Amount(true);
        }

        protected void grdInvoiceInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                if (ViewState["PP_TCustomerInvoice_Detail_DataSet"] != null)
                {
                    foreach (DataRow row in (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdInvoiceInformation_Select] = true;
                    }

                }
                foreach (GridDataItem dataItem in grdInvoiceInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                if (ViewState["PP_TCustomerInvoice_Detail_DataSet"] != null)
                {
                    foreach (DataRow row in (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdInvoiceInformation_Select] = false;
                    }
                }

                foreach (GridDataItem dataItem in grdInvoiceInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
            Update_Into_Detail_DataSet();
            Get_Base_Amount(true);
        }

        protected void Get_Base_Amount(bool varGetDetail)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet;
            decimal varTotalBaseAmount = 0;
            decimal varArticulatorAmount = 0;
            decimal varNetAmountINR = 0;
            decimal varAdjustmentAmount = 0;
            decimal varNetProductDiscountAmountINR = 0;
            decimal varGSTAmount = 0;
            string[] varAdjustmentamountEffectiveDate = Convert.ToString(BL_Common.Common.Const_Adjustmentamount_EffectiveDate).Split('-').ToArray();
            DateTime newAdjustmentamountEffectDate = new DateTime(Convert.ToInt32(varAdjustmentamountEffectiveDate[0]), Convert.ToInt32(varAdjustmentamountEffectiveDate[1]), Convert.ToInt32(varAdjustmentamountEffectiveDate[2]));

            var vartransactiondate = dtpInvoiceDate.SelectedDate;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if ((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows.Count != 0)
            {

                for (int i = 0; i < (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    varNetAmountINR = 0;
                    if (Convert.ToBoolean((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i][pconst_grdInvoiceInformation_Select]) == true)
                    {
                        varTotalBaseAmount = varTotalBaseAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalPrice"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalPrice"]);
                        varGSTAmount = varGSTAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTAmount"])
                            + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTAmount"])
                            + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTAmount"]);
                        varNetProductDiscountAmountINR = varNetProductDiscountAmountINR + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscountAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscountAmount"]);
                        //varNetCouponDiscountAmountINR = varNetCouponDiscountAmountINR + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CouponDiscountAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CouponDiscountAmount"]);
                    }
                    if (Convert.ToBoolean((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i][pconst_grdInvoiceInformation_Select]) == true)
                    {
                        varArticulatorAmount = varArticulatorAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ArticulatorAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ArticulatorAmount"]);
                    }
                    if ((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows.Count != 0)
                    {
                        varNetAmountINR = (Convert.ToDecimal(txtExchangeRate.Text) *
                                           Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalPrice"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalPrice"]));
                        (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["NetAmountInINR"] = Math.Round(varNetAmountINR, 2).ToString();
                    }
                }
            }

            txtGrossAmount.Text = varTotalBaseAmount.ToString();
            txtArticulator.Text = varArticulatorAmount.ToString();
            txtGSTAmount.Text = varGSTAmount.ToString();
            //txtDiscount.Text = varNetProductDiscountAmountINR.ToString();
            //txtDiscount.Text = "300";
            //varNetProductDiscountAmountINR.ToString();
            //if (txtAdjustmentAmount.Text == "")
            //{
            //    varAdjustmentAmount = 0;
            //}
            //else
            //{
            //    varAdjustmentAmount = Convert.ToDecimal(txtAdjustmentAmount.Text);
            //}
            
            if (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) != 0)
            {


                if (vartransactiondate <= newAdjustmentamountEffectDate.Date || cmbCurrency.SelectedItem.Value != Convert.ToString(BL_Common.Common.Const_CurrencyID_INR))
                {
                    txtAdjustmentAmount.Text = "0";
                    txtAdjustmentAmount.ReadOnly = false;
                    txtNetAmount.Text = (
                                         (
                                         Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                         Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                         Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                         Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text) +
                                         Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                         Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                         Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                         Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                         Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                         Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text)) -
                                         (
                                          Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                          Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                         ).ToString();
                }
                else
                {
                    txtAdjustmentAmount.ReadOnly = true;
                    txtNetAmount.Text = (
                                     (
                                     Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                     Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                     Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                     Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                     Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                     Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                     Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                     Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text)) -
                                     (
                                      Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                      Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                     ).ToString();

                    if (vartransactiondate <= newAdjustmentamountEffectDate.Date || cmbCurrency.SelectedItem.Value != Convert.ToString(BL_Common.Common.Const_CurrencyID_INR))
                    {
                        txtAdjustmentAmount.Text = "0";
                        txtAdjustmentAmount.ReadOnly = false;
                    }
                    else
                    {

                        txtAdjustmentAmount.Text = Convert.ToString( 
                                                    (Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0)
                                                    - Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 2)
                                                    ));
                    }
                    txtNetAmount.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0));



                }
                txtNetAmountinINR.Text = (Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) *
                                        Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();
            }
            else
            {
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, varGetDetail);
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                txtGrossAmount.Text = "";
                txtGSTAmount.Text = "";
                txtTCDAmount.Text = "";
                txtNetAmount.Text = "";
                txtDiscount.Text = "";

                txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                    Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                    Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                    Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                    Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                    Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                    Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                    Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text)) -
                                    (
                                     Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                    ).ToString();

                if (vartransactiondate <= newAdjustmentamountEffectDate.Date || cmbCurrency.SelectedItem.Value != Convert.ToString(BL_Common.Common.Const_CurrencyID_INR))
                {
                    txtAdjustmentAmount.Text = "0";
                    txtAdjustmentAmount.ReadOnly = false;
                }
                else
                {
                    txtAdjustmentAmount.Text = Convert.ToString( 
                                                (Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0)
                                                - Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 2)
                                                ));
                }
                txtNetAmount.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0));

                txtNetAmountinINR.Text = (Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) *
                                        Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();
            }
            grdInvoiceTCD.Rebind();
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                lblMessage.Text = ex.Message;
                varReturnVal = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

            }
            return varReturnVal;
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["CustomerInvoiceID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["CustomerInvoiceDetailID"] = 0;
                ViewState["ExcludeInvoice"] = false;
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnit.Text = "";
                    txtOrganizationUnitCode.Text = "";
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbNumberingType.Items.Clear();
                    cmbNumberingType.Enabled = true;
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }

                chkIncludeJobOfSisterConcern.Checked = false;

                cmbNumberingType.Enabled = true;
                // AdDeD bY vIVEk
                txtAdjustmentAmount.Text = "";
                cmbFormtoReceive.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                dtpFormIssueDate.SelectedDate = null;
                txtFormSerialNo.Text = "";
                btnAccountEffect.Visible = false;
                btnAccountEffect_Top.Visible = false;
                lnkbtnOtherInfo.Visible = false;
                lnkbtnOtherInfo_Top.Visible = false;
                
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingTypeDescription.Text = "";
                hdfInvoiceno.Value = "";
                txtInvoiceNo.Text = "";
                txtReferenceEntryNo.Text = "";
                hdfCustomerID.Value = "";
                hdfGeneralLedgerAccountID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";

                txtCustomerCode.ReadOnly = false;
                imgbtnCustomer.Enabled = true;

                hdfBillingBranchID.Value = "";
                txtBillingBranchCode.Text = "";
                txtBillingBranch.Text = "";

                hdfPayTermID.Value = "";
                txtPayTermCode.Text = "";
                txtPayTerm.Text = "";
                hdfCourierID.Value = "";
                txtCourierCode.Text = "";
                txtCourier.Text = "";
                txtAirwayBillNo.Text = "";
                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCD.Text = "";
                hdfEmergencyGroupTCDID.Value = "";
                txtEmergencyGroupTCDCode.Text = "";
                txtEmergencyGroupTCD.Text = "";
                txtRemarks.Text = "";

                txtImpressionNo.Text = "";
                hdfImpressionNo.Value = "";
                hdfImpressinReferenceID.Value = "";
                hdfReferenceCustomerID.Value = "";
                txtReferenceCustomerCode.Text = "";
                txtReferenceCustomer.Text = "";
                dtpConsideredJobDueDate.SelectedDate = null;
                txtBalanceAmount.Text = "";
                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtDiscount.Text = "";
                txtNetAmount.Text = "";
                txtShippingInbound.Text = "";
                txtExchangeRate.Text = "";
                txtExchangeRate.ReadOnly = false;
                txtArticulator.Text = "";
                txtMillingCaseAmt.Text = "";
                txtCustomerCreditLimit.Text = "";
                txtInvoiceCreditLimit.Text = "";
                txtOutStandingDueAmount.Text = "";
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCurrency.Enabled = true;
                dtpInvoiceDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;
                Set_Numbering_System_ViewState();
                //*** Screen wise changes
                dtpConsideredJobDueDate.SelectedDate = null;

                txtReferenceCustomerCode.ReadOnly = false;
                imgbtnReferenceCustomer.Enabled = true;
                btnExportGST.Visible = false;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblBooksInvoiceID.Text = "";
                lblBooksInvoiceNo.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                btnGetDetails.Enabled = true;

                dtpJobUptoDate.Clear();
                txtTrackingno.Text = "";
                txtBranchCode.Text = "";
                txtBranchDescription.Text = "";
                hdfBranchID.Value = "";
                chkIncludeJobOfSisterConcern.Checked = false;
                dtpShippingBillDate.SelectedDate = null;
                txtShippingBillNo.Text = "";

                txtLateFee.Text = "";
                txtConvenienceCharge.Text = "";
                txtShippingOutbound.Text = "";
                txtCreditAmount.Text = "";
                lblCity.Text = "";
                hdfDeliveryZoneID.Value = "";

                chkIs3ShapeInvoice.Enabled = true;
                chkIs3ShapeInvoice.Checked = false;
                chkIs3ShapeInvoice.Enabled = false;

                txtGSTAmount_SC.Text = "";
                ViewState["GSTAmount_SC_IGST"] = 0;
                ViewState["GSTAmount_SC_CGST"] = 0;
                ViewState["GSTAmount_SC_SGST"] = 0;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_TCustomerInvoice_DataAdapter"] = null;
                ViewState["PP_TCustomerInvoice_DataSet"] = null;

                ViewState["PP_TCustomerInvoice_Detail_DataSet_Original"] = null;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false);
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, false);

                dtpStartDate.SelectedDate = null;
                dtpEndDate.SelectedDate = null;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varCustomerInvoiceID, int varReferenceID, bool varFromPageLoad, bool varGetDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true && varCustomerInvoiceID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInvoiceInformation);
                    ViewState["PP_TCustomerInvoice_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TCustomerInvoice_Detail_DataSet_Original"] = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varCustomerInvoiceID == 0 && varGetDetail == false)
                {
                    (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["PP_TCustomerInvoice_Detail_DataSet_Original"] = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varGetDetail == true)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //*** Screen wise changes for parameter                                                                                            
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TCustomerInvoice_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, varReferenceID, varCustomerInvoiceID, true, Convert.ToDateTime(dtpJobUptoDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobUptoDate.SelectedDate), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value), Convert.ToInt32(hdfImpressionNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNo.Value), Convert.ToInt32(hdfImpressinReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressinReferenceID.Value), txtTrackingno.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), chkIncludeJobOfSisterConcern.Checked, Convert.ToDateTime(dtpInvoiceDate.SelectedDate), objLogin_Information.LoginCompanyID, chkIs3Shape.Checked);
                    ViewState["PP_TCustomerInvoice_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    // Set_Grid_Total_Price();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //*** Screen wise changes for parameter                    
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TCustomerInvoice_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, varReferenceID, varCustomerInvoiceID, false, Convert.ToDateTime(dtpJobUptoDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobUptoDate.SelectedDate), 0, 0, 0, 0, 0, "", 0, chkIncludeJobOfSisterConcern.Checked, Convert.ToDateTime(dtpInvoiceDate.SelectedDate), objLogin_Information.LoginCompanyID, chkIs3Shape.Checked);
                    ViewState["PP_TCustomerInvoice_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TCustomerInvoice_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    //grdInvoiceInformation.VirtualItemCount = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows.Count;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }
        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varCustomerInvoiceID, int ReferenceID, bool varFromPageLoad, bool varGetDetail)
        {
            try
            {
                if (Search_Detail_Information(varCustomerInvoiceID, ReferenceID, varFromPageLoad, varGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    grdInvoiceInformation.DataSource = (DataSet)ViewState["PP_TCustomerInvoice_Detail_DataSet"];
                    //grdInvoiceInformation.VirtualItemCount = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    if ((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows.Count > 0 && varGetDetail == true)
                    {
                        txtCreditAmount.Text = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows[0]["CreditCasesAmount"].ToString();
                        txtLateFee.Text = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows[0]["LateFeeAmount"].ToString();
                        txtConvenienceCharge.Text = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows[0]["ConvenienceFeeAmount"].ToString();
                        txtShippingInbound.Text = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows[0]["InboundShippingAmount"].ToString();
                        txtShippingOutbound.Text = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows[0]["OutboundShippingAmount"].ToString();
                        txtOutStandingDueAmount.Text = Math.Round(Convert.ToDecimal((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows[0]["PreviousBalance"]), 2).ToString();
                        txtArticulator.Text = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Compute("Sum(ArticulatorAmount)", "").ToString();
                        txtMillingCaseAmt.Text = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows[0]["MillingCaseAmt"].ToString();
                    }

                    //string[] arr = new string[2];
                    //arr[0] = "ValidationMessage";
                    //arr[1] = "ProductCode";

                    //DataTable dtErroDetails = new DataTable();
                    //if ((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Select("ValidationMessage <> '' ").Count() > 0)
                    //{
                    //    dtErroDetails = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Select("ValidationMessage <> ''").CopyToDataTable().DefaultView.ToTable(true,
                    //        arr);
                    //    grdInvoiceErrorDetails.DataSource = dtErroDetails;
                    //    grdInvoiceErrorDetails.DataBind();
                    //    lnkbtnViewErrorDetails.Visible = true;
                    //}
                    //else
                    //{
                    //    lnkbtnViewErrorDetails.Visible = false;
                    //}
                    if ((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
                    {
                        ViewState["CustomerInvoiceDetailID"] = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows[0]["CustomerInvoiceDetailID"].ToString();
                    }
                    Get_Base_Amount(varGetDetail);
                    grdInvoiceInformation.DataBind();
                    ViewState["InvoiceInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        #endregion

        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, bool varGetDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_SaleTypeDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, 0, 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 0);
                    ViewState["Common_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    DateTime gstEffectDate = new DateTime(2017, 7, 1);

                    if (Convert.ToDateTime(dtpInvoiceDate.SelectedDate).Date < gstEffectDate.Date)//GST Effect From 01st July, 2017
                    {
                        SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, Convert.ToInt32(ViewState["CustomerInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
                        if (varGetDetail == true)
                        {
                            SQL_SaleTypeDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, Convert.ToInt32(ViewState["CustomerInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 3);

                            if (SQL_SaleTypeDataSet_Detail_Information != null && SQL_SaleTypeDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                            {
                                for (int i = 0; i < SQL_SaleTypeDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                                {
                                    DataRow dr = SQL_SaleTypeDataSet_Detail_Information.Tables[0].Rows[i];
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dr.ItemArray);
                                }
                                SQL_MyDataSet_Detail_Information.AcceptChanges();
                            }
                        }
                    }
                    else
                    {

                        string[] vargstProductWiseEffectDate = Convert.ToString(ViewState["GSTEffectiveDate_CustomerInvoice"]).Split('-').ToArray();

                        DateTime gstProductWiseEffectDate = new DateTime(Convert.ToInt32(vargstProductWiseEffectDate[0]), Convert.ToInt32(vargstProductWiseEffectDate[1]), Convert.ToInt32(vargstProductWiseEffectDate[2]));

                        SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, Convert.ToInt32(ViewState["CustomerInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
                        if (varGetDetail == true && Convert.ToDateTime(dtpInvoiceDate.SelectedDate).Date < gstProductWiseEffectDate.Date)
                        {
                            SQL_SaleTypeDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, Convert.ToInt32(ViewState["CustomerInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfSaleTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeGroupID.Value), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 4);

                            if (SQL_SaleTypeDataSet_Detail_Information != null && SQL_SaleTypeDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                            {
                                for (int i = 0; i < SQL_SaleTypeDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                                {
                                    DataRow dr = SQL_SaleTypeDataSet_Detail_Information.Tables[0].Rows[i];
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dr.ItemArray);
                                }
                                SQL_MyDataSet_Detail_Information.AcceptChanges();
                            }
                        }
                    }
                    ViewState["Common_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_Invoice_TCD//Grid New Code

        private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, bool varGetDetail)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad, varGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    grdInvoiceTCD.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            objWS_Finance = new WS_DentaSoft.WS_Finance();
            try
            {
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)


                //UsageGeneralLedgerAccountExists


                if (double.Parse(txtLateFee.Text) > 0)  //Finance Charge & Late Fee
                {

                    if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                        Convert.ToDateTime(dtpInvoiceDate.SelectedDate),
                        4,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                        ) == false)
                    {
                        ajxmngr.Alert("General Ledger Account Not Exists For Usage Finance Charge & Late Fee");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (double.Parse(txtConvenienceCharge.Text) > 0) //Convenience Charge
                {

                    if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                        Convert.ToDateTime(dtpInvoiceDate.SelectedDate),
                        5,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                        ) == false)
                    {
                        ajxmngr.Alert("General Ledger Account Not Exists For Usage Convenience Charge");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (double.Parse(txtShippingInbound.Text) > 0) //Shipping Charge (Inbound)
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();
                    if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                        Convert.ToDateTime(dtpInvoiceDate.SelectedDate),
                        6,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                        ) == false)
                    {
                        ajxmngr.Alert("General Ledger Account Not Exists For Usage Shipping Charge (Inbound)");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (double.Parse(txtShippingOutbound.Text) > 0) //Shipping Charge (Outbound)
                {

                    if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                        Convert.ToDateTime(dtpInvoiceDate.SelectedDate),
                        3,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                        ) == false)
                    {
                        ajxmngr.Alert("General Ledger Account Not Exists For Adjustment Amount");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (double.Parse(txtAdjustmentAmount.Text) > 0) //Adjustment Amount add by rupesh
                {

                    if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                        Convert.ToDateTime(dtpInvoiceDate.SelectedDate),
                        2,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                        ) == false)
                    {
                        ajxmngr.Alert("General Ledger Account Not Exists For Adjustment Amount");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


                //System Adjustment Round Off Checking
                if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                    Convert.ToDateTime(dtpInvoiceDate.SelectedDate),
                    7,
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                    ) == false)
                {
                    ajxmngr.Alert("General Ledger Account Not Exists For System Adjustment Amount");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }




                //


                if ((bool)ViewState["ScreenInEditMode"] == false)
                {
                    if ((Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual)
                        && (txtInvoiceNo.Text != "")))
                    {
                        string CheckUniqueKeyMessage = new BL_Common.Form_Common_Method().Fn_CheckUniqueKey_Transaction(txtInvoiceNo.Text.Trim(), Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice));
                        if (CheckUniqueKeyMessage != "")
                        {
                            ajxmngr.Alert(CheckUniqueKeyMessage);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                }

                if (BL_Common.Form_Common_Method.TransactionNumber_Validation(Session, ajxmngr, Convert.ToInt32(txtInvoiceNo.Text.Trim().Length), Convert.ToInt32(cmbNumberingType.SelectedValue), Convert.ToBoolean(ViewState["ScreenInEditMode"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpInvoiceDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Get_Base_Amount(true);

                if (Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text) == 0)
                {
                    ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToDecimal(txtCustomerCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCustomerCreditLimit.Text) != 0)
                {
                    if (Convert.ToDecimal(txtInvoiceCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtInvoiceCreditLimit.Text) != 0)
                    {
                        if (Convert.ToDecimal(txtInvoiceCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtInvoiceCreditLimit.Text) < Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text))
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (Convert.ToDecimal(txtOutStandingDueAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtOutStandingDueAmount.Text) != 0)
                        {
                            if (Convert.ToDecimal(txtOutStandingDueAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtOutStandingDueAmount.Text) + Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) > Convert.ToDecimal(txtCustomerCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCustomerCreditLimit.Text))
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                    else
                    {
                        if (Convert.ToDecimal(txtCustomerCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCustomerCreditLimit.Text) < Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text))
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }




                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice], pconst_grdInvoiceInformation_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }




                DataSet My_DataSet_CustomerInvoice = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet);
                DataTable My_DataTable_CustomerInvoice = My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_TCustomerInvoice];
                //DataTable My_DataTable_PriceList = My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_MPriceList];
                //DataTable My_DataTable_Alloy = My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_MAlloy];

                DataRow[] My_DataRow_PriceList;

                //for (int i = 0; i < My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows.Count; i++)
                //{
                //    if (Convert.ToBoolean(My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i][pconst_grdInvoiceInformation_Select]) == true)
                //    {
                //        //if (Convert.ToDecimal(My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i][pconst_grdInvoiceInformation_UnitRate]) != 0)
                //        //{
                //        //    My_DataRow_PriceList = My_DataTable_PriceList.Select(pconstDataSet_Table_PP_MPriceList_JobEntryID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_JobEntryID]) +
                //        //    " and " + pconstDataSet_Table_PP_MPriceList_JobEntryReferenceID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_JobEntryReferenceID]) +
                //        //    " and " + pconstDataSet_Table_PP_MPriceList_ProductID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_ProductID]) +
                //        //    " and '" + Convert.ToDateTime(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_JobEntryDate]) + "' >= PriceListEffectiveFrom and ('" + Convert.ToDateTime(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_JobEntryDate]) + "' <= isnull(PriceListEffectiveTo,'" + objLogin_Information.NullDate + "') or isnull(PriceListEffectiveTo,'" + objLogin_Information.NullDate + "') = '" + objLogin_Information.NullDate + "')");//                          
                //        //    if (My_DataRow_PriceList.Length > 0)
                //        //    {
                //        //        if (Convert.ToBoolean(My_DataRow_PriceList[0]["FixedRate"] == DBNull.Value ? false : My_DataRow_PriceList[0]["FixedRate"]) == false)
                //        //        {

                //        //            if (My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MinimumRate] != DBNull.Value && My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate] != DBNull.Value)
                //        //            {
                //        //                if (Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MinimumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MinimumRate]) == 0)
                //        //                {
                //        //                    if (Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate]) != 0)
                //        //                    {
                //        //                        if (Convert.ToDecimal(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_UnitRate]) > Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate]))
                //        //                        {
                //        //                            ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                //        //                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdInvoiceInformation, i, pconst_grdInvoiceInformation_UnitRate);
                //        //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        //                        }
                //        //                    }
                //        //                }
                //        //                else
                //        //                {
                //        //                    if (Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate]) == 0)
                //        //                    {
                //        //                        if (Convert.ToDecimal(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_UnitRate]) < Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MinimumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MinimumRate]))
                //        //                        {
                //        //                            ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                //        //                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdInvoiceInformation, i, pconst_grdInvoiceInformation_UnitRate);
                //        //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        //                        }
                //        //                    }
                //        //                    else if (Convert.ToDecimal(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_UnitRate]) < Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MinimumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MinimumRate]) || Convert.ToDecimal(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_UnitRate]) > Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate]))
                //        //                    {
                //        //                        ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                //        //                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdInvoiceInformation, i, pconst_grdInvoiceInformation_UnitRate);
                //        //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        //                    }
                //        //                }
                //        //            }
                //        //        }
                //        //    }
                //        //}
                //        //<Vivek>//
                //        //else
                //        //{
                //        //    ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                //        //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdInvoiceInformation, i, pconst_grdInvoiceInformation_UnitRate);
                //        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        //}
                //    }
                //}
                // account checking for SALE ACCOUNT EFFECT


                if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                {
                    if (My_DataSet_CustomerInvoice.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < My_DataSet_CustomerInvoice.Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToBoolean(My_DataSet_CustomerInvoice.Tables[0].Rows[i][pconst_grdInvoiceInformation_Select]) == false && Convert.ToInt32(My_DataSet_CustomerInvoice.Tables[0].Rows[i][pconst_grdInvoiceInformation_CustomerInvoiceDetailID]) != 0)
                            {
                                int varJobEntryID, varJobEntryreferenceID;
                                varJobEntryID = Convert.ToInt32(My_DataSet_CustomerInvoice.Tables[0].Rows[i][pconst_grdInvoiceInformation_JobEntryID]);
                                varJobEntryreferenceID = Convert.ToInt32(My_DataSet_CustomerInvoice.Tables[0].Rows[i][pconst_grdInvoiceInformation_JobEntryReferenceID]);
                                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice,
                                    varJobEntryID, varJobEntryreferenceID, 1) == true)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReferenceExisNotAllowed]["Description"].ToString());
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }

                }

                objWS_Finance = new WS_DentaSoft.WS_Finance();
                if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(ViewState["ReferenceID"]),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    Convert.ToDateTime(dtpInvoiceDate.SelectedDate),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == false)
                {
                    ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                // account checking for CUSTOMER ACCOUNT EFFECT

                objWS_Finance = new WS_DentaSoft.WS_Finance();
                if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(ViewState["ReferenceID"]),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    Convert.ToDateTime(dtpInvoiceDate.SelectedDate),
                     Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == false)
                {
                    ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //objWS_Finance = new WS_DentaSoft.WS_Finance();
                //if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(hdfSaleTypeID.Value),
                //    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                //    Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType),
                //    Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                //    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                //    Convert.ToDateTime(dtpInvoiceDate.SelectedDate)) == false)
                //{
                //    ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                //    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

              

                string[] vargstProductWiseEffectDate = Convert.ToString(ViewState["GSTEffectiveDate_CustomerInvoice"]).Split('-').ToArray();

                DateTime gstProductWiseEffectDate = new DateTime(Convert.ToInt32(vargstProductWiseEffectDate[0]), Convert.ToInt32(vargstProductWiseEffectDate[1]), Convert.ToInt32(vargstProductWiseEffectDate[2]));
                
                if (Convert.ToDateTime(dtpInvoiceDate.SelectedDate).Date >= gstProductWiseEffectDate.Date)
                {
                    DataView view = new DataView(My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_TCustomerInvoice]);
                    DataTable distinctValues = view.ToTable(true,   "IGSTSaleTypeID", "CGSTSaleTypeID", "SGSTSaleTypeID",
                                                                    "IGSTSaleTypeTCDID", "CGSTSaleTypeTCDID", "SGSTSaleTypeTCDID", 
                                                                    "IGSTSaleTypeCode", "CGSTSaleTypeCode", "SGSTSaleTypeCode",
                                                                    "IGSTSaleTypeTCDCode", "CGSTSaleTypeTCDCode", "SGSTSaleTypeTCDCode");

                    for (int k = 0; k < distinctValues.Rows.Count; k++)
                    {
                        //Sale type checking
                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType),
                                              Convert.ToInt32(distinctValues.Rows[k]["IGSTSaleTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : distinctValues.Rows[k]["IGSTSaleTypeID"].ToString()),
                                          Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                          Convert.ToDateTime(dtpInvoiceDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales,
                                          (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                           Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                                ajxmngr.Alert("Applied General Ledger Account is not proper for sale type code(" + distinctValues.Rows[k]["IGSTSaleTypeCode"].ToString() + ")");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType),
                                              Convert.ToInt32(distinctValues.Rows[k]["CGSTSaleTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : distinctValues.Rows[k]["CGSTSaleTypeID"].ToString()),
                                          Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                          Convert.ToDateTime(dtpInvoiceDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales,
                                          (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                           Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            ajxmngr.Alert("Applied General Ledger Account is not proper for sale type code(" + distinctValues.Rows[k]["CGSTSaleTypeCode"].ToString() + ")");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType),
                                              Convert.ToInt32(distinctValues.Rows[k]["SGSTSaleTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : distinctValues.Rows[k]["SGSTSaleTypeID"].ToString()),
                                          Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                          Convert.ToDateTime(dtpInvoiceDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales,
                                          (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                           Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            ajxmngr.Alert("Applied General Ledger Account is not proper for sale type code(" + distinctValues.Rows[k]["SGSTSaleTypeCode"].ToString() + ")");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        //Sale type TCD checking
                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(distinctValues.Rows[k]["IGSTSaleTypeTCDID"]),
                            Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                            Convert.ToDateTime(dtpInvoiceDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales,
                            (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                             
                            ajxmngr.Alert("Applied TCD Account is not available for TCD code(" + distinctValues.Rows[k]["IGSTSaleTypeTCDCode"] + ")");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(distinctValues.Rows[k]["CGSTSaleTypeTCDID"]),
                            Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                            Convert.ToDateTime(dtpInvoiceDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales,
                            (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {

                            ajxmngr.Alert("Applied TCD Account is not available for TCD code(" + distinctValues.Rows[k]["CGSTSaleTypeTCDCode"] + ")");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(distinctValues.Rows[k]["SGSTSaleTypeTCDID"]),
                            Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                            Convert.ToDateTime(dtpInvoiceDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales,
                            (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {

                            ajxmngr.Alert("Applied TCD Account is not available for TCD code(" + distinctValues.Rows[k]["SGSTSaleTypeTCDCode"] + ")");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }


                }
                else
                {
                    DateTime gstEffectDate = new DateTime(2017, 7, 1);
                    if (Convert.ToDateTime(dtpInvoiceDate.SelectedDate).Date < gstEffectDate.Date)//GST Effect From 01st July, 2017
                    {
                        if (Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value) > 0)
                        {
                            if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType), Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value),
                                         Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                        Convert.ToDateTime(dtpInvoiceDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                            {
                                ajxmngr.Alert("Applied General Ledger Account is not proper for Customer's Sale Type");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                    else
                    {
                        if (Convert.ToInt32(hdfSaleTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeGroupID.Value) > 0)
                        {
                            if (new BL_Common.Form_Common_Method().Check_TCDPurchaseSale(Convert.ToDateTime(dtpInvoiceDate.SelectedDate), Convert.ToInt32(cmbCurrency.SelectedValue), Convert.ToInt32(hdfSaleTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeGroupID.Value),
                            objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LoginCompanyID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)))
                            {
                                ajxmngr.Alert("Applied General Ledger Account is not proper for Customer's Sale Type Group or Tax Type");
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        else
                        {
                            if (new BL_Common.Form_Common_Method().Check_SaleTypeGroupID((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value)))
                            {
                                ajxmngr.Alert("Customer Sale Type Group is not defined");
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }
 
                //Common TCD Checking
                if ((ViewState["Common_Invoice_TCD_DataSet"] as DataSet) != null && (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    for (int k = 0; k < (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Count; k++)
                    {
                        if (Convert.ToBoolean((ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[k]["Delete"]) == false &&
                                //Srinivas- 20/09/2017...Discount effect not checking and subtracting from base amount on account effecting. 
                                Convert.ToByte((ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[k][pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount
                            )
                        {
                            if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32((ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[k]["TCDID"]),
                                Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0,
                                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), 0,
                                Convert.ToDateTime(dtpInvoiceDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                            {
                                ajxmngr.Alert("Applied TCD Account is not available for : " + (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[k]["TCD"]);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                    }
                }
                 
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Activate_Related_Buttons

        private void Activate_Related_Buttons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnOtherInfo_Top.Attributes.Add("OnClick", "Open_AddOtherInformation('" + Convert.ToString(txtInvoiceNo.Text) + "','" + Convert.ToInt32(ViewState["CustomerInvoiceID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','"+ Convert.ToInt32(hdfBillingBranchID.Value) + "')");
                lnkbtnOtherInfo.Attributes.Add("OnClick", "Open_AddOtherInformation()");
            }
            else
            {
                lnkbtnOtherInfo.Attributes.Remove("OnClick");
                lnkbtnOtherInfo_Top.Attributes.Remove("OnClick");
            }
        }

        #endregion

        private void Set_Grid_Total_Price()
        {
            DataSet My_DataSet_CustomerInvoice = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet);
            DataTable My_DataTable_CustomerInvoice = My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_TCustomerInvoice];
            //DataTable My_DataTable_PriceList = My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_MPriceList];
            // DataTable My_DataTable_Alloy = My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_MAlloy];

            DataRow[] My_DataRow_PriceList;
            DataRow[] My_DataRow_Alloy;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //for (int i = 0; i < (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows.Count; i++)
            //{
            //    decimal varUnitRate = 0;
            //    My_DataRow_PriceList = My_DataTable_PriceList.Select(pconstDataSet_Table_PP_MPriceList_JobEntryID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_JobEntryID]) +
            //    " and " + pconstDataSet_Table_PP_MPriceList_JobEntryReferenceID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_JobEntryReferenceID]) +
            //    " and " + pconstDataSet_Table_PP_MPriceList_ProductID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_ProductID]) +
            //    " and '" + Convert.ToDateTime(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_JobEntryDate]) + "' >= PriceListEffectiveFrom and ('" + Convert.ToDateTime(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_JobEntryDate]) + "' <= isnull(PriceListEffectiveTo,'" + objLogin_Information.NullDate + "') or isnull(PriceListEffectiveTo,'" + objLogin_Information.NullDate + "') = '" + objLogin_Information.NullDate + "')");//                          
            //    if (My_DataRow_PriceList.Length > 0)
            //    {
            //        varUnitRate = Convert.ToDecimal(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_UnitRate]) * Convert.ToDecimal(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_Unit]);
            //        //  ViewState["UnitRate"] = My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_UnitRate];
            //        // My_DataTable_CustomerInvoice.Rows[i]["UnitRate"] = Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_UnitRate] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_UnitRate]);


            //    }
            //    My_DataRow_Alloy = My_DataTable_Alloy.Select(pconstDataSet_Table_PP_MAlloy_JobEntryID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_JobEntryID]) +
            //        " and " + pconstDataSet_Table_PP_MAlloy_JobEntryReferenceID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_JobEntryReferenceID]) +
            //        " and " + pconstDataSet_Table_PP_MAlloy_ProductID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_ProductID]) +
            //        " and '" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate) + "' >= AlloyEffectiveFrom and ('" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate) + "' <= isnull(AlloyEffectiveTo,'" + objLogin_Information.NullDate + "') or isnull(AlloyEffectiveTo,'" + objLogin_Information.NullDate + "') = '" + objLogin_Information.NullDate + "' " +
            //        // " and '" + Convert.ToDateTime(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_JobEntryDate]) + "' >= AlloyEffectiveFrom and ('" + Convert.ToDateTime(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_JobEntryDate]) + "' <= isnull(AlloyEffectiveTo,'" + objLogin_Information.NullDate + "') or isnull(AlloyEffectiveTo,'" + objLogin_Information.NullDate + "') = '" + objLogin_Information.NullDate + "' " +
            //        " and currencyID = '" + cmbCurrency.SelectedValue + "')");
            //    if (My_DataRow_Alloy.Length > 0)
            //    {
            //        My_DataTable_CustomerInvoice.Rows[i]["AlloyRate"] = My_DataRow_Alloy[0][pconstDataSet_Table_PP_MAlloy_Rate].ToString();
            //        My_DataTable_CustomerInvoice.Rows[i]["TotalPrice"] = Math.Round(Convert.ToDecimal((Convert.ToDecimal(My_DataTable_CustomerInvoice.Rows[i]["AlloyRate"]) * Convert.ToDecimal(My_DataTable_CustomerInvoice.Rows[i]["AlloyWeight"])) + varUnitRate), 2).ToString();
            //    }
            //    else
            //    {
            //        My_DataTable_CustomerInvoice.Rows[i]["TotalPrice"] = Math.Round(varUnitRate, 2).ToString();
            //    }
            //}
            ViewState["PP_TCustomerInvoice_Detail_DataSet"] = My_DataSet_CustomerInvoice;

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                bool varIsApplicableform = false;
                try
                {
                    //*** Screen wise changes for softwaresubcomponent                  

                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Set_Validator_Error_Message();
                    Fill_Combo();
                    ViewState["FixedRate"] = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["CustomerInvoiceID"] = 0;
                    ViewState["CustomerInvoiceDetailID"] = 0;
                    ViewState["GSTAmount_SC_IGST"] = 0;
                    ViewState["GSTAmount_SC_CGST"] = 0;
                    ViewState["GSTAmount_SC_SGST"] = 0;
                    ViewState["ExcludeInvoice"] = false;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    DateTime dt = new BL_Common.Form_Common_Method().GSTEffectiveDate_CustomerInvoice();
                    ViewState["GSTEffectiveDate_CustomerInvoice"] = dt.ToString("yyyy-MM-dd");

                    DateTime dt2 = new BL_Common.Form_Common_Method().Bizdent_New_CustomerInvoice_EffectiveDate();
                    ViewState["BizdentNew_EffectiveDate_CustomerInvoice"] = dt2.ToString("yyyy-MM-dd");

                    //if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    //{
                    //    grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = true;
                    //}
                    //else
                    //{
                    //    grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;
                    //}
                    //

                    if (objLogin_Information.LoginCompanyCode == "Laxmi Dental" || objLogin_Information.LoginCompanyCode == "Laxmi-USA")
                    {
                        Activate_Related_Buttons();
                    }

                    Set_Operation_Button();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, false);
                    if (objLogin_Information.LoginUserID == 1 || BL_Common.Common.Const_ExportRights.Contains(objLogin_Information.LoginUser))
                    {
                        btnExport.Visible = true;
                        btnExport_Top.Visible = true;
                        btnBulkEmailSend.Visible = true;
                        btnBulkEmailSend_Top.Visible = true;
                    }
                    if (objLogin_Information.LoginOrganizationUnitID != 0)
                    {
                        varIsApplicableform = objWS_ProductionPlanning.fn_check_FormApplicable(objLogin_Information.LoginOrganizationUnitID == 0 ? 0 : objLogin_Information.LoginOrganizationUnitID);
                        if (varIsApplicableform)
                        {
                            ajxmngr.Alert("Please ask Admin to set System Configuration Details");
                            hdfOrganizationUnitID.Value = "";
                            txtOrganizationUnit.Text = "";
                            txtOrganizationUnitCode.Text = "";
                        }
                    }
                    btnAccountEffect.Visible = false;
                    btnAccountEffect_Top.Visible = false;
                    lnkbtnOtherInfo.Visible = false;
                lnkbtnOtherInfo_Top.Visible = false;

                    btnExportGST.Visible = false;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceInformation, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, null);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    ViewState["InvoiceInformation_Edit_Row"] = true;

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtInvoiceNo.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTCustomerInvoice);

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmTCustomerInvoice , 3046, 4, "", "labguru", "Common_I18N_New", 0);
                    Page_Locking_Setup();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                }
            }
        }

        protected bool Save()
        {
            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (objLogin_Information.LoginUserID == 0)
                {
                    ajxmngr.Alert("Session Expired !");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    return false;
                }

                if (grdInvoiceErrorDetails.Items.Count > 0)
                {
                    ajxmngr.Alert("Kindly clear the all validations");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    return false;
                }
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.LoginRoleTypeID == 2 &&
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0 &&
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) !=
                        objLogin_Information.LoginOrganizationUnitID &&
                        BL_Common.Common.const_CheckSession == true)
                {
                    ajxmngr.Alert("It seems that you are using Labguru in Multiple Tabs which is not allowed on this page.Kindly re-start Labguru in Single Tab only and proceed.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    return false;
                }
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["PP_TCustomerInvoice_Detail_DataSet"] != null))
                {
                   // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    
                    
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        string varCustomerInvoiceTransactionNumber;
                        int varCustomerInvoiceID;
                        int varCustomerInvoiceReferenceID;

                        int varError_Number = 0;

                        btnCalculate_Click(null, null);

                        try
                        {
                            string varEmailIDPhoneNumber = "";
                            varEmailIDPhoneNumber = objWS_ProductionPlanning.fn_Set_EmailSMSPhoneNo(
                             Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                             (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfBillingBranchID.Value == "" ? "0" : hdfBillingBranchID.Value));
                            //$$$ If Screen is in edit mode then update record
                            //DateTime varInvoiceuptoDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate).AddDays(Convert.ToDouble(hdfduedays.Value));

                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {

                                
                                //Krupali 2/16/2024  Start
                                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                string varIsExist = "";
                                varIsExist = objWS_ProductionPlanning.fn_check_exist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, Convert.ToInt32(ViewState["CustomerInvoiceID"].ToString()), Convert.ToInt32(ViewState["ReferenceID"].ToString()), 0);
                                if (varIsExist != "")
                                {
                                    ajxmngr.Alert("System will not allow to save changes in Invoice .Kindly check invoice reference.");
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                    return false;
                                }

                                //Krupali 2/16/2024  End

                                DataSet My_DataSet_CustomerInvoice = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet);
                                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                                varError_Number = objWS_ProductionPlanning.PP_TCustomerInvoice_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CustomerInvoiceID"].ToString()),
                                    Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString()),
                                    txtInvoiceNo.Text.Trim(), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate), txtReferenceEntryNo.Text,
                                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                                    Convert.ToInt32(hdfBillingBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBillingBranchID.Value),
                                    Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value),
                                    Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString()),
                                    Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToInt32(hdfEmergencyGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmergencyGroupTCDID.Value),
                                    Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value), txtAirwayBillNo.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text),
                                    Convert.ToDateTime(dtpConsideredJobDueDate.SelectedDate == null ? objLogin_Information.NullDate : dtpConsideredJobDueDate.SelectedDate),
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text),
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text),
                                    Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text),
                                    Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text),
                                    Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text),
                                    Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text),
                                    0, // previous shipping charge
                                    txtRemarks.Text, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), objLogin_Information.NatureOfBusinessID,
                                    Convert.ToByte(cmbFormtoReceive.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFormtoReceive.SelectedValue),
                                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text),
                                    ((DataSet)ViewState["PP_TCustomerInvoice_Detail_DataSet"]), (ViewState["Common_Invoice_TCD_DataSet"] as DataSet),
                                    chkIs3Shape.Checked
                                     , Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text),
                                     txtShippingBillNo.Text.Trim(),
                                        Convert.ToDateTime(dtpShippingBillDate.SelectedDate == null ? objLogin_Information.NullDate : dtpShippingBillDate.SelectedDate),
                                        Convert.ToDecimal(ViewState["GSTAmount_SC_IGST"]),
                                        Convert.ToDecimal(ViewState["GSTAmount_SC_CGST"]),
                                        Convert.ToDecimal(ViewState["GSTAmount_SC_SGST"])
                                    );

                                //$$$ If update into database is sucessful
                                if (varError_Number == 0)
                                {
                                    //$$$ If insert into dataset is sucessful
                                    if (Update_Into_DataSet() == true)
                                    {
                                        //Neha
                                        ViewState["InvoiceNo"] = txtInvoiceNo.Text;
                                        Set_Control_Value_From_DataSet();
                                        DataSet Sql_MyDataSet = new DataSet();
                                        Sql_MyDataSet = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet);
                                        pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                                        string varFilePath = ExporttoDisk(Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["CustomerInvoiceID"]), Convert.ToDateTime(dtpInvoiceDate.SelectedDate), (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CityName"].ToString(), Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"]),
                                            (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString(),
                                            (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["LegacyCode"].ToString());
                                        Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["FilePath"] = varFilePath;
                                        Sql_MyDataSet.AcceptChanges();
                                        ViewState["PP_TCustomerInvoice_DataSet"] = Sql_MyDataSet;

                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    //$$$ If update into dataset is not sucessful
                                    else
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                }
                                //$$$ If update into database is not sucessful
                                else
                                {
                                    //$$$ If Unique Key Violation 
                                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                    else if (varError_Number == BL_Common.Common.Account_Not_Defined_Violation)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AccountInformation_NotProvided_Customer]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                    //$$$ If Other than Unique Key Violation 
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                }
                            }

                            //$$$ If Screen is in insert mode then insert record
                            else
                            {
                                //*** Screen wise changes for parameters                    
                                varError_Number = objWS_ProductionPlanning.PP_TCustomerInvoice_Insert
                                    (BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, Convert.ToByte(objLogin_Information.LoginRoleTypeID),
                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginReferenceID,
                                    objLogin_Information.LoginLanguageID, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                                    txtInvoiceNo.Text.Trim(), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate), txtReferenceEntryNo.Text,
                                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                    Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), Convert.ToInt32(hdfBillingBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBillingBranchID.Value),
                                    Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                                    Convert.ToInt32(hdfEmergencyGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmergencyGroupTCDID.Value), Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value),
                                    txtAirwayBillNo.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                    Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text), Convert.ToDateTime(dtpConsideredJobDueDate.SelectedDate == null ? objLogin_Information.NullDate : dtpConsideredJobDueDate.SelectedDate),
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text),
                                    Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text),
                                    0, // previous shipping charges
                                    txtRemarks.Text, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                                    objLogin_Information.NatureOfBusinessID,
                                    Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text),
                                    Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text),
                                    Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text),
                                    Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text),
                                    Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text),
                                    Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text),
                                    Convert.ToDecimal(txtOutStandingDueAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtOutStandingDueAmount.Text),
                                    Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text),
                                    Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text),
                                    ((DataSet)ViewState["PP_TCustomerInvoice_Detail_DataSet"]), (ViewState["Common_Invoice_TCD_DataSet"] as DataSet),
                                    txtOrganizationUnit.Text.Trim(), Convert.ToByte(cmbFormtoReceive.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFormtoReceive.SelectedValue),
                                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text),
                                    out varCustomerInvoiceTransactionNumber, out varCustomerInvoiceID, out varCustomerInvoiceReferenceID, varEmailIDPhoneNumber, chkIs3Shape.Checked
                                    , Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text),
                                       txtShippingBillNo.Text.Trim(),
                                        Convert.ToDateTime(dtpShippingBillDate.SelectedDate == null ? objLogin_Information.NullDate : dtpShippingBillDate.SelectedDate),
                                        Convert.ToDecimal(ViewState["GSTAmount_SC_IGST"]),
                                        Convert.ToDecimal(ViewState["GSTAmount_SC_CGST"]),
                                        Convert.ToDecimal(ViewState["GSTAmount_SC_SGST"])
                                        );


                                ViewState["varCustomerInvoiceTransactionNumber"] = varCustomerInvoiceTransactionNumber;

                                if (varError_Number == 0)
                                {
                                    //Neha
                                    ViewState["InvoiceNo"] = varCustomerInvoiceTransactionNumber;
                                    //  ExporttoDisk(varCustomerInvoiceReferenceID, varCustomerInvoiceID);
                                    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                    ViewState["ConfirmationPostBack_Save"] = true;

                                    //Clear_Page_Control();
                                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varCustomerInvoiceTransactionNumber;
                                }
                                //$$$ If insert into database is not sucessful
                                else
                                {
                                    //$$$ If Unique Key Violation 
                                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                    else if (varError_Number == BL_Common.Common.Account_Not_Defined_Violation)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AccountInformation_NotProvided_Customer]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                    //$$$ If Other than Unique Key Violation 
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        finally
                        {
                            objWS_ProductionPlanning.Dispose();
                            objWS_General.Dispose();

                        }
                    }
                }
                
            }
            return false;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {



            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            try
            {
                //Start Date and EndDate both should be selected if any otherwise OK
                if (dtpStartDate.SelectedDate != null || dtpEndDate.SelectedDate != null)
                {
                    if (dtpStartDate.SelectedDate == null)
                    {
                        ajxmngr.Alert("Both date should be selected.");
                        dtpStartDate.Focus();
                        return;
                    }
                    if (dtpEndDate.SelectedDate == null)
                    {
                        ajxmngr.Alert("Both date should be selected.");
                        dtpEndDate.Focus();
                        return;
                    }

                }

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_TCustomerInvoice_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, Convert.ToByte(objLogin_Information.OrganizationLanguageID),
                        objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtInvoiceNo.Text.Trim(),
                        objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, objLogin_Information.NullDate, "", out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate,
                        Convert.ToByte(cmbFormtoReceive.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFormtoReceive.SelectedValue), Convert.ToBoolean(ViewState["ExcludeInvoice"]));
                    ViewState["Search_From_TextChange"] = false;
                    
                }
                else
                {
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_ProductionPlanning.PP_TCustomerInvoice_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt16(objLogin_Information.LoginUserID), Convert.ToInt32(hdfInvoiceno.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInvoiceno.Value), objLogin_Information.LoginReferenceID,
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtInvoiceNo.Text.Trim(), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value),
                        Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToInt32(hdfEmergencyGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmergencyGroupTCDID.Value),
                        Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                        Convert.ToDateTime(dtpJobUptoDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobUptoDate.SelectedDate), txtRemarks.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter,
                        Convert.ToDateTime(dtpStartDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartDate.SelectedDate),
                        Convert.ToDateTime(dtpEndDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndDate.SelectedDate),
                        Convert.ToByte(cmbFormtoReceive.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFormtoReceive.SelectedValue),Convert.ToBoolean(ViewState["ExcludeInvoice"])
                        );
                    ViewState["ExcludeInvoice"] = false;
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_TCustomerInvoice_DataSet"] = Sql_MyDataSet;
                    Session["PP_TCustomerInvoice_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();



                    if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing) &&
                        objWS_Finance.Reverify_Debit_Credit_Amount(Convert.ToInt32(ViewState["ReferenceID"]),
                            Convert.ToInt32(ViewState["CustomerInvoiceID"]),
                            (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice,
                            Convert.ToString(txtInvoiceNo.Text.Trim())) != 0)
                    {
                        ajxmngr.Alert(BL_Common.Common.Const_Reverify_Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }

                    btnGetDetails.Enabled = false;
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();

                    //------------------- btnSave Disabled

                    if (Convert.ToInt64(ViewState["ZohoID"]) != 0)
                    {
                        //if (Check_Zoho_State(Convert.ToInt64(ViewState["ZohoID"])) == true)
                        //{
                            btnSave.Enabled = false;
                            btnSave_Top.Enabled = false;
                            ajxmngr.Alert(Convert.ToString(ViewState["Message"]));
                        //}
                    }

                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            finally
            {
                objWS_ProductionPlanning.Dispose();
                objWS_Finance.Dispose();
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            //Checking Save on Invoice Receipt V!veK
            string varIsExist = "";
            varIsExist = objWS_ProductionPlanning.fn_check_exist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, Convert.ToInt32(ViewState["CustomerInvoiceID"].ToString()), Convert.ToInt32(ViewState["ReferenceID"].ToString()), 0);
            if (varIsExist != "")
            {
                ajxmngr.Alert(varIsExist);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                return;
            }
        

            //------------------- Delete froom Zoho  -------------------

                if (Convert.ToInt64(ViewState["ZohoID"]) != 0)
                {
                    Delete_Zoho_Invoice(Convert.ToInt64(ViewState["ZohoID"]));
                }
            

           


            //end
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                ViewState["Delete_Confirmation"] = false;
                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    return;
                }
                hdfSoftwareSubComponentID.Value = "";

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["PP_TCustomerInvoice_DataSet"];

                    //Sql_MyDataSet = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet);
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows.Count;
                    int varDeletedCustomerInvoiceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["CustomerInvoiceID"]);
                    int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);
                    string filName = (string)Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["FilePath"];
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {

                        varError_Number = objWS_ProductionPlanning.PP_TCustomerInvoice_Delete(varDeletedCustomerInvoiceID, varDeletedReferenceID);
                        if (File.Exists(filName))
                            File.Delete(filName);
                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["PP_TCustomerInvoice_DataSet"] = Sql_MyDataSet;

                            //--- new Function Call
                           
                            //if(Convert.ToInt64(ViewState["ZohoID"]) != 0)
                            //{
                            //    Zoho_Cancel_Invoice(Convert.ToInt32(ViewState["ZohoID"]));
                            //}

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString();
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
                            }
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void grdInvoiceInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceInformation.DataSource = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice];
            }
        }

        protected void grdInvoiceInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["InvoiceInformation_Edit_Row"] == true)
            {
                for (int i = 0; i < grdInvoiceInformation.Items.Count; i++)
                {
                    grdInvoiceInformation.Items[i].Edit = true;
                }
                grdInvoiceInformation.Rebind();
                ViewState["InvoiceInformation_Edit_Row"] = false;
            }

            SetSelectColumn();
        }

        protected void grdInvoiceInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceInformation, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //(item[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdInvoiceInformation_Unit].Controls[0] as RadNumericTextBox).Enabled = false;

                (item[pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdInvoiceInformation_Unit].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                //if ((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows.Count != 0)
                //{
                //    if ((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows.Count > e.Item.ItemIndex)
                //    {
                //        if (Convert.ToBoolean((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[e.Item.ItemIndex]["FixedRate"]) == true)
                //        {
                //            ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                //        }
                //        else
                //        {
                //            ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                //        }
                //    }
                //    else
                //    {
                //        ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                //    }
                //}
                //else
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                //}

                if (Convert.ToDecimal((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + item.ItemIndex]["AlloyRate"]) == Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).ReadOnly = true;
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).ReadOnly = true;
                }
            }
            if (e.Item is GridCommandItem)
            {
                ((e.Item as GridCommandItem).FindControl("lblFixedColumnText") as Label).Text = "Selected Impression No.:";
                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                hdfItemCommandLabelName.Value = pconst_grdInvoiceInformation_JobEntryNo + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }

        }

        protected void grdInvoiceInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtWeightGrid_TextChanged);

                //((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtUnitGrid_TextChanged);
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation("*", ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_Unit].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox));
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
            }
        }


        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TCustomerInvoice_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_TCustomerInvoice_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            if (dtpInvoiceDate.SelectedDate != null && hdfCustomerID.Value != "")
            {

                if (dtpJobUptoDate.SelectedDate == null && txtTrackingno.Text == "")
                {
                    ajxmngr.Alert("Please Provide Job upto date or Tracking no");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobUptoDate);
                    return;
                }
                if (dtpJobUptoDate.SelectedDate != null && txtTrackingno.Text != "")
                {
                    ajxmngr.Alert("You can enter Job upto date or Tracking no only");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobUptoDate);
                    return;
                }

                if (dtpJobUptoDate.SelectedDate != null && dtpJobUptoDate.SelectedDate > dtpInvoiceDate.SelectedDate)
                {
                    ajxmngr.Alert("Job upto date should be less than or equal to Invoice Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobUptoDate);
                    return;
                }

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                string[] vargstProductWiseEffectDate = Convert.ToString(ViewState["GSTEffectiveDate_CustomerInvoice"]).Split('-').ToArray();

                DateTime gstProductWiseEffectDate = new DateTime(Convert.ToInt32(vargstProductWiseEffectDate[0]), Convert.ToInt32(vargstProductWiseEffectDate[1]), Convert.ToInt32(vargstProductWiseEffectDate[2]));

                //string validationMsg = "";
                //if (Convert.ToDateTime(dtpInvoiceDate.SelectedDate).Date >= gstProductWiseEffectDate.Date)
                //{
                //    validationMsg = BL_Common.Form_Common_Method.Check_GSTStateMapped(Session, Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), 0);

                //    if (validationMsg != "")
                //    {
                //        ajxmngr.Alert(validationMsg);
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobUptoDate);
                //        return;
                //    }
                //}

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerInvoiceID"]), objLogin_Information.LoginReferenceID, false, true);

                if (Convert.ToDateTime(dtpInvoiceDate.SelectedDate).Date >= gstProductWiseEffectDate.Date)
                {
                    string[] arr = new string[2];
                    arr[0] = "ProductCode";
                    arr[1] = "ProductValidationMessage";
                  

                    DataTable dtErroDetails = new DataTable();
                    if ((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Select("CustomerValidationMessage <> '' ").Count() > 0)
                    {
                        ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows[0]["CustomerValidationMessage"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                        return;
                    }
                    else if ((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Select("ProductValidationMessage <> '' ").Count() > 0)
                    {
                        dtErroDetails = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Select("ProductValidationMessage <> ''").CopyToDataTable().DefaultView.ToTable(true,
                            arr);
                        grdInvoiceErrorDetails.DataSource = dtErroDetails;
                        grdInvoiceErrorDetails.DataBind();
                        lnkbtnViewErrorDetails.Visible = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                        return;
                    }
                    else
                    {
                        dtErroDetails = (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Select("ProductValidationMessage = ''").CopyToDataTable().DefaultView.ToTable(true,
                          arr);
                        dtErroDetails.Rows.Clear();
                        grdInvoiceErrorDetails.DataSource = dtErroDetails;
                        grdInvoiceErrorDetails.DataBind();
                        lnkbtnViewErrorDetails.Visible = false;
                    }
                }
                if (((DataSet)ViewState["PP_TCustomerInvoice_Detail_DataSet"]).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows.Count == 0)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            else
            {
                if (dtpInvoiceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                else if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
            }
        }

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {

            tltpInvoiceErrorDetails.Show();
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(e.Value) == objLogin_Information.LocalCurrencyID)
            {
                txtExchangeRate.Text = "1";
                txtExchangeRate.ReadOnly = true;
            }
            else
            {
                txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                txtExchangeRate.ReadOnly = false;
            }
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            bool varIsApplicableform = false;
            if (grdInvoiceInformation.Items.Count > 0 && hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            hdfLoginOULegacyCode.Value = My_DataRow["LegacyCode"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                ViewState["OrganizationUnit"] = txtOrganizationUnitCode.Text;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                varIsApplicableform = objWS_ProductionPlanning.fn_check_FormApplicable(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value));
                if (varIsApplicableform)
                {
                    ajxmngr.Alert("Please ask Admin to set System Configuration Details");
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnit.Text = "";
                    txtOrganizationUnitCode.Text = "";
                    return;
                }
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
                Set_Numbering_System_ViewState();
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtInvoiceNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, txtInvoiceNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNo.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtInvoiceNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtInvoiceNo.Text.Trim(), txtTrackingno.Text.Trim(), 0, 0, 0, 0);
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                hdfInvoiceno.Value = My_DataRow["ID"].ToString();
                txtInvoiceNo.Text = My_DataRow["TransactionNumber"].ToString();
                dtpInvoiceDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                if (txtInvoiceNo.Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
            }

        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (grdInvoiceInformation.Items.Count > 0 && hdfCustomerID.Value != "")
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Customer"] = true;
                return;
            }

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);

                ViewState["ImageButtonClicked"] = false;

                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomer.Text = My_DataRow["Description"].ToString();
                hdfBillingBranchID.Value = My_DataRow["BranchID"].ToString();
                txtBillingBranchCode.Text = My_DataRow["BranchCode"].ToString();
                txtBillingBranch.Text = My_DataRow["Branch"].ToString();
                hdfPayTermID.Value = My_DataRow["PayTermID"].ToString();
                txtPayTermCode.Text = My_DataRow["PayTermCode"].ToString();
                txtPayTerm.Text = My_DataRow["PayTerm"].ToString();
                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString();
                hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();
                hdfEmergencyGroupTCDID.Value = My_DataRow["EmergencyGroupTCDID"].ToString();
                txtEmergencyGroupTCDCode.Text = My_DataRow["EmergencyGroupTCDCode"].ToString();
                txtEmergencyGroupTCD.Text = My_DataRow["EmergencyGroupTCD"].ToString();
                txtCustomerCreditLimit.Text = My_DataRow["CustomerCreditLimit"].ToString();
                txtInvoiceCreditLimit.Text = My_DataRow["SingleInvoiceCreditLimit"].ToString();
                hdfduedays.Value = My_DataRow["DueDays"].ToString();
                hdfSaleTypeID.Value = My_DataRow["SaleTypeID"].ToString();
                hdfSaleTypeGroupID.Value = My_DataRow["SaleTypeGroupID"].ToString();
                hdfGeneralLedgerAccountID.Value = My_DataRow["GeneralLedgerAccountID"].ToString();

                if (objLogin_Information.NatureOfBusinessID == (int)BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Client_Service || objLogin_Information.NatureOfBusinessID == (int)BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Both)
                {
                    hdfReferenceCustomerID.Value = My_DataRow["ID"].ToString();
                    txtReferenceCustomerCode.Text = My_DataRow["Code"].ToString();
                    txtReferenceCustomer.Text = My_DataRow["Description"].ToString();
                }
                if (My_DataRow["Description"].ToString() == "")
                {
                    hdfDeliveryZoneID.Value = "";
                    ViewState["Customer"] = txtCustomerCode.Text;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else
                {
                    if (txtBillingBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                    }
                    hdfDeliveryZoneID.Value = new BL_Common.Form_Common_Method().Get_Customer_City(Convert.ToInt32(hdfCustomerID.Value)).ToString();
                }
                //for set exchange rate textbox...
                if (My_DataRow["CurrencyID"].ToString() != "" && My_DataRow["CurrencyID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbCurrency.Enabled = false;
                    if (Convert.ToByte(My_DataRow["CurrencyID"]) == objLogin_Information.LocalCurrencyID)
                    {
                        txtExchangeRate.Text = "1";
                        txtExchangeRate.ReadOnly = true;
                    }
                    else
                    {
                        txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                        txtExchangeRate.ReadOnly = false;
                    }
                }
                else
                {
                    cmbCurrency.Enabled = true;
                    txtExchangeRate.Text = "";
                    txtExchangeRate.ReadOnly = false;
                }
                if (hdfduedays.Value != "" && dtpInvoiceDate.SelectedDate != null)
                {
                    dtpConsideredJobDueDate.SelectedDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInvoiceDate.SelectedDate)).AddDays(Convert.ToDouble(hdfduedays.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfduedays.Value));
                }
            }
            else
            {
                txtCustomerCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtPayTermCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow);
                hdfPayTermID.Value = My_DataRow["ID"].ToString();
                txtPayTermCode.Text = My_DataRow["Code"].ToString();
                txtPayTerm.Text = My_DataRow["Description"].ToString();
                hdfduedays.Value = My_DataRow["DueDays"].ToString();
                ViewState["ImageButtonClicked"] = false;
                if (hdfduedays.Value != "")
                {
                    dtpConsideredJobDueDate.SelectedDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInvoiceDate.SelectedDate)).AddDays(Convert.ToDouble(hdfduedays.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfduedays.Value));
                }
                if (My_DataRow["Description"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);

                }
            }
            else
            {
                txtPayTermCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void txtCourierCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtCourierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCourierCode.ID, out My_DataRow);
            hdfCourierID.Value = My_DataRow["ID"].ToString();
            txtCourierCode.Text = My_DataRow["Code"].ToString();
            txtCourier.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCourierCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAirwayBillNo);
            }
        }

        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
                txtGroupTCDCode.Text = My_DataRow["Code"].ToString();
                txtGroupTCD.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["Description"].ToString() != "")
                {
                    Set_Invoice_TCD();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, false);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    txtTCDAmount.Text = "";
                    txtDiscount.Text = "";
                    txtNetAmount.Text = (
                                     (
                                     Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                      Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                     Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text) +
                                     Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                     Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                     Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                     Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                     Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                     Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text)) -
                                     (
                                      Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                      Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                     ).ToString();

                    txtNetAmountinINR.Text = (Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) *
                                        Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();


                    grdInvoiceTCD.Rebind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                }
            }
            else
            {
                txtGroupTCDCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void txtEmergencyGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtEmergencyGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmergencyGroupTCDCode.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                hdfEmergencyGroupTCDID.Value = My_DataRow["ID"].ToString();
                txtEmergencyGroupTCDCode.Text = My_DataRow["Code"].ToString();
                txtEmergencyGroupTCD.Text = My_DataRow["Description"].ToString();
                if (My_DataRow["Description"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmergencyGroupTCDCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);

                }
            }
            else
            {
                txtEmergencyGroupTCDCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void txtImpressionNo_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtImpressionNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtImpressionNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtImpressionNo.Text.Trim(), "", 0, 0, 0, 0);
                txtImpressionNo.Text = My_DataRow["Transactionnumber"].ToString();
                hdfImpressionNo.Value = My_DataRow["ID"].ToString();
                hdfImpressinReferenceID.Value = My_DataRow["ReferenceID"].ToString();

                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Transactionnumber"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
                else
                {

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }
            }
            else
            {
                txtImpressionNo.Text = "";
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }
        protected void txtReferenceCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (grdInvoiceInformation.Items.Count > 0 && hdfReferenceCustomerID.Value != "")
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefCustomer"] = true;
                return;
            }

            if (hdfOrganizationUnitID.Value != "")
            {
                if (hdfCustomerID.Value != "")
                {
                    DataRow My_DataRow;
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtReferenceCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReferenceCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtReferenceCustomerCode.Text.Trim(), false, true, true, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                    hdfReferenceCustomerID.Value = My_DataRow["ID"].ToString();
                    txtReferenceCustomerCode.Text = My_DataRow["Code"].ToString();
                    txtReferenceCustomer.Text = My_DataRow["Description"].ToString();
                    hdfBranchID.Value = My_DataRow["BranchID"].ToString();
                    txtBranchCode.Text = My_DataRow["BranchCode"].ToString();
                    txtBranchDescription.Text = My_DataRow["Branch"].ToString();
                    ViewState["ImageButtonClicked"] = false;
                    if (My_DataRow["Description"].ToString() != "")
                    {
                        ViewState["RefCustomer"] = txtReferenceCustomerCode.Text;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                    }
                }
                else
                {
                    txtReferenceCustomerCode.Text = "";
                    ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
            }
            else
            {
                txtReferenceCustomerCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        protected void txtBranchCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBranchCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtBranchCode.Text.Trim(), 0, false, 0, true);
                ViewState["ImageButtonClicked"] = false;

                hdfBranchID.Value = My_DataRow["ID"].ToString();
                txtBranchCode.Text = My_DataRow["Code"].ToString();
                txtBranchDescription.Text = My_DataRow["Description"].ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            }
            else
            {
                txtBranchCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void txtBillingBranchCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtBillingBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBillingBranchCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtBillingBranchCode.Text.Trim(), 0, false, 0, true);
                ViewState["ImageButtonClicked"] = false;

                hdfBillingBranchID.Value = My_DataRow["ID"].ToString();
                txtBillingBranchCode.Text = My_DataRow["Code"].ToString();
                txtBillingBranch.Text = My_DataRow["Description"].ToString();
                if (hdfBillingBranchID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingBranchCode);
                }
            }
            else
            {
                txtBillingBranchCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        //protected void txtUnitGrid_TextChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;

        //    if ((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows.Count != 0)
        //    {
        //        if (Convert.ToBoolean((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex]["FixedRate"] == DBNull.Value ? false : (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex]["FixedRate"]) == false)
        //        {
        //            if ((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MinimumRate] != DBNull.Value && (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate] != DBNull.Value)
        //            {
        //                if (Convert.ToDecimal((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MinimumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MinimumRate]) == 0)
        //                {
        //                    if (Convert.ToDecimal((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate]) != 0)
        //                    {
        //                        if (Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text) > Convert.ToDecimal((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate]))
        //                        {
        //                            (sender as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //                            ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
        //                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadNumericTextBox));
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    if (Convert.ToDecimal((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate]) == 0)
        //                    {
        //                        if (Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text) < Convert.ToDecimal((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MinimumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MinimumRate]))
        //                        {
        //                            (sender as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //                            ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
        //                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadNumericTextBox));
        //                        }
        //                    }
        //                    else if (Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text) < Convert.ToDecimal((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MinimumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MinimumRate]) || Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text) > Convert.ToDecimal((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate]))
        //                    {
        //                        (sender as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //                        ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
        //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadNumericTextBox));
        //                    }
        //                }
        //            }
        //            decimal varAlloyRate = Convert.ToDecimal((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[varGridEditableItem.ItemIndex][pconst_grdInvoiceInformation_AlloyRate]) * Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text);
        //            (varGridEditableItem[pconst_grdInvoiceInformation_TotalPrice].Controls[0] as RadNumericTextBox).Text = Convert.ToString((Convert.ToDecimal(Convert.ToDecimal((sender as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (sender as RadNumericTextBox).Text) * Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_Unit].Controls[0] as RadNumericTextBox).Text))) + varAlloyRate);
        //            (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_UnitRate] = (sender as RadNumericTextBox).Text;
        //            (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[varGridEditableItem.ItemIndex][pconst_grdInvoiceInformation_AlloyWeight] = (varGridEditableItem[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text;
        //            Update_Into_Detail_DataSet();
        //            Get_Base_Amount();
        //        }
        //    }
        //    else
        //    {
        //        decimal varAlloyRate = Convert.ToDecimal((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[varGridEditableItem.ItemIndex][pconst_grdInvoiceInformation_AlloyRate]) * Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text);
        //        (varGridEditableItem[pconst_grdInvoiceInformation_TotalPrice].Controls[0] as RadNumericTextBox).Text = Convert.ToString((Convert.ToDecimal(Convert.ToDecimal((sender as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (sender as RadNumericTextBox).Text) * Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_Unit].Controls[0] as RadNumericTextBox).Text))) + varAlloyRate);
        //        (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_UnitRate] = (sender as RadNumericTextBox).Text;
        //        (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[varGridEditableItem.ItemIndex][pconst_grdInvoiceInformation_AlloyWeight] = (varGridEditableItem[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text;
        //        Update_Into_Detail_DataSet();
        //        Get_Base_Amount();
        //    }
        //}

        protected void txtWeightGrid_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
            decimal varUnitRate = Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text) * Convert.ToDecimal((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[varGridEditableItem.ItemIndex][pconst_grdInvoiceInformation_Unit]);
            (varGridEditableItem[pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text = Convert.ToString((Convert.ToDecimal(Convert.ToDecimal((sender as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (sender as RadNumericTextBox).Text) * Convert.ToDecimal((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[varGridEditableItem.ItemIndex][pconst_grdInvoiceInformation_AlloyRate]))) + varUnitRate);
            Get_Base_Amount(true);
        }

        protected void imgbtnBranchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBranchCode_TextChanged(sender, e);
        }

        protected void imgbtnBillingBranchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBillingBranchCode_TextChanged(sender, e);
        }

        protected void imgbtnInvoiceNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtInvoiceNo_TextChanged(sender, e);
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnPayTerm_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayTermCode_TextChanged(sender, e);
        }

        protected void imgbtnCourier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCourierCode_TextChanged(sender, e);
        }

        protected void imgbtnGroupTCD_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCDCode_TextChanged(sender, e);
        }

        protected void imgbtnEmergencyGroupTCD_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmergencyGroupTCDCode_TextChanged(sender, e);
        }

        protected void imgReferenceCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReferenceCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnImpressionNo_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtImpressionNo_TextChanged(sender, e);
        }


        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpInvoiceDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            cmbInvoice.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], 0, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_invoicetype);
            cmbInvoice1.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], 0, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_invoicetype);

            txtExchangeRate.Text = Convert.ToString(1);
            txtExchangeRate.ReadOnly = true;
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;

                cmbNumberingType.Items.Clear();
                cmbNumberingType.ClearSelection();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
                Set_Numbering_System_ViewState();

                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";

                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
            }
        }

        private void Set_Numbering_System_ViewState()
        {
            if (cmbNumberingType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual)))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                rqfvInvoiceNo.Enabled = true;
                lblInvoiceNo.Font.Bold = true;
                lblInvoiceNo.Font.Italic = true;
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = true;
                rqfvInvoiceNo.Enabled = false;
                lblInvoiceNo.Font.Bold = false;
                lblInvoiceNo.Font.Italic = false;
            }
        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingType.Items.Count > 0)
            {
                txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
            }
        }

        protected void dtpInvoiceDate_SelectedDateChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            Page_Locking_Setup();
            if (dtpInvoiceDate.SelectedDate != null && hdfduedays.Value != "")
            {
                dtpConsideredJobDueDate.SelectedDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInvoiceDate.SelectedDate)).AddDays(Convert.ToDouble(hdfduedays.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfduedays.Value));
            }

            if (grdInvoiceInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Customer"] = true;
                return;
            }
            Set_Invoice_TCD();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNo);
        }

        protected void grdInvoiceTCD_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_Invoice_TCD"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet"];
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdInvoiceTCD, (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[0], pconst_grdInvoiceTCD_Edit, pconst_grdInvoiceTCD_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = false;
            }

            //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdInvoiceTCD,
            //    pconst_grdInvoiceTCD_Percentage,
            //    pconst_grdInvoiceTCD_Amount);
        }

        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdInvoiceTCD_CalculateGST].Controls[0] as CheckBox).Enabled = false;
                (item[pconst_grdInvoiceTCD_CalculateGST].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;
          
                (item[pconst_grdInvoiceTCD_TCDType].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceTCD_TCDType].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                if (Convert.ToByte((item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                {
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                if (Convert.ToByte((item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                {
                    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }

                if ((item[pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                }
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Percentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox), (item[pconst_grdInvoiceTCD_Remark].Controls[0] as TextBox));
            }
        }

        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalAmount = 0, varTotalDiscountAmount = 0;
            
            if ((ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                //if (txtDiscount.Text == "")
                //{
                //    varTotalDiscountAmount = 0;
                //}
                //else
                //{
                //    varTotalDiscountAmount = Convert.ToDecimal(txtDiscount.Text);
                //}
                
                foreach (DataRow row in (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToBoolean(row["Delete"]) == false)
                    {
                        if (Convert.ToByte(row[pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                        {
                            varTotalAmount = varTotalAmount + Convert.ToDecimal(row[pconst_grdInvoiceTCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdInvoiceTCD_Amount].ToString());
                        }
                        else
                        {
                            varTotalDiscountAmount = varTotalDiscountAmount + Convert.ToDecimal(row[pconst_grdInvoiceTCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdInvoiceTCD_Amount].ToString());
                        }
                    }
                }
                txtTCDAmount.Text = (varTotalAmount).ToString();
                txtDiscount.Text = varTotalDiscountAmount.ToString();
                string[] varAdjustmentamountEffectiveDate = Convert.ToString(BL_Common.Common.Const_Adjustmentamount_EffectiveDate).Split('-').ToArray();
                DateTime newAdjustmentamountEffectDate = new DateTime(Convert.ToInt32(varAdjustmentamountEffectiveDate[0]), Convert.ToInt32(varAdjustmentamountEffectiveDate[1]), Convert.ToInt32(varAdjustmentamountEffectiveDate[2]));

                //var varparameterDate = DateTime.ParseExact("10-04-2018", "dd-MM-yyyy", CultureInfo.InvariantCulture);
                var vartransactiondate = dtpInvoiceDate.SelectedDate;

                if (vartransactiondate <= newAdjustmentamountEffectDate.Date || cmbCurrency.SelectedItem.Value != Convert.ToString(BL_Common.Common.Const_CurrencyID_INR))
                {

                    txtAdjustmentAmount.Text = "0";
                    txtAdjustmentAmount.ReadOnly = false;

                    if (Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text) != 1)
                    {
                        txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text) +
                                    Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                    Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                    Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                    Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                    Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                    Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text)) -
                                    (
                                     Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                    ).ToString();
                    }
                    else
                    {
                        txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text) +
                                    Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                    Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                    Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                    Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                    Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                    Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text) +
                                      Convert.ToDecimal(txtGSTAmount_SC.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount_SC.Text)) -
                                    (
                                     Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                    ).ToString();
                    }
                }
                else
                {
                    txtAdjustmentAmount.ReadOnly = true;

                    if (Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text) != 1)
                    {
                        txtNetAmount.Text = (
                                   (
                                   Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                   Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                   Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                   Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                   Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                   Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                   Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                   Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                   Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text)) -
                                   (
                                    Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                    Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                   ).ToString();
                    }
                    else
                    {
                        txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                    Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                    Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                    Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                    Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                    Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                    Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                    Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text) +
                                    Convert.ToDecimal(txtGSTAmount_SC.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount_SC.Text)) -
                                    (
                                     Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                    ).ToString();
                    }
                    txtAdjustmentAmount.Text = Convert.ToString(
                                                    (Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0)
                                                    - Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 2)
                                                    ));
                    txtNetAmount.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0));
                }

                txtNetAmountinINR.Text = (Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) *
                                        Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();
                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    e.Result = varTotalAmount;
                    //txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString());
                }
            }
        }

        protected void grdInvoiceTCD_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdInvoiceTCD_Row"] = e;
                //((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).TextChanged += new EventHandler(txtPercent_TextChanged);

                //((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).TextChanged += new EventHandler(txtAmount_TextChanged);

                //((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralLedgerAccount_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);

                //((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplier_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_SupplierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);

                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox).TextChanged += new EventHandler(txtTCD_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_TCD.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);
            }
        }

        protected void grdInvoiceTCD_ItemCommand(object source, GridCommandEventArgs e)
        {
            objWS_General = new WS_DentaSoft.WS_General();
            //$$$ If New row or exiting row information confirmed by user
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_TCD(e);
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["Common_Invoice_TCD_DataSet"] = null;
                ViewState["Common_Invoice_TCD_DataSet"] = (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Copy();
            }

            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdInvoiceTCD.EditItems.Count != 0) || (grdInvoiceTCD.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.CancelCommandName)
                {
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet"];
                    ViewState["Common_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
        }

        protected void Update_Single_Row_In_Dataset_TCD(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                        }
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                                {
                                    DataSet_Row[pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = 0;
                                    DataSet_Row[pconst_grdInvoiceTCD_Delete] = false;
                                    DataSet_Row[pconst_grdInvoiceTCD_Edit] = false;
                                    int count1 = 0;
                                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                                    {
                                        if (DataSet_Row["TCDID"].ToString() == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDID"].ToString())
                                        {
                                            count1++;
                                            break;
                                        }
                                    }

                                    if (count1 > 0)
                                    {
                                        ajxmngr.Alert("TCD already exists in grid.");
                                        count1 = 0;
                                        return;
                                    }
                                    else
                                    {
                                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox));
                                    }
                                }
                                ViewState["Common_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdInvoiceTCD.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                                {
                                    int count = 0;
                                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                                    {
                                        if (DataSet_Row["TCDID"] == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDID"])
                                        {
                                            count++;
                                            break;
                                        }
                                    }
                                    if (count > 0)
                                    {
                                        ajxmngr.Alert("TCD already exists in grid.");
                                        count = 0;
                                        return;
                                    }
                                    else
                                    {
                                        DataSet_Row[pconst_grdInvoiceTCD_Edit] = true;
                                    }
                                }
                                ViewState["Common_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdInvoiceTCD.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet"];
                    if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete].ToString()));
                    }
                    ViewState["Common_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier))
                //{
                //    ViewState["SearchComponentButtonClicked"] = true;
                //    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                //    txtSupplier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox), e);

                //}
                //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
                //{
                //    ViewState["SearchComponentButtonClicked"] = true;
                //    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];

                //    txtGeneralLedgerAccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                //}
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtTCD_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtTCD_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox), e);
                    }
                }

            }
        }

        protected void txtGeneralLedgerAccount_TextChanged(object sender, EventArgs e)
        {
            // GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            string[] varItemIndex = hdfSearchComponent.Value.Split(',');
            if (hdfSearchComponent.Value != "")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_GeneralLedgerAccountCode.ToString()), out My_DataRow);
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                if ((grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtSupplier_TextChanged(object sender, EventArgs e)
        {
            // GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string[] varItemIndex = hdfSearchComponent.Value.Split(',');
            if (hdfSearchComponent.Value != "")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_SupplierCode.ToString()), out My_DataRow);
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox));

                }
            }

            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtPercent_TextChanged(object sender, EventArgs e)
        {
            Update_Into_TCD_Detail_DataSet();
            if (txtGrossAmount.Text != "")
            {
                objWS_General = new WS_DentaSoft.WS_General();
                objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
                txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                    Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                    Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                    Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                    Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                    Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                    Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                    Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text)) -
                                    (
                                     Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                   + objWS_General.Compute_Net_Amount((ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information])).ToString();
                txtNetAmountinINR.Text = (Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) *
                                        Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();
            }
            grdInvoiceTCD.Rebind();
            objWS_General.Dispose();
        }

        protected void txtAmount_TextChanged(object sender, EventArgs e)
        {
            Update_Into_TCD_Detail_DataSet();
            if (txtGrossAmount.Text != "")
            {
                objWS_General = new WS_DentaSoft.WS_General();
                objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
            }
            grdInvoiceTCD.Rebind();
            objWS_General.Dispose();
        }

        #region Update_Into_TCD_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_TCD_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            try
            {
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    if (grdInvoiceTCD.Items[i].IsInEditMode == true)
                    {
                        if (Convert.ToInt32((ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_TCDID]) == Convert.ToInt32((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text))
                        {
                            (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Percentage] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).Text;
                            (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Amount] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).Text;
                            (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID].Controls[0] as RadNumericTextBox).Text;
                            (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierID] = Convert.ToInt32((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text);
                            (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierCode] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).Text;
                            (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Supplier] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).Text;
                            (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_GeneralLedgerAccountID] = Convert.ToInt32((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text);
                            (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_GeneralLedgerAccountCode] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).Text;
                            (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_GeneralLedgerAccount] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).Text;
                            (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Remark] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Remark].Controls[0] as TextBox).Text;
                        }
                    }
                }
                (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].AcceptChanges();
                (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).AcceptChanges();
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return returnVal;
        }

        #endregion

        private void Set_Invoice_TCD()
        {
            if (ViewState["Common_Invoice_TCD_DataSet"] != null)
            {
                if (hdfGroupTCDID.Value == "" || dtpInvoiceDate.SelectedDate == null)
                {
                    (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                    (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].AcceptChanges();
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, false);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                }
                //Update_Into_TCD_Detail_DataSet();
                if (txtGrossAmount.Text != "")
                {
                    objWS_General = new WS_DentaSoft.WS_General();
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    string[] varAdjustmentamountEffectiveDate = Convert.ToString(BL_Common.Common.Const_Adjustmentamount_EffectiveDate).Split('-').ToArray();
                    DateTime newAdjustmentamountEffectDate = new DateTime(Convert.ToInt32(varAdjustmentamountEffectiveDate[0]), Convert.ToInt32(varAdjustmentamountEffectiveDate[1]), Convert.ToInt32(varAdjustmentamountEffectiveDate[2]));

                    //var varparameterDate = DateTime.ParseExact("10-04-2018", "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    var vartransactiondate = dtpInvoiceDate.SelectedDate;

                    if (vartransactiondate <= newAdjustmentamountEffectDate.Date || cmbCurrency.SelectedItem.Value != Convert.ToString(BL_Common.Common.Const_CurrencyID_INR))
                    {
                        txtAdjustmentAmount.Text = "0";
                        txtAdjustmentAmount.ReadOnly = false;
                        txtNetAmount.Text = (
                                     (
                                     Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                      Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                     Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text) +
                                     Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                     Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                     Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                     Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                     Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                     Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text)) -
                                     (
                                      Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                      Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                     ).ToString();
                    }
                    else
                    {


                        txtAdjustmentAmount.ReadOnly = true;
                        txtNetAmount.Text = (
                                     (
                                     Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                     Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                     Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                     Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                     Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                     Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                     Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                     Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text)) -
                                     (
                                      Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                      Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                     ).ToString();

                        txtAdjustmentAmount.Text = Convert.ToString(
                                            (Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0)
                                            - Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 2)
                                            ));
                        txtNetAmount.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0));

                    }

                    txtNetAmountinINR.Text = (Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) *
                                        Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, false);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    txtTCDAmount.Text = "";
                    txtDiscount.Text = "";
                    txtNetAmount.Text = "";
                    txtAdjustmentAmount.Text = "";
                    string[] varAdjustmentamountEffectiveDate = Convert.ToString(BL_Common.Common.Const_Adjustmentamount_EffectiveDate).Split('-').ToArray();
                    DateTime newAdjustmentamountEffectDate = new DateTime(Convert.ToInt32(varAdjustmentamountEffectiveDate[0]), Convert.ToInt32(varAdjustmentamountEffectiveDate[1]), Convert.ToInt32(varAdjustmentamountEffectiveDate[2]));

                    //var varparameterDate = DateTime.ParseExact("10-04-2018", "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    var vartransactiondate = dtpInvoiceDate.SelectedDate;

                    if (vartransactiondate <= newAdjustmentamountEffectDate.Date || cmbCurrency.SelectedItem.Value != Convert.ToString(BL_Common.Common.Const_CurrencyID_INR))
                    {
                        txtAdjustmentAmount.Text = "0";
                        txtAdjustmentAmount.ReadOnly = false;
                        txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                    Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text) +
                                    Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                    Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                    Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                    Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                    Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                    Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text)) -
                                    (
                                     Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                    ).ToString();


                    }
                    else
                    {
                        txtAdjustmentAmount.ReadOnly = true;
                        txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                    Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                    Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                    Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                    Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                    Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                    Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text)) -
                                    (
                                     Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                    ).ToString();
                        txtAdjustmentAmount.Text = Convert.ToString(
                                            (Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0)
                                            - Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 2)
                                            ));
                        txtNetAmount.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0));
                    }
                    txtNetAmountinINR.Text = (Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) *
                                        Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();
                }
                grdInvoiceTCD.Rebind();
            }
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }
        protected void cmbInvoice_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbInvoice1.SelectedValue = cmbInvoice.SelectedValue;
        }

        protected void cmbInvoice1_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbInvoice.SelectedValue = cmbInvoice1.SelectedValue;
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {

            ArrayList varControlArrayList = new ArrayList();
            try
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                {
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                        {
                            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice);
                            hdfSoftwareSubComponentID.Value = "";
                            return;
                        }
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                        {

                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    txtInvoiceNo.Text = ViewState["InvoiceNo"].ToString();
                                    ViewState["Search_From_TextChange"] = true;
                                    btnSearch_Click(sender, e);
                                    ExporttoDisk(Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["CustomerInvoiceID"]), Convert.ToDateTime(dtpInvoiceDate.SelectedDate), (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["CityName"].ToString(), Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"]),
                                        (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString(),
                                        (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[pvarDataSet_RowCounter]["LegacyCode"].ToString());
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["InvoiceNo"];
                                }
                                else
                                {
                                    Clear_Page_Control(true);
                                    Set_Operation_Button();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["InvoiceNo"];
                                }
                                ViewState["InvoiceNo"] = "";
                                ViewState["ConfirmationPostBack_Save"] = false;
                                hdfSoftwareSubComponentID.Value = "";
                            }
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    Set_Grid_Value_From_DataSet(0, 0, false, false);
                                    txtOrganizationUnitCode_TextChanged(sender, e);
                                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceInformation.ID.ToString(), false);
                                }
                                else
                                {
                                    txtOrganizationUnitCode.Text = ViewState["OrganizationUnit"].ToString();
                                }
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID.ToString(), false);
                                ViewState["ConfirmationPostBack_OU"] = false;
                            }
                            else if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Customer"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    Set_Grid_Value_From_DataSet(0, 0, false, false);
                                    txtCustomerCode_TextChanged(sender, e);
                                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceInformation.ID.ToString(), false);
                                }
                                else
                                {
                                    txtCustomerCode.Text = ViewState["Customer"].ToString();
                                }
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID.ToString(), false);

                                ViewState["ConfirmationPostBack_Customer"] = false;
                            }
                            else if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefCustomer"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    Set_Grid_Value_From_DataSet(0, 0, false, false);
                                    txtReferenceCustomerCode_TextChanged(sender, e);
                                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceInformation.ID.ToString(), false);
                                }
                                else
                                {
                                    txtReferenceCustomerCode.Text = ViewState["RefCustomer"].ToString();
                                }
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtReferenceCustomerCode.ID.ToString(), false);

                                ViewState["ConfirmationPostBack_RefCustomer"] = false;
                            }
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                        {
                            if (varSearchComponent_Grid.Length == 1)
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                            }

                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            bool varIsApplicableform = false;
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);
                                                varControlArrayList.Add(hdfLoginOULegacyCode);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    ViewState["OrganizationUnit"] = txtOrganizationUnitCode.Text;
                                                    varIsApplicableform = objWS_ProductionPlanning.fn_check_FormApplicable(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value));
                                                    if (varIsApplicableform)
                                                    {
                                                        ajxmngr.Alert("Please ask Admin to set System Configuration Details");
                                                        hdfOrganizationUnitID.Value = "";
                                                        txtOrganizationUnit.Text = "";
                                                        txtOrganizationUnitCode.Text = "";
                                                        return;
                                                    }
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                        {
                                                            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                            Set_Numbering_System_ViewState();
                                                            if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            txtNumberingTypeDescription.Text = "";
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                        {
                                            if (varSearchComponent[2].ToString() == txtBranchCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfBranchID);
                                                varControlArrayList.Add(txtBranchCode);
                                                varControlArrayList.Add(txtBranchDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfBranchID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtBillingBranchCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfBillingBranchID);
                                                varControlArrayList.Add(txtBillingBranchCode);
                                                varControlArrayList.Add(txtBillingBranch);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfBillingBranchID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingBranchCode);
                                                }
                                            }
                                        }
                                        break;
                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfInvoiceno);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtInvoiceNo);
                                                varControlArrayList.Add(dtpInvoiceDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                if (txtInvoiceNo.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtImpressionNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfImpressionNo);
                                                varControlArrayList.Add(hdfImpressinReferenceID);
                                                varControlArrayList.Add(txtImpressionNo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                                if (hdfImpressionNo.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                                }

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdInvoiceTCD.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdInvoiceTCD_SupplierCode)
                                                    {
                                                        varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        if ((grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox));

                                                        }
                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    Session["grdInvoiceTCD_Row"] = null;
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD_QuickSearch:
                                        {
                                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceTCD.ID, false);
                                            if (varSearchComponent_Grid[2] == grdInvoiceTCD.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdInvoiceTCD_TCDCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDType].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_HasEffectOnNetRate].Controls[0] as CheckBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_ModuleSoftwareSubComponentID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_ModuleID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_ModuleReferenceID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDTypeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDLevelID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SerialNo].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Remark].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDAppliedOnID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDAccountRuleID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Value].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_RoundTypeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierIsMandatory].Controls[0] as CheckBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SlabBased].Controls[0] as CheckBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_CalculateGST].Controls[0] as CheckBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                                                        ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                                        ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = false;
                                                    }
                                                    if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                                                        ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                                        ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = false;
                                                    }

                                                    if (((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Checked == true)
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                                                        ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                                                    }

                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["grdInvoiceTCD_Row"] = null;
                                            }
                                            hdfSearchComponent.Value = "";
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount:
                                        {
                                            if (varSearchComponent_Grid[2] == grdInvoiceTCD.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdInvoiceTCD_GeneralLedgerAccountCode)
                                                {
                                                    varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if ((grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                    }
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdInvoiceTCD_Row"] = null;
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomer);
                                                varControlArrayList.Add(hdfBillingBranchID);
                                                varControlArrayList.Add(txtBillingBranchCode);
                                                varControlArrayList.Add(txtBillingBranch);
                                                varControlArrayList.Add(hdfPayTermID);
                                                varControlArrayList.Add(txtPayTermCode);
                                                varControlArrayList.Add(txtPayTerm);
                                                varControlArrayList.Add(hdfduedays);
                                                varControlArrayList.Add(cmbCurrency);
                                                varControlArrayList.Add(hdfGroupTCDID);
                                                varControlArrayList.Add(txtGroupTCDCode);
                                                varControlArrayList.Add(txtGroupTCD);
                                                varControlArrayList.Add(hdfEmergencyGroupTCDID);
                                                varControlArrayList.Add(txtEmergencyGroupTCDCode);
                                                varControlArrayList.Add(txtEmergencyGroupTCD);
                                                varControlArrayList.Add(txtCustomerCreditLimit);
                                                varControlArrayList.Add(txtInvoiceCreditLimit);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(hdfSaleTypeID);
                                                varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                                varControlArrayList.Add(hdfSaleTypeGroupID);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_40, varSearchComponent.Length);
                                                if (hdfCustomerID.Value == "")
                                                {
                                                    hdfDeliveryZoneID.Value = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                }
                                                else
                                                {
                                                    ViewState["Customer"] = txtCustomerCode.Text;
                                                    if (txtBillingBranchCode.Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingBranchCode);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                                                    }
                                                    hdfDeliveryZoneID.Value = new BL_Common.Form_Common_Method().Get_Customer_City(Convert.ToInt32(hdfCustomerID.Value)).ToString();
                                                }
                                                if (objLogin_Information.NatureOfBusinessID == (int)BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Client_Service || objLogin_Information.NatureOfBusinessID == (int)BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Both)
                                                {
                                                    hdfReferenceCustomerID.Value = hdfCustomerID.Value;
                                                    txtReferenceCustomerCode.Text = txtCustomerCode.Text;
                                                    txtReferenceCustomer.Text = txtCustomer.Text;
                                                }
                                                if (hdfduedays.Value != "" && dtpInvoiceDate.SelectedDate != null)
                                                {
                                                    dtpConsideredJobDueDate.SelectedDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInvoiceDate.SelectedDate)).AddDays(Convert.ToDouble(hdfduedays.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfduedays.Value));
                                                }
                                                if (Convert.ToByte(cmbCurrency.SelectedValue) != 0)
                                                {
                                                    cmbCurrency.Enabled = false;
                                                    if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                                                    {
                                                        txtExchangeRate.Text = "1";
                                                        txtExchangeRate.ReadOnly = true;
                                                    }
                                                    else
                                                    {
                                                        txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                                                        txtExchangeRate.ReadOnly = false;
                                                    }
                                                }
                                                else
                                                {
                                                    cmbCurrency.Enabled = true;
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtReferenceCustomerCode.ID.ToString())
                                            {

                                                varControlArrayList.Add(hdfReferenceCustomerID);
                                                varControlArrayList.Add(txtReferenceCustomerCode);
                                                varControlArrayList.Add(txtReferenceCustomer);
                                                varControlArrayList.Add(hdfBranchID);
                                                varControlArrayList.Add(txtBranchCode);
                                                varControlArrayList.Add(txtBranchDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);

                                                if (hdfReferenceCustomerID.Value != "")
                                                {
                                                    ViewState["RefCustomer"] = txtReferenceCustomerCode.Text;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                                                }

                                            }
                                        }
                                        break;
                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    //    {
                                    //        if (varSearchComponent[2].ToString() == txtImpressionNo.ID.ToString())
                                    //        {
                                    //            varControlArrayList.Add(hdfImpressionNo);
                                    //            varControlArrayList.Add(hdfImpressinReferenceID);
                                    //            varControlArrayList.Add(txtImpressionNo);
                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                    //            if (hdfImpressionNo.Value != "")
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                    //            }
                                    //            else
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                    //            }

                                    //        }
                                    //    }
                                    //    break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPayTermCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPayTermID);
                                                varControlArrayList.Add(txtPayTermCode);
                                                varControlArrayList.Add(txtPayTerm);
                                                varControlArrayList.Add(hdfduedays);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                                if (hdfPayTermID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                                }
                                                if (hdfduedays.Value != "" && dtpInvoiceDate.SelectedDate != null)
                                                {
                                                    dtpConsideredJobDueDate.SelectedDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInvoiceDate.SelectedDate)).AddDays(Convert.ToDouble(hdfduedays.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfduedays.Value));
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCourierCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCourierID);
                                                varControlArrayList.Add(txtCourierCode);
                                                varControlArrayList.Add(txtCourier);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                                if (hdfCourierID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCourierCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAirwayBillNo);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                        {
                                            if (varSearchComponent[2].ToString() == txtGroupTCDCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfGroupTCDID);
                                                varControlArrayList.Add(txtGroupTCDCode);
                                                varControlArrayList.Add(txtGroupTCD);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfGroupTCDID.Value != "")
                                                {
                                                    Set_Invoice_TCD();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                                                }
                                                else
                                                {
                                                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, false);
                                                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                                                    txtTCDAmount.Text = "";
                                                    txtDiscount.Text = "";
                                                    txtNetAmount.Text = (
                                                    (
                                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                                    Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text) +
                                                    Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                                    Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                                    Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                                    Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                                    Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                                    Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text)) -
                                                    (
                                                     Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                                    ).ToString();

                                                    txtNetAmountinINR.Text = (Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) *
                                            Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();

                                                    grdInvoiceTCD.Rebind();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                                }

                                            }

                                            else if (varSearchComponent[2].ToString() == txtEmergencyGroupTCDCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmergencyGroupTCDID);
                                                varControlArrayList.Add(txtEmergencyGroupTCDCode);
                                                varControlArrayList.Add(txtEmergencyGroupTCD);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfEmergencyGroupTCDID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmergencyGroupTCDCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);

                                                }
                                            }
                                        }
                                        break;
                                }
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                            hdfSearchComponent.Value = "";
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
            }

        }

        //public void SetOULogo(int varLoginOrganizationUnitID, string varOUName)
        //{
        //    byte[] byteArrayIn;
        //    FolderPath = "/OULogo/";
        //    try
        //    {
        //        byteArrayIn = BL_Common.Common_Report.Get_OULogo(varLoginOrganizationUnitID);
        //        if (byteArrayIn != null)
        //        {
        //            using (MemoryStream mStream = new MemoryStream(byteArrayIn))
        //            {
        //                if (!System.IO.Directory.Exists(FolderPath))
        //                {
        //                    System.IO.Directory.CreateDirectory(FolderPath);
        //                }

        //                System.Drawing.Image img = System.Drawing.Image.FromStream(mStream);
        //                img.Save(Context.Server.MapPath(Context.Request.ApplicationPath + FolderPath) + varOUName + ".jpg", System.Drawing.Imaging.ImageFormat.Jpeg);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        if (System.IO.File.Exists(Context.Server.MapPath(Context.Request.ApplicationPath + FolderPath) + varOUName + ".jpg"))
        //        {
        //            System.IO.File.Delete(Context.Server.MapPath(Context.Request.ApplicationPath + FolderPath) + varOUName + ".jpg");
        //        }
        //        ajxmngr.Alert(ex.Message);
        //    }
        //}

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string[] varGSTEffectiveDate = Convert.ToString(ViewState["GSTEffectiveDate_CustomerInvoice"]).Split('-').ToArray();            
            DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));


            string[] varBizdentTaxInvoiceffectiveDate = Convert.ToString(ViewState["BizdentNew_EffectiveDate_CustomerInvoice"]).Split('-').ToArray();
            DateTime newBizdentRPTDate = new DateTime(Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[0]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[1]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[2]));
            DateTime newIllusionRPTDate = new DateTime(Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[0]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[1]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[2]));


            var TransactionDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate);
            var CompanyName = Convert.ToString(ConfigurationManager.AppSettings["Company"]);
            //var myReportDocument2 = "";
            //if (newGSTEffectDate > TransactionDate)
            //{
            //    //if (objLogin_Information.LoginCompanyCode == "Bizdent" && newBizdentRPTDate >= TransactionDate)
            //    if (objLogin_Information.LoginCompanyCode == "Bizdent" && newBizdentRPTDate <= TransactionDate)
            //    {
            //        //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_Bizdent.rpt"));
            //        myReportDocument2 = "New RPT";
            //    }
            //    else
            //    {
            //        //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice.rpt"));
            //        myReportDocument2 = "Old RPT";
            //    }

            //}
            //else
            //{
            //    if (objLogin_Information.LoginCompanyCode == "Bizdent" && newBizdentRPTDate <= TransactionDate)
            //    {
            //        //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_Bizdent.rpt"));
            //        myReportDocument2 = "New RPT";
            //    }
            //    else
            //    {
            //        //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice.rpt"));
            //        myReportDocument2 = "GST RPT";
            //    }
            //    //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New.rpt"));
            //    //myReportDocument2 = "GST RPT"; 
            //}

            ReportDocument myReportDocument = new ReportDocument();

            if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
            {
                if (objLogin_Information.LoginCompanyCode == "Solitaire Smile")
                {
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceStatement_SS.rpt"));
                }
                else
                {
                    switch (Convert.ToByte(cmbInvoice.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithAlternativeJobNo:
                            {

                                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithAltNo.rpt"));
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.Standard:
                            {
                                //FolderPath = "/OULogo/";

                                //myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + FolderPath) + (txtOrganizationUnit.Text.Trim()) + ".jpg") + "\"";

                                //if (newGSTEffectDate > TransactionDate)
                                //{
                                //    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice.rpt"));
                                //}
                                //else
                                //{
                                //    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New.rpt"));
                                //}

                                if (newGSTEffectDate > TransactionDate)
                                {
                                    if (objLogin_Information.LoginCompanyCode == "Bizdent" && newBizdentRPTDate <= TransactionDate)
                                    {
                                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_Bizdent.rpt"));
                                    }
                                    else
                                    {
                                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice.rpt"));
                                    }

                                }
                                else
                                {
                                    if (objLogin_Information.LoginCompanyCode == "Bizdent" && newBizdentRPTDate <= TransactionDate)
                                    {
                                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_Bizdent.rpt"));
                                    }
                                    else if (objLogin_Information.LoginCompanyCode == "IDL" && newIllusionRPTDate <= TransactionDate)
                                    {
                                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_latest.rpt"));
                                    }
                                    else
                                    {
                                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New.rpt"));
                                    }
                                    //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New.rpt"));
                                }

                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithOrderNo:
                            {
                                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithOrderNo.rpt"));
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithoutPatientName:
                            {
                                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithOutPatientName.rpt"));
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithPatientName:
                            {
                                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithPatientName.rpt"));
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithSubDoctorandModelNo:
                            {
                                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithSubDr.rpt"));
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.ThirdPartyInvoice:
                            {
                                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_ThirdParty_Invoice.rpt"));
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.ExportInvoice:
                            {
                                if (newGSTEffectDate > TransactionDate)
                                {
                                    if (objLogin_Information.LoginCompanyCode == "Bizdent" && newBizdentRPTDate <= TransactionDate)
                                    {
                                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_Bizdent.rpt"));
                                    }
                                    else
                                    {
                                        //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice.rpt"));
                                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New_ExportInvoice.rpt"));
                                    }

                                }
                                else
                                {
                                    if (objLogin_Information.LoginCompanyCode == "Bizdent" && newBizdentRPTDate <= TransactionDate)
                                    {
                                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_Bizdent.rpt"));
                                    }
                                    else if (objLogin_Information.LoginCompanyCode == "IDL" && newIllusionRPTDate <= TransactionDate)
                                    {
                                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_latest.rpt"));
                                    }
                                    else
                                    {
                                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New_ExportInvoice.rpt"));
                                    }
                                    //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New.rpt"));
                                }

                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.CommercialGSTInvoice:
                            {
                                if (objLogin_Information.LoginCompanyCode == "Laxmi Dental" || objLogin_Information.LoginCompanyCode == "Laxmi-USA")
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_CommercialGST.rpt"));
                                }
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.CommercialInvoice:
                            {
                                if (objLogin_Information.LoginCompanyCode == "Laxmi Dental" || objLogin_Information.LoginCompanyCode == "Laxmi-USA")
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_Commercial.rpt"));
                                }
                            }
                            break;
                    }
                }
            }
            else
            {
                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceStatement.rpt"));
            }

            try
                {
                string vaOUName = "";
                string vaOUNameForLogo = "";
                //if (Convert.ToInt32(hdfCityID.Value == "" ? "0" : hdfCityID.Value) == 504 && Convert.ToInt32(hdfOrganizationUnitID.Value) == 19) //504 pune and sdl --19 then 7 i.e.illusion
                //{
                //    vaOUName = "Illusion Dental Laboratory Pvt. Ltd";
                //}
                //if (Convert.ToInt32(hdfDeliveryZoneID.Value == "" ? "0" : hdfDeliveryZoneID.Value) == 372 && Convert.ToInt32(hdfOrganizationUnitID.Value) == 7) //lmc 
                //{
                vaOUName = Convert.ToString(ViewState["InvoiceOrganizationunit"]);
                vaOUNameForLogo = Convert.ToString(ViewState["InvoiceOrganizationUnitCode"]);

                //vaOUName = "Lab Milling Centre";
                //}
                //else
                //{
                //    vaOUName = txtOrganizationUnit.Text.Trim();
                //}
                FolderPath = "/OULogo/";
                myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + FolderPath) + (vaOUNameForLogo) + ".jpg") + "\"";
                string varFolderPath = "/QRCode/";
                myReportDocument.DataDefinition.FormulaFields["QRCode"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + varFolderPath) + (vaOUName) + ".jpg") + "\"";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }

            if (cmbInvoice.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Auto_Invoice_Type.CommercialGSTInvoice) ||
                cmbInvoice.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Auto_Invoice_Type.CommercialInvoice))
            {
                if (objWS_ProductionPlanning.Show_RPT_PP_CustomerInvoice_Commercial(Session, this, myReportDocument,
                    objLogin_Information.OrganizationLanguageID,
                   objLogin_Information.LoginLanguageID,
                   Convert.ToInt32(hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
                    Convert.ToInt32(ViewState["CustomerInvoiceID"]),
                        Convert.ToInt32(ViewState["ReferenceID"]) ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    return;
                }
            }
            else
            {
                if (objWS_ProductionPlanning.Show_RPT_PP_CustomerInvoice(Session, this, myReportDocument,
                   (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice,
                   objLogin_Information.OrganizationLanguageID,
                   objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                   Convert.ToInt32(hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
                   Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["CustomerInvoiceID"]), Convert.ToInt32(hdfBillingBranchID.Value),
                   objLogin_Information.LoginCompanyID,
                   Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                  "", "", (null as DataSet), Convert.ToByte(cmbInvoice.SelectedValue),
                  Convert.ToDateTime(dtpInvoiceDate.SelectedDate), Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value), txtInvoiceNo.Text.Trim(), txtOrganizationUnit.Text.Trim(), "",
                  Convert.ToInt32(hdfDeliveryZoneID.Value == "" ? "0" : hdfDeliveryZoneID.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    return;
                }
            }
            
            objWS_ProductionPlanning.Dispose();
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void grdInvoiceInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            grdInvoiceInformation.Rebind();
            ViewState["InvoiceInformation_Edit_Row"] = true;
        }
        //>>

        protected void btnExport_Click(object sender, EventArgs e)
        {
            ViewState["ExcludeInvoice"] = true;
            btnSearch_Click(null, null);
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSearch.ID, false);
            try
            {


                if (ViewState["PP_TCustomerInvoice_DataSet"] != null)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    string FolderPath = string.Empty;
                    string Directory = string.Empty;
                    string[] varGSTEffectiveDate = Convert.ToString(ViewState["GSTEffectiveDate_CustomerInvoice"]).Split('-').ToArray();
                    DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));
                    var TransactionDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate);

                    string[] varBizdentTaxInvoiceffectiveDate = Convert.ToString(ViewState["BizdentNew_EffectiveDate_CustomerInvoice"]).Split('-').ToArray();
                    DateTime newBizdentRPTDate = new DateTime(Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[0]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[1]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[2]));
                    DateTime newIllusionRPTDate = new DateTime(Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[0]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[1]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[2]));

                    ReportDocument myReportDocument = new ReportDocument();
                    if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                    {
                        switch (Convert.ToByte(cmbInvoice.SelectedValue))
                        {

                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithAlternativeJobNo:
                                {

                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithAltNo.rpt"));
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.Standard:
                                {
                                    //if (newGSTEffectDate > TransactionDate)
                                    //{
                                    //    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice.rpt"));
                                    //}
                                    //else
                                    //{
                                    //    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New.rpt"));
                                    //}

                                    if (newGSTEffectDate > TransactionDate)
                                    {
                                        if (objLogin_Information.LoginCompanyCode == "Bizdent" && newBizdentRPTDate <= TransactionDate)
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_Bizdent.rpt"));
                                        }
                                        else
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice.rpt"));
                                        }

                                    }
                                    else
                                    {
                                        if (objLogin_Information.LoginCompanyCode == "Bizdent" && newBizdentRPTDate <= TransactionDate)
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_Bizdent.rpt"));
                                        }
                                        else if (objLogin_Information.LoginCompanyCode == "IDL" && newIllusionRPTDate <= TransactionDate)
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_latest.rpt"));
                                        }
                                        else
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New.rpt"));
                                        }
                                        //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New.rpt"));
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithOrderNo:
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithOrderNo.rpt"));
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithoutPatientName:
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithOutPatientName.rpt"));
                                }
                                break;

                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithPatientName:
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithPatientName.rpt"));
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithSubDoctorandModelNo:
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithSubDr.rpt"));
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.ThirdPartyInvoice:
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_ThirdParty_Invoice.rpt"));
                                }
                                break;
                        }
                    }
                    else
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceStatement.rpt"));
                    }
                    var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerInvoice);
                    string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

                    for (int i = 0; i < (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        DateTime varTransactionDate = Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["TransactionDate"]);
                        string varInvoiceNo = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["TransactionNumber"].ToString();

                        if (varInvoiceNo.Trim().Contains("/") == false)
                        {
                            try
                            {
                                ExporttoDisk_Bulk((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["TransactionNumber"].ToString(),
                                    (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["OrganizationUnit"].ToString(),
                                    Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["ReferenceID"].ToString()),
                                    Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["CustomerInvoiceID"].ToString()),
                                    Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["CustomerBranchID"]),
                                    Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["CustomerID"]),
                                    Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["TransactionDate"]),
                                    Convert.ToDecimal((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["NetAmountInINR"]),
                                    myReportDocument, Convert.ToInt32(cmbInvoice.SelectedValue)
                                    , serverPhysicalFilePath//Srinivas
                                    , Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["OrganizationUnitID"].ToString()),//Srinivas
                                    false, (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["CC_PhoneNo"].ToString(),
                                    (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["CC_Email_ID"].ToString(),
                                    (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["CityName"].ToString(),
                                   Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["DeliveryZoneID"].ToString()),
                                   (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["InvoiceOrganizationunit"].ToString(),
                                   (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["LegacyCode"].ToString(),
                                    (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["InvoiceOrganizationUnitCode"].ToString());


                            }
                            catch (Exception ex)
                            {

                                myReportDocument.Close();
                                myReportDocument.Dispose();
                                ajxmngr.Alert(ex.Message);
                                return;
                            }
                        }
                    }
                    myReportDocument.Close();
                    myReportDocument.Dispose();

                    ajxmngr.Alert("Export Success");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnExport_Top);
                }
            }

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnExport_Top);
            }

        }

        public bool URLExists(string url)
        {
            //bool result = true;

            //WebRequest webRequest = WebRequest.Create(url);
            //webRequest.Timeout = 1200; // miliseconds
            //webRequest.Method = "HEAD";

            //try
            //{
            //    webRequest.GetResponse();
            //}
            //catch
            //{
            //    result = false;
            //}

            //return result;


            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(url);
            request.Method = "HEAD";

            bool exists;
            try
            {
                request.GetResponse();
                exists = true;
            }
            catch
            {
                exists = false;
            }
            if (!exists)
            {

            }
            return exists;
        }

        //private bool downloadFile(string url)
        //{
        //    bool downloadresult = false;
        //    try
        //    {
        //        string file = System.IO.Path.GetFileName(url);

        //        var webClient = new WebClient();
        //        byte[] imageBytes = webClient.DownloadData(url);

        //        string downloadImagepath = @"C:\MyImages";
        //        string finalFileName = string.Empty;
        //        string directoryTomake;
        //        finalFileName = System.IO.Path.Combine(downloadImagepath, file);
        //        directoryTomake = downloadImagepath;

        //        if (!(Directory.Exists(directoryTomake)))
        //            Directory.CreateDirectory(directoryTomake);

        //        if (file != null)
        //        {
        //            try
        //            {
        //                using (var fileStream = System.IO.File.Create(finalFileName))
        //                {
        //                    using (BinaryWriter bw = new BinaryWriter(fileStream))
        //                    {
        //                        bw.Write(imageBytes); bw.Close();
        //                        downloadresult = true;
        //                    }
        //                }
        //            }
        //            catch (Exception)
        //            {

        //                downloadresult = false;
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        downloadresult = false;
        //    }
        //    return downloadresult;
        //}

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            if (ViewState["PP_TCustomerInvoice_DataSet"] != null)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                string FolderName = string.Empty;
                string zipName = string.Empty;

                using (ZipFile zip = new ZipFile())
                {
                    zip.AlternateEncodingUsage = ZipOption.AsNecessary;

                    //Neha
                    if (cmbInvoice.SelectedValue == "5")
                    {
                        FolderName = "/WithoutPatient";
                    }
                    else
                    {
                        FolderName = "/Standard";
                    }
                    var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerInvoice);
                    string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

                    int DocumentslocationID = Convert.ToInt32(serverFolderPath.Tables[0].Rows[0]["Documents_location"].ToString());
                    string varFolderPath = serverFolderPath.Tables[0].Rows[0]["FolderPath"].ToString();
                    string AzurePath = serverFolderPath.Tables[0].Rows[0]["AzurePath"].ToString();
                    string ContainerName = serverFolderPath.Tables[0].Rows[0]["ContainerName"].ToString();
                    string StorageConnectionString = serverFolderPath.Tables[0].Rows[0]["StorageConnectionString"].ToString();

                    for (int i = 0; i < (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        string filename = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[0].Rows[i]["Transactionnumber"].ToString() + ".PDF";
                        string City = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["CityName"].ToString();
                        string OULegacyCode = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["LegacyCode"].ToString();

                        string filepath = "";
                        if (objLogin_Information.LoginOrganizationUnitID == 7 && objLogin_Information.LoginCompanyCode == "IDL")//City Wise- only for Mira Road OU in illusion company
                        {

                            filepath = (serverPhysicalFilePath + OULegacyCode + "/" + (Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[0].Rows[i]["TransactionDate"])).ToString("yyyy") + "/" + (Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[0].Rows[i]["TransactionDate"])).ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + FolderName + "/") + "/" + City + "/" + filename;
                        }
                        else
                        {
                            filepath = (serverPhysicalFilePath + OULegacyCode + "/" + (Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[0].Rows[i]["TransactionDate"])).ToString("yyyy") + "/" + (Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[0].Rows[i]["TransactionDate"])).ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + FolderName + "/") + filename;
                        }
                        string Azure = System.IO.Path.Combine(AzurePath, ContainerName, varFolderPath, OULegacyCode, (Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[0].Rows[i]["TransactionDate"])).ToString("yyyy"), (Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[0].Rows[i]["TransactionDate"])).ToString("MMMM"), Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard");
                        string AzurePathNEw = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[0].Rows[i]["FilePath"].ToString();

                        if (!AzurePathNEw.Contains(AzurePath))
                        {
                            if (File.Exists(AzurePathNEw))
                            {
                                zip.AddFile(AzurePathNEw, "Files").FileName = filename;
                            }
                        }

                        else if (new BL_Common.AzureStorage().downloadFile_New(AzurePathNEw))
                        {
                            string file = System.IO.Path.GetFileName(AzurePathNEw);
                            string downloadImagepath = @"C:\MyImages";
                            string finalFileName = string.Empty;
                            finalFileName = System.IO.Path.Combine(downloadImagepath, file);
                            zip.AddFile(finalFileName, "Files").FileName = filename;

                            Response.ContentType = "application/zip";
                            Response.AddHeader("content-disposition", "attachment; filename=" + string.Concat(System.IO.Path.GetFileNameWithoutExtension(finalFileName) + ".zip"));
                            zip.Save(Response.OutputStream);


                            DirectoryInfo dinfo = new DirectoryInfo(downloadImagepath);
                            FileInfo[] args = dinfo.GetFiles();

                            for (int j = 0; j < args.Length; j++)
                            {
                                args[j].Delete();
                            }
                            Response.End();
                        }
                    }
                    if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                    {
                        string FinalFile = (serverPhysicalFilePath + (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[0]["LegacyCode"].ToString() + "/" + (Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[0].Rows[0]["TransactionDate"])).ToString("yyyy") + "/" + (Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[0].Rows[0]["TransactionDate"])).ToString("MMMM") + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + FolderName + "/Final.PDF");
                        if (File.Exists(FinalFile))
                        {
                            zip.AddFile(FinalFile, "Files").FileName = "Final.PDF";
                        }
                        Response.Clear();
                        Response.BufferOutput = false;
                        if (cmbInvoice.SelectedValue == "5")
                        {
                            zipName = "Statements_WithoutPatient.zip";
                        }
                        else
                        {
                            zipName = "Statements_Standard.zip";
                        }
                        Response.ContentType = "application/zip";
                        Response.AddHeader("content-disposition", "attachment; filename=" + zipName);
                        zip.Save(Response.OutputStream);
                        Response.End();
                    }
                }
            }

        }

        private string ExporttoDisk(int varReferenceID, int varCustomerInvoiceID, DateTime dtpTransactionDate, string varCity, int varOrganizationUnitID, string varInvoiceNo, string OULegacyCode)
        {
            string varServerFolderPath = string.Empty;

            try
            {
                if ((ViewState["InvoiceNo"]).ToString().Contains("/") == false)
                {
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    string FolderPath = string.Empty;
                    string Directory = string.Empty;
                    int varError_Number = 0;
                    string[] varGSTEffectiveDate = Convert.ToString(ViewState["GSTEffectiveDate_CustomerInvoice"]).Split('-').ToArray();
                    DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));
                    var TransactionDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate);

                    string[] varBizdentTaxInvoiceffectiveDate = Convert.ToString(ViewState["BizdentNew_EffectiveDate_CustomerInvoice"]).Split('-').ToArray();
                    DateTime newBizdentRPTDate = new DateTime(Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[0]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[1]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[2]));
                    DateTime newIllusionRPTDate = new DateTime(Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[0]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[1]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[2]));

                    string varItemRequestTransactionNumber = txtInvoiceNo.Text.Trim();
                    ReportDocument myReportDocument = new ReportDocument();
                    if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                    {
                        switch (Convert.ToByte(cmbInvoice.SelectedValue))
                        {

                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithAlternativeJobNo:
                                {

                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithAltNo.rpt"));
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.Standard:
                                {
                                    //if (newGSTEffectDate > TransactionDate)
                                    //{
                                    //    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice.rpt"));
                                    //}
                                    //else
                                    //{
                                    //    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New.rpt"));
                                    //}
                                    if (newGSTEffectDate > TransactionDate)
                                    {
                                        if (objLogin_Information.LoginCompanyCode == "Bizdent" && newBizdentRPTDate <= TransactionDate)
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_Bizdent.rpt"));
                                        }
                                        else
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice.rpt"));
                                        }

                                    }
                                    else
                                    {
                                        if (objLogin_Information.LoginCompanyCode == "Bizdent" && newBizdentRPTDate <= TransactionDate)
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_Bizdent.rpt"));
                                        }
                                        else if (objLogin_Information.LoginCompanyCode == "IDL" && newIllusionRPTDate <= TransactionDate)
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_latest.rpt"));
                                        }
                                        else
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New.rpt"));
                                        }
                                        //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New.rpt"));
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithOrderNo:
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithOrderNo.rpt"));
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithoutPatientName:
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithOutPatientName.rpt"));
                                }
                                break;

                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithPatientName:
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithPatientName.rpt"));
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithSubDoctorandModelNo:
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithSubDr.rpt"));
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.ThirdPartyInvoice:
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_ThirdParty_Invoice.rpt"));
                                }
                                break;
                        }
                    }
                    else
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceStatement.rpt"));
                    }

                    myReportDocument = objWS_ProductionPlanning.Export_RPT_PP_CustomerInvoice(Session, this, myReportDocument,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice,
                    objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                    Convert.ToInt32(hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
                    varReferenceID,
                    varCustomerInvoiceID,
                    Convert.ToInt32(hdfBillingBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBillingBranchID.Value),
                    objLogin_Information.LoginCompanyID,
                    Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                    "", "", (null as DataSet), Convert.ToByte(cmbInvoice.SelectedValue),
                    Convert.ToDateTime(dtpInvoiceDate.SelectedDate),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),
                    Convert.ToString(txtInvoiceNo.Text), txtOrganizationUnit.Text.Trim(),
                    Convert.ToInt32(hdfDeliveryZoneID.Value == "" ? "0" : hdfDeliveryZoneID.Value));

                    try
                    {
                        string vaOUName = "";
                        string vaOUNameForLogo = "";
                        vaOUName = Convert.ToString(ViewState["InvoiceOrganizationunit"]);
                        vaOUNameForLogo = Convert.ToString(ViewState["InvoiceOrganizationUnitCode"]);
                        FolderPath = "/OULogo/";
                        myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + FolderPath) + (vaOUNameForLogo).ToUpper() + ".JPG") + "\"";
                        string varFolderPath = "/QRCode/";
                        myReportDocument.DataDefinition.FormulaFields["QRCode"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + varFolderPath) + (vaOUName).ToUpper() + ".JPG") + "\"";

                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }

                    myReportDocument.Refresh();
                    //Neha
                    //if (cmbInvoice.SelectedValue == "5")
                    //{
                    //    if (OULegacyCode != "")
                    //    {
                    //        FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + "WithoutPatient" + "/" + txtInvoiceNo.Text.Trim().ToString() + ".PDF";
                    //        Directory = "~/Reports/Statements/" + OULegacyCode + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + "WithoutPatient";
                    //    }
                    //    else
                    //    {
                    //        FolderPath = "~/Reports/Statements/" + hdfLoginOULegacyCode.Value + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + "WithoutPatient" + "/" + txtInvoiceNo.Text.Trim().ToString() + ".PDF";
                    //        Directory = "~/Reports/Statements/" + hdfLoginOULegacyCode.Value + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + "WithoutPatient";
                    //    }
                    //}
                    //else
                    //{
                    //    if (OULegacyCode != "")
                    //    {
                    //        FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + "Standard" + "/" + txtInvoiceNo.Text.Trim().ToString() + ".PDF";
                    //        Directory = "~/Reports/Statements/" + OULegacyCode + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + "Standard";
                    //    }
                    //    else
                    //    {
                    //        FolderPath = "~/Reports/Statements/" + hdfLoginOULegacyCode.Value + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + "Standard" + "/" + txtInvoiceNo.Text.Trim().ToString() + ".PDF";
                    //        Directory = "~/Reports/Statements/" + hdfLoginOULegacyCode.Value + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + "Standard";
                    //    }
                    //}
                    string AzurePath = "";

                    if (Convert.ToInt32(cmbInvoice.SelectedValue) == 5)
                    {
                        FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "WithoutPatient" + "/" + varInvoiceNo.ToString().ToUpper() + ".PDF";
                        Directory = "~/Reports/Statements/" + OULegacyCode + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "WithoutPatient";
                        AzurePath = OULegacyCode + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "WithoutPatient";
                    }
                    else if (varOrganizationUnitID == 7 && objLogin_Information.LoginCompanyCode == "IDL")//City Wise- only for Mira Road OU in illusion company
                    {
                        FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varCity + "/" + varInvoiceNo.ToString().ToUpper() + ".PDF";
                        Directory = "~/Reports/Statements/" + OULegacyCode + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varCity;
                        AzurePath = OULegacyCode + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varCity;
                    }
                    else
                    {
                        FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varInvoiceNo.ToString().ToUpper() + ".PDF";
                        Directory = "~/Reports/Statements/" + OULegacyCode + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard";
                        AzurePath = OULegacyCode + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard";
                    }
                    var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerInvoice);
                    string ServerfolderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();


                    string varPassword = Guid.NewGuid().ToString();// System.Web.Security.Membership.GeneratePassword(6, 3);                  
                    varPassword = varPassword + "_" + Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]);

                    string varServerDirectory = string.Empty;
                    varServerFolderPath = FolderPath.Replace("~/Reports/Statements/", ServerfolderPath);
                    varServerDirectory = Directory.Replace("~/Reports/Statements/", ServerfolderPath);

                    varError_Number = objWS_ProductionPlanning.PP_TCustomerInvoice_Bill_Insert(varItemRequestTransactionNumber, varServerFolderPath, varPassword, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, (int)BL_Common.Common.Enum_FolderID.CustomerInvoice);


                    if (File.Exists(varServerFolderPath))
                        File.Delete(varServerFolderPath);

                    if (!System.IO.Directory.Exists(varServerDirectory))
                    {
                        System.IO.Directory.CreateDirectory(varServerDirectory);
                    }
                    myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, varServerFolderPath);

                    // Azure Start 
                    new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.CustomerInvoice, varServerFolderPath, AzurePath, varServerDirectory);
                    //Azure End

                    // myReportDocument.Close();
                    myReportDocument.Dispose();
                    objWS_ProductionPlanning.Dispose();
                }
            }

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            return varServerFolderPath;
        }

        //protected void btnExportPL_Click(object sender, EventArgs e)
        //{
        //    btnSearch_Click(null, null);
        //    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSearch.ID, false);

        //    if (ViewState["PP_TCustomerInvoice_DataSet"] != null)

        //    {
        //        for (int i = 0; i < (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
        //        {
        //            DateTime varTransactionDate = Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["TransactionDate"]);
        //            string varInvoiceNo = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["TransactionNumber"].ToString();

        //            if (varInvoiceNo.Trim().Contains("/") == false)
        //            {
        //                try
        //                {
        //                    Export_PL(Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["CustomerID"]),
        //                        (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["TransactionNumber"].ToString(),

        //                        (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["CityName"].ToString());


        //                }
        //                catch (Exception ex)
        //                {


        //                    ajxmngr.Alert(ex.Message);
        //                    return;
        //                }
        //            }
        //        }
        //    }
        //}


        //private void Export_PL(int varCustomerID,string varInvoiceNo,string city)
        //{
        //    DataSet serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerInvoice);
        //    string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
        //    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //    if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
        //    {
        //        ReportDocument myReportDocument_PL = new ReportDocument();
        //        myReportDocument_PL = new ReportDocument();
        //        myReportDocument_PL.Load(Server.MapPath(@"~/Reports1/rpt_Customer_PriceList.rpt"));

        //        DataSet setupForOU = new DataSet();
        //        setupForOU = new BL_Common.Form_Common_Method().Customer_PL(myReportDocument_PL, varCustomerID);
        //        string varPriceList = "PriceList", serverPhysicalFolderPath ="";
        //        if (setupForOU.Tables[0].Rows.Count > 0)
        //        {

        //            serverPhysicalFilePath =  serverPhysicalFilePath +"/" +varPriceList +"/"+city+"_" + varInvoiceNo + ".pdf";
        //            serverPhysicalFolderPath = serverPhysicalFilePath + "/" + varPriceList;

        //            if (File.Exists(serverPhysicalFilePath))
        //                File.Delete(serverPhysicalFilePath);

        //            if (!System.IO.Directory.Exists(serverPhysicalFolderPath))
        //            {
        //                System.IO.Directory.CreateDirectory(serverPhysicalFolderPath);
        //            }
        //            myReportDocument_PL.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, serverPhysicalFilePath);


        //        }
        //        myReportDocument_PL.Close();
        //        myReportDocument_PL.Dispose();
        //    }
        //}

        private void ExporttoDisk_Bulk(string varInvoiceNo, string varOU, int varReferenceID, int varCustomerInvoiceID, int varCustomerBranchID, int varCustomerID, DateTime varTransactionDate, Decimal varNetAmountINR, ReportDocument myReportDocument, int varInvoiceTypeID, string serverPhysicalFilePath, int varOrganizationUnitID, bool varIsManual, string varCC_PhoneNo, string varCC_Email_ID, string varCity, int varDeliveryZoneID, string varInvoiceOrganizationunit, string OULegacyCode,
            string varInvoiceOrganizationUnitCode)

        {
            try
            {

                int varError_Number = 0;

                if (varInvoiceNo.Trim().Contains("/") == false)
                {
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    string FolderPath = string.Empty;
                    string Directory = string.Empty;


                    if (objLogin_Information.NatureOfBusinessID != Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                    {
                        myReportDocument = new ReportDocument();
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceStatement.rpt"));

                    }

                    myReportDocument = objWS_ProductionPlanning.Export_RPT_PP_CustomerInvoice(Session, this, myReportDocument,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice,
                    objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                    Convert.ToInt32(hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
                    varReferenceID,
                    varCustomerInvoiceID,
                    varCustomerBranchID,
                    objLogin_Information.LoginCompanyID,
                    0,
                    "", "", (null as DataSet), Convert.ToByte(cmbInvoice.SelectedValue),
                    varTransactionDate,
                    varCustomerID,
                    Convert.ToString(varInvoiceNo), txtOrganizationUnitCode.Text,
                    Convert.ToInt32(varDeliveryZoneID)
                   );

                    try
                    {

                        string vaOUName = "";
                        string vaOUNameLogo = "";
                        //if (varCityID == 504 && Convert.ToInt32(hdfOrganizationUnitID.Value) == 19) //504 pune and sdl --19 then 7 i.e.illusion
                        //{
                        //    vaOUName = "Illusion Dental Laboratory Pvt. Ltd";
                        //}
                        //else 
                        vaOUName = varInvoiceOrganizationunit; //Convert.ToString(ViewState["InvoiceOrganizationunit"]);
                        vaOUNameLogo = varInvoiceOrganizationUnitCode;
                        //if (varDeliveryZoneID == 372 && Convert.ToInt32(varOrganizationUnitID) == 7) //lmc 
                        //{
                        //    vaOUName = Convert.ToString(ViewState["InvoiceOrganizationunit"]);
                        //    //vaOUName = "Lab Milling Centre";
                        //}
                        //else
                        //{
                        //    vaOUName = txtOrganizationUnit.Text.Trim();
                        //}

                        FolderPath = "/OULogo/";
                        myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + FolderPath) + (vaOUNameLogo).ToUpper() + ".JPG") + "\"";
                        string varFolderPath = "/QRCode/";
                        myReportDocument.DataDefinition.FormulaFields["QRCode"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + varFolderPath) + (vaOUName).ToUpper() + ".JPG") + "\"";

                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }

                    myReportDocument.Refresh();

                    string AzurePath = "";

                    if (varInvoiceTypeID == 5)
                    {
                        FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "WithoutPatient" + "/" + varInvoiceNo.ToString().ToUpper() + ".PDF";
                        Directory = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "WithoutPatient";
                        AzurePath = OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + "WithoutPatient";
                    }
                    else if (varOrganizationUnitID == 7 && objLogin_Information.LoginCompanyCode == "IDL")//City Wise- only for Mira Road OU in illusion company
                    {
                        FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varCity + "/" + varInvoiceNo.ToString().ToUpper() + ".PDF";
                        Directory = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varCity;
                        AzurePath = OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varCity;
                    }
                    else
                    {
                        FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varInvoiceNo.ToString().ToUpper() + ".PDF";
                        Directory = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard";
                        AzurePath = OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard";
                    }


                    string varServerFolderPath = string.Empty;
                    string varServerDirectory = string.Empty;
                    string varVirtualFolderPath = string.Empty;

                    varServerFolderPath = FolderPath.Replace("~/Reports/Statements/", serverPhysicalFilePath);
                    varServerDirectory = Directory.Replace("~/Reports/Statements/", serverPhysicalFilePath);

                    string varPassword = Guid.NewGuid().ToString();// System.Web.Security.Membership.GeneratePassword(6, 3);                    
                    varPassword = varPassword + "_" + Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]);

                    varError_Number = objWS_ProductionPlanning.PP_TCustomerInvoice_Bill_Insert(varInvoiceNo, varServerFolderPath, varPassword, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, (int)BL_Common.Common.Enum_FolderID.CustomerInvoice);

                    if (File.Exists(varServerFolderPath))
                        File.Delete(varServerFolderPath);

                    if (!System.IO.Directory.Exists(varServerDirectory))
                    {
                        System.IO.Directory.CreateDirectory(varServerDirectory);
                    }

                    myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, varServerFolderPath);

                    // Azure Start 
                    new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.CustomerInvoice, varServerFolderPath, AzurePath, varServerDirectory);
                    //Azure End

                    //21-11-2018 POD Merge in Invocie Vivek
                    if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                    {
                        ReportDocument myReportDocument_POD = new ReportDocument();
                        myReportDocument_POD = new ReportDocument();
                        myReportDocument_POD.Load(Server.MapPath(@"~/Reports1/POD.rpt"));

                        DataSet setupForOU = new DataSet();
                        setupForOU = new BL_Common.Form_Common_Method().POD(myReportDocument_POD, Convert.ToInt32(hdfOrganizationUnitID.Value), varTransactionDate, varInvoiceNo);

                        if (setupForOU.Tables[0].Rows.Count > 0)
                        {
                            varServerFolderPath = varServerFolderPath.Replace(varInvoiceNo, varInvoiceNo + "_POD");
                            myReportDocument_POD.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, varServerFolderPath);

                            // Azure Start 
                            new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.CustomerInvoice, varServerFolderPath, AzurePath, varServerDirectory);
                            //Azure End
                        }
                        myReportDocument_POD.Close();
                        myReportDocument_POD.Dispose();
                    }

                    //if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                    //{
                    //    ReportDocument myReportDocument_PL = new ReportDocument();
                    //    myReportDocument_PL = new ReportDocument();
                    //    myReportDocument_PL.Load(Server.MapPath(@"~/Reports1/rpt_Customer_PriceList.rpt"));

                    //    DataSet setupForOU = new DataSet();
                    //    setupForOU = new BL_Common.Form_Common_Method().Customer_PL(myReportDocument_PL, varCustomerID);

                    //    if (setupForOU.Tables[0].Rows.Count > 0)
                    //    {
                    //        varServerFolderPath = varServerFolderPath.Replace(varInvoiceNo + "_POD", varInvoiceNo + "_PL");
                    //        myReportDocument_PL.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, varServerFolderPath);

                    //        // Azure Start 
                    //        new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.CustomerInvoice, varServerFolderPath, AzurePath, varServerDirectory);
                    //        //Azure End
                    //    }
                    //    myReportDocument_PL.Close();
                    //    myReportDocument_PL.Dispose();
                    //}

                    ////Start...Srinivas

                    //varIsEmailSMSApplicable = objWS_ProductionPlanning.fn_check_EmailSMSApplicable(
                    //   varCustomerID,
                    //    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, Convert.ToInt32(hdfOrganizationUnitID.Value), varCustomerBranchID);

                    //if (varIsEmailSMSApplicable == true)
                    //{
                    //    BL_Common.Document_FilesDTO documentFilesDTO = new BL_Common.Document_FilesDTO();

                    //    documentFilesDTO.DocumentID = 0;
                    //    documentFilesDTO.VersionNumber = 1;
                    //    documentFilesDTO.RelatedVersionID = 1;
                    //    documentFilesDTO.RelatedVersionNumber = 1;
                    //    documentFilesDTO.FolderId = (int)BL_Common.Common.Enum_FolderID.CustomerInvoice;
                    //    documentFilesDTO.StatusID = 1;
                    //    documentFilesDTO.Description = null;
                    //    documentFilesDTO.FileName = varInvoiceNo;
                    //    documentFilesDTO.VirtualFilePath = null;
                    //    documentFilesDTO.PhysicalFilePath = varServerDirectory + "/";
                    //    documentFilesDTO.CreatedBy = objLogin_Information.LoginUser;
                    //    documentFilesDTO.CreatedOn = objLogin_Information.ServerDate;
                    //    documentFilesDTO.LastUpdatedBy = objLogin_Information.LoginUser;
                    //    documentFilesDTO.LastUpdatedOn = DateTime.Now;
                    //    documentFilesDTO.IsDeleted = false;
                    //    documentFilesDTO.PublishOn = DateTime.Now;
                    //    documentFilesDTO.ExpirationOn = DateTime.Now;
                    //    documentFilesDTO.FileSize = "0";
                    //    documentFilesDTO.FileType = "pdf";
                    //    documentFilesDTO.UploadedFileName = varInvoiceNo;
                    //    documentFilesDTO.TransactionNumber = varInvoiceNo;
                    //    Guid emailAttachmentID = Guid.NewGuid();
                    //    documentFilesDTO.EmailAttachmentsID = emailAttachmentID;
                    //    documentFilesDTO.IsManual = varIsManual;

                    //    new BL_Common.Form_Common_Method().SaveDocumentFiles(documentFilesDTO);
                    //    string varEmailIDPhoneNumber = "";
                    //    varEmailIDPhoneNumber = objWS_ProductionPlanning.fn_Set_EmailSMSPhoneNo(
                    //   varCustomerID,
                    //    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, varOrganizationUnitID, varCustomerBranchID);


                    //    SendMail(emailAttachmentID, varCustomerID, varCustomerBranchID, varInvoiceNo, varOrganizationUnitID, varOU, varNetAmountINR, varEmailIDPhoneNumber, false, varCC_PhoneNo, varCC_Email_ID);
                    //    SendSMS(varCustomerID, varCustomerBranchID, varInvoiceNo, varOrganizationUnitID, varOU, varTransactionDate, varNetAmountINR, varEmailIDPhoneNumber, varPassword);
                    //    //End...Srinivas

                    //}

                    objWS_ProductionPlanning.Dispose();

                    if (objLogin_Information.NatureOfBusinessID != Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                    {
                        myReportDocument.Close();
                        myReportDocument.Dispose(); 
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        private void MergePDFs(string outPutFilePath, string filesPath)
        {
            List<PdfReader> readerList = new List<PdfReader>();
            string[] filesPath1 = filesPath.Split(',');
            foreach (var File in filesPath1)
            {
                PdfReader pdfReader = new PdfReader(File);
                readerList.Add(pdfReader);
            }

            //Define a new output document and its size, type
            Document document = new Document(PageSize.A4, 0, 0, 0, 0);
            //Create blank output pdf file and get the stream to write on it.
            PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(outPutFilePath, FileMode.Create));
            document.Open();

            foreach (PdfReader reader in readerList)
            {
                for (int i = 1; i <= reader.NumberOfPages; i++)
                {
                    PdfImportedPage page = writer.GetImportedPage(reader, i);
                    document.Add(iTextSharp.text.Image.GetInstance(page));
                }
            }
            document.Close();
        }

        protected void imgShip_Click(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(txtShippingInbound.Text == "" ? "0" : txtShippingInbound.Text) > 0)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                grdShippingDetails.DataSource = objWS_ProductionPlanning.PP_TCustomerInvoice_OtherCharges(Session,
                Convert.ToInt32(hdfCustomerID.Value == "" ? "0" :
                hdfCustomerID.Value), Convert.ToDateTime(dtpInvoiceDate.SelectedDate), 0, (bool)ViewState["ScreenInEditMode"] == true ? txtInvoiceNo.Text : "");
                grdShippingDetails.DataBind();
                tltpShippingDetails.Show();
            }
            else
            {
                ajxmngr.Alert("Nothing To Display!");
            }
        }

        protected void imgMillingCaseAmt_Click(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? "0" : txtMillingCaseAmt.Text) > 0)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                grdShippingDetails.DataSource = objWS_ProductionPlanning.PP_TCustomerInvoice_OtherCharges(Session,
                Convert.ToInt32(hdfCustomerID.Value == "" ? "0" :
                hdfCustomerID.Value), Convert.ToDateTime(dtpInvoiceDate.SelectedDate), 2, (bool)ViewState["ScreenInEditMode"] == true ? txtInvoiceNo.Text : "");
                grdShippingDetails.DataBind();
                tltpShippingDetails.Show();
                objWS_ProductionPlanning.Dispose();
            }
            else
            {
                ajxmngr.Alert("Nothing To Display!");
            }

        }

        protected void imgConven_Click(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(txtConvenienceCharge.Text == "" ? "0" : txtConvenienceCharge.Text) > 0)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                grdShippingDetails.DataSource = objWS_ProductionPlanning.PP_TCustomerInvoice_OtherCharges(Session,
                Convert.ToInt32(hdfCustomerID.Value == "" ? "0" :
                hdfCustomerID.Value), Convert.ToDateTime(dtpInvoiceDate.SelectedDate), 1, (bool)ViewState["ScreenInEditMode"] == true ? txtInvoiceNo.Text : "");
                grdShippingDetails.DataBind();
                tltpShippingDetails.Show();
                objWS_ProductionPlanning.Dispose();
            }
            else
            {
                ajxmngr.Alert("Nothing To Display!");
            }

        }
        protected void txtExchangeRate_TextChanged(object sender, EventArgs e)
        {
            if (txtExchangeRate.Text == "0" || txtExchangeRate.Text == " ")
            {
                ajxmngr.Alert("Exchange rate should be greater than zero");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                txtExchangeRate.Text = "";
            }
            else
            {
                Get_Base_Amount(true);
                grdInvoiceInformation.Rebind();
            }
        }

        protected void txtTCD_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
            ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD_QuickSearch,
            (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
            HttpUtility.UrlEncode(pconst_grdInvoiceTCD_TCDCode.ToString()), out My_DataRow, (sender as TextBox).Text, 0, 0, 0);

            (varGridEditableItem[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDCode].Controls[0] as TextBox).Text = My_DataRow["TCDCode"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox).Text = My_DataRow["TCD"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDType].Controls[0] as TextBox).Text = My_DataRow["TCDType"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).Text = My_DataRow["Percentage"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).Text = My_DataRow["Amount"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text = My_DataRow["SupplierID"].ToString(); ;
            (varGridEditableItem[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).Text = My_DataRow["SupplierCode"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).Text = My_DataRow["Supplier"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["GeneralLedgerAccountID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["GeneralLedgerAccountCode"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["GeneralLedgerAccount"].ToString();
            //(varGridEditableItem[pconst_grdInvoiceTCD_CommonGroupTCDDetailID].Controls[0] as RadNumericTextBox).Text = My_DataRow["CommonGroupTCDDetailID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_ModuleSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ModuleSoftwareSubComponentID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_ModuleID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ModuleID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_ModuleReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ModuleReferenceID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Text = My_DataRow["Fixed"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDTypeID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDBasisID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDLevelID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDLevelID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_SerialNo].Controls[0] as RadNumericTextBox).Text = My_DataRow["SerialNo"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Remark].Controls[0] as TextBox).Text = My_DataRow["Remark"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDAppliedOnID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDAppliedOnID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDAccountRuleID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDAccountRuleID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Value].Controls[0] as RadNumericTextBox).Text = My_DataRow["Value"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_RoundTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["RoundTypeID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_SupplierIsMandatory].Controls[0] as CheckBox).Text = My_DataRow["SupplierIsMandatory"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_SlabBased].Controls[0] as CheckBox).Text = My_DataRow["SlabBased"].ToString();

            if (Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                DataSet SQL_MyDataSet;
                int TCDID = Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text);

                SQL_MyDataSet = objWS_Account.Get_CalculateGST(TCDID);
                if (SQL_MyDataSet.Tables[0].Rows.Count > 0)
                {
                    (varGridEditableItem[pconst_grdInvoiceTCD_CalculateGST].Controls[0] as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet.Tables[0].Rows[0]["CalculateGST"]);

                }


            }
            else
            {
                (varGridEditableItem[pconst_grdInvoiceTCD_CalculateGST].Controls[0] as CheckBox).Text = "false";
            }

            if (Convert.ToByte((varGridEditableItem[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
            {
                (varGridEditableItem[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = false;
            }
            if (Convert.ToByte((varGridEditableItem[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
            {
                (varGridEditableItem[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = false;
            }

            if ((varGridEditableItem[pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Checked == true)
            {
                (varGridEditableItem[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
            }

            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text != "")
            {
                (varGridEditableItem[pconst_grdInvoiceTCD_HasEffectOnNetRate].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["HasEffectOnNetRate"]);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox));
            }
        }

        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtGSTAmount_SC.Text = "";
                ViewState["GSTAmount_SC_IGST"] = 0;
                ViewState["GSTAmount_SC_CGST"] = 0;
                ViewState["GSTAmount_SC_SGST"] = 0;
                decimal varGrossAmount = 0;
                //if (txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                for (int i = 0; i < (ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceInformation_Select]).ToString()))
                    {
                        varGrossAmount = varGrossAmount + Convert.ToDecimal(((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceInformation_TotalPrice]).ToString());
                        //          txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString());
                    }
                }
                if (varGrossAmount != null)
                {
                    txtGrossAmount.Text = varGrossAmount.ToString();
                }
                if (txtGrossAmount.Text == "")
                {
                    ajxmngr.Alert("For TCD Calculation Base Amount Is Compulsory.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculate);
                    //ViewState["Set_Edit_Delete_Column"] = true;
                    grdInvoiceInformation.Rebind();
                    return;
                }
                if (objWS_General.Update_Into_TCD_Detail_DataSet_New1((ViewState["Common_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    ViewState["Common_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    objWS_General.Calculate_Grid_Percentage_Amount_New(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet"] as DataSet).Tables[0], null, null, true);
                    grdInvoiceTCD.Rebind();
                }
                objWS_General.Dispose();
                string[] varAdjustmentamountEffectiveDate = Convert.ToString(BL_Common.Common.Const_Adjustmentamount_EffectiveDate).Split('-').ToArray();
                DateTime newAdjustmentamountEffectDate = new DateTime(Convert.ToInt32(varAdjustmentamountEffectiveDate[0]), Convert.ToInt32(varAdjustmentamountEffectiveDate[1]), Convert.ToInt32(varAdjustmentamountEffectiveDate[2]));

                CalculateGSTAmountShipping((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet), (ViewState["Common_Invoice_TCD_DataSet"] as DataSet));

                decimal ShippingoutBoundAmount = 0;
                ShippingoutBoundAmount = Convert.ToDecimal(txtShippingOutbound.Text);
                if (ShippingoutBoundAmount > 0)
                {
                    CalculateGSTAmountShippingOutboundAmount((ViewState["PP_TCustomerInvoice_Detail_DataSet"] as DataSet));
                }

                //var varparameterDate = DateTime.ParseExact("10-04-2018", "dd-MM-yyyy", CultureInfo.InvariantCulture);
                var vartransactiondate = dtpInvoiceDate.SelectedDate;

                if (vartransactiondate <= newAdjustmentamountEffectDate.Date || cmbCurrency.SelectedItem.Value != Convert.ToString(BL_Common.Common.Const_CurrencyID_INR))
                {
                    txtAdjustmentAmount.Text = "0";
                    txtAdjustmentAmount.ReadOnly = false;

                    if (Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text) != 1)
                    {
                        txtNetAmount.Text = (
                                 (
                                 Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                 Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                 Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                 Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text) +
                                 Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                 Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                 Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                 Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                 Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                 Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text)) -
                                 (
                                  Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                  Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                 ).ToString();
                    }
                    else
                    {
                        txtNetAmount.Text = (
                                  (
                                  Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                  Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                  Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                  Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text) +
                                  Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                  Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                  Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                  Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                  Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                  Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text) +
                                  Convert.ToDecimal(txtGSTAmount_SC.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount_SC.Text)) -
                                  (
                                   Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                   Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                  ).ToString();
                    }
                }
                else
                {
                    txtAdjustmentAmount.ReadOnly = true;

                    if (Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text) != 1)
                    {
                        txtNetAmount.Text = (
                                     (
                                     Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                     Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                      Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                     Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                     Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                     Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                     Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                     Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                     Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text)) -
                                     (
                                      Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                      Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                     ).ToString();
                    }
                    else
                    {
                        txtNetAmount.Text = (
                                     (
                                     Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                     Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                      Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                     Convert.ToDecimal(txtShippingInbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingInbound.Text) +
                                     Convert.ToDecimal(txtShippingOutbound.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingOutbound.Text) +
                                     Convert.ToDecimal(txtLateFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLateFee.Text) +
                                     Convert.ToDecimal(txtConvenienceCharge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConvenienceCharge.Text) +
                                     Convert.ToDecimal(txtArticulator.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtArticulator.Text) +
                                     Convert.ToDecimal(txtMillingCaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMillingCaseAmt.Text) +
                                     Convert.ToDecimal(txtGSTAmount_SC.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount_SC.Text)) -
                                     (
                                      Convert.ToDecimal(txtCreditAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditAmount.Text) +
                                      Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                     ).ToString();
                    }
                    txtAdjustmentAmount.Text = Convert.ToString(
                                              (Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0)
                                              - Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 2)
                                              ));
                    txtNetAmount.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0));

                }
                txtNetAmountinINR.Text = (Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) *
                                        Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();

            }
        }

        private void CalculateGSTAmountShipping(DataSet SQL_MyDataSet_Detail_Information, DataSet TCD_Details)
        {
            //try
            //{
            DataTable dt = new DataTable();
            dt = SQL_MyDataSet_Detail_Information.Tables[0];
            decimal CGSTAmount = 0;
            decimal SGSTAmount = 0;
            decimal IGSTAmount = 0;
            decimal GSTAmount = 0;

            decimal varCGSTRate = Convert.ToDecimal(dt.AsEnumerable()
                        .Where(row => row["Select"].ToString() == "True")
                        .Max(row => row["CGSTRate"]));
            decimal varSGSTRate = Convert.ToDecimal(dt.AsEnumerable()
                        .Where(row => row["Select"].ToString() == "True")
                        .Max(row => row["SGSTRate"]));
            decimal varIGSTRate = Convert.ToDecimal(dt.AsEnumerable()
                        .Where(row => row["Select"].ToString() == "True")
                        .Max(row => row["IGSTRate"]));


            //decimal varCGSTRate = Convert.ToDecimal(dt.AsEnumerable().Where(s => s.Field<bool>("Delete").ToString() == "False")
            //                .Max(row => row["CGSTRate"]));
            //    decimal varSGSTRate = Convert.ToDecimal(dt.AsEnumerable().Where(s => s.Field<bool>("Delete").ToString() == "False")
            //                .Max(row => row["SGSTRate"]));
            //    decimal varIGSTRate = Convert.ToDecimal(dt.AsEnumerable().Where(s => s.Field<bool>("Delete").ToString() == "False")
            //                .Max(row => row["IGSTRate"]));

            for (int i = 0; i < TCD_Details.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
            {
                if ((Convert.ToBoolean(TCD_Details.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_CalculateGST]) == true) && Convert.ToBoolean(TCD_Details.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Delete]) == false && Convert.ToInt32(TCD_Details.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i]["TCDTypeID"]) == (int)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge)
                {
                    if (varIGSTRate == 0 && Convert.ToDecimal(txtExchangeRate.Text) != 1)
                    {
                        varIGSTRate = 5;
                    }
                    
                    decimal varAmount = Convert.ToDecimal(TCD_Details.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Amount]);
                    CGSTAmount = Math.Round((((varAmount) * varCGSTRate) / 100), 2);
                    SGSTAmount = Math.Round((((varAmount) * varSGSTRate) / 100), 2);
                    IGSTAmount = Math.Round((((varAmount) * varIGSTRate) / 100), 2);

                    ViewState["GSTAmount_SC_IGST"] = Convert.ToDecimal(ViewState["GSTAmount_SC_IGST"]) + IGSTAmount;
                    ViewState["GSTAmount_SC_CGST"] = Convert.ToDecimal(ViewState["GSTAmount_SC_CGST"]) + CGSTAmount;
                    ViewState["GSTAmount_SC_SGST"] = Convert.ToDecimal(ViewState["GSTAmount_SC_SGST"]) + SGSTAmount;

                    GSTAmount = GSTAmount + CGSTAmount + SGSTAmount + IGSTAmount;

                    CGSTAmount = 0;
                    SGSTAmount = 0;
                    IGSTAmount = 0;
                }

            }
            txtGSTAmount_SC.Text = Convert.ToString(GSTAmount);
            //}
            //catch (Exception ex)
            //{
            //    ex.Message;
            //    //throw ex.Message;
            //}
        }
        private void CalculateGSTAmountShippingOutboundAmount(DataSet SQL_MyDataSet_Detail_Information)
        {
            DataTable dt = new DataTable();
            dt = SQL_MyDataSet_Detail_Information.Tables[0];
            decimal CGSTAmount = 0;
            decimal SGSTAmount = 0;
            decimal IGSTAmount = 0;
            decimal GSTAmount = 0;
            decimal GSTAmount_SC = 0;
            GSTAmount_SC = Convert.ToDecimal(txtGSTAmount_SC.Text);

            decimal varCGSTRate = Convert.ToDecimal(dt.AsEnumerable()
                        .Where(row => row["Select"].ToString() == "True")
                        .Max(row => row["CGSTRate"]));
            decimal varSGSTRate = Convert.ToDecimal(dt.AsEnumerable()
                        .Where(row => row["Select"].ToString() == "True")
                        .Max(row => row["SGSTRate"]));
            decimal varIGSTRate = Convert.ToDecimal(dt.AsEnumerable()
                        .Where(row => row["Select"].ToString() == "True")
                        .Max(row => row["IGSTRate"]));

            decimal varAmount = Convert.ToDecimal(txtShippingOutbound.Text);

            CGSTAmount = Math.Round((((varAmount) * varCGSTRate) / 100), 2);
            SGSTAmount = Math.Round((((varAmount) * varSGSTRate) / 100), 2);
            IGSTAmount = Math.Round((((varAmount) * varIGSTRate) / 100), 2);

            ViewState["GSTAmount_SC_IGST"] = Convert.ToDecimal(ViewState["GSTAmount_SC_IGST"]) + IGSTAmount;
            ViewState["GSTAmount_SC_CGST"] = Convert.ToDecimal(ViewState["GSTAmount_SC_CGST"]) + CGSTAmount;
            ViewState["GSTAmount_SC_SGST"] = Convert.ToDecimal(ViewState["GSTAmount_SC_SGST"]) + SGSTAmount;

            GSTAmount = GSTAmount_SC + CGSTAmount + SGSTAmount + IGSTAmount;
            txtGSTAmount_SC.Text = Convert.ToString(GSTAmount);

        }

        //Start...Srinivas
        protected void SendMail(Guid emailAttachmentID, int varCustomerID, int varCustomerBranchID, string varInvoiceNo, int varOrganizationUnitID, string varOU, Decimal varNetAmountINR, string varEmailIDPhoneNumber, bool IsManual, string varCC_PhoneNo, string varCC_Email_ID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            short varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice;
            DateTime dt = Convert.ToDateTime(dtpInvoiceDate.SelectedDate);
            string InvoiceDate = dt.ToShortDateString();
            string EmailMessageTemplate = string.Empty;
            EmailMessageTemplate = new BL_Common.Form_Common_Method().GetEmailMessageTextSender((short)varSoftwareSubComponentID);
            DataSet setupForOU = new DataSet();
            setupForOU = new BL_Common.Form_Common_Method().select_Get_invoice_OU(varSoftwareSubComponentID, varInvoiceNo, null);
            string varSETUPOUNAME = setupForOU.Tables[0].Rows[0]["Organizationunit"].ToString();
            int varSETUPOUID = Convert.ToInt32(setupForOU.Tables[0].Rows[0]["InvoiceOUID"]);
            if (!String.IsNullOrEmpty(EmailMessageTemplate))
            {
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                //string monthName = Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMM", System.Globalization.CultureInfo.InvariantCulture);
                // string yearname = Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy");
                string FullDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy");
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<mmm_year>>", FullDate); //monthName + "/" + yearname
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<amount>>", Math.Round(varNetAmountINR, 0).ToString());
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<OrganizationUnit>>", varSETUPOUNAME);//Vivek//varOU
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<ContactNo>>", varCC_PhoneNo);
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<EmailID>>", varCC_Email_ID);
            }
            //Database insertion code
            BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();

            objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
            objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
            objEmailTransactionDTO.EmailCC = "";
            objEmailTransactionDTO.EmailBcc = "";
            objEmailTransactionDTO.Subject = "Customer Invoice Email";
            objEmailTransactionDTO.MessageText = EmailMessageTemplate;
            objEmailTransactionDTO.ScheduledOn = Convert.ToDateTime(objLogin_Information.ServerDate);
            objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
            objEmailTransactionDTO.Status = 0;
            objEmailTransactionDTO.EmailTypeID = 1;
            objEmailTransactionDTO.SituationCode = varSoftwareSubComponentID;
            objEmailTransactionDTO.OrganisationUnitID = varSETUPOUID;//Vivek//varOrganizationUnitID;
            objEmailTransactionDTO.SituationDescription = "Customer Invoice";
            objEmailTransactionDTO.TransactionNumber = varInvoiceNo;
            objEmailTransactionDTO.CustomerID = varCustomerID;
            objEmailTransactionDTO.BranchID = varCustomerBranchID;
            objEmailTransactionDTO.JobEntryNo = "";
            objEmailTransactionDTO.EmailAttachmentsID = emailAttachmentID;
            objEmailTransactionDTO.DoctorID = 0;
            objEmailTransactionDTO.IsManual = IsManual;

            BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, null);
            // update Document_Files with emailAttachmentID where 31 and transa/..
            //if (objemailtransactiondto.emailattachmentsid != null)
            //{
            //    bl_common.form_common_method.update_document_files(objemailtransactiondto, (int)bl_common.common.enum_folderid.customerinvoice, txtinvoiceno.text);
            //}           

        }

        private void SendSMS(int varCustomerID, int varCustomerBranchID, string varInvoiceNo, int varOrganizationUnitID, string varOU, DateTime varTransactionDate, Decimal varNetAmountINR, string varEmailIDPhoneNumber, string varPassword)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataSet setupForOU = new DataSet();
            setupForOU = new BL_Common.Form_Common_Method().select_Get_invoice_OU((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, varInvoiceNo, null);
            string varSETUPOUNAME = setupForOU.Tables[0].Rows[0]["Organizationunit"].ToString();
            int varSETUPOUID = Convert.ToInt32(setupForOU.Tables[0].Rows[0]["InvoiceOUID"]);

            short varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice;
            // string SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText(varSoftwareSubComponentID);
            string SMSMessageTemplate = new BL_Common.Form_Common_Method().GetAutoSMSEventMessageText(varSoftwareSubComponentID,
                varOrganizationUnitID);

            if (!String.IsNullOrEmpty(SMSMessageTemplate))
            {
                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                //string monthName = varTransactionDate.ToString("MMM", System.Globalization.CultureInfo.InvariantCulture);
                //string yearname = varTransactionDate.ToString("yyyy");
                string FullDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy");
                SMSMessageTemplate = SMSMessageTemplate.Replace("<<mmm_year>>", FullDate); //monthName + "/" + yearname
                SMSMessageTemplate = SMSMessageTemplate.Replace("<<amount>>", Math.Round(varNetAmountINR, 2).ToString());
                SMSMessageTemplate = SMSMessageTemplate.Replace("<<OrganizationUnit>>", varSETUPOUNAME);//vivek// varOU
                SMSMessageTemplate = SMSMessageTemplate.Replace("<<EmailID>>", varEmailIDPhoneNumber.Trim() == "" ? "NA" : varEmailIDPhoneNumber);
                //SMSMessageTemplate = SMSMessageTemplate.Replace("<<Passwrd>>", varPassword);

                BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                objSMSTransactionDTO.TransactionNumber = varInvoiceNo;
                objSMSTransactionDTO.CustomerID = varCustomerID;
                objSMSTransactionDTO.OrganisationUnitID = varSETUPOUID;//vivek// varOrganizationUnitID;
                //objSMSTransactionDTO.MobileNumber = "7498479074";
                objSMSTransactionDTO.SituationDescription = "Customer Invoice";
                objSMSTransactionDTO.ScheduledOn = varTransactionDate;
                //objSMSTransactionDTO.SentOn = DateTime.Now;
                objSMSTransactionDTO.SMSTypeID = 1;
                objSMSTransactionDTO.MessageText = SMSMessageTemplate;//Get the message from SMS Template Table
                objSMSTransactionDTO.SentStatus = false;
                objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
                objSMSTransactionDTO.BranchID = varCustomerBranchID;
                objSMSTransactionDTO.JobEntryNo = "";
                objSMSTransactionDTO.DoctorID = 0;
                BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);
            }


        }

        //End...Srinivas

        protected void imgbtnMerge_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (dtpInvoiceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                    ajxmngr.Alert("Please select Transaction Date");
                    return;
                }
                if (objLogin_Information.LoginOrganizationUnitID == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, imgbtnMerge);
                    ajxmngr.Alert("Please Login with OU");
                    return;
                }
                var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerInvoice);
                string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

                DateTime varTransactionDate = dtpInvoiceDate.SelectedDate.Value;
                string OULegacyCode = objLogin_Information.LoginOULegacyCode;
                string Directory = serverPhysicalFilePath + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard";

                DirectoryInfo di = new DirectoryInfo(Directory);
                if (di.Exists)
                {
                    if (di.GetDirectories().Count() > 0)
                    {
                        foreach (var cityFolder in di.GetDirectories())
                        {
                            if (cityFolder.ToString() != "Merge")
                            {
                                FileInfo[] files = cityFolder.GetFiles("*.PDF");

                                if (files.Length == 0)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, imgbtnMerge);
                                    ajxmngr.Alert("No files Found for the selected date invoice.");
                                    return;
                                }
                                string varFileNames = "", varFinalMergeFile = "";
                                for (int i = 0; i < files.Length; i++)
                                {
                                    if (files[i].Name != "Final.PDF")
                                        varFileNames = varFileNames + "," + files[i].FullName;
                                }
                                if (varFileNames != "")
                                {
                                    // varFinalMergeFile = Directory + "\\" + Convert.ToString(cityFolder) + "\\Final.PDF";
                                    if (!System.IO.Directory.Exists(Directory + "\\" + "Merge\\"))
                                    {
                                        System.IO.Directory.CreateDirectory(Directory + "\\" + "Merge\\");
                                    }
                                    varFinalMergeFile = Directory + "\\" + "Merge\\" + Convert.ToString(cityFolder) + ".PDF";
                                    MergePDFs(varFinalMergeFile, varFileNames.Substring(1));
                                }

                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, imgbtnMerge);
                                ajxmngr.Alert("File Merged");
                            }
                        }
                    }
                    else
                    {
                        FileInfo[] files = di.GetFiles("*.PDF");

                        if (files.Length == 0)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, imgbtnMerge);
                            ajxmngr.Alert("No files Found for the selected date invoice.");
                            return;
                        }
                        string varFileNames = "", varFinalMergeFile = "";
                        for (int i = 0; i < files.Length; i++)
                        {
                            if (files[i].Name != "Final.PDF")
                                varFileNames = varFileNames + "," + files[i].FullName;
                        }
                        if (varFileNames != "")
                        {
                            // varFinalMergeFile = Directory + "\\Final.PDF";
                            if (!System.IO.Directory.Exists(Directory + "\\" + "Merge\\"))
                            {
                                System.IO.Directory.CreateDirectory(Directory + "\\" + "Merge\\");
                            }
                            varFinalMergeFile = Directory + "\\" + "Merge.PDF";
                            MergePDFs(varFinalMergeFile, varFileNames.Substring(1));
                        }

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, imgbtnMerge);
                        ajxmngr.Alert("File Merged");
                    }

                    //string zipName = string.Empty;
                    //using (ZipFile zip = new ZipFile())
                    //{
                    //    zip.AlternateEncodingUsage = ZipOption.AsNecessary;

                    //    if (File.Exists(varFinalMergeFile))
                    //    {
                    //        zip.AddFile(varFinalMergeFile, "Files").FileName = "Final";
                    //    }

                    //    Response.Clear();
                    //    Response.BufferOutput = false;
                    //    zipName = "Invoice.zip";

                    //    Response.ContentType = "application/zip";
                    //    Response.AddHeader("content-disposition", "attachment; filename=" + zipName);
                    //    zip.Save(Response.OutputStream);
                    //    Response.End();
                    //}
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, imgbtnMerge);
                    ajxmngr.Alert("No files found to merge");
                    return;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }

        }
        protected void btnPrintPOD_Click(object sender, EventArgs e)
        {
            if (dtpInvoiceDate.SelectedDate == null)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                ajxmngr.Alert("Please select invoice date.");
                return;
            }
            if (hdfOrganizationUnitID.Value == "" || hdfOrganizationUnitID.Value == "0")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                ajxmngr.Alert("Please Provide OU");
                return;
            }
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/POD.rpt"));
            if (objWS_ProductionPlanning.Show_RPT_PP_CustomerInvoice_POD(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate), Convert.ToString(txtInvoiceNo.Text)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            objWS_ProductionPlanning.Dispose();
        }
        protected void btnSendMail_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtInvoiceNo.Text.Trim().Contains("/") == false)
                {
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    string FolderPath = string.Empty;
                    string Directory = string.Empty;
                    string[] varGSTEffectiveDate = Convert.ToString(ViewState["GSTEffectiveDate_CustomerInvoice"]).Split('-').ToArray();
                    DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));
                    var TransactionDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate);

                    string[] varBizdentTaxInvoiceffectiveDate = Convert.ToString(ViewState["BizdentNew_EffectiveDate_CustomerInvoice"]).Split('-').ToArray();
                    DateTime newBizdentRPTDate = new DateTime(Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[0]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[1]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[2]));
                    DateTime newIllusionRPTDate = new DateTime(Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[0]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[1]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[2]));

                    ReportDocument myReportDocument = new ReportDocument();
                    if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                    {
                        switch (Convert.ToByte(cmbInvoice.SelectedValue))
                        {
                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithAlternativeJobNo:
                                {

                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithAltNo.rpt"));
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.Standard:
                                {
                                    //if (newGSTEffectDate > TransactionDate)
                                    //{
                                    //    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice.rpt"));
                                    //}
                                    //else
                                    //{
                                    //    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New.rpt"));
                                    //}
                                    if (newGSTEffectDate > TransactionDate)
                                    {
                                        if (objLogin_Information.LoginCompanyCode == "Bizdent" && newBizdentRPTDate <= TransactionDate)
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_Bizdent.rpt"));
                                        }
                                        else
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice.rpt"));
                                        }

                                    }
                                    else
                                    {
                                        if (objLogin_Information.LoginCompanyCode == "Bizdent" && newBizdentRPTDate <= TransactionDate)
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_Bizdent.rpt"));
                                        }
                                        else if (objLogin_Information.LoginCompanyCode == "IDL" && newIllusionRPTDate <= TransactionDate)
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_latest.rpt"));
                                        }
                                        else
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New.rpt"));
                                        }
                                        //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New.rpt"));
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithOrderNo:
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithOrderNo.rpt"));
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithoutPatientName:
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithOutPatientName.rpt"));
                                }
                                break;

                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithPatientName:
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithPatientName.rpt"));
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithSubDoctorandModelNo:
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithSubDr.rpt"));
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.ThirdPartyInvoice:
                                {
                                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_ThirdParty_Invoice.rpt"));
                                }
                                break;
                        }
                    }
                    else
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceStatement.rpt"));
                    }

                    var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerInvoice);
                    string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

                    myReportDocument = objWS_ProductionPlanning.Export_RPT_PP_CustomerInvoice(Session, this, myReportDocument,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice,
                    objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                    Convert.ToInt32(hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
                    Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["CustomerInvoiceID"]),
                    Convert.ToInt32(hdfBillingBranchID.Value), objLogin_Information.LoginCompanyID, 0,
                    "", "", (null as DataSet), Convert.ToByte(cmbInvoice.SelectedValue),
                    Convert.ToDateTime(dtpInvoiceDate.SelectedDate), Convert.ToInt32(hdfCustomerID.Value),
                    Convert.ToString(txtInvoiceNo.Text), txtOrganizationUnit.Text,
                    Convert.ToInt32(hdfDeliveryZoneID.Value == "" ? "0" : hdfDeliveryZoneID.Value));
                    try
                    {
                        string vaOUName = "";
                        string vaOUNameForLogo = "";
                        //if (Convert.ToInt32(hdfCityID.Value == "" ? "0" : hdfCityID.Value) == 504 && Convert.ToInt32(hdfOrganizationUnitID.Value) == 19) //504 pune and sdl --19 then 7 i.e.illusion
                        //{
                        //    vaOUName = "Illusion Dental Laboratory Pvt. Ltd";
                        //}
                        //else 
                        //if (Convert.ToInt32(hdfDeliveryZoneID.Value == "" ? "0" : hdfDeliveryZoneID.Value) == 372 && Convert.ToInt32(hdfOrganizationUnitID.Value) == 7) //lmc 
                        //{
                        vaOUName = Convert.ToString(ViewState["InvoiceOrganizationunit"]);
                        vaOUNameForLogo = Convert.ToString(ViewState["InvoiceOrganizationUnitCode"]);
                        //vaOUName = "Lab Milling Centre";
                        //}
                        //else
                        //{
                        //     vaOUName = txtOrganizationUnit.Text.Trim();
                        // }
                        FolderPath = "/OULogo/";
                        myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + FolderPath) + (vaOUNameForLogo) + ".jpg") + "\"";
                        string varFolderPath = "/QRCode/";
                        myReportDocument.DataDefinition.FormulaFields["QRCode"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + varFolderPath) + (vaOUName) + ".jpg") + "\"";

                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    myReportDocument.Refresh();
                    string OULegacyCode = Convert.ToString(ViewState["LegacyCode"]);
                    FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + lblCity.Text + "/" + txtInvoiceNo.Text.ToString() + ".PDF";
                    Directory = "~/Reports/Statements/" + OULegacyCode + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + lblCity.Text;
                    string AzurePath = OULegacyCode + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + lblCity.Text;

                    string varServerFolderPath = string.Empty;
                    string varServerDirectory = string.Empty;

                    varServerFolderPath = FolderPath.Replace("~/Reports/Statements/", serverPhysicalFilePath);
                    varServerDirectory = Directory.Replace("~/Reports/Statements/", serverPhysicalFilePath);

                    if (File.Exists(varServerFolderPath))
                        File.Delete(varServerFolderPath);

                    if (!System.IO.Directory.Exists(varServerDirectory))
                    {
                        System.IO.Directory.CreateDirectory(varServerDirectory);
                    }
                    myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, varServerFolderPath);


                    // Azure Start 
                    new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.CustomerInvoice, varServerFolderPath, AzurePath, varServerDirectory);
                    //Azure End

                    BL_Common.Document_FilesDTO documentFilesDTO = new BL_Common.Document_FilesDTO();

                    documentFilesDTO.DocumentID = 0;
                    documentFilesDTO.VersionNumber = 1;
                    documentFilesDTO.RelatedVersionID = 1;
                    documentFilesDTO.RelatedVersionNumber = 1;
                    documentFilesDTO.FolderId = (int)BL_Common.Common.Enum_FolderID.CustomerInvoice;
                    documentFilesDTO.StatusID = 1;
                    documentFilesDTO.Description = null;
                    documentFilesDTO.FileName = txtInvoiceNo.Text.ToUpper();
                    documentFilesDTO.VirtualFilePath = null;
                    documentFilesDTO.PhysicalFilePath = varServerDirectory + "/";
                    documentFilesDTO.CreatedBy = objLogin_Information.LoginUser;
                    documentFilesDTO.CreatedOn = objLogin_Information.ServerDate;
                    documentFilesDTO.LastUpdatedBy = objLogin_Information.LoginUser;
                    documentFilesDTO.LastUpdatedOn = DateTime.Now;
                    documentFilesDTO.IsDeleted = false;
                    documentFilesDTO.PublishOn = DateTime.Now;
                    documentFilesDTO.ExpirationOn = DateTime.Now;
                    documentFilesDTO.FileSize = "0";
                    documentFilesDTO.FileType = "PDF";
                    documentFilesDTO.UploadedFileName = txtInvoiceNo.Text.ToUpper();
                    documentFilesDTO.TransactionNumber = txtInvoiceNo.Text;
                    Guid emailAttachmentID = Guid.NewGuid();
                    documentFilesDTO.EmailAttachmentsID = emailAttachmentID;
                    documentFilesDTO.IsManual = false;


                    new BL_Common.Form_Common_Method().SaveDocumentFiles(documentFilesDTO);
                    string varEmailIDPhoneNumber = "";
                    varEmailIDPhoneNumber = objWS_ProductionPlanning.fn_Set_EmailSMSPhoneNo(
                   Convert.ToInt32(hdfCustomerID.Value),
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToInt32(hdfBillingBranchID.Value));

                    SendMail(emailAttachmentID, Convert.ToInt32(hdfCustomerID.Value), Convert.ToInt32(hdfBillingBranchID.Value), txtInvoiceNo.Text, Convert.ToInt32(hdfOrganizationUnitID.Value), txtOrganizationUnit.Text, Convert.ToDecimal(txtNetAmountinINR.Text), varEmailIDPhoneNumber, true, ViewState["CC_PhoneNo"].ToString(), ViewState["CC_Email_ID"].ToString());
                    objWS_ProductionPlanning.Dispose();
                    ajxmngr.Alert("Mail Send Successfully.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        protected void btnOpenGL_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            short varSoftwareSubComponent = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement);
            short varReportTypeID = 1;
            bool varShowPhaseWise = true;
            bool varIsConsolidated = false;
            bool varIsLedgerStatement = true;
            byte varNatureOfBusinessID = 0;
            string varNatureOfBusiness = "";
            int varChartofaccountID = 0;
            string varChartofaccountCode = "";
            string varChartofaccount = "";
            int varCompanyID = 0;
            string varCompanyCode = "";
            string varCompany = "";
            byte varCurrencyID = 0;
            int varGLAccountGroupID = 0;
            string varGLAccountGroupCode = "";
            string varGLAccountGroup = "";
            int varGLAccountID = 0;
            string varGLAccountCode = "";
            string varGLAccount = "";
            byte varSelectionType = 1;
            string varSelection = "Select Single";
            DateTime varFromDate;
            DateTime varToDate;
            bool varIsAccountGroup = false;
            bool varIsLedgerGroup = false;
            bool varIncludeZeroBalance = true;
            bool varIndividualPages = false;
            bool varDisplayInformationInLocalCurrency = false;
            string varLedger_Stmt_Acct_ActyDataSetName = "NewDataSet";
            string varLedger_Stmt_Acct_ActyTableName = "Table1";
            DataSet varLedger_Stmt_Acct_ActyxmlText = null;
            int varOrderBy = 1;
            bool varShowRemarksParticular = false;
            int varOrganizationunitID = 0;
            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) == Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert("Please Provide Customer.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                return;
            }
            if (Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value) == Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert("Ledger Account not mapped with provided Customer.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Button));
                return;
            }
            varGLAccountID = Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value);
            varFromDate = DateTime.Now.AddDays(-365);
            varToDate = DateTime.Now;
            varCurrencyID = Convert.ToByte(cmbCurrency.SelectedValue);
            varChartofaccountID = Convert.ToInt32(objLogin_Information.LoginCompanyChartOfAccountID.ToString());
            varCompanyID = Convert.ToInt32(objLogin_Information.LoginCompanyID.ToString());

            WS_DentaSoft.WS_Reports objWS_Report;
            objWS_Report = new WS_DentaSoft.WS_Reports();

            varOrganizationunitID = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_acc_LedgerStatement.rpt"));
            if (objWS_Report.Ledger_Statement_Detail_Account_Activity_New(Session, this, myReportDocument,
            varSoftwareSubComponent, varReportTypeID, varShowPhaseWise, varIsConsolidated, varIsLedgerStatement, varNatureOfBusinessID, varNatureOfBusiness,
            varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varCurrencyID, varGLAccountGroupID,
            varGLAccountGroupCode, varGLAccountGroup, varGLAccountID, varGLAccountCode, varGLAccount, varSelectionType, varSelection, varFromDate, varToDate,
            varIsAccountGroup, varIsLedgerGroup, varIncludeZeroBalance, varIndividualPages, varDisplayInformationInLocalCurrency, varLedger_Stmt_Acct_ActyDataSetName,
            varLedger_Stmt_Acct_ActyTableName, varLedger_Stmt_Acct_ActyxmlText, varOrderBy, varShowRemarksParticular, varOrganizationunitID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnOpenGL);
                return;
            }

        }

        protected void btnBulkEmailSend_Click(object sender, EventArgs e)
        {
            btnSearch_Click(null, null);
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSearch.ID, false);

            if (ViewState["PP_TCustomerInvoice_DataSet"] != null)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                string FolderPath = string.Empty;
                string Directory = string.Empty;
                string varAllFile = AllfileISExists((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet));
                if (varAllFile == "")
                {
                    var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerInvoice);
                    string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

                    for (int i = 0; i < (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        DateTime varTransactionDate = Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["TransactionDate"]);
                        string varInvoiceNo = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["TransactionNumber"].ToString();

                        string varMergeFilePath = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["MergeFilePath"].ToString();
                       
                        if (varInvoiceNo.Trim().Contains("/") == false && varMergeFilePath == "")
                            {
                                //string varInvoiceNo = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["TransactionNumber"].ToString();
                                string varOU = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["OrganizationUnit"].ToString();
                                int varReferenceID = Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["ReferenceID"].ToString());
                                int varCustomerInvoiceID = Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["CustomerInvoiceID"].ToString());
                                int varCustomerBranchID = Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["CustomerBranchID"]);
                                int varCustomerID = Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["CustomerID"]);
                                //DateTime varTransactionDate = Convert.ToDateTime((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["TransactionDate"]);
                                Decimal varNetAmountINR = Convert.ToDecimal((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["NetAmountInINR"]);
                                int varInvoiceTypeID = Convert.ToInt32(cmbInvoice.SelectedValue);
                                int varOrganizationUnitID = Convert.ToInt32((ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["OrganizationUnitID"].ToString());
                                bool varIsManual = false;
                                string varCC_PhoneNo = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["CC_PhoneNo"].ToString();
                                string varCC_Email_ID = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["CC_Email_ID"].ToString();
                                string varCity = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["CityName"].ToString();

                                string OULegacyCode = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[i]["LegacyCode"].ToString();

                                bool varIsEmailSMSApplicable = true;
                                string varServerDirectory = string.Empty;
                                string varServerFolderPath = string.Empty;
                                string varPassword = Guid.NewGuid().ToString();

                                if (varInvoiceNo.Trim().Contains("/") == false)
                                {
                                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();


                                    if (Convert.ToInt32(cmbInvoice.SelectedValue == "" ? "0" : cmbInvoice.SelectedValue) == 5)
                                    {
                                        FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "WithoutPatient" + "/" + varInvoiceNo.ToString() + ".PDF";
                                        Directory = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "WithoutPatient";
                                    }
                                    else if (varOrganizationUnitID == 7 && objLogin_Information.LoginCompanyCode == "IDL")//City Wise- only for Mira Road OU in illusion company
                                    {
                                        FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varCity + "/" + varInvoiceNo.ToString() + ".PDF";
                                        Directory = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varCity;
                                    }
                                    else
                                    {
                                        //  FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + "Standard" + "/" + varCity + "/" + varInvoiceNo.ToString() + ".PDF";
                                        //  Directory = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + "Standard" + "/" + varCity;

                                        FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varInvoiceNo.ToString() + ".PDF";
                                        Directory = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard";
                                    }
                                    varServerFolderPath = FolderPath.Replace("~/Reports/Statements/", serverPhysicalFilePath);
                                    varServerDirectory = Directory.Replace("~/Reports/Statements/", serverPhysicalFilePath);


                                    varIsEmailSMSApplicable = objWS_ProductionPlanning.fn_check_EmailSMSApplicable(
                                       varCustomerID,
                                        (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, Convert.ToInt32(hdfOrganizationUnitID.Value), varCustomerBranchID);

                                    if (varIsEmailSMSApplicable == true)
                                    {
                                        BL_Common.Document_FilesDTO documentFilesDTO = new BL_Common.Document_FilesDTO();

                                        documentFilesDTO.DocumentID = 0;
                                        documentFilesDTO.VersionNumber = 1;
                                        documentFilesDTO.RelatedVersionID = 1;
                                        documentFilesDTO.RelatedVersionNumber = 1;
                                        documentFilesDTO.FolderId = (int)BL_Common.Common.Enum_FolderID.CustomerInvoice;
                                        documentFilesDTO.StatusID = 1;
                                        documentFilesDTO.Description = null;
                                        documentFilesDTO.FileName = varInvoiceNo.ToUpper();
                                        documentFilesDTO.VirtualFilePath = null;
                                        documentFilesDTO.PhysicalFilePath = varServerDirectory + "/";
                                        documentFilesDTO.CreatedBy = objLogin_Information.LoginUser;
                                        documentFilesDTO.CreatedOn = objLogin_Information.ServerDate;
                                        documentFilesDTO.LastUpdatedBy = objLogin_Information.LoginUser;
                                        documentFilesDTO.LastUpdatedOn = DateTime.Now;
                                        documentFilesDTO.IsDeleted = false;
                                        documentFilesDTO.PublishOn = DateTime.Now;
                                        documentFilesDTO.ExpirationOn = DateTime.Now;
                                        documentFilesDTO.FileSize = "0";
                                        documentFilesDTO.FileType = "PDF";
                                        documentFilesDTO.UploadedFileName = varInvoiceNo.ToUpper();
                                        documentFilesDTO.TransactionNumber = varInvoiceNo;
                                        Guid emailAttachmentID = Guid.NewGuid();
                                        documentFilesDTO.EmailAttachmentsID = emailAttachmentID;
                                        documentFilesDTO.IsManual = varIsManual;

                                        new BL_Common.Form_Common_Method().SaveDocumentFiles(documentFilesDTO);
                                        string varEmailIDPhoneNumber = "";
                                        varEmailIDPhoneNumber = objWS_ProductionPlanning.fn_Set_EmailSMSPhoneNo(
                                       varCustomerID,
                                        (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, varOrganizationUnitID, varCustomerBranchID);


                                        SendMail(emailAttachmentID, varCustomerID, varCustomerBranchID, varInvoiceNo, varOrganizationUnitID, varOU, varNetAmountINR, varEmailIDPhoneNumber, false, varCC_PhoneNo, varCC_Email_ID);
                                        SendSMS(varCustomerID, varCustomerBranchID, varInvoiceNo, varOrganizationUnitID, varOU, varTransactionDate, varNetAmountINR, varEmailIDPhoneNumber, varPassword);

                                    }
                                    objWS_ProductionPlanning.Dispose();

                                    if (objLogin_Information.NatureOfBusinessID != Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                                    {
                                    }
                                }
                            }
                       
                         
                       
                    }
                    ajxmngr.Alert("Emails Sent");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                else
                {
                    ajxmngr.Alert("These all Files are not Exists First Export : " + varAllFile);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
            }
        }
        private string AllfileISExists(DataSet NewDataSet)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string varTrueFalse = string.Empty;
            int varInvoiceTypeID = Convert.ToInt32(cmbInvoice.SelectedValue);
            string FolderPath = string.Empty;
            string Directory = string.Empty;
            string varServerFolderPath = string.Empty;
            string varServerDirectory = string.Empty;
            string varExistsFiles = "";



            var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerInvoice);
            string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

            int DocumentslocationID = Convert.ToInt32(serverFolderPath.Tables[0].Rows[0]["Documents_location"].ToString());
            string varFolderPath = serverFolderPath.Tables[0].Rows[0]["FolderPath"].ToString();
            string AzurePath = serverFolderPath.Tables[0].Rows[0]["AzurePath"].ToString();
            string ContainerName = serverFolderPath.Tables[0].Rows[0]["ContainerName"].ToString();
            string StorageConnectionString = serverFolderPath.Tables[0].Rows[0]["StorageConnectionString"].ToString();
            string AzurePathNEw = varFolderPath;



            for (int j = 0; j < NewDataSet.Tables[0].Rows.Count; j++)
            {
                int varOrganizationUnitID = Convert.ToInt32(NewDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[j]["OrganizationUnitID"].ToString());
                DateTime varTransactionDate = Convert.ToDateTime(NewDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[j]["TransactionDate"]);
                string varInvoiceNo = NewDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[j]["TransactionNumber"].ToString();
                string varCity = NewDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[j]["CityName"].ToString();
                string OULegacyCode = NewDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[j]["LegacyCode"].ToString();
                if (varInvoiceTypeID == 5)
                {
                    FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "WithoutPatient" + "/" + varInvoiceNo.ToString() + ".PDF";
                    Directory = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "WithoutPatient";
                    AzurePathNEw = AzurePathNEw + "/" + OULegacyCode + " / " + varTransactionDate.ToString("yyyy") + " / " + varTransactionDate.ToString("MMMM") + " / " + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "WithoutPatient";
                }
                else if (varOrganizationUnitID == 7 && objLogin_Information.LoginCompanyCode == "IDL")
                {
                    FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varCity + "/" + varInvoiceNo.ToString() + ".PDF";
                    Directory = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varCity;
                    AzurePathNEw = AzurePathNEw + "/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varCity;
                }
                else
                {
                    FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varInvoiceNo.ToString() + ".PDF";
                    Directory = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard";
                    AzurePathNEw = AzurePathNEw + "/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy") + "/" + "Standard";
                }

                varServerFolderPath = FolderPath.Replace("~/Reports/Statements/", serverPhysicalFilePath);
                varServerDirectory = Directory.Replace("~/Reports/Statements/", serverPhysicalFilePath);

                if (File.Exists(varServerFolderPath))
                {

                }
                else
                {
                    if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Azure_Location)
                    {
                        if (URLExists(BL_Common.AzureHelper.AzureCloudFileUristring(ContainerName, AzurePathNEw + "/" + varInvoiceNo.ToString() + ".PDF", StorageConnectionString)))
                        {

                        }
                        else
                        {
                            varExistsFiles += varInvoiceNo + ", ";
                        }
                    }
                    else
                    {
                        varExistsFiles += varInvoiceNo + ", ";
                    }
                }
            }
            return varExistsFiles;
        }

        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, txtInvoiceNo.Text, 0);
                grdAccountEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[0];
                grdCostCenterEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[1];
                DataTable table, table1;

                table = SQL_MyDataSet_Detail_Information.Tables[0];
                table1 = SQL_MyDataSet_Detail_Information.Tables[1];
                object sumObject, sumObject1, costCenterCredit, costCenterDebit;
                sumObject = table.Compute("Sum(LocalAmount)", "LocalAmount<0");
                sumObject1 = table.Compute("Sum(LocalAmount)", "LocalAmount>0");

                if (!string.IsNullOrEmpty(sumObject.ToString()))
                {
                    txtgrdTotalCreditAmount.Text = (Math.Round(Convert.ToDecimal(sumObject), 2)).ToString();
                }
                else
                {
                    txtgrdTotalCreditAmount.Text = "0.00";
                }

                if (!string.IsNullOrEmpty(sumObject1.ToString()))
                {
                    txtgrdTotalDebitAmount.Text = (Math.Round(Convert.ToDecimal(sumObject1), 2)).ToString();
                }
                else
                {
                    txtgrdTotalDebitAmount.Text = "0.00";
                }



                if (table1.Rows.Count != 0)
                {
                    costCenterCredit = table1.Compute("Sum(LocalAmount)", "LocalAmount<0");
                    costCenterDebit = table1.Compute("Sum(LocalAmount)", "LocalAmount>0");
                    if (!string.IsNullOrEmpty(costCenterCredit.ToString()))
                    {
                        txtgrdCostCenterCreditAmount.Text = Math.Round(Convert.ToDecimal(costCenterCredit.ToString() == "" ? "0" : costCenterCredit), 2).ToString();
                    }
                    else
                    {
                        txtgrdCostCenterCreditAmount.Text = "0.00";
                    }

                    if (!string.IsNullOrEmpty(costCenterDebit.ToString()))
                    {
                        txtgrdCostCenterDebitAmount.Text = Math.Round(Convert.ToDecimal(costCenterDebit.ToString() == "" ? "0" : costCenterDebit), 2).ToString();
                    }
                    else
                    {
                        txtgrdCostCenterDebitAmount.Text = "0.00";
                    }

                }
                grdAccountEffect.DataBind();
                grdCostCenterEffect.DataBind();
                tltpAccountEffect.Visible = true;
                tltpAccountEffect.Show();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }



        private void Get_Document_Amount(int varCustomerInvoiceID, int ReferenceID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();

                decimal varAmount = new WS_DentaSoft.WS_Finance().Get_document_amount(
                                  ((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice),
                                   Convert.ToInt32(ViewState["CustomerInvoiceID"].ToString() == "" ? "0" : ViewState["CustomerInvoiceID"].ToString()),
                                     Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? "0" : ViewState["ReferenceID"].ToString()), 0,
                                     Convert.ToDecimal(txtNetAmount.Text.ToString() == "" ? "0" : txtNetAmount.Text.ToString()),
                                     0, 0, 0, 0, 0, objLogin_Information.NullDate);

                txtBalanceAmount.Text = varAmount.ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }
        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //Check for Lock setup

            if (dtpInvoiceDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice), Convert.ToInt32(objLogin_Information.LoginUserID), dtpInvoiceDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                btnSave_Top.Enabled = false;
                dtpInvoiceDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
            //
        }

        protected void ImgBalanceAmount_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.PP_Check_Invoice_Reference(0, ((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice), txtInvoiceNo.Text.Trim());

                grdBalanceAmount.DataSource = ds;
                grdBalanceAmount.VirtualItemCount = ds.Tables[0].Rows.Count;
                grdBalanceAmount.CurrentPageIndex = 0;
                grdBalanceAmount.DataBind();
                tltpBalanceAmount.Show();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        protected void btnExportGST_Click(object sender, EventArgs e)
        {
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varErrorNumber = 0;

                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                {
                    varErrorNumber = BL_Common.Form_Common_Method.Insert_GSTAccountEffect(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice),
                                       ViewState["CustomerInvoiceID"].ToString() == "" ? 0 : Convert.ToInt32(ViewState["CustomerInvoiceID"]),
                                         ViewState["ReferenceID"].ToString() == "" ? 0 : Convert.ToInt32(ViewState["ReferenceID"]));

                    if (varErrorNumber == 0)
                    {
                        ajxmngr.Alert("GST has been added succesfully");
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        protected void btnSyncOutstanding_Click(object sender, EventArgs e)
        {
            try
            {
                long ViewID = 387070000063313954;
                var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Analytics/ViewData");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("postman-token", "6c934297-79cb-766a-0bc2-bd1ce60840f6");
                request.AddHeader("cache-control", "no-cache");
                request.AddHeader("Content-Type", "application/json");
                var body = @"{""ViewID"":" + Convert.ToInt64(ViewID) + @"}";
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                ajxmngr.Alert("Outstanding synced successfully");
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
    }
}