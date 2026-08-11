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
using System.Text.RegularExpressions;
using iTextSharp.text.pdf;
using iTextSharp.text;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TCustomerInvoice_ClientService : System.Web.UI.Page
    {

        //*** Replace PP_TCustomerInvoice With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TCustomerInvoice_ClientService = 0;
        //const byte pconstDataSet_Table_PP_MPriceList = 1;
        //const byte pconstDataSet_Table_PP_MAlloy = 2;

        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Finance objWS_Finance;
        int pvarDataSet_RowCounter;
        const string pconst_grdInvoiceInformation_Select = "Select";
        const string pconst_grdInvoiceInformation_CustomerServiceInvoiceDetailID = "CustomerServiceInvoiceDetailID";
        const string pconst_grdInvoiceInformation_ReferenceID = "ReferenceID";
        const string pconst_grdInvoiceInformation_CustomerServiceInvoiceID = "CustomerServiceInvoiceID";

        const string pconst_grdInvoiceInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdInvoiceInformation_RefDocID = "RefDocID";
        const string pconst_grdInvoiceInformation_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdInvoiceInformation_RefDocReferenceID = "RefDocReferenceID";

        const string pconst_grdInvoiceInformation_JobEntryID = "JobEntryID";
        const string pconst_grdInvoiceInformation_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdInvoiceInformation_JobEntryNo = "JobEntryNo";
        const string pconst_grdInvoiceInformation_JobEntryDate = "JobEntryDate";
        const string pconst_grdInvoiceInformation_JobEntryReferenceEntryNo = "JobEntryReferenceEntryNo";
        const string pconst_grdInvoiceInformation_Patient = "Patient";
        const string pconst_grdInvoiceInformation_DoctorID = "DoctorID";
        const string pconst_grdInvoiceInformation_DoctorCode = "DoctorCode@";
        const string pconst_grdInvoiceInformation_Doctor = "Doctor";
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
        const string pconst_grdInvoiceInformation_Remark1 = "Remark1";
        const string pconst_grdInvoiceInformation_Createdby = "Createdby";
        const string pconst_grdInvoiceInformation_CreationDate = "CreationDate";
        const string pconst_grdInvoiceInformation_ModifyBy = "ModifyBy";
        const string pconst_grdInvoiceInformation_ModificationDate = "ModificationDate";

        const string pconst_grdInvoiceInformation_AlloyID = "AlloyID";
        const string pconst_grdInvoiceInformation_ParentPriceListID = "ParentPriceListID";

        //********
        const int pconst_grdInvoiceInformation_ColIndex_Edit = 0;
        const int pconst_grdInvoiceInformation_ColIndex_Delete = 1;
        const int pconst_grdInvoiceInformation_ColIndex_Select = 2;
        const int pconst_grdInvoiceInformation_ColIndex_CustomerServiceInvoiceDetailID = 3;
        const int pconst_grdInvoiceInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdInvoiceInformation_ColIndex_CustomerServiceInvoiceID = 5;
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

        const string pconstDataSet_Table_PP_MPriceList_PriceListID = "PriceListID";
        const string pconstDataSet_Table_PP_MPriceList_JobEntryID = "JobEntryID";
        const string pconstDataSet_Table_PP_MPriceList_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconstDataSet_Table_PP_MPriceList_ProductID = "ProductID";
        const string pconstDataSet_Table_PP_MPriceList_PriceListEffectiveFrom = "PriceListEffectiveFrom";
        const string pconstDataSet_Table_PP_MPriceList_PriceListEffectiveTo = "PriceListEffectiveTo";
        const string pconstDataSet_Table_PP_MPriceList_UnitRate = "UnitRate";
        const string pconstDataSet_Table_PP_MPriceList_PricingFactor = "PricingFactor";
        const string pconstDataSet_Table_PP_MPriceList_RoundTypeID = "RoundTypeID";
        const string pconstDataSet_Table_PP_MPriceList_ActualRate = "ActualRate";
        const string pconstDataSet_Table_PP_MPriceList_FixedRate = "FixedRate";
        const string pconstDataSet_Table_PP_MPriceList_MinimumRate = "MinimumRate";
        const string pconstDataSet_Table_PP_MPriceList_MaximumRate = "MaximumRate";

        //******
        const string pconstDataSet_Table_PP_MAlloy_AlloyID = "AlloyID";
        const string pconstDataSet_Table_PP_MAlloy_JobEntryID = "JobEntryID";
        const string pconstDataSet_Table_PP_MAlloy_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconstDataSet_Table_PP_MAlloy_ProductID = "ProductID";
        const string pconstDataSet_Table_PP_MAlloy_AlloyEffectiveFrom = "AlloyEffectiveFrom";
        const string pconstDataSet_Table_PP_MAlloy_AlloyEffectiveTo = "AlloyEffectiveTo";
        const string pconstDataSet_Table_PP_MAlloy_Rate = "Rate";
        const string pconstDataSet_Table_PP_MAlloy_CurrencyID = "CurrencyID";

        //******
        const string pconst_grdInvoiceTCD_GroupTCDID = "GroupTCDID";
        const string pconst_grdInvoiceTCD_TCDID = "TCDID";
        const string pconst_grdInvoiceTCD_TCDCode = "TCDCode@";
        const string pconst_grdInvoiceTCD_TCD = "TCD";
        const string pconst_grdInvoiceTCD_TCD1 = "TCD1";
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
        const string pconst_grdInvoiceTCD_IsDocumentLevel = "IsDocumentLevel";
        const string pconst_grdInvoiceTCD_IsItemWise = "IsItemWise";
        const string pconst_grdInvoiceTCD_RoundTypeID = "RoundTypeID";
        const string pconst_grdInvoiceTCD_Remark = "Remark";

        const int pconst_grdInvoiceTCD_ColIndex_GroupTCDID = 0;
        const int pconst_grdInvoiceTCD_ColIndex_TCDID = 1;
        const int pconst_grdInvoiceTCD_ColIndex_TCDCode = 2;
        const int pconst_grdInvoiceTCD_ColIndex_TCD = 3;
        const int pconst_grdInvoiceTCD_ColIndex_TCD1 = 4;
        const int pconst_grdInvoiceTCD_ColIndex_Percentage = 5;
        const int pconst_grdInvoiceTCD_ColIndex_Amount = 6;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierID = 7;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierCode = 8;
        const int pconst_grdInvoiceTCD_ColIndex_Supplier = 9;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccountID = 10;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccountCode = 11;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccount = 12;
        const int pconst_grdInvoiceTCD_ColIndex_CommonGroupTCDDetailID = 13;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleSoftwareSubComponentID = 14;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleID = 15;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleReferenceID = 16;
        const int pconst_grdInvoiceTCD_ColIndex_Fixed = 17;
        const int pconst_grdInvoiceTCD_ColIndex_TCDTypeID = 18;
        const int pconst_grdInvoiceTCD_ColIndex_TCDBasisID = 19;
        const int pconst_grdInvoiceTCD_ColIndex_IsDocumentLevel = 20;
        const int pconst_grdInvoiceTCD_ColIndex_IsItemWise = 21;
        const int pconst_grdInvoiceTCD_ColIndex_RoundTypeID = 22;

        #endregion

        # region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationUnitCode.ErrorMessage = (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvInvoiceNo.ErrorMessage = (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvdtpInvoiceDate.ErrorMessage = (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvBillingBranchCode.ErrorMessage = (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvCustomer.ErrorMessage = (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();


                rqfvDeliveryMode.ErrorMessage = (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString();
                rqfvOutgoingcourier.ErrorMessage = (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString();
                rqfvOutgoingCourierAWBNo.ErrorMessage = (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                rqfvDeliveryBoyEMPCode.ErrorMessage = (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();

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
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet) == null ? null : (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet) == null ? null : (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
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

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["CustomerServiceInvoiceID"] = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CustomerServiceInvoiceID"].ToString();
                ViewState["ReferenceID"] = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                hdfOrganizationUnitID.Value = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                cmbNumberingType.Items.Clear();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                cmbNumberingType.SelectedValue = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                txtNumberingTypeDescription.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                cmbNumberingType.Enabled = false;
                Set_Numbering_System_ViewState();

                txtInvoiceNo.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                dtpInvoiceDate.SelectedDate = Convert.ToDateTime((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["Transactiondate"]);

                txtReferenceEntryNo.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["EntryDate"]);

                hdfCustomerID.Value = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomer.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["Customer"].ToString();

                txtCustomerCreditLimit.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CustomerCreditLimit"].ToString();
                txtInvoiceCreditLimit.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["InvoiceCreditLimit"].ToString();
                //txtOutStandingDueAmount.Text = "";

                txtCustomerCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;

                hdfBillingBranchID.Value = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CustomerBranchID"].ToString();
                txtBillingBranchCode.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"].ToString();
                txtBillingBranch.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CustomerBranch"].ToString();

                cmbDeliveryMode.SelectedValue = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["DeliveryModeID"].ToString();

                DeliveryModeChange();

                txtOutgoingCourierAWBNo.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["OutgoingCourierAWBNo"].ToString();
                hdfoutgoingcourierid.Value = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CourierID"].ToString();
                txtOutgoingcourier.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CourierCode"].ToString();
                txtOutgoingdescription.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["Courier"].ToString();

                hdfDeliveryBoyEMPID.Value = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["DeliveryBoyEmployeeID"].ToString();
                txtDeliveryBoyEMPCode.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["DeliveryBoyEmployeeCode"].ToString();
                txtDeliveryBoyEMP.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["DeliveryBoyEmployee"].ToString();

                hdfGroupTCDID.Value = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCD.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();

                txtTCDAmount.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["TCDAmount"].ToString();


                hdfSearchComponent.Value = "";
                if ((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["DueDate"] == DBNull.Value)
                {
                    dtpConsideredJobDueDate.SelectedDate = null;
                }
                else
                {
                    if (Convert.ToDateTime((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["DueDate"]) == objLogin_Information.NullDate)
                    {
                        dtpConsideredJobDueDate.SelectedDate = null;
                    }
                    else
                    {
                        dtpConsideredJobDueDate.SelectedDate = Convert.ToDateTime((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["DueDate"]);
                    }
                }

                txtRemarks.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                cmbCurrency.SelectedValue = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                cmbCurrency.Enabled = false;
                if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    txtExchangeRate.ReadOnly = true;
                }
                else
                {
                    txtExchangeRate.ReadOnly = false;
                }
                txtExchangeRate.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();
                //*** Screen wise changes

                lblCreatedBy.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord_Top.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows.Count.ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows.Count.ToString();

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerServiceInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false);
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, false);
                // Set_Invoice_TCD();
                if (Session["Common_Invoice_TCD_DataSet"] != null)
                {
                    objWS_General = new WS_DentaSoft.WS_General();
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
                    //txtTCDAmount.Text = objWS_General.Compute_Net_Amount((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
                }
                else
                {
                    // txtTCDAmount.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                txtNetAmount.Text = (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)).ToString();



                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);

                ActivateRelatedButtons();//Srinivas

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, txtInvoiceNo, txtInvoiceNo.ID, imgbtnInvoiceNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtEmergencyGroupTCDCode, txtEmergencyGroupTCDCode.ID, imgbtnEmergencyGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtBranchCode, txtBranchCode.ID, imgbtnBranchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtBillingBranchCode, txtBillingBranchCode.ID, imgbtnBillingBranchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtReferenceCustomerCode, txtReferenceCustomerCode.ID, imgbtnReferenceCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtImpressionNo, txtImpressionNo.ID, imgbtnImpressionNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtOutgoingcourier, txtOutgoingcourier.ID, imgbtnCourier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliveryBoyEMPCode, txtDeliveryBoyEMPCode.ID, imgbtnDeliveryBoyEMP.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, hlnkHelp);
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
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliveryMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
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
                Sql_MyDataSet = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtInvoiceNo.Text.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["Transactiondate"] = dtpInvoiceDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"] = txtReferenceEntryNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CustomerID"] = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomer.Text.Trim();


                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["DueDate"] = Convert.ToDateTime(dtpConsideredJobDueDate.SelectedDate == null ? objLogin_Information.NullDate : dtpConsideredJobDueDate.SelectedDate);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim());

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CustomerBranchID"] = Convert.ToInt32(hdfBillingBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBillingBranchID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"] = txtBillingBranchCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CustomerBranch"] = txtBillingBranch.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["DeliveryModeID"] = Convert.ToByte(cmbDeliveryMode.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["OutgoingCourierAWBNo"] = txtOutgoingCourierAWBNo.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CourierID"] = Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfoutgoingcourierid.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CourierCode"] = txtOutgoingcourier.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["Courier"] = txtOutgoingdescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["DeliveryBoyEmployeeID"] = Convert.ToInt32(hdfDeliveryBoyEMPID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDeliveryBoyEMPID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["DeliveryBoyEmployeeCode"] = txtDeliveryBoyEMPCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["DeliveryBoyEmployee"] = txtDeliveryBoyEMP.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCD.Text.Trim();

                //*** Screen wise changes
                Sql_MyDataSet.AcceptChanges();
                Session["PP_TCustomerInvoice_ClientService_DataSet"] = Sql_MyDataSet;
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
                SQL_MyDataSet_Detail_Information = (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet);
                for (int i = 0; i < grdInvoiceInformation.Items.Count; i++)
                {
                    // no need for this calculation
                    //decimal varAlloyRate = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyRate]) * Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyWeight] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyWeight]));

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_Select] = (grdInvoiceInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_UnitRate] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyWeight] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyRate] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_AlloyRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_AlloyRate].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_TotalPrice] = Math.Round((Convert.ToDecimal((grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text)), 2);// + varAlloyRate), 2);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_Remark] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_Remark].Controls[0] as TextBox).Text;
                    varTotalPrice = varTotalPrice + Math.Round((Convert.ToDecimal((grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text)), 2);// + varAlloyRate), 2);
                }
                txtGrossAmount.Text = varTotalPrice.ToString();
                SQL_MyDataSet_Detail_Information.AcceptChanges();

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
            SQL_MyDataSet_Detail_Information = Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet;
            if (SQL_MyDataSet_Detail_Information != null)
            {
                for (int i = 0; i < grdInvoiceInformation.MasterTableView.Items.Count; i++)
                {
                    (grdInvoiceInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_Select]);
                }
            }
        }

        protected void grdInvoiceInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            Update_Into_Detail_DataSet();
            Get_Base_Amount();
        }

        protected void grdInvoiceInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                if (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] != null)
                {
                    foreach (DataRow row in (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[0].Rows)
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
                if (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] != null)
                {
                    foreach (DataRow row in (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[0].Rows)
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
            Get_Base_Amount();
        }

        protected void Get_Base_Amount()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet;
            decimal varTotalBaseAmount = 0;
            if ((Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[0].Rows.Count != 0)
            {
                for (int i = 0; i < (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean((Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[i][pconst_grdInvoiceInformation_Select]) == true)
                    {
                        varTotalBaseAmount = varTotalBaseAmount + Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalPrice"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalPrice"]), 2);
                    }
                }
            }

            txtGrossAmount.Text = varTotalBaseAmount.ToString();

            if (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) != 0)
            {
                txtNetAmount.Text = (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)).ToString();
            }
            else
            {
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtNetAmount.Text = "";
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                ViewState["CustomerServiceInvoiceID"] = 0;
                cmbNumberingType.Enabled = true;
                //cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //txtNumberingTypeDescription.Text = "";
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    Set_Default_OU_Value();
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                }
                else
                {
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                }

                chkIncludeJobOfSisterConcern.Checked = false;

                cmbNumberingType.Enabled = true;
                //cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //txtNumberingTypeDescription.Text = "";
                hdfInvoiceno.Value = "";
                txtInvoiceNo.Text = "";
                txtReferenceEntryNo.Text = "";
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";

                txtCustomerCode.ReadOnly = false;
                imgbtnCustomer.Enabled = true;

                hdfBillingBranchID.Value = "";
                txtBillingBranchCode.Text = "";
                txtBillingBranch.Text = "";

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



                txtNetAmount.Text = "";
                txtExchangeRate.Text = "";
                txtExchangeRate.ReadOnly = false;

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
                cmbDeliveryMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfDeliveryBoyEMPID.Value = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                hdfoutgoingcourierid.Value = "";
                txtOutgoingcourier.Text = "";
                txtOutgoingdescription.Text = "";
                txtOutgoingCourierAWBNo.Text = "";

                dtpJobUptoDate.SelectedDate = null;
                txtTrackingno.Text = "";
                hdfBranchID.Value = "";
                txtBranchCode.Text = "";
                txtBranchDescription.Text = "";
                txtImpressionNo.Text = "";
                chkIncludeJobOfSisterConcern.Checked = false;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCD.Text = "";

                btnGetDetails.Enabled = true;
                DeliveryModeChange();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_TCustomerInvoice_ClientService_DataAdapter"] = null;
                Session["PP_TCustomerInvoice_ClientService_DataSet"] = null;

                Session["PP_TCustomerInvoice_ClientService_Detail_DataSet_Original"] = null;

                set_Link_Button_Information();//srinivas
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerServiceInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false);
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);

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
                    Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TCustomerInvoice_ClientService_Detail_DataSet_Original"] = (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varCustomerInvoiceID == 0 && varGetDetail == false)
                {
                    (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    Session["PP_TCustomerInvoice_ClientService_Detail_DataSet_Original"] = (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varGetDetail == true)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //*** Screen wise changes for parameter                                                                                            
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TCustomerInvoice_ClientService_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, varReferenceID, varCustomerInvoiceID, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), true, Convert.ToDateTime(dtpJobUptoDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobUptoDate.SelectedDate), Convert.ToInt32(hdfImpressionNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNo.Value), Convert.ToInt32(hdfImpressinReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressinReferenceID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value), txtTrackingno.Text.Trim(), chkIncludeJobOfSisterConcern.Checked);
                    Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    // Set_Grid_Total_Price();Commented coz Total Price calculation is done in backend as we are taking the UnitRate from JobEntry
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //*** Screen wise changes for parameter                    
                    //SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TCustomerInvoice_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, varReferenceID, varCustomerInvoiceID, false, Convert.ToDateTime(dtpJobUptoDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobUptoDate.SelectedDate), 0, 0, 0, 0, 0, "", 0, chkIncludeJobOfSisterConcern.Checked);
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TCustomerInvoice_ClientService_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, varReferenceID, varCustomerInvoiceID, 0, false, Convert.ToDateTime(dtpJobUptoDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobUptoDate.SelectedDate), 0, 0, 0, 0, "", chkIncludeJobOfSisterConcern.Checked);

                    Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TCustomerInvoice_ClientService_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdInvoiceInformation.VirtualItemCount = (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows.Count;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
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
                    grdInvoiceInformation.DataSource = (DataSet)Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"];
                    grdInvoiceInformation.VirtualItemCount = (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    Get_Base_Amount();
                    grdInvoiceInformation.Rebind();
                    ViewState["InvoiceInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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

            try
            {
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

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
                Get_Base_Amount();

                if (Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text) == 0)
                {
                    ajxmngr.Alert((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (Convert.ToDecimal(txtCustomerCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCustomerCreditLimit.Text) != 0)
                //{
                //    if (Convert.ToDecimal(txtInvoiceCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtInvoiceCreditLimit.Text) != 0)
                //    {
                //        if (Convert.ToDecimal(txtInvoiceCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtInvoiceCreditLimit.Text) < Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text))
                //        {
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //        if (Convert.ToDecimal(txtOutStandingDueAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtOutStandingDueAmount.Text) != 0)
                //        {
                //            if (Convert.ToDecimal(txtOutStandingDueAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtOutStandingDueAmount.Text) + Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) > Convert.ToDecimal(txtCustomerCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCustomerCreditLimit.Text))
                //            {
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //    }
                //    else
                //    {
                //        if (Convert.ToDecimal(txtCustomerCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCustomerCreditLimit.Text) < Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text))
                //        {
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}


                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService], pconst_grdInvoiceInformation_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }




                DataSet My_DataSet_CustomerInvoice = (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet);
                DataTable My_DataTable_CustomerInvoice = My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService];
                //Commented coz Total Price calculation is done in backend as we are taking the UnitRate from JobEntry
                /*DataTable My_DataTable_PriceList = My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_MPriceList];
                DataTable My_DataTable_Alloy = My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_MAlloy];

                DataRow[] My_DataRow_PriceList;

                for (int i = 0; i < My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[i][pconst_grdInvoiceInformation_Select]) == true)
                    {
                        if (Convert.ToDecimal(My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[i][pconst_grdInvoiceInformation_UnitRate]) != 0)
                        {
                            My_DataRow_PriceList = My_DataTable_PriceList.Select(pconstDataSet_Table_PP_MPriceList_JobEntryID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_JobEntryID]) +
                            " and " + pconstDataSet_Table_PP_MPriceList_JobEntryReferenceID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_JobEntryReferenceID]) +
                            " and " + pconstDataSet_Table_PP_MPriceList_ProductID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_ProductID]) +
                            " and '" + Convert.ToDateTime(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_JobEntryDate]) + "' >= PriceListEffectiveFrom and ('" + Convert.ToDateTime(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_JobEntryDate]) + "' <= isnull(PriceListEffectiveTo,'" + objLogin_Information.NullDate + "') or isnull(PriceListEffectiveTo,'" + objLogin_Information.NullDate + "') = '" + objLogin_Information.NullDate + "')");//                          
                            if (My_DataRow_PriceList.Length > 0)
                            {
                                if (Convert.ToBoolean(My_DataRow_PriceList[0]["FixedRate"] == DBNull.Value ? false : My_DataRow_PriceList[0]["FixedRate"]) == false)
                                {

                                    if (My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MinimumRate] != DBNull.Value && My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate] != DBNull.Value)
                                    {
                                        if (Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MinimumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MinimumRate]) == 0)
                                        {
                                            if (Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate]) != 0)
                                            {
                                                if (Convert.ToDecimal(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_UnitRate]) > Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate]))
                                                {
                                                    ajxmngr.Alert((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdInvoiceInformation, i, pconst_grdInvoiceInformation_UnitRate);
                                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate]) == 0)
                                            {
                                                if (Convert.ToDecimal(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_UnitRate]) < Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MinimumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MinimumRate]))
                                                {
                                                    ajxmngr.Alert((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdInvoiceInformation, i, pconst_grdInvoiceInformation_UnitRate);
                                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                                }
                                            }
                                            else if (Convert.ToDecimal(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_UnitRate]) < Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MinimumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MinimumRate]) || Convert.ToDecimal(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_UnitRate]) > Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_MaximumRate]))
                                            {
                                                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdInvoiceInformation, i, pconst_grdInvoiceInformation_UnitRate);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        //else
                        //{
                        //    ajxmngr.Alert((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                        //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdInvoiceInformation, i, pconst_grdInvoiceInformation_UnitRate);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                    }
                }*/
                // account checking for SALE ACCOUNT EFFECT


                if (My_DataSet_CustomerInvoice.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < My_DataSet_CustomerInvoice.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(My_DataSet_CustomerInvoice.Tables[0].Rows[i][pconst_grdInvoiceInformation_Select]) == false && Convert.ToInt32(My_DataSet_CustomerInvoice.Tables[0].Rows[i][pconst_grdInvoiceInformation_CustomerServiceInvoiceDetailID]) != 0)
                        {
                            int varJobEntryID, varJobEntryreferenceID;
                            varJobEntryID = Convert.ToInt32(My_DataSet_CustomerInvoice.Tables[0].Rows[i][pconst_grdInvoiceInformation_JobEntryID]);
                            varJobEntryreferenceID = Convert.ToInt32(My_DataSet_CustomerInvoice.Tables[0].Rows[i][pconst_grdInvoiceInformation_JobEntryReferenceID]);
                            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                            if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService,
                                varJobEntryID, varJobEntryreferenceID, 1) == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReferenceExisNotAllowed]["Description"].ToString());
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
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
                    ajxmngr.Alert((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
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
                    ajxmngr.Alert((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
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

        //private void Set_Grid_Total_Price()
        //{
        //    DataSet My_DataSet_CustomerInvoice = (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet);
        //    DataTable My_DataTable_CustomerInvoice = My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService];
        //    DataTable My_DataTable_PriceList = My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_MPriceList];
        //    DataTable My_DataTable_Alloy = My_DataSet_CustomerInvoice.Tables[pconstDataSet_Table_PP_MAlloy];

        //    DataRow[] My_DataRow_PriceList;
        //    DataRow[] My_DataRow_Alloy;

        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //    for (int i = 0; i < (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows.Count; i++)
        //    {
        //        decimal varUnitRate = 0;
        //        My_DataRow_PriceList = My_DataTable_PriceList.Select(pconstDataSet_Table_PP_MPriceList_JobEntryID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_JobEntryID]) +
        //        " and " + pconstDataSet_Table_PP_MPriceList_JobEntryReferenceID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_JobEntryReferenceID]) +
        //        " and " + pconstDataSet_Table_PP_MPriceList_ProductID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_ProductID]) +
        //      // " and '" + Convert.ToDateTime(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_JobEntryDate]) + "' >= PriceListEffectiveFrom and ('" + Convert.ToDateTime(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_JobEntryDate]) + "' <= isnull(PriceListEffectiveTo,'" + objLogin_Information.NullDate + "') or isnull(PriceListEffectiveTo,'" + objLogin_Information.NullDate + "') = '" + objLogin_Information.NullDate + "')");//                          
        //        " and '" + Convert.ToDateTime(dtpInvoiceDate.SelectedDate) + "' >= PriceListEffectiveFrom and ('" + Convert.ToDateTime(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_JobEntryDate]) + "' <= isnull(PriceListEffectiveTo,'" + objLogin_Information.NullDate + "') or isnull(PriceListEffectiveTo,'" + objLogin_Information.NullDate + "') = '" + objLogin_Information.NullDate + "')");//                          
        //        if (My_DataRow_PriceList.Length > 0)
        //        {
        //            varUnitRate = Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_UnitRate] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_UnitRate]) * Convert.ToDecimal(My_DataTable_CustomerInvoice.Rows[i]["Unit"]);
        //            ViewState["UnitRate"] = My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_UnitRate];
        //            My_DataTable_CustomerInvoice.Rows[i]["UnitRate"] = Convert.ToDecimal(My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_UnitRate] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow_PriceList[0][pconstDataSet_Table_PP_MPriceList_UnitRate]);
        //        }
        //        My_DataRow_Alloy = My_DataTable_Alloy.Select(pconstDataSet_Table_PP_MAlloy_JobEntryID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_JobEntryID]) +
        //            " and " + pconstDataSet_Table_PP_MAlloy_JobEntryReferenceID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_JobEntryReferenceID]) +
        //            " and " + pconstDataSet_Table_PP_MAlloy_ProductID + "=" + Convert.ToInt32(My_DataTable_CustomerInvoice.Rows[i][pconstDataSet_Table_PP_MPriceList_ProductID]) +
        //            " and '" + Convert.ToDateTime(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_JobEntryDate]) + "' >= AlloyEffectiveFrom and ('" + Convert.ToDateTime(My_DataTable_CustomerInvoice.Rows[i][pconst_grdInvoiceInformation_JobEntryDate]) + "' <= isnull(AlloyEffectiveTo,'" + objLogin_Information.NullDate + "') or isnull(AlloyEffectiveTo,'" + objLogin_Information.NullDate + "') = '" + objLogin_Information.NullDate + "' " +
        //            " and currencyID = '" + cmbCurrency.SelectedValue + "')");
        //        if (My_DataRow_Alloy.Length > 0)
        //        {
        //            My_DataTable_CustomerInvoice.Rows[i]["AlloyRate"] = My_DataRow_Alloy[0][pconstDataSet_Table_PP_MAlloy_Rate].ToString();
        //            My_DataTable_CustomerInvoice.Rows[i]["TotalPrice"] = Convert.ToDecimal((Convert.ToDecimal(My_DataTable_CustomerInvoice.Rows[i]["AlloyRate"]) * Convert.ToDecimal(My_DataTable_CustomerInvoice.Rows[i]["AlloyWeight"])) + varUnitRate);
        //        }
        //        else
        //        {
        //            My_DataTable_CustomerInvoice.Rows[i]["TotalPrice"] = Math.Round(varUnitRate, 2).ToString();
        //        }
        //    }
        //    Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] = My_DataSet_CustomerInvoice;

        //}

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent

                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Set_Validator_Error_Message();
                    Fill_Combo();
                    ViewState["FixedRate"] = false;
                    ViewState["ScreenInEditMode"] = false;

                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["CustomerServiceInvoiceID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = true;
                    }
                    else
                    {
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;
                    }

                    Set_Operation_Button();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    set_Link_Button_Information();//srinivas
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerServiceInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, false);

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceInformation, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, null);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    ViewState["InvoiceInformation_Edit_Row"] = true;
                    if (objLogin_Information.LoginUserID == 1)
                    {
                        btnExport.Visible = true;
                        btnExport_Top.Visible = true;
                    }
                    //French Language - 24/10/2017
                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTCustomerInvoice_ClientService);
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmTCustomerInvoice_ClientService, 3056, 4, "", "labguru", "Common_I18N_New", 0);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        string varCustomerInvoiceTransactionNumber;
                        int varCustomerInvoiceID;
                        int varCustomerInvoiceReferenceID;

                        int varError_Number = 0;

                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        try
                        {
                            //$$$ If Screen is in edit mode then update record
                            //DateTime varInvoiceuptoDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate).AddDays(Convert.ToDouble(hdfduedays.Value));

                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                                //*** Screen wise changes for parameters
                                //ajit
                                varError_Number = objWS_ProductionPlanning.PP_TCustomerInvoice_ClientService_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, Convert.ToInt32((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["CustomerServiceInvoiceID"].ToString()),
                                    Convert.ToInt32((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString()),
                                    txtInvoiceNo.Text, Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate), txtReferenceEntryNo.Text,
                                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt32(hdfBillingBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBillingBranchID.Value), Convert.ToByte(cmbDeliveryMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliveryMode.SelectedValue), Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfoutgoingcourierid.Value), txtOutgoingCourierAWBNo.Text, Convert.ToInt32(hdfDeliveryBoyEMPID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDeliveryBoyEMPID.Value), 0,
                                   Convert.ToInt32((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString()),
                                    Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), 0,
                                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                   Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text), Convert.ToDateTime(dtpConsideredJobDueDate.SelectedDate == null ? objLogin_Information.NullDate : dtpConsideredJobDueDate.SelectedDate),
                                Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text),
                                        Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text),
                                        Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text),

                                txtRemarks.Text, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), ((DataSet)Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"]), (Session["Common_Invoice_TCD_DataSet"] as DataSet));

                                //$$$ If update into database is sucessful
                                if (varError_Number == 0)
                                {
                                    //$$$ If insert into dataset is sucessful
                                    if (Update_Into_DataSet() == true)
                                    {
                                        Set_Control_Value_From_DataSet();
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
                                //ajit
                                varError_Number = objWS_ProductionPlanning.PP_TCustomerInvoice_ClientService_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, Convert.ToByte(objLogin_Information.LoginRoleTypeID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginReferenceID, objLogin_Information.LoginLanguageID, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtInvoiceNo.Text, Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfBillingBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBillingBranchID.Value), Convert.ToByte(cmbDeliveryMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliveryMode.SelectedValue), Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfoutgoingcourierid.Value), txtOutgoingCourierAWBNo.Text, Convert.ToInt32(hdfDeliveryBoyEMPID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDeliveryBoyEMPID.Value),
                                0,
                                Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                                0, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text), Convert.ToDateTime(dtpConsideredJobDueDate.SelectedDate == null ? objLogin_Information.NullDate : dtpConsideredJobDueDate.SelectedDate),
                               Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text),
                                        Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text),
                                        Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text),
                                         txtRemarks.Text, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), ((DataSet)Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"]), (Session["Common_Invoice_TCD_DataSet"] as DataSet), out varCustomerInvoiceTransactionNumber, out varCustomerInvoiceID, out varCustomerInvoiceReferenceID);


                                if (varError_Number == 0)
                                {
                                    //ViewState["InvoiceNo"] = varCustomerInvoiceTransactionNumber;
                                    //BL_Common.Error_Message.ShowConfirm((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                    //ViewState["ConfirmationPostBack_Save"] = true;


                                    ViewState["InvoiceNo"] = varCustomerInvoiceTransactionNumber;
                                    ViewState["CustomerServiceInvoiceID"] = varCustomerInvoiceID;
                                    ViewState["ReferenceID"] = varCustomerInvoiceReferenceID;
                                    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                    ViewState["ConfirmationPostBack_Save"] = true;
                                    return;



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
                            //$$$ If Screen is in edit mode
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                ajxmngr.Alert(ex.Message);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                            //$$$ If Screen is in insert mode
                            else
                            {
                                ajxmngr.Alert(ex.Message);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                            ViewState["ConfirmationPostBack_Save"] = false;
                        }
                        finally
                        {
                            objWS_ProductionPlanning = null;
                        }
                    }
                }

            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //ajit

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
                    SearchResult = objWS_ProductionPlanning.PP_TCustomerInvoice_ClientService_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtInvoiceNo.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, 0, objLogin_Information.NullDate, 0, 0, "", 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_ProductionPlanning.PP_TCustomerInvoice_ClientService_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt16(objLogin_Information.LoginUserID), Convert.ToInt32(hdfInvoiceno.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInvoiceno.Value), objLogin_Information.LoginReferenceID,
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtInvoiceNo.Text.Trim(), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, 0,
                        Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                        Convert.ToDateTime(dtpJobUptoDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobUptoDate.SelectedDate), Convert.ToByte(cmbDeliveryMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliveryMode.SelectedValue), Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfoutgoingcourierid.Value), txtOutgoingCourierAWBNo.Text, Convert.ToInt32(hdfDeliveryBoyEMPID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDeliveryBoyEMPID.Value), txtRemarks.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter,
                        Convert.ToDateTime(dtpStartDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartDate.SelectedDate),
                        Convert.ToDateTime(dtpEndDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndDate.SelectedDate)
                        );
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_TCustomerInvoice_ClientService_DataSet"] = Sql_MyDataSet;
                    Session["PP_TCustomerInvoice_ClientService_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    set_Link_Button_Information();//srinivas
                    btnGetDetails.Enabled = false;
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)Session["PP_TCustomerInvoice_ClientService_DataSet"];

                    //Sql_MyDataSet = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet);
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows.Count;
                    int varDeletedCustomerInvoiceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[(int)ViewState["DataSet_RowCounter"]]["CustomerServiceInvoiceID"]);
                    int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);

                    //$$$ If delete from dataset is successful
                    if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService,
                      varDeletedCustomerInvoiceID, varDeletedReferenceID, 0) == false)
                    {

                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_ProductionPlanning.PP_TCustomerInvoice_ClientService_Delete(varDeletedCustomerInvoiceID, varDeletedReferenceID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["PP_TCustomerInvoice_ClientService_DataSet"] = Sql_MyDataSet;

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
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReferenceExisNotAllowed]["Description"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void grdInvoiceInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceInformation.DataSource = (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService];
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
                (item[pconst_grdInvoiceInformation_Unit].Controls[0] as RadNumericTextBox).ReadOnly = true;

                (item[pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdInvoiceInformation_Unit].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).ReadOnly = true;

                //if ((Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows.Count != 0)
                //{
                //    if ((Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows.Count > e.Item.ItemIndex)
                //    {
                //        if (Convert.ToBoolean((Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[e.Item.ItemIndex]["FixedRate"]) == true)
                //        {
                //            ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                //        }
                //        else
                //        {
                //            ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
                //        }

                //        if (Convert.ToDecimal((Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[0].Rows[e.Item.ItemIndex]["PriceListPrice"]) > Convert.ToDecimal((Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[0].Rows[e.Item.ItemIndex]["UnitRate"]))
                //        {
                //            ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).BackColor = System.Drawing.Color.Red;
                //        }
                //        else if (Convert.ToDecimal((Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[0].Rows[e.Item.ItemIndex]["PriceListPrice"]) < Convert.ToDecimal((Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[0].Rows[e.Item.ItemIndex]["UnitRate"]))
                //        {
                //            ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).BackColor = System.Drawing.Color.Green;
                //        }
                //    }
                //    else
                //    {
                //        ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
                //    }
                //}
                //else
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
                //}

                if (Convert.ToDecimal((Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + item.ItemIndex]["AlloyRate"]) == Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                }
            }
            if (e.Item is GridCommandItem)
            {
                //((e.Item as GridCommandItem).FindControl("lblFixedColumnText") as Label).Text = "Selected Impression No.:";
                //Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                //hdfItemCommandLabelName.Value = pconst_grdInvoiceInformation_JobEntryNo + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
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
                if (((varMoveToRecordCounter + 1) <= (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TCustomerInvoice_ClientService_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_TCustomerInvoice_ClientService_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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

                if (dtpJobUptoDate.SelectedDate != null && dtpJobUptoDate.SelectedDate > dtpInvoiceDate.SelectedDate)
                {
                    ajxmngr.Alert("Job upto date should be less than or equal to Invoice Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobUptoDate);
                    return;
                }

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerServiceInvoiceID"]), objLogin_Information.LoginReferenceID, false, true);

                if (((DataSet)Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"]).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows.Count == 0)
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
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
            }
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
            if (grdInvoiceInformation.Items.Count > 0 && hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                ViewState["OrganizationUnit"] = txtOrganizationUnitCode.Text;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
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
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, txtInvoiceNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNo.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtInvoiceNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtInvoiceNo.Text.Trim(), txtTrackingno.Text.Trim(), 0, 0, 0, 0);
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
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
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
                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString();
                hdfEmergencyGroupTCDID.Value = My_DataRow["EmergencyGroupTCDID"].ToString();
                txtEmergencyGroupTCDCode.Text = My_DataRow["EmergencyGroupTCDCode"].ToString();
                txtEmergencyGroupTCD.Text = My_DataRow["EmergencyGroupTCD"].ToString();
                txtCustomerCreditLimit.Text = My_DataRow["CustomerCreditLimit"].ToString();
                txtInvoiceCreditLimit.Text = My_DataRow["SingleInvoiceCreditLimit"].ToString();

                hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();

                if (My_DataRow["Description"].ToString() == "")
                {
                    ViewState["Customer"] = txtCustomerCode.Text;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else
                {
                    if (new BL_Common.Form_Common_Method().Check_PP_MCustomer_BlockDelivery(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value)))
                    {
                        ajxmngr.Alert("Customer is blocked for delivery(CSI) kindly contact admin.");
                        hdfCustomerID.Value = "";
                        txtCustomerCode.Text = "";
                        txtCustomer.Text = "";
                        hdfBillingBranchID.Value = "";
                        txtBillingBranchCode.Text = "";
                        txtBillingBranch.Text = "";
                        cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        cmbCurrency.Enabled = true;
                        hdfEmergencyGroupTCDID.Value = "";
                        txtEmergencyGroupTCDCode.Text = "";
                        txtEmergencyGroupTCD.Text = "";
                        txtCustomerCreditLimit.Text = "";
                        txtInvoiceCreditLimit.Text = "";
                        hdfGroupTCDID.Value = "";
                        txtGroupTCDCode.Text = "";
                        txtGroupTCD.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                        return;
                    }
                    if (txtBillingBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                    }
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
                //if (hdfduedays.Value != "" && dtpInvoiceDate.SelectedDate != null)
                //{
                //    dtpConsideredJobDueDate.SelectedDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInvoiceDate.SelectedDate)).AddDays(Convert.ToDouble(hdfduedays.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfduedays.Value));
                //}
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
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
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }
        protected void txtReferenceCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (grdInvoiceInformation.Items.Count > 0 && hdfReferenceCustomerID.Value != "")
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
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
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                    }
                }
                else
                {
                    txtReferenceCustomerCode.Text = "";
                    ajxmngr.Alert((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
            }
            else
            {
                txtReferenceCustomerCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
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

                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            }
            else
            {
                txtBranchCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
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
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        //protected void txtUnitGrid_TextChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;

        //    if ((Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows.Count != 0)
        //    {
        //        if (Convert.ToBoolean((Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex]["FixedRate"] == DBNull.Value ? false : (Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex]["FixedRate"]) == false)
        //        {
        //            if ((Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MinimumRate] != DBNull.Value && (Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate] != DBNull.Value)
        //            {
        //                if (Convert.ToDecimal((Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MinimumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MinimumRate]) == 0)
        //                {
        //                    if (Convert.ToDecimal((Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate]) != 0)
        //                    {
        //                        if (Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text) > Convert.ToDecimal((Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate]))
        //                        {
        //                            (sender as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //                            ajxmngr.Alert((Session["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
        //                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadNumericTextBox));
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    if (Convert.ToDecimal((Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate]) == 0)
        //                    {
        //                        if (Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text) < Convert.ToDecimal((Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MinimumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MinimumRate]))
        //                        {
        //                            (sender as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //                            ajxmngr.Alert((Session["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
        //                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadNumericTextBox));
        //                        }
        //                    }
        //                    else if (Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text) < Convert.ToDecimal((Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MinimumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MinimumRate]) || Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text) > Convert.ToDecimal((Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_MaximumRate]))
        //                    {
        //                        (sender as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //                        ajxmngr.Alert((Session["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
        //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadNumericTextBox));
        //                    }
        //                }
        //            }
        //            decimal varAlloyRate = Convert.ToDecimal((Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[varGridEditableItem.ItemIndex][pconst_grdInvoiceInformation_AlloyRate]) * Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text);
        //            (varGridEditableItem[pconst_grdInvoiceInformation_TotalPrice].Controls[0] as RadNumericTextBox).Text = Convert.ToString((Convert.ToDecimal(Convert.ToDecimal((sender as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (sender as RadNumericTextBox).Text) * Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_Unit].Controls[0] as RadNumericTextBox).Text))) + varAlloyRate);
        //            (Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_UnitRate] = (sender as RadNumericTextBox).Text;
        //            (Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[varGridEditableItem.ItemIndex][pconst_grdInvoiceInformation_AlloyWeight] = (varGridEditableItem[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text;
        //            Update_Into_Detail_DataSet();
        //            Get_Base_Amount();
        //        }
        //    }
        //    else
        //    {
        //        decimal varAlloyRate = Convert.ToDecimal((Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[varGridEditableItem.ItemIndex][pconst_grdInvoiceInformation_AlloyRate]) * Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text);
        //        (varGridEditableItem[pconst_grdInvoiceInformation_TotalPrice].Controls[0] as RadNumericTextBox).Text = Convert.ToString((Convert.ToDecimal(Convert.ToDecimal((sender as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (sender as RadNumericTextBox).Text) * Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_Unit].Controls[0] as RadNumericTextBox).Text))) + varAlloyRate);
        //        (Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_UnitRate] = (sender as RadNumericTextBox).Text;
        //        (Session["PP_TCustomerInvoice_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[varGridEditableItem.ItemIndex][pconst_grdInvoiceInformation_AlloyWeight] = (varGridEditableItem[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text;
        //        Update_Into_Detail_DataSet();
        //        Get_Base_Amount();
        //    }
        //}

        protected void txtWeightGrid_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
            decimal varUnitRate = Convert.ToDecimal((varGridEditableItem[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text) * Convert.ToDecimal((Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[varGridEditableItem.ItemIndex][pconst_grdInvoiceInformation_Unit]);
            (varGridEditableItem[pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text = Convert.ToString((Convert.ToDecimal(Convert.ToDecimal((sender as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (sender as RadNumericTextBox).Text) * Convert.ToDecimal((Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[varGridEditableItem.ItemIndex][pconst_grdInvoiceInformation_AlloyRate]))) + varUnitRate);
            Get_Base_Amount();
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
            cmbDeliveryMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier));
            DeliveryModeChange();
            txtExchangeRate.Text = Convert.ToString(1);
            txtExchangeRate.ReadOnly = true;
            Set_Default_OU_Value();

        }

        private void Set_Default_OU_Value()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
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
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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

            //if (dtpInvoiceDate.SelectedDate != null && hdfduedays.Value != "")
            //{
            //    dtpConsideredJobDueDate.SelectedDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInvoiceDate.SelectedDate)).AddDays(Convert.ToDouble(hdfduedays.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfduedays.Value));
            //}
            Set_Invoice_TCD();

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNo);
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
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {

                        //if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        //{
                        //    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                        //    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                        //    {
                        //        txtInvoiceNo.Text = ViewState["InvoiceNo"].ToString();
                        //        ViewState["Search_From_TextChange"] = true;
                        //        btnSearch_Click(sender, e);
                        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["InvoiceNo"];
                        //    }
                        //    else
                        //    {
                        //        Clear_Page_Control(true);
                        //        Set_Operation_Button();
                        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["InvoiceNo"];
                        //    }
                        //    ViewState["InvoiceNo"] = "";
                        //    ViewState["ConfirmationPostBack_Save"] = false;
                        //    hdfSoftwareSubComponentID.Value = "";
                        //}
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            if ((Convert.ToBoolean(varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1]))) == true)
                            {
                                btnPrint_Click(sender, e);
                                Clear_Page_Control(true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["InvoiceNo"];
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["InvoiceNo"];
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                            }
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnPrint.ID.ToString(), false);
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
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                ViewState["OrganizationUnit"] = txtOrganizationUnitCode.Text;
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDeliveryBoyEMPCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDeliveryBoyEMPID);
                                            varControlArrayList.Add(txtDeliveryBoyEMPCode);
                                            varControlArrayList.Add(txtDeliveryBoyEMP);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (hdfDeliveryBoyEMPID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                    {

                                        if (varSearchComponent[2].ToString() == txtOutgoingcourier.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfoutgoingcourierid);
                                            varControlArrayList.Add(txtOutgoingcourier);
                                            varControlArrayList.Add(txtOutgoingdescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfoutgoingcourierid.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                            }
                                        }
                                    }
                                    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService:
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

                                //break;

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
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(cmbCurrency);
                                            varControlArrayList.Add(hdfGroupTCDID);
                                            varControlArrayList.Add(txtGroupTCDCode);
                                            varControlArrayList.Add(txtGroupTCD);
                                            varControlArrayList.Add(hdfEmergencyGroupTCDID);
                                            varControlArrayList.Add(txtEmergencyGroupTCDCode);
                                            varControlArrayList.Add(txtEmergencyGroupTCD);
                                            varControlArrayList.Add(txtCustomerCreditLimit);
                                            varControlArrayList.Add(txtInvoiceCreditLimit);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_10, varSearchComponent.Length);
                                            if (hdfCustomerID.Value == "")
                                            {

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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                                                }
                                                if (new BL_Common.Form_Common_Method().Check_PP_MCustomer_BlockDelivery(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value)))
                                                {
                                                    ajxmngr.Alert("Customer is blocked for delivery(CSI) kindly contact admin.");
                                                    hdfCustomerID.Value = "";
                                                    txtCustomerCode.Text = "";
                                                    txtCustomer.Text = "";
                                                    hdfBillingBranchID.Value = "";
                                                    txtBillingBranchCode.Text = "";
                                                    txtBillingBranch.Text = ""; cmbCurrency.Enabled = true;
                                                    cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                                    hdfEmergencyGroupTCDID.Value = "";
                                                    txtEmergencyGroupTCDCode.Text = "";
                                                    txtEmergencyGroupTCD.Text = "";
                                                    txtCustomerCreditLimit.Text = "";
                                                    txtInvoiceCreditLimit.Text = "";
                                                    hdfGroupTCDID.Value = "";
                                                    txtGroupTCDCode.Text = "";
                                                    txtGroupTCD.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                    return;
                                                }
                                            }
                                            //if (hdfduedays.Value != "" && dtpInvoiceDate.SelectedDate != null)
                                            //{
                                            //    dtpConsideredJobDueDate.SelectedDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInvoiceDate.SelectedDate)).AddDays(Convert.ToDouble(hdfduedays.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfduedays.Value));
                                            //}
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
                                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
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
                                                Set_Grid_Value_From_DataSet_Invoice_TCD(true, true);
                                                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                                                txtNetAmount.Text = txtGrossAmount.Text;
                                                txtTCDAmount.Text = "";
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

        protected void cmbDeliveryMode_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            DeliveryModeChange();

            if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)))
            {
                hdfDeliveryBoyEMPID.Value = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingCourierAWBNo);
            }
            else if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)))
            {
                hdfoutgoingcourierid.Value = "";
                txtOutgoingcourier.Text = "";
                txtOutgoingdescription.Text = "";
                txtOutgoingCourierAWBNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
            }
            else
            {
                hdfDeliveryBoyEMPID.Value = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                hdfoutgoingcourierid.Value = "";
                txtOutgoingcourier.Text = "";
                txtOutgoingdescription.Text = "";
                txtOutgoingCourierAWBNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
            }
        }

        private void DeliveryModeChange()
        {
            if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)))
            {
                txtOutgoingcourier.ReadOnly = false;
                imgbtnCourier.Enabled = true;
                txtOutgoingCourierAWBNo.ReadOnly = false;
                txtDeliveryBoyEMPCode.ReadOnly = true;
                imgbtnDeliveryBoyEMP.Enabled = false;

                rqfvOutgoingcourier.Enabled = true;
                rqfvOutgoingCourierAWBNo.Enabled = true;
                rqfvDeliveryBoyEMPCode.Enabled = false;

                lblOutgoingcourier.Font.Bold = true;
                lblDeliveryBoyEMP.Font.Bold = false;
                lblOutgoingCourierAWBNo.Font.Bold = true;
                SearchDefaultCourier();

            }
            else if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)))
            {
                txtOutgoingcourier.ReadOnly = true;
                imgbtnCourier.Enabled = false;
                txtOutgoingCourierAWBNo.ReadOnly = true;
                txtDeliveryBoyEMPCode.ReadOnly = false;
                imgbtnDeliveryBoyEMP.Enabled = true;

                rqfvOutgoingcourier.Enabled = false;
                rqfvOutgoingCourierAWBNo.Enabled = false;
                rqfvDeliveryBoyEMPCode.Enabled = true;

                lblOutgoingcourier.Font.Bold = false;
                lblDeliveryBoyEMP.Font.Bold = true;
                lblOutgoingCourierAWBNo.Font.Bold = false;

            }
            else
            {
                txtOutgoingcourier.ReadOnly = true;
                imgbtnCourier.Enabled = false;
                txtOutgoingCourierAWBNo.ReadOnly = true;
                txtDeliveryBoyEMPCode.ReadOnly = true;
                imgbtnDeliveryBoyEMP.Enabled = false;

                rqfvOutgoingcourier.Enabled = false;
                rqfvOutgoingCourierAWBNo.Enabled = false;
                rqfvDeliveryBoyEMPCode.Enabled = false;

                lblOutgoingcourier.Font.Bold = false;
                lblDeliveryBoyEMP.Font.Bold = false;
                lblOutgoingCourierAWBNo.Font.Bold = false;

            }
        }

        protected void imgbtnCourier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOutgoingcourier_TextChanged(sender, e);
        }

        protected void imgbtnDeliveryBoyEMP_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDeliveryBoyEMPCode_TextChanged(sender, e);
        }
        protected void txtDeliveryBoyEMPCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtDeliveryBoyEMPCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliveryBoyEMPCode.ID, out My_DataRow
                , (byte)BL_Common.Common.Enum_SituationID.Five, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);

            ViewState["ImageButtonClicked"] = false;
            hdfDeliveryBoyEMPID.Value = My_DataRow["ID"].ToString();
            txtDeliveryBoyEMPCode.Text = My_DataRow["Code"].ToString();
            txtDeliveryBoyEMP.Text = My_DataRow["Description"].ToString();

            if (hdfDeliveryBoyEMPID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
            }


        }

        protected void txtOutgoingcourier_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtOutgoingcourier.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOutgoingcourier.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfoutgoingcourierid.Value = My_DataRow["ID"].ToString();
            txtOutgoingcourier.Text = My_DataRow["Code"].ToString();
            txtOutgoingdescription.Text = My_DataRow["Description"].ToString();

            if (hdfoutgoingcourierid.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            switch (Convert.ToByte(cmbInvoice.SelectedValue))
            {

                //case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithAlternativeJobNo:
                //    {

                //        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithAltNo.rpt"));
                //    }
                //    break;
                case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.Standard:
                    {
                        //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerServiceInvoice.rpt"));
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CreateInvoice.rpt"));

                        string vaOUCode = txtOrganizationUnitCode.Text.Trim(), LogoFolderPath = "";
                        LogoFolderPath = "/OULogo/";
                    
                        myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + LogoFolderPath) + (vaOUCode).ToUpper() + ".JPG") + "\"";

                    }
                    break;
                    //case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithOrderNo:
                    //    {
                    //        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithOrderNo.rpt"));
                    //    }
                    //    break;
                    //case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithoutPatientName:
                    //    {
                    //        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithOutPatientName.rpt"));
                    //    }
                    //    break;

                    //case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithPatientName:
                    //    {
                    //        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithPatientName.rpt"));
                    //    }
                    //    break;
                    //case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithSubDoctorandModelNo:
                    //    {
                    //        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithSubDr.rpt"));
                    //    }
                    //    break;
                    //case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.ThirdPartyInvoice:
                    //    {
                    //        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_ThirdParty_Invoice.rpt"));
                    //    }
                    //    break;
            }
            ////myReportDocument.Load(Server.MapPath("/Reports/rpt_pp_CustomerInvoiceWithAltNo.rpt"));
            //// myReportDocument.Load(Server.MapPath("/Reports/rpt_pp_CustomerInvoiceWithOrderNo.rpt"));
            //myReportDocument.Load(Server.MapPath("/Reports/rpt_pp_CustomerInvoiceWithOutPatientName.rpt"));
            //// myReportDocument.Load(Server.MapPath("/Reports/rpt_pp_CustomerInvoiceWithPatientName.rpt"));
            //// myReportDocument.Load(Server.MapPath("/Reports/rpt_pp_CustomerInvoiceWithSubDr.rpt"));
            if (objWS_ProductionPlanning.Show_RPT_PP_CustomerServiceInvoice(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService,
                objLogin_Information.OrganizationLanguageID,
                objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                Convert.ToInt32(hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
                Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["CustomerServiceInvoiceID"]), Convert.ToInt32(hdfBillingBranchID.Value),
                objLogin_Information.LoginCompanyID,
                Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
               "", "", (null as DataSet), Convert.ToByte(cmbInvoice.SelectedValue), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }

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
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    txtNetAmount.Text = txtGrossAmount.Text;
                    txtTCDAmount.Text = "";
                    grdInvoiceTCD.Rebind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                }
            }
            else
            {
                txtGroupTCDCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TCustomerInvoice_ClientService_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }


        protected void grdInvoiceTCD_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column_Invoice_TCD"]) == true)
            {
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    if ((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Checked == false)
                    {
                        grdInvoiceTCD.Items[i].Edit = true;
                    }
                }
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = false;
                grdInvoiceTCD.Rebind();
            }
        }

        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, e);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if (Convert.ToByte((item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                {
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                }
                if (Convert.ToByte((item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                {
                    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                }

                (item[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            }
        }

        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalAmount = 0;
            if ((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToByte(row[pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDouble(row[pconst_grdInvoiceTCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdInvoiceTCD_Amount].ToString());
                    }
                }
                txtTCDAmount.Text = varTotalAmount.ToString();
                txtNetAmount.Text = (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)).ToString();
                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    e.Result = varTotalAmount;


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
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtPercent_TextChanged);

                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtAmount_TextChanged);

                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralLedgerAccount_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);

                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplier_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_SupplierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);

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
                objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
                //txtTCDAmount.Text = objWS_General.Compute_Net_Amount((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
                txtNetAmount.Text = (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + objWS_General.Compute_Net_Amount((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information])).ToString();
            }
            grdInvoiceTCD.Rebind();
        }

        protected void txtAmount_TextChanged(object sender, EventArgs e)
        {
            Update_Into_TCD_Detail_DataSet();
            if (txtGrossAmount.Text != "")
            {
                objWS_General = new WS_DentaSoft.WS_General();
                objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
                // txtTCDAmount.Text = objWS_General.Compute_Net_Amount((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
                //txtNetAmount.Text = (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + objWS_General.Compute_Net_Amount((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information])).ToString();
            }
            grdInvoiceTCD.Rebind();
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
                        if (Convert.ToInt32((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_TCDID]) == Convert.ToInt32((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text))
                        {
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Percentage] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Amount] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID].Controls[0] as RadNumericTextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierID] = Convert.ToInt32((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text);
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierCode] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Supplier] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_GeneralLedgerAccountID] = Convert.ToInt32((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text);
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_GeneralLedgerAccountCode] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_GeneralLedgerAccount] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Remark] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Remark].Controls[0] as TextBox).Text;
                        }
                    }
                }
                (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].AcceptChanges();
                (Session["Common_Invoice_TCD_DataSet"] as DataSet).AcceptChanges();
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return returnVal;
        }

        #endregion

        private void Set_Invoice_TCD()
        {
            if (Session["Common_Invoice_TCD_DataSet"] != null)
            {
                if (hdfGroupTCDID.Value == "" || dtpInvoiceDate.SelectedDate == null)
                {
                    (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                    (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].AcceptChanges();
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                }
                Update_Into_TCD_Detail_DataSet();
                if (txtGrossAmount.Text != "")
                {
                    objWS_General = new WS_DentaSoft.WS_General();
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    //txtTCDAmount.Text = objWS_General.Compute_Net_Amount((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
                    txtNetAmount.Text = (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)).ToString();
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    txtTCDAmount.Text = "";
                    txtNetAmount.Text = "";
                }
                grdInvoiceTCD.Rebind();
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                    txtSupplier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox), e);

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];

                    txtGeneralLedgerAccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                }
            }
        }

        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, 0, 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 0);
                    Session["Common_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService, Convert.ToInt32(ViewState["CustomerServiceInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 0);
                    Session["Common_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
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

        private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceTCD.DataSource = (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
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



        private void SearchDefaultCourier()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            SearchResult = objWS_ProductionPlanning.PP_MCourier_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", "", "", "", true, false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfoutgoingcourierid.Value = Sql_MyDataSet.Tables[0].Rows[0]["CourierID"].ToString();
                txtOutgoingcourier.Text = Sql_MyDataSet.Tables[0].Rows[0]["Code"].ToString();
                txtOutgoingdescription.Text = Sql_MyDataSet.Tables[0].Rows[0]["Description"].ToString();
            }
        }

        protected void btnSendMail_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerServiceInvoice.rpt"));

            string AzurePath = "";

            string varInvoiceNo = txtInvoiceNo.Text;

            var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.Customer_Service_Invoice); //Customer_Service_Invoice
            string folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

            string filName = folderPath + varInvoiceNo.ToUpper() + ".PDF";

            if (!System.IO.Directory.Exists(folderPath))
            {
                System.IO.Directory.CreateDirectory(folderPath);
            }
            if (varInvoiceNo.Trim().Contains("/") == false)
            {

                try
                {
                    myReportDocument = objWS_ProductionPlanning.Export_RPT_PP_CustomerInvoice_ClientService(Session, this, myReportDocument,
                   (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService,
                   objLogin_Information.OrganizationLanguageID,
                   objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                   Convert.ToInt32(hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
                   Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["CustomerServiceInvoiceID"]), Convert.ToInt32(hdfBillingBranchID.Value),
                   objLogin_Information.LoginCompanyID,
                   Convert.ToInt32(hdfBillingBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBillingBranchID.Value),
                  "", "", (null as DataSet), Convert.ToByte(cmbInvoice.SelectedValue), 0, 0, (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet));

                    if (File.Exists(filName))
                        File.Delete(filName);

                    myReportDocument.Refresh();
                    myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, filName);

                    // Azure Start 
                    new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.Customer_Service_Invoice, filName, AzurePath, "");
                    //Azure End

                    //sudhir
                    BL_Common.Document_FilesDTO documentFilesDTO = new BL_Common.Document_FilesDTO();

                    documentFilesDTO.DocumentID = 0;
                    documentFilesDTO.VersionNumber = 1;
                    documentFilesDTO.RelatedVersionID = 1;
                    documentFilesDTO.RelatedVersionNumber = 1;
                    documentFilesDTO.FolderId = (int)BL_Common.Common.Enum_FolderID.Customer_Service_Invoice;
                    documentFilesDTO.StatusID = 1;
                    documentFilesDTO.Description = null;
                    documentFilesDTO.FileName = varInvoiceNo.ToUpper();
                    documentFilesDTO.VirtualFilePath = null;
                    documentFilesDTO.PhysicalFilePath = folderPath;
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

                    new BL_Common.Form_Common_Method().SaveDocumentFiles(documentFilesDTO);

                    SendMail(emailAttachmentID);
                }
                catch (Exception ex)
                {

                    myReportDocument.Close();
                    myReportDocument.Dispose();
                    ajxmngr.Alert(ex.Message);
                    return;
                }
            }

            myReportDocument.Close();
            myReportDocument.Dispose();
            ajxmngr.Alert("Email Sent Successfully.");
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);

        }

        protected void SendMail(Guid emailAttachmentID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet CustomerInvoice_ClientService_Detail_DataSet;
            CustomerInvoice_ClientService_Detail_DataSet = (Session["PP_TCustomerInvoice_ClientService_Detail_DataSet"] as DataSet);

            DataSet CustomerInvoice_ClientService_DataSet;
            CustomerInvoice_ClientService_DataSet = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet);

            int varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService;

            DateTime dt = Convert.ToDateTime(dtpInvoiceDate.SelectedDate);
            string InvoiceDate = dt.ToShortDateString();

            DataView view = new DataView(CustomerInvoice_ClientService_Detail_DataSet.Tables[0]);
            DataTable distinctValues = view.ToTable(true, "JobEntryNo");

            string varCount = NumbersToWords(distinctValues.Rows.Count);

            if (CustomerInvoice_ClientService_Detail_DataSet != null)
            {
                string EmailMessageTemplate = string.Empty;
                EmailMessageTemplate = new BL_Common.Form_Common_Method().GetEmailMessageTextSender((short)varSoftwareSubComponentID);
                if (!String.IsNullOrEmpty(EmailMessageTemplate))
                {
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<count>>", varCount);
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<CourierName>>", txtOutgoingcourier.Text.ToString());
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<TrackingNo>>", txtOutgoingCourierAWBNo.Text.ToString());
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<InvoiceDate>>", InvoiceDate);
                }
                //Database insertion code
                BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();

                objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                objEmailTransactionDTO.EmailCC = "";
                objEmailTransactionDTO.EmailBcc = "";
                objEmailTransactionDTO.Subject = "Shipment sent - " + txtOutgoingcourier.Text + " Tracking No. " + txtOutgoingCourierAWBNo.Text + " - " + InvoiceDate;
                objEmailTransactionDTO.MessageText = EmailMessageTemplate;
                objEmailTransactionDTO.ScheduledOn = Convert.ToDateTime(objLogin_Information.ServerDate);
                objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                objEmailTransactionDTO.Status = 0;
                objEmailTransactionDTO.EmailTypeID = 1;
                objEmailTransactionDTO.SituationCode = (short)varSoftwareSubComponentID;
                objEmailTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
                objEmailTransactionDTO.SituationDescription = "Customer Service Invoice";
                objEmailTransactionDTO.TransactionNumber = txtInvoiceNo.Text;
                objEmailTransactionDTO.CustomerID = Convert.ToInt32(hdfCustomerID.Value);
                objEmailTransactionDTO.BranchID = Convert.ToInt32(hdfBillingBranchID.Value == "" ? "0" : hdfBillingBranchID.Value);
                objEmailTransactionDTO.JobEntryNo = txtInvoiceNo.Text;
                objEmailTransactionDTO.EmailAttachmentsID = emailAttachmentID;
                objEmailTransactionDTO.DoctorID = Convert.ToInt32(CustomerInvoice_ClientService_Detail_DataSet.Tables[0].Rows[0]["DoctorID"]);
                objEmailTransactionDTO.IsManual = true;
                BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, null);
            }
        }
        public static string NumbersToWords(int inputNumber)
        {
            int inputNo = inputNumber;

            if (inputNo == 0)
                return "Zero";

            int[] numbers = new int[4];
            int first = 0;
            int u, h, t;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            if (inputNo < 0)
            {
                sb.Append("Minus ");
                inputNo = -inputNo;
            }

            string[] words0 = {"" ,"One ", "Two ", "Three ", "Four ",
            "Five " ,"Six ", "Seven ", "Eight ", "Nine "};
            string[] words1 = {"Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ",
            "Fifteen ","Sixteen ","Seventeen ","Eighteen ", "Nineteen "};
            string[] words2 = {"Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ",
            "Seventy ","Eighty ", "Ninety "};
            string[] words3 = { "Thousand ", "Lakh ", "Crore " };

            numbers[0] = inputNo % 1000; // units
            numbers[1] = inputNo / 1000;
            numbers[2] = inputNo / 100000;
            numbers[1] = numbers[1] - 100 * numbers[2]; // thousands
            numbers[3] = inputNo / 10000000; // crores
            numbers[2] = numbers[2] - 100 * numbers[3]; // lakhs

            for (int i = 3; i > 0; i--)
            {
                if (numbers[i] != 0)
                {
                    first = i;
                    break;
                }
            }
            for (int i = first; i >= 0; i--)
            {
                if (numbers[i] == 0) continue;
                u = numbers[i] % 10; // ones
                t = numbers[i] / 10;
                h = numbers[i] / 100; // hundreds
                t = t - 10 * h; // tens
                if (h > 0) sb.Append(words0[h] + "Hundred ");
                if (u > 0 || t > 0)
                {
                    if (h > 0 || i == 0)
                        if (t == 0)
                            sb.Append(words0[u]);
                        else if (t == 1)
                            sb.Append(words1[u]);
                        else
                            sb.Append(words2[t - 2] + words0[u]);
                }
                if (i != 0) sb.Append(words3[i - 1]);
            }
            return sb.ToString().TrimEnd();
        }

        //Start...Srinivas

        private void ActivateRelatedButtons()
        {
            string pattern = "[\\~#%&*{}/:<>?|\"-]";
            string replacement = "-";
            Regex regEx = new Regex(pattern);
            string varInvoiceNo = Regex.Replace(regEx.Replace(txtInvoiceNo.Text.Trim(), replacement), @"\s+", " ");

            int varModuleSoftwareSubComponentID = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService);
            lnkbtnUploadDocuments.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["CustomerServiceInvoiceID"]) + " ,'" + Server.UrlEncode(varInvoiceNo).Replace("'", "\\'") + "','" + Server.UrlEncode("").Replace("'", "\\'") + "','" + varModuleSoftwareSubComponentID + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "')");

        }

        private void DeActivateRelatedButtons()
        {
            lnkbtnUploadDocuments.Attributes.Remove("Onclick");
        }
        #region set Link Button

        protected void set_Link_Button_Information()
        {
            if ((bool)ViewState["ScreenInEditMode"])
            {
                lnkbtnUploadDocuments.Enabled = true;

            }
            else
            {
                DeActivateRelatedButtons();
                lnkbtnUploadDocuments.Enabled = false;

            }
        }
        #endregion
        //End...Srinivas



        protected void btnExport_Click(object sender, EventArgs e)
        {
            btnSearch_Click(null, null);
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSearch.ID, false);

            if (Session["PP_TCustomerInvoice_ClientService_DataSet"] != null)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                string FolderPath = string.Empty;
                string Directory = string.Empty;

                ReportDocument myReportDocument = new ReportDocument();
                //if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                //{
                //    switch (Convert.ToByte(cmbInvoice.SelectedValue))
                //    {

                //        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithAlternativeJobNo:
                //            {

                //                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithAltNo.rpt"));
                //            }
                //            break;
                //        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.Standard:
                //            {
                //                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice.rpt"));
                //            }
                //            break;
                //        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithOrderNo:
                //            {
                //                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithOrderNo.rpt"));
                //            }
                //            break;
                //        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithoutPatientName:
                //            {
                //                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithOutPatientName.rpt"));
                //            }
                //            break;

                //        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithPatientName:
                //            {
                //                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithPatientName.rpt"));
                //            }
                //            break;
                //        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithSubDoctorandModelNo:
                //            {
                //                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithSubDr.rpt"));
                //            }
                //            break;
                //        case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.ThirdPartyInvoice:
                //            {
                //                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_ThirdParty_Invoice.rpt"));
                //            }
                //            break;
                //    }
                //}
                //else
                //{
                //    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerServiceInvoice.rpt"));
                //}

                switch (Convert.ToByte(cmbInvoice.SelectedValue))
                {

                    //case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithAlternativeJobNo:
                    //    {

                    //        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithAltNo.rpt"));
                    //    }
                    //    break;
                    case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.Standard:
                        {
                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerServiceInvoice.rpt"));
                        }
                        break;
                }
                var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.Customer_Service_Invoice);
                string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

                for (int i = 0; i < (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    DateTime varTransactionDate = Convert.ToDateTime((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[i]["TransactionDate"]);
                    string varInvoiceNo = (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[i]["TransactionNumber"].ToString();

                    if (varInvoiceNo.Trim().Contains("/") == false)
                    {
                        try
                        {
                            ExporttoDisk_Bulk((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[i]["TransactionNumber"].ToString(),
                                (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[i]["OrganizationUnit"].ToString(),
                                Convert.ToInt32((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[i]["ReferenceID"].ToString()),
                                Convert.ToInt32((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[i]["CustomerServiceInvoiceID"].ToString()),
                                Convert.ToInt32((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[i]["CustomerBranchID"]),
                                Convert.ToInt32((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[i]["CustomerID"]),
                                Convert.ToDateTime((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[i]["TransactionDate"]),
                                0,
                                myReportDocument, Convert.ToInt32(cmbInvoice.SelectedValue)
                                , serverPhysicalFilePath//Srinivas
                                , Convert.ToInt32((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[i]["OrganizationUnitID"].ToString()),//Srinivas
                                false,
                                "",
                                "",
                                "",
                               0,
                               (Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerInvoice_ClientService].Rows[i]["OrganizationUnit"].ToString());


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


            }
        }


        private void ExporttoDisk_Bulk(string varInvoiceNo, string varOU, int varReferenceID, int varCustomerInvoiceID, int varCustomerBranchID, int varCustomerID, DateTime varTransactionDate, Decimal varNetAmountINR, ReportDocument myReportDocument, int varInvoiceTypeID, string serverPhysicalFilePath, int varOrganizationUnitID, bool varIsManual, string varCC_PhoneNo, string varCC_Email_ID, string varCity, int varDeliveryZoneID, string varInvoiceOrganizationunit)
        {
            try
            {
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
                      //  myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerServiceInvoice.rpt"));
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CreateInvoice.rpt"));
                    }

                    try
                    {
                        string vaOUCode = txtOrganizationUnitCode.Text.Trim(), LogoFolderPath = "";
                        LogoFolderPath = "/OULogo/";
                        myReportDocument.Load(Server.MapPath("~/Reports/rpt_pp_CreateInvoice.rpt"));

                        myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + LogoFolderPath) + (vaOUCode).ToUpper() + ".JPG") + "\"";

                        myReportDocument = objWS_ProductionPlanning.Show_RPT_PP_CustomerServiceInvoice_Export(Session, this, myReportDocument,
                                  (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService,
                                  objLogin_Information.OrganizationLanguageID,
                                  objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                                  Convert.ToInt32(hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
                                  varReferenceID,
                                  varCustomerInvoiceID,
                                  //Convert.ToInt32(hdfBillingBranchID.Value),
                                  Convert.ToInt32(varCustomerBranchID),
                                  objLogin_Information.LoginCompanyID,
                                  Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                                  "", "", (null as DataSet), Convert.ToByte(cmbInvoice.SelectedValue), 0, 0);

                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    myReportDocument.Refresh();
                    string varDate = dtpInvoiceDate.SelectedDate.Value.ToString("dd-MMM-yyyy");
                    FolderPath = "~/Reports/Statements/" + objLogin_Information.LoginOULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + "Standard" + "/" + varDate + "/" + varInvoiceNo.ToString().ToUpper() + ".PDF";
                    Directory = "~/Reports/Statements/" + objLogin_Information.LoginOULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + "Standard" + "/" + varDate;
                    string AzurePath = objLogin_Information.LoginOULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + "Standard" + "/" + varDate;


                    string varServerFolderPath = string.Empty;
                    string varServerDirectory = string.Empty;
                    string varVirtualFolderPath = string.Empty;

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
                    new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.Customer_Service_Invoice, varServerFolderPath, AzurePath, varServerDirectory);
                    //Azure End

                    objWS_ProductionPlanning.Dispose();

                    //if (objLogin_Information.NatureOfBusinessID != Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                    //{
                    myReportDocument.Close();
                    myReportDocument.Dispose();
                    // }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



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
                var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.Customer_Service_Invoice);
                string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
                string varDate = dtpInvoiceDate.SelectedDate.Value.ToString("dd-MMM-yyyy");
                DateTime varTransactionDate = dtpInvoiceDate.SelectedDate.Value;
                string Directory = serverPhysicalFilePath + objLogin_Information.LoginOULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + "Standard/" + varDate;

                string varMergeFileName = "Merge_" + varDate + ".pdf";

                DirectoryInfo di = new DirectoryInfo(Directory);
                if (di.Exists)
                {
                    if (di.GetDirectories().Count() > 0)
                    {
                        foreach (var cityFolder in di.GetDirectories())
                        {
                            FileInfo[] files = cityFolder.GetFiles("*.pdf");

                            if (files.Length == 0)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, imgbtnMerge);
                                ajxmngr.Alert("No files Found for the selected date invoice.");
                                return;
                            }
                            string varFileNames = "", varFinalMergeFile = "";
                            for (int i = 0; i < files.Length; i++)
                            {
                                if (files[i].Name != varMergeFileName)
                                    varFileNames = varFileNames + "," + files[i].FullName;
                            }
                            if (varFileNames != "")
                            {

                                if (File.Exists(Directory + "\\" + varMergeFileName))
                                    File.Delete(Directory + "\\" + varMergeFileName);

                                varFinalMergeFile = Directory + "\\" + varMergeFileName;
                                MergePDFs(varFinalMergeFile, varFileNames.Substring(1));
                            }

                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, imgbtnMerge);
                            ajxmngr.Alert("File Merged");

                        }
                    }
                    else
                    {
                        FileInfo[] files = di.GetFiles("*.pdf");

                        if (files.Length == 0)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, imgbtnMerge);
                            ajxmngr.Alert("No files Found for the selected date invoice.");
                            return;
                        }
                        string varFileNames = "", varFinalMergeFile = "";
                        for (int i = 0; i < files.Length; i++)
                        {
                            if (files[i].Name != varMergeFileName)
                                varFileNames = varFileNames + "," + files[i].FullName;
                        }
                        if (varFileNames != "")
                        {

                            if (File.Exists(Directory + "\\" + varMergeFileName))
                                File.Delete(Directory + "\\" + varMergeFileName);

                            varFinalMergeFile = Directory + "\\" + varMergeFileName;
                            MergePDFs(varFinalMergeFile, varFileNames.Substring(1));
                        }

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, imgbtnMerge);
                        ajxmngr.Alert("File Merged");
                    }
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
        private void MergePDFs(string outPutFilePath, string filesPath)
        {
            List<PdfReader> readerList = new List<PdfReader>();
            string[] filesPath1 = filesPath.Split(',');
            foreach (var File in filesPath1)
            {
                PdfReader pdfReader = new PdfReader(File);
                readerList.Add(pdfReader);
            }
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


        protected void btnDownload_Click(object sender, EventArgs e)
        {

            if (Session["PP_TCustomerInvoice_ClientService_DataSet"] != null)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                string FolderName = string.Empty;
                string zipName = string.Empty;
                var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.Customer_Service_Invoice);
                string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
                string FinalFile = "", varMergeFileName = "";
                string varDate = dtpInvoiceDate.SelectedDate.Value.ToString("dd-MMM-yyyy");
                varMergeFileName = "Merge_" + varDate + ".pdf";
                using (ZipFile zip = new ZipFile())
                {
                    zip.AlternateEncodingUsage = ZipOption.AsNecessary;

                    if (cmbInvoice.SelectedValue == "5")
                    {
                        FolderName = "/WithoutPatient";
                        FinalFile = (serverPhysicalFilePath + objLogin_Information.LoginOULegacyCode + "/" + (Convert.ToDateTime((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[0].Rows[0]["TransactionDate"])).ToString("yyyy") + "/" + (Convert.ToDateTime((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[0].Rows[0]["TransactionDate"])).ToString("MMMM") + FolderName + "/" + varDate + "/" + varMergeFileName);

                    }
                    else
                    {
                        FolderName = "/Standard";
                        FinalFile = (serverPhysicalFilePath + objLogin_Information.LoginOULegacyCode + "/" + (Convert.ToDateTime((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[0].Rows[0]["TransactionDate"])).ToString("yyyy") + "/" + (Convert.ToDateTime((Session["PP_TCustomerInvoice_ClientService_DataSet"] as DataSet).Tables[0].Rows[0]["TransactionDate"])).ToString("MMMM") + FolderName + "/" + varDate + "/" + varMergeFileName);
                    }


                    if (File.Exists(FinalFile))
                    {
                        zip.AddFile(FinalFile, "Files").FileName = varMergeFileName;
                    }
                    Response.Clear();
                    Response.BufferOutput = false;
                    if (cmbInvoice.SelectedValue == "5")
                    {
                        zipName = "CSI_Standard_WithoutPatient.zip";
                    }
                    else
                    {
                        zipName = "Merge_" + varDate + ".zip";
                    }
                    Response.ContentType = "application/zip";
                    Response.AddHeader("content-disposition", "attachment; filename=" + zipName);
                    zip.Save(Response.OutputStream);
                    Response.End();
                }
            }

        }
    }
}
